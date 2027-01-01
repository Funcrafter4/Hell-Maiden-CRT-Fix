using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace CrtInstaller {
internal sealed class Window:Form {
    readonly Profile p;
    TextBox path=new TextBox();
    ComboBox mode=new ComboBox();
    NumericUpDown scale=new NumericUpDown();
    Button apply=new Button(),restore=new Button();
    Label status=new Label(),hint=new Label();
    Timer timer=new Timer{Interval=400};
    T Place<T>(T c,int x,int y,int w,int h,string title) where T:Control{
        c.SetBounds(x,y,w,h); c.Text=title; Controls.Add(c);return c;
    }
    public Window(Profile profile){
        p=profile;
        Font=new Font("Segoe UI",10); AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(560,390);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
        BackColor=Color.White;ForeColor=Color.FromArgb(25,43,56);
        StartPosition=FormStartPosition.CenterScreen; Text=p.Name+"  •  4:3 CRT Fix  "+Application.ProductVersion;
        var header=Place(new Label(),0,0,560,62,"    "+p.Name+"   /   4:3 CRT Fix");
        header.TextAlign=ContentAlignment.MiddleLeft;header.Font=new Font(Font.FontFamily,16,FontStyle.Bold);
        header.BackColor=ForeColor;header.ForeColor=Color.White;
        Place(new Label(),22,78,490,23,"Game folder");
        Place(path,22,103,404,29,"");
        Place(new Button(),433,100,105,31,"Browse…").Click+=delegate{
            using(var d=new FolderBrowserDialog{Description="Select the folder containing "+p.Exe,ShowNewFolderButton=false}){
                if(Directory.Exists(path.Text))d.SelectedPath=path.Text;
                if(d.ShowDialog(this)==DialogResult.OK)path.Text=d.SelectedPath;
            }
        };
        Place(new Label(),22,151,280,24,"Cutscene mode");
        mode.DropDownStyle=ComboBoxStyle.DropDownList;
        Place(mode,22,176,300,30,"");mode.Items.AddRange(p.Choices);
        Place(hint,22,211,516,43,"");
        mode.SelectedIndexChanged+=delegate{hint.Text=p.Hints[mode.SelectedIndex];};
        mode.SelectedIndex=p.DefaultChoice;
        Place(new Label(),352,151,180,24,"UI scale (%)").Visible=p.Scale;
        Place(scale,352,176,186,30,"100");scale.Minimum=75;scale.Maximum=100;scale.Value=100;scale.Visible=p.Scale;
        Place(status,22,254,516,70,"Choose your game folder.");status.AutoEllipsis=true;
        Place(restore,22,333,175,38,"Restore originals");
        Place(apply,352,333,186,38,"Apply patch");
        apply.FlatStyle=FlatStyle.Flat;apply.BackColor=Color.FromArgb(0,109,99);apply.ForeColor=Color.White;
        restore.Enabled=apply.Enabled=false;
        path.TextChanged+=delegate{timer.Stop();apply.Enabled=restore.Enabled=false;status.Text="Checking folder…";timer.Start();};
        timer.Tick+=delegate{RefreshState(null);};
        Shown+=delegate{if(path.Text=="")path.Text=Steam.Detect(p);RefreshState(null);};
        apply.Click+=delegate{Run(false);};restore.Click+=delegate{Run(true);};
        Disposed+=delegate{timer.Dispose();};
    }
    void RefreshState(string message){
        timer.Stop();apply.Enabled=restore.Enabled=false;
        try{
            var i=new Install(p,path.Text);
            restore.Enabled=i.CanRestore;apply.Enabled=true;
            status.Text=message??(i.Patched?"Patch detected. Apply again to use the settings shown.":"Compatible game found. Originals will be backed up in "+p.Backup+".");
        }catch(Exception e){status.Text=e.Message;}
    }
    void Run(bool undo){
        try{
            var i=new Install(p,path.Text);
            string action=undo?"Restore original files":("Apply "+mode.Text+(p.Scale?" with "+scale.Value+"% UI scale":""));
            if(MessageBox.Show(this,action+"?\n\n"+i.Root,Text,MessageBoxButtons.OKCancel,MessageBoxIcon.Question)!=DialogResult.OK)return;
            UseWaitCursor=true;
            i.Run(undo,mode.SelectedIndex,(int)scale.Value);
            RefreshState(undo?"Original files restored. Backups retained.":"Patch applied. "+p.After);
        }catch(Exception e){RefreshState(null);MessageBox.Show(this,e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Error);}
        finally{UseWaitCursor=false;}
    }
}
}
