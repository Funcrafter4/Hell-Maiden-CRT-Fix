using System;
using System.IO;
using System.Drawing;
using CrtInstaller;
class CrtTests {
 static void Assert(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine(msg);}
 static string H(string file){return Install.Hash(File.ReadAllBytes(file));}
 [STAThread] static int Main(){
 try{
 Program.Setup();
 var p=new HellMaiden();
 string root=Path.GetFullPath(@"Steam Library [test]\Hell Maiden");
 string dir=Path.Combine(root,p.RelativeDir);
 using(var w=new Window(p))using(var bmp=new Bitmap(w.Width,w.Height)){
 foreach(System.Windows.Forms.Control c in w.Controls){var handle=c.Handle;} w.DrawToBitmap(bmp,new Rectangle(0,0,w.Width,w.Height));bmp.Save("preview.png");}
 var i=new Install(p,"\""+Path.Combine(root,p.Exe)+"\"");
 if(i.CanRestore){i.Run(true,2,100);Console.WriteLine("Existing patch restored");}
 string fresh=Path.Combine("fresh-"+Guid.NewGuid(),"steamapps");
 string copy=Path.GetFullPath(Path.Combine(fresh,"common","Hell Maiden"));
 Directory.CreateDirectory(Path.Combine(copy,p.RelativeDir));
 File.Copy(Path.Combine(root,p.Exe),Path.Combine(copy,p.Exe));
 foreach(var f in Directory.GetFiles(dir))File.Copy(f,Path.Combine(copy,p.RelativeDir,Path.GetFileName(f)));
 File.WriteAllText(Path.Combine(fresh,"appmanifest_"+p.AppId+".acf"),"\"installdir\" \"Hell Maiden\"");
 Assert(Steam.Find(p,Path.GetFullPath(Path.GetDirectoryName(fresh)))==copy,"Steam detection");
 dir=Path.Combine(copy,p.RelativeDir);
 var main=Path.Combine(dir,"Assembly-CSharp.dll");
 using(var locked=File.Open(main,FileMode.Open,FileAccess.Read,FileShare.Read)){
 try{new Install(p,copy).Run(false,0,75);throw new Exception("Lock ignored");}catch(IOException){}
 }
 Assert(!new Install(p,copy).Patched,"Rollback");
 for(int m=0;m<3;m++){
 new Install(p,copy).Run(false,m,new[]{75,95,100}[m]);
 foreach(var f in p.Originals.Keys)Assert(H(Path.Combine(dir,f))==H(p.Choices[m]+"-"+f),p.Choices[m]+" "+f);
 }
 new Install(p,copy).Run(true,2,100);
 Assert(!new Install(p,copy).Patched,"Restore");
 File.AppendAllText(main,"invalid");
 try{new Install(p,copy);throw new Exception("Unknown build allowed");}catch(InvalidOperationException){Console.WriteLine("Unknown build rejected");}
 return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}
 }
}
