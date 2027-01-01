using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace CrtInstaller {
internal sealed class HellMaiden : Profile {
    const string MainDll="Assembly-CSharp.dll", Ui="UnityEngine.UI.dll", Helper="HMCRT.dll";
    public HellMaiden() {
        Name="Hell Maiden"; AppId="3372060"; Exe="Hell Maiden.exe";
        RelativeDir=@"Hell Maiden_Data\Managed"; Backup="HM-CRT-backup";
        Originals.Add(MainDll,"2984D28AECFA5441416302492CC54E3E89C321B1E20C64ED446A85435E3D45D3");
        Originals.Add(Ui,"E0B03B8529B7F7B8EB3C3B804F37F3B9968A91204452CC153D1DA9464D6867BA");
        Payloads.Add(Helper,"A36400E28E41F9A382E41D34BF02984A6F8212F1C7FD4977AD50E20FC7F33B94");
        Choices=new[]{"Bars","Stretch","Adaptive"}; DefaultChoice=2;
        Hints=new[]{"Keep movie proportions with black bars.","Fill the screen, including any encoded borders.","Detect embedded bars, then fill the screen."};
        Scale=true;
        After="Select your preferred 4:3 resolution in the game’s display settings.";
    }
    static MethodDefinition Method(TypeDefinition t,string name) {
        return t.Methods.Single(m=>m.Name==name);
    }
    static ILProcessor LateUpdate(TypeDefinition t) {
        if(t.Methods.Any(x=>x.Name=="LateUpdate")) throw new InvalidDataException("Unexpected LateUpdate method.");
        var m=new MethodDefinition("LateUpdate",MethodAttributes.Private,t.Module.TypeSystem.Void);
        t.Methods.Add(m);
        return m.Body.GetILProcessor();
    }
    static byte[] Output(ModuleDefinition mod) {
        using(var s=new MemoryStream()){mod.Write(s);return s.ToArray();}
    }
    public override void Build(string managed,Dictionary<string,byte[]> files,int mode,int percent) {
        using(var resolver=new DefaultAssemblyResolver()) {
            resolver.AddSearchDirectory(managed);
            var read=new ReaderParameters { AssemblyResolver=resolver };
            using(var mod=ModuleDefinition.ReadModule(new MemoryStream(files[MainDll]),read))
            using(var lib=ModuleDefinition.ReadModule(new MemoryStream(files[Helper]),read)) {
                var screen=mod.Types.Single(t=>t.Name=="ScreenSettingsHelper");
                var filter=screen.NestedTypes.SelectMany(t=>t.Methods).Single(m=>m.Name=="<GetAvailableResolutions>b__13_0");
                filter.Body.Instructions.Clear();
                var il=filter.Body.GetILProcessor();
                il.Emit(OpCodes.Ldc_I4_1);il.Emit(OpCodes.Ret);
                var ratio=Method(screen,".ctor").Body.Instructions.Where(i=>i.OpCode==OpCodes.Ldc_R4).ToArray();
                if(ratio.Length!=2) throw new InvalidDataException("Unexpected aspect ratio constructor.");
                ratio[0].Operand=4f;ratio[1].Operand=3f;
                var movie=mod.Types.Single(t=>t.Name=="CinematicPlayer");
                var fit=mod.ImportReference(Method(lib.GetType("HMCRT"),"Fit"));
                il=LateUpdate(movie);
                var flag=new FieldDefinition("HMCRTTitle",FieldAttributes.Assembly,mod.TypeSystem.Boolean);
                movie.Fields.Add(flag);
                var init=Method(mod.Types.Single(t=>t.Name=="TitleScreenMenuView"),"Init");
                var warm=init.Body.Instructions.Single(i=>i.OpCode==OpCodes.Callvirt &&
                    ((MethodReference)i.Operand).Name=="PreWarm" && i.Previous.Operand is FieldReference &&
                    ((FieldReference)i.Previous.Operand).Name=="titleVideo");
                var edit=init.Body.GetILProcessor();
                edit.InsertBefore(warm,edit.Create(OpCodes.Dup));
                edit.InsertBefore(warm,edit.Create(OpCodes.Ldc_I4_1));
                edit.InsertBefore(warm,edit.Create(OpCodes.Stfld,flag));
                var skip=il.Create(OpCodes.Ret);
                il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldfld,flag);il.Emit(OpCodes.Brtrue,skip);
                foreach(string name in new[]{"rawImage","VideoPlayer"}) {
                    il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldfld,movie.Fields.Single(f=>f.Name==name));
                }
                il.Emit(mode==2?OpCodes.Ldc_I4_2:mode==0?OpCodes.Ldc_I4_1:OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Call,fit);il.Emit(OpCodes.Ret);il.Append(skip);
                var layout=mod.ImportReference(Method(lib.GetType("Loading31"),"Fit"));
                il=LateUpdate(mod.GetType("LoadingScreenBackground"));
                il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Call,layout);il.Emit(OpCodes.Ret);
                files[MainDll]=Output(mod);
            }
            if(percent==100)return;
            using(var u=ModuleDefinition.ReadModule(new MemoryStream(files[Ui]),read)) {
                var scaler=Method(u.GetType("UnityEngine.UI.CanvasScaler"),"HandleScaleWithScreenSize");
                var il=scaler.Body.GetILProcessor();
                var call=scaler.Body.Instructions.Single(i=>i.OpCode==OpCodes.Call && ((MethodReference)i.Operand).Name=="SetScaleFactor");
                il.InsertBefore(call,il.Create(OpCodes.Ldc_R4,percent/100f));
                il.InsertBefore(call,il.Create(OpCodes.Mul));
                files[Ui]=Output(u);
            }
        }
    }
}
}
