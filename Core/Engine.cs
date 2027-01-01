using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace CrtInstaller {
internal abstract class Profile {
    public string Name,AppId,Exe,RelativeDir,Backup,After;
    public string[] Choices,Hints;
    public int DefaultChoice;
    public bool Scale;
    public readonly Dictionary<string,string> Originals=new Dictionary<string,string>();
    public readonly Dictionary<string,string> Payloads=new Dictionary<string,string>();
    public abstract void Build(string target,Dictionary<string,byte[]> files,int mode,int percent);
}
internal static class Steam {
    static string[] Values(string path,string key) {
        if(!File.Exists(path))return new string[0];
        return Regex.Matches(File.ReadAllText(path),"\""+key+"\"\\s+\"([^\"]+)\"",RegexOptions.IgnoreCase)
            .Cast<Match>().Select(m=>m.Groups[1].Value.Replace(@"\\",@"\")).ToArray();
    }
    public static string Find(Profile p,string root) {
        if(String.IsNullOrEmpty(root))return "";
        foreach(string library in new[]{root}.Concat(Values(Path.Combine(root,@"steamapps\libraryfolders.vdf"),"path"))) {
            var folder=Path.Combine(library,"steamapps");
            foreach(string name in Values(Path.Combine(folder,"appmanifest_"+p.AppId+".acf"),"installdir")) {
                if(name!=Path.GetFileName(name)||name==".."||name==".")continue;
                var path=Path.Combine(folder,"common",name);
                if(File.Exists(Path.Combine(path,p.Exe)))return path;
            }
        }
        return "";
    }
    public static string Detect(Profile p) {
        foreach(string key in new[]{@"HKEY_CURRENT_USER\Software\Valve\Steam",@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam",@"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam",""}) {
            try {
                string root=key==""?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam"):
                    Registry.GetValue(key,key.StartsWith("HKEY_CURRENT")?"SteamPath":"InstallPath",null) as string;
                var found=Find(p,root);
                if(found!="")return found;
            } catch(Exception) { /* Manual selection remains available. */ }
        }
        return "";
    }
}
internal sealed class Install {
    readonly Profile p;
    readonly string target,backup,state;
    readonly Dictionary<string,string> before=new Dictionary<string,string>();
    readonly HashSet<string> known=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    public bool Patched,CanRestore;
    public readonly string Root;
    public static byte[] Resource(string name) {
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using(var b=new MemoryStream()){
            if(s==null)throw new InvalidDataException("Missing embedded file: "+name);
            s.CopyTo(b);return b.ToArray();
        }
    }
    public static string Hash(byte[] b){
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(b)).Replace("-","");
    }
    static string Digest(string f){return File.Exists(f)?Hash(File.ReadAllBytes(f)):null;}
    static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);}
    static void Regular(string path){
        if(File.Exists(path)||Directory.Exists(path))
            Check((File.GetAttributes(path)&FileAttributes.ReparsePoint)==0,"Linked target or backup. Select the real installation.");
    }
    public Install(Profile profile,string input){
        p=profile;
        input=input.Trim().Trim('"');
        Check(input.Length>0,"Select the folder containing "+p.Exe+".");
        Root=Path.GetFullPath(input);
        if(File.Exists(Root)&&String.Equals(Path.GetFileName(Root),p.Exe,StringComparison.OrdinalIgnoreCase))
            Root=Path.GetDirectoryName(Root);
        Check(File.Exists(Path.Combine(Root,p.Exe)),"Choose the game folder containing "+p.Exe+".");
        target=Path.Combine(Root,p.RelativeDir);
        backup=Path.Combine(Root,p.Backup);
        state=Path.Combine(backup,"installed.txt");
        Regular(backup);Regular(state);Regular(target);
        if(File.Exists(state))foreach(var line in File.ReadAllLines(state))
            if(Regex.IsMatch(line,"^[0-9A-Fa-f]{64}$"))known.Add(line);
        CanRestore=true;
        foreach(var pair in p.Originals){
            var file=Path.Combine(target,pair.Key);
            var original=Path.Combine(backup,pair.Key);
            Regular(file);Regular(original);
            string current=before[pair.Key]=Digest(file);
            Check(current!=null,"Missing "+pair.Key+". Check the game folder.");
            if(current!=pair.Value){
                Check(known.Contains(current),"Unsupported build or modified "+pair.Key+". No files changed.");
                Patched=true;
            }
            var saved=Digest(original);
            if(saved==null)CanRestore=false;
            else Check(saved==pair.Value,"Damaged backup of "+pair.Key+". No files changed.");
        }
        foreach(var pair in p.Payloads){
            string f=Path.Combine(target,pair.Key);Regular(f);
            var current=before[pair.Key]=Digest(f);
            Check(current==null||current==pair.Value,"Unknown "+pair.Key+". Restore with the previous installer first.");
            Patched|=current!=null;
        }
        Check(!Patched||CanRestore,"Original backup missing. Check the game files in Steam.");
        CanRestore&=Patched;
    }
    void Closed(){
        foreach(var proc in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(p.Exe)))
            using(proc){throw new InvalidOperationException("Close "+p.Name+" before applying or restoring.");}
    }
    // Write in the same directory so individual replacements are atomic.
    static void Put(string path,byte[] data){
        if(data==null){File.Delete(path);return;}
        string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try {
            File.WriteAllBytes(temp,data);
            Check(Digest(temp)==Hash(data),"Staging verification failed.");
            if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
        } finally{if(File.Exists(temp))File.Delete(temp);}
    }
    public void Run(bool restore,int choice,int ui){
        Closed();
        Check(!restore||CanRestore,"No installed patch to restore.");
        Check(choice>=0&&choice<p.Choices.Length&&ui>=75&&ui<=100,"Invalid patch options.");
        var files=new Dictionary<string,byte[]>();
        var prior=new Dictionary<string,byte[]>();
        foreach(var f in before.Keys){
            var path=Path.Combine(target,f);
            prior[f]=File.Exists(path)?File.ReadAllBytes(path):null;
            Check((prior[f]==null?null:Hash(prior[f]))==before[f],"Game files changed. Recheck the folder.");
        }
        foreach(var pair in p.Originals){
            var saved=Path.Combine(backup,pair.Key);
            var original=File.Exists(saved)?File.ReadAllBytes(saved):prior[pair.Key];
            Check(Hash(original)==pair.Value,"Original file check failed.");
            files[pair.Key]=original;
        }
        if(!restore){
            foreach(var pair in p.Payloads){
                var payload=Resource(pair.Key);
                Check(Hash(payload)==pair.Value,"Embedded helper verification failed.");
                files.Add(pair.Key,payload);
            }
            p.Build(target,files,choice,ui);
            Directory.CreateDirectory(backup);
            foreach(var pair in p.Originals){
                string saved=Path.Combine(backup,pair.Key);
                if(!File.Exists(saved)){
                    Check(before[pair.Key]==pair.Value,"Missing original.");
                    using(var stream=new FileStream(saved,FileMode.CreateNew,FileAccess.Write))
                        stream.Write(prior[pair.Key],0,prior[pair.Key].Length);
                }
                Check(Digest(saved)==pair.Value,"Backup verification failed.");
                known.Add(Hash(files[pair.Key]));
            }
            Put(state,Encoding.ASCII.GetBytes(String.Join("\r\n",known)+"\r\n"));
        }
        var order=p.Payloads.Keys.Concat(p.Originals.Keys.Reverse()).ToArray();
        if(restore)Array.Reverse(order);
        var done=new Stack<string>();
        Closed();
        try{
            foreach(var f in order){
                var path=Path.Combine(target,f);
                var next=files.ContainsKey(f)?files[f]:null;
                var expected=next==null?null:Hash(next);
                Check(Digest(path)==before[f],"Another program changed "+f+".");
                if(expected==before[f])continue;
                Put(path,next);done.Push(f);
                Check(Digest(path)==expected,"Verification failed for "+f);
            }
        }catch(Exception error){
            var failed=new List<string>();
            foreach(var f in done){
                try{var path=Path.Combine(target,f);Put(path,prior[f]);if(Digest(path)!=before[f])failed.Add(f);}
                catch{failed.Add(f);}
            }
            if(failed.Count>0)throw new IOException("Rollback incomplete for "+String.Join(", ",failed)+". Keep "+p.Backup+" and verify game files.",error);
            throw;
        }
    }
}
}
