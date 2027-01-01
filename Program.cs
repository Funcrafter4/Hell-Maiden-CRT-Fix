using System;
using System.Reflection;
using System.Windows.Forms;
using System.Threading;
using CrtInstaller;
[assembly:AssemblyVersion("1.1.0.0")]
[assembly:AssemblyInformationalVersion("1.1")]
[assembly:System.Runtime.CompilerServices.InternalsVisibleTo("CrtTests")]
class Program {
    internal static void Setup(){
        AppDomain.CurrentDomain.AssemblyResolve+=delegate(object sender,ResolveEventArgs e){
            return new AssemblyName(e.Name).Name=="Mono.Cecil"?Assembly.Load(Install.Resource("Mono.Cecil.dll")):null;
        };
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
    }
    [STAThread] static void Main(){
        Setup();
        bool first;
        using(var guard=new Mutex(true,@"Local\CrtInstaller3372060",out first)){
            if(first)Application.Run(new Window(new HellMaiden()));
            else MessageBox.Show("Installer already open.");
        }
    }
}
