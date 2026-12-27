using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace CmdPause {
 public class Binding {
  public string Category, Action;
  public int Native, Assigned;
  public Binding() { }
  public Binding(string group,string action,int key) { Category=group; Action=action; Native=Assigned=key; }
 }
 public class Profile { public bool Enabled=true; public List<Binding> Bindings=new List<Binding>(); }
 public static class Profiles {
  public const int Toggle=(int)(Keys.Control|Keys.Alt|Keys.F12);
  public static string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"StrongholdHDTacticalPause");
  public static string FilePath(string game) { if(game!="standard") throw new ArgumentException("Unknown game"); return Path.Combine(Root,"hotkeys-"+game+".xml"); }
  public static string Display(int key) { return key==0?"Disabled":new KeysConverter().ConvertToString((Keys)key); }
  public static bool Valid(int key) {
   int vk=key&65535;
   return key==0 || (vk>=8 && vk<=254 && vk!=16 && vk!=17 && vk!=18 && vk!=91 && vk!=92 && (vk<160 || vk>165) && (key & ~0x700ff)==0);
  }
  public static Profile Defaults(string game) {
   FilePath(game); var p=new Profile();
   Action<string,string,Keys> add=(c,a,k)=>p.Bindings.Add(new Binding(c,a,(int)k));
   add("Game","Pause / resume",Keys.P); add("Camera","Flatten",Keys.Space); add("Game","Menu / cancel / briefing",Keys.Escape);
   add("Game","Chat",Keys.Enter); add("Game","Faster",Keys.Add); add("Game","Slower",Keys.Subtract);
   add("Camera","Left",Keys.Left);add("Camera","Right",Keys.Right);add("Camera","Up",Keys.Up);add("Camera","Down",Keys.Down);
   add("Camera","Zoom",Keys.Z);add("Camera","Rotate left",Keys.X);add("Camera","Rotate right",Keys.C);
   add("Camera","Lower landscape",Keys.V);add("Camera","Signposts",Keys.S);add("Camera","Lord",Keys.L);
   add("Units","Stand ground",Keys.Q);add("Units","Defend",Keys.W);add("Units","Attack stance",Keys.E);
   string[] names={"Armoury","Barracks","Keep","Granary","Market","Engineers","Tunnelers"};
   Keys[] building={Keys.A,Keys.B,Keys.H,Keys.G,Keys.M,Keys.I,Keys.T};
   for(int i=0;i<names.Length;i++) {add("Building: focus",names[i],building[i]);add("Building: panel",names[i],Keys.Control|building[i]);add("Building: return",names[i],Keys.Shift|building[i]);}
   for(int i=0;i<10;i++) {
    Keys k=(Keys)((int)Keys.D0+i);
    add("Group / rally point",i.ToString(),k);add("Assign group",i.ToString(),Keys.Control|k);
    add("Recall bookmark",i.ToString(),Keys.Alt|k);add("Save bookmark",i.ToString(),Keys.Control|Keys.Alt|k);
   }
   for(int i=0;i<12;i++)add("Taunt / contextual F-key",(i+1).ToString(),(Keys)((int)Keys.F1+i));
   add("Capture","Screenshot",Keys.Alt|Keys.Q);add("Capture","Repeated screenshots",Keys.Shift|Keys.Alt|Keys.Q);
   add("Map editor","Halt",Keys.Alt|Keys.H);add("Map editor","Remove animals",Keys.Alt|Keys.E);add("Map editor","Respawn lord",Keys.Alt|Keys.V);
   add("Map editor","Connections",Keys.Alt|Keys.D);
   // These dispatch keys have contextual meanings; keep their native names instead of guessing actions.
   add("Camera","Interface panel",Keys.Tab);
   foreach(Keys k in new[]{Keys.Back,Keys.Delete,Keys.Home,Keys.End,Keys.PageUp,Keys.PageDown,Keys.Insert}) add("Other native keys",Display((int)k),k);
   for(int i=0;i<10;i++)add("Native numpad",i.ToString(),(Keys)((int)Keys.NumPad0+i));
   p.Bindings.First(b=>b.Native==(int)Keys.P).Assigned=(int)Keys.Space;
   p.Bindings.First(b=>b.Native==(int)Keys.Space).Assigned=(int)Keys.B;
   p.Bindings.First(b=>b.Native==(int)Keys.B).Assigned=0;
   return p;
  }
  public static void Validate(Profile p) {
   var natives=new HashSet<int>(); var assigned=new HashSet<int>();
   if(p==null || p.Bindings==null)throw new InvalidDataException("Empty hotkey profile.");
   foreach(var b in p.Bindings) {
    if(!Valid(b.Native)||b.Native==0||!Valid(b.Assigned)||b.Assigned==Toggle||b.Native==Toggle)throw new InvalidDataException("Invalid or reserved shortcut.");
    if(!natives.Add(b.Native))throw new InvalidDataException("Duplicate native shortcut: "+Display(b.Native));
    if(b.Assigned!=0 && !assigned.Add(b.Assigned))throw new InvalidDataException("Shortcut already assigned: "+Display(b.Assigned));
   }
  }
  public static Profile Load(string game) {
   var p=Defaults(game); string file=FilePath(game); if(!File.Exists(file))return p;
   Profile saved; using(var s=File.OpenRead(file))saved=(Profile)new XmlSerializer(typeof(Profile)).Deserialize(s);
   Validate(saved); p.Enabled=true;
   foreach(var b in saved.Bindings) {var entry=p.Bindings.FirstOrDefault(x=>x.Native==b.Native);if(entry!=null)entry.Assigned=b.Assigned;else p.Bindings.Add(b);}
   Validate(p);return p;
  }
  public static void Save(string game,Profile p) {
   p.Enabled=true; Validate(p); Directory.CreateDirectory(Root);string file=FilePath(game),temp=file+".tmp";
   using(var s=File.Create(temp))new XmlSerializer(typeof(Profile)).Serialize(s,p);
   if(File.Exists(file))File.Replace(temp,file,null);else File.Move(temp,file);
  }
  public static bool Start(int pid,string game) {
   bool created;
   using (var probe = new Mutex(false,"Local\\StrongholdHDCmdPause_"+pid,out created))
       if (!created) throw new InvalidOperationException("CmdPause hotkeys are already active for this game. Close the game and relaunch to apply a new profile.");
   var p=Load(game);if(!p.Bindings.Any(b=>b.Native!=b.Assigned))return false;
   string ready="Local\\CmdPauseReady_"+Guid.NewGuid().ToString("N");
   using(var signal=new EventWaitHandle(false,EventResetMode.ManualReset,ready)) {
    var si=new ProcessStartInfo(Assembly.GetExecutingAssembly().Location,"--run "+pid+" "+game+" "+ready);
    si.UseShellExecute=false;si.CreateNoWindow=true;si.WindowStyle=ProcessWindowStyle.Hidden;
    using(var child=Process.Start(si)) {
     for(int i=0;i<100;i++){if(signal.WaitOne(100))return true;if(child.HasExited)throw new Exception("Hotkey helper could not start. See its error message.");}
     if(!child.HasExited)child.Kill();throw new Exception("Hotkey helper did not become ready.");
    }
   }
  }
 }

 public sealed class AboutDialog : Form {
  static readonly Color Gold=Color.FromArgb(245,199,66);
  public AboutDialog(){
   Text="About StrongholdHD - CmdPause";ClientSize=new Size(660,730);StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(34,35,37);ForeColor=Color.FromArgb(220,223,227);AutoScaleMode=AutoScaleMode.Dpi;
   var header=new Panel{Dock=DockStyle.Top,Height=132,BackColor=Color.FromArgb(17,18,20)};
   header.Controls.Add(new Panel{Dock=DockStyle.Top,Height=4,BackColor=Gold});
   header.Controls.Add(new Label{Text="StrongholdHD",AutoSize=true,Location=new Point(36,22),ForeColor=Color.FromArgb(249,246,238),Font=new Font("Segoe UI",24,FontStyle.Bold)});
   header.Controls.Add(new Label{Text="CmdPause",AutoSize=true,Location=new Point(36,72),ForeColor=Gold,Font=new Font("Segoe UI",20,FontStyle.Bold)});
   var bottom=new Panel{Dock=DockStyle.Bottom,Height=64};
   var close=new Button{Text="Close",DialogResult=DialogResult.Cancel,Size=new Size(128,36),Location=new Point(496,14),Anchor=AnchorStyles.Right|AnchorStyles.Top,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(58,59,61),ForeColor=Color.White};bottom.Controls.Add(close);CancelButton=close;
   var body=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(36,24,28,12)};
   AddText(body,"MOD AUTHOR",true);AddText(body,"Sloul Des Tucs",false);
   AddText(body,"CREDITS",true);AddText(body,"Developed with assistance from OpenAI Codex.",false);
   AddText(body,"DISCLAIMER",true);AddText(body,"StrongholdHD - CmdPause is an unofficial fan-made utility for Stronghold HD. It is not affiliated with or endorsed by Firefly Studios. Stronghold and related trademarks belong to their respective owners. No game assets are included. Intended for single-player play; multiplayer use is unsupported.",false);
   AddText(body,"Join us !",true);AddText(body,"Join us at Pause Tacticality for more games and RTS featuring tactical pause:",false);
   var link=new LinkLabel{Text="https://steamcommunity.com/groups/pausetacticality",AutoSize=true,MaximumSize=new Size(570,0),LinkColor=Color.FromArgb(0,190,215),ActiveLinkColor=Gold,Margin=new Padding(0,0,0,12)};
   link.LinkClicked+=(sender,e)=>{try{Process.Start(new ProcessStartInfo("https://steamcommunity.com/groups/pausetacticality"){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(this,ex.Message,"Could not open link");}};body.Controls.Add(link);
   Controls.Add(body);Controls.Add(bottom);Controls.Add(header);
   Height=Math.Min(Height,Screen.FromControl(this).WorkingArea.Height-40);
  }
  static void AddText(Control parent,string text,bool title){parent.Controls.Add(new Label{Text=text,AutoSize=true,MaximumSize=new Size(570,0),ForeColor=title&&text!="Join us !"?Gold:Color.FromArgb(220,223,227),Font=new Font("Segoe UI",10,title?FontStyle.Bold:FontStyle.Regular),Margin=new Padding(0,text=="Join us !"?18:0,0,text.StartsWith("Join us at Pause Tacticality")?0:(title?12:22))});}
 }

 public sealed class Capture : Form {
  public int Value; Label preview;
  public Capture(string title,int initial) {
   Text=title;ClientSize=new Size(450,170);StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;KeyPreview=true;
   Font=new Font("Segoe UI",10);Value=initial;
   Controls.Add(new Label{Text="Press a key or a Ctrl / Shift / Alt combination.",AutoSize=true,Location=new Point(18,18)});
   preview=new Label{Text=Profiles.Display(initial),AutoSize=false,TextAlign=ContentAlignment.MiddleCenter,Location=new Point(18,50),Size=new Size(414,44),BackColor=Color.FromArgb(244,238,221),Font=new Font("Segoe UI",15,FontStyle.Bold)};Controls.Add(preview);
   var use=new Button{Text="Use shortcut",Location=new Point(188,117),Size=new Size(125,32)};
   use.Click+=(s,e)=>{if(Value!=0 && Profiles.Valid(Value) && Value!=Profiles.Toggle){DialogResult=DialogResult.OK;Close();}};
   var cancel=new Button{Text="Cancel",Location=new Point(322,117),Size=new Size(110,32)};cancel.Click+=(s,e)=>{DialogResult=DialogResult.Cancel;Close();};Controls.Add(use);Controls.Add(cancel);
   KeyDown+=(s,e)=>{e.SuppressKeyPress=true;if(Profiles.Valid((int)e.KeyData)&&e.KeyData!=Keys.None){Value=(int)e.KeyData;preview.Text=Value==Profiles.Toggle?"Reserved: typing-mode toggle":Profiles.Display(Value);}};
  }
 }
 public sealed class HotkeyPanel : UserControl {
  string game="standard";Profile profile; DataGridView grid; TextBox search;Label heading;Panel actions;
  Dictionary<string,Profile> drafts=new Dictionary<string,Profile>();
  HashSet<string> dirty=new HashSet<string>();
  public event EventHandler ProfileChanged;
  public HotkeyPanel() {
   Font=new Font("Segoe UI",9);BackColor=Color.FromArgb(245,243,237);
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=3};
   layout.RowStyles.Add(new RowStyle(SizeType.Absolute,30));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,30));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,132));Controls.Add(layout);
   var top=new FlowLayoutPanel{Dock=DockStyle.Fill};heading=new Label{AutoSize=true,Text="KEYBINDS",Margin=new Padding(0,6,12,0),Font=new Font("Segoe UI",9,FontStyle.Bold)};top.Controls.Add(heading);layout.Controls.Add(top,0,0);layout.SetColumnSpan(top,2);
   var searchRow=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2};searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,54));searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));searchRow.Controls.Add(new Label{Text="Search",AutoSize=true,Margin=new Padding(0,5,0,0)});search=new TextBox{Dock=DockStyle.Fill};search.TextChanged+=(s,e)=>RefreshRows();searchRow.Controls.Add(search);layout.Controls.Add(searchRow,0,1);
   grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White,BorderStyle=BorderStyle.FixedSingle};
   grid.Columns.Add("action","Action");grid.Columns.Add("assigned","Keybind (click to edit)");grid.Columns.Add(new DataGridViewLinkColumn{Name="clear",HeaderText="Clear",AutoSizeMode=DataGridViewAutoSizeColumnMode.None,Width=48,TrackVisitedState=false,LinkColor=Color.FromArgb(150,65,55),ActiveLinkColor=Color.FromArgb(110,40,30),LinkBehavior=LinkBehavior.NeverUnderline,DefaultCellStyle=new DataGridViewCellStyle{Alignment=DataGridViewContentAlignment.MiddleCenter}});grid.Columns[0].FillWeight=180;grid.Columns[1].MinimumWidth=170;foreach(DataGridViewColumn column in grid.Columns)column.SortMode=DataGridViewColumnSortMode.NotSortable;
   grid.CellClick+=(s,e)=>{if(e.RowIndex>=0 && grid.Rows[e.RowIndex].Tag is Binding){grid.ClearSelection();grid.Rows[e.RowIndex].Selected=true;if(e.ColumnIndex==grid.Columns["assigned"].Index)Rebind();else if(e.ColumnIndex==grid.Columns["clear"].Index)Assign(0);}};layout.Controls.Add(grid,0,2);
   actions=new Panel{Dock=DockStyle.Fill,Margin=new Padding(0),Padding=new Padding(3,0,3,0)};layout.Controls.Add(actions,1,2);var buttons=new FlowLayoutPanel{Dock=DockStyle.Top,Height=140,WrapContents=false,FlowDirection=FlowDirection.TopDown,Margin=new Padding(0)};actions.Controls.Add(buttons);
   AddButton(buttons,"Reset selected",()=>{var b=Selected();if(b!=null){var original=Profiles.Defaults(game).Bindings.FirstOrDefault(x=>x.Native==b.Native);Assign(original==null?b.Native:original.Assigned);}});
   AddButton(buttons,"Restore defaults",()=>{if(MessageBox.Show(this,"Restore this game's default shortcuts?","Restore defaults",MessageBoxButtons.YesNo)==DialogResult.Yes){profile=Profiles.Defaults(game);drafts[game]=profile;Changed();RefreshRows();}});
   AddButton(buttons,"Cancel",()=>CancelEdits());
   AddButton(buttons,"Save",()=>SaveCurrent());
  }
  public void SetLaunchButton(Button button){button.Dock=DockStyle.Bottom;button.Height=74;actions.Controls.Add(button);}
  void AddButton(Control parent,string text,Action action) {var b=new Button{Text=text,AutoSize=false,Width=120,Height=28,Margin=new Padding(3,3,3,1)};b.Click+=(s,e)=>{try{action();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Hotkeys",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};parent.Controls.Add(b);}
  Binding Selected(){return grid.SelectedRows.Count==0?null:grid.SelectedRows[0].Tag as Binding;}
  void RefreshRows(){if(grid==null||profile==null)return;grid.Rows.Clear();int fixedIndex=grid.Rows.Add("Typing mode: suspend / restore custom hotkeys", "Ctrl+Alt+F12 (fixed)", "");var fixedRow=grid.Rows[fixedIndex];fixedRow.Frozen=true;fixedRow.ReadOnly=true;fixedRow.Height=54;fixedRow.DefaultCellStyle.ForeColor=Color.Gray;fixedRow.DefaultCellStyle.BackColor=Color.FromArgb(237,237,237);fixedRow.DefaultCellStyle.WrapMode=DataGridViewTriState.True;fixedRow.Cells[0].ToolTipText="Press Ctrl+Alt+F12 in the game to type normally. Press again to restore custom hotkeys. This shortcut cannot be changed.";string q=search.Text.Trim().ToLowerInvariant();foreach(var b in profile.Bindings){if(q.Length>0 && !(b.Category+" "+b.Action+" "+Profiles.Display(b.Native)+" "+Profiles.Display(b.Assigned)).ToLowerInvariant().Contains(q))continue;int row=grid.Rows.Add(profile.Bindings.Count(x=>x.Action==b.Action)>1?b.Category+": "+b.Action:b.Action,b.Assigned==0?"":Profiles.Display(b.Assigned),"\u00d7");grid.Rows[row].Tag=b;if(b.Native!=b.Assigned)grid.Rows[row].DefaultCellStyle.ForeColor=Color.FromArgb(145,97,28);}}
  void Rebind(){var b=Selected();if(b==null)return;using(var d=new Capture("Set shortcut: "+b.Action,b.Assigned)){if(d.ShowDialog(this)==DialogResult.OK)Assign(d.Value);}}
  static DialogResult Conflict(IWin32Window owner,string action,string key){
   using(var dialog=new Form{Text="Shortcut conflict",ClientSize=new Size(500,190),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,Font=new Font("Segoe UI",9)}){
    dialog.Controls.Add(new Label{Text=key+" is already assigned to "+action+".\r\n\r\nSwap exchanges the two keybinds.\r\nReassign gives this key to the selected action and disables the other binding.",Location=new Point(18,16),Size=new Size(464,112)});
    var swap=new Button{Text="Swap",DialogResult=DialogResult.Yes,Location=new Point(170,140),Size=new Size(96,32)};
    var reassign=new Button{Text="Reassign",DialogResult=DialogResult.No,Location=new Point(278,140),Size=new Size(96,32)};
    var cancel=new Button{Text="Cancel",DialogResult=DialogResult.Cancel,Location=new Point(386,140),Size=new Size(96,32)};
    dialog.Controls.Add(swap);dialog.Controls.Add(reassign);dialog.Controls.Add(cancel);dialog.CancelButton=cancel;
    return dialog.ShowDialog(owner);
   }
  }
  void Assign(int value){var b=Selected();if(b==null)return;var other=profile.Bindings.FirstOrDefault(x=>x!=b&&value!=0&&x.Assigned==value);int old=b.Assigned;if(other!=null){var choice=Conflict(this,other.Category+" / "+other.Action,Profiles.Display(value));if(choice!=DialogResult.Yes&&choice!=DialogResult.No)return;other.Assigned=choice==DialogResult.Yes?old:0;}b.Assigned=value;Changed();RefreshRows();}
  void Changed(){dirty.Add(game);UpdateHeading();if(ProfileChanged!=null)ProfileChanged(this,EventArgs.Empty);}
  void UpdateHeading(){heading.Text="KEYBINDS";}
  public void SaveCurrent(){foreach(string key in dirty)Profiles.Validate(drafts[key]);foreach(string key in dirty.ToArray()){Profiles.Save(key,drafts[key]);dirty.Remove(key);}UpdateHeading();if(ProfileChanged!=null)ProfileChanged(this,EventArgs.Empty);}
  public void CancelEdits(){var saved=new Dictionary<string,Profile>();foreach(string key in drafts.Keys)saved[key]=Profiles.Load(key);drafts=saved;dirty.Clear();LoadProfile(game);}
  public void LoadProfile(string key){Profile next;if(!drafts.TryGetValue(key,out next)){next=Profiles.Load(key);drafts.Add(key,next);}game=key;profile=next;UpdateHeading();search.Clear();RefreshRows();if(ProfileChanged!=null)ProfileChanged(this,EventArgs.Empty);}
  public string PauseKey {get{if(profile==null)return "P";return Profiles.Display(profile.Bindings.First(x=>x.Native==(int)Keys.P).Assigned);}}
 }

 // A chord maps to another native chord. Unknown chords pass through unchanged.
 public sealed class KeyMap {
  Dictionary<int,int> map=new Dictionary<int,int>();HashSet<int> native=new HashSet<int>();
  public KeyMap(Profile p){Profiles.Validate(p);foreach(var b in p.Bindings){native.Add(b.Native);if(b.Assigned!=0)map.Add(b.Assigned,b.Native);}}
  public int Resolve(int chord){int target;if(map.TryGetValue(chord,out target))return target;return native.Contains(chord)?0:chord;}
 }

 public sealed class Runtime : ApplicationContext {
  delegate IntPtr HookProc(int code,IntPtr msg,IntPtr data);
  [StructLayout(LayoutKind.Sequential)]struct KBD {public uint vk,scan,flags,time;public UIntPtr extra;}
  [StructLayout(LayoutKind.Sequential)]struct INPUT {public uint type;public UNION u;}
  [StructLayout(LayoutKind.Explicit)]struct UNION {[FieldOffset(0)]public KEYINPUT key;[FieldOffset(0)]public MOUSEINPUT mouse;}
  [StructLayout(LayoutKind.Sequential)]struct KEYINPUT {public ushort vk,scan;public uint flags,time;public UIntPtr extra;}
  [StructLayout(LayoutKind.Sequential)]struct MOUSEINPUT {public int x,y;public uint data,flags,time;public UIntPtr extra;}
  [DllImport("user32.dll",SetLastError=true)]static extern IntPtr SetWindowsHookEx(int id,HookProc proc,IntPtr module,uint thread);
  [DllImport("user32.dll")]static extern bool UnhookWindowsHookEx(IntPtr hook);
  [DllImport("user32.dll")]static extern IntPtr CallNextHookEx(IntPtr hook,int code,IntPtr msg,IntPtr data);
  [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
  [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
  [DllImport("user32.dll",SetLastError=true)]static extern uint SendInput(uint count,INPUT[] input,int size);
  [DllImport("user32.dll")]static extern uint MapVirtualKey(uint key,uint mode);
  [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern IntPtr GetModuleHandle(string name);
  Process game; KeyMap map;HookProc callback;IntPtr hook;System.Windows.Forms.Timer timer;NotifyIcon tray;
  Dictionary<int,int> held=new Dictionary<int,int>();HashSet<int> swallowed=new HashSet<int>();
  bool[] physical=new bool[256],logical=new bool[256];bool suspended,failed;
  int? ActiveChord(){foreach(int chord in held.Values.Reverse())if(chord!=0)return chord;return null;}
  static int[] modifiers={160,161,162,163,164,165};
  bool Focus(){uint id;GetWindowThreadProcessId(GetForegroundWindow(),out id);return id==(uint)game.Id;}
  int Mods(){return (physical[160]||physical[161]?(int)Keys.Shift:0)|(physical[162]||physical[163]?(int)Keys.Control:0)|(physical[164]||physical[165]?(int)Keys.Alt:0);}
  static bool Modifier(int vk){return vk>=160&&vk<=165;}
  static int Normalize(KBD k){if(k.vk==16)return k.scan==54?161:160;if(k.vk==17)return (k.flags&1)!=0?163:162;if(k.vk==18)return (k.flags&1)!=0?165:164;return (int)k.vk;}
  static INPUT Input(int vk,bool up){uint scan=MapVirtualKey((uint)vk,0);uint flags=(up?2u:0u);if(vk==163||vk==165||vk==33||vk==34||vk==35||vk==36||vk==37||vk==38||vk==39||vk==40||vk==45||vk==46||vk==111)flags|=1;return new INPUT{type=1,u=new UNION{key=new KEYINPUT{vk=(ushort)vk,scan=(ushort)scan,flags=flags}}};}
  void Send(List<INPUT> batch){if(batch.Count==0)return;if(SendInput((uint)batch.Count,batch.ToArray(),Marshal.SizeOf(typeof(INPUT)))!=(uint)batch.Count)failed=true;}
  void SetMods(List<INPUT> batch,int? chord){for(int i=0;i<modifiers.Length;i++){int vk=modifiers[i];bool want=physical[vk];if(chord.HasValue){int flag=i<2?(int)Keys.Shift:i<4?(int)Keys.Control:(int)Keys.Alt;want=(chord.Value&flag)!=0 && i%2==0;}if(want!=logical[vk]){batch.Add(Input(vk,!want));logical[vk]=want;}}}
  void Release(){var batch=new List<INPUT>();foreach(var pair in held){if(pair.Value!=0)batch.Add(Input(pair.Value&65535,true));swallowed.Add(pair.Key);}held.Clear();SetMods(batch,null);Send(batch);}
  IntPtr Handle(int code,IntPtr msg,IntPtr data){if(code<0)return CallNextHookEx(hook,code,msg,data);KBD k=(KBD)Marshal.PtrToStructure(data,typeof(KBD));if((k.flags&0x10)!=0)return CallNextHookEx(hook,code,msg,data);int vk=Normalize(k);bool up=(k.flags&0x80)!=0;if(vk<0||vk>255)return CallNextHookEx(hook,code,msg,data);
   physical[vk]=!up;
   try {
    if(Modifier(vk)){if(ActiveChord().HasValue){var batch=new List<INPUT>();SetMods(batch,ActiveChord());Send(batch);return (IntPtr)1;}logical[vk]=!up;return CallNextHookEx(hook,code,msg,data);}
    if(swallowed.Contains(vk)){if(up)swallowed.Remove(vk);return (IntPtr)1;}
    int existing;if(held.TryGetValue(vk,out existing)){
     var batch=new List<INPUT>();if(up){if(existing!=0)batch.Add(Input(existing&65535,true));held.Remove(vk);SetMods(batch,ActiveChord());}else if(Focus()&&existing!=0)batch.Add(Input(existing&65535,false));Send(batch);return (IntPtr)1;
    }
    if(!Focus() || up)return CallNextHookEx(hook,code,msg,data);
    int chord=vk|Mods();if(chord==Profiles.Toggle){Release();suspended=!suspended;swallowed.Add(vk);tray.Text=suspended?"CmdPause: typing mode (hotkeys suspended)":"CmdPause: custom hotkeys active";tray.ShowBalloonTip(1200,"CmdPause",suspended?"Typing mode on. Press Ctrl+Alt+F12 to restore hotkeys.":"Custom hotkeys restored.",ToolTipIcon.Info);return (IntPtr)1;}
    if(suspended || physical[91] || physical[92])return CallNextHookEx(hook,code,msg,data);
    int target=map.Resolve(chord);if(target==chord)return CallNextHookEx(hook,code,msg,data);
    held[vk]=target;var output=new List<INPUT>();if(target!=0){SetMods(output,target);output.Add(Input(target&65535,false));}Send(output);return (IntPtr)1;
   }catch{failed=true;return CallNextHookEx(hook,code,msg,data);}
  }
  public Runtime(int pid,Profile profile){game=Process.GetProcessById(pid);map=new KeyMap(profile);for(int i=0;i<256;i++)physical[i]=logical[i]=(GetAsyncKeyState(i)&0x8000)!=0;
   callback=Handle;hook=SetWindowsHookEx(13,callback,GetModuleHandle(null),0);if(hook==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error());
   tray=new NotifyIcon{Icon=SystemIcons.Application,Visible=true,Text="CmdPause: custom hotkeys active"};var menu=new ContextMenuStrip();menu.Items.Add("Toggle typing mode",null,(s,e)=>{Release();suspended=!suspended;tray.Text=suspended?"CmdPause: typing mode":"CmdPause: custom hotkeys active";});menu.Items.Add("Stop custom hotkeys",null,(s,e)=>ExitThread());tray.ContextMenuStrip=menu;
   timer=new System.Windows.Forms.Timer{Interval=100};timer.Tick+=(s,e)=>{if(game.HasExited){ExitThread();return;}if(!Focus()&&held.Count>0)Release();if(failed){ExitThread();MessageBox.Show("Custom hotkeys stopped because Windows rejected keyboard delivery. The pause mod is still active.","CmdPause hotkeys");}};timer.Start();
  }
  protected override void ExitThreadCore(){if(timer!=null){timer.Stop();timer.Dispose();}Release();if(hook!=IntPtr.Zero){UnhookWindowsHookEx(hook);hook=IntPtr.Zero;}if(tray!=null){tray.Visible=false;tray.Dispose();}game.Dispose();base.ExitThreadCore();}
  public static int InputSize(){return Marshal.SizeOf(typeof(INPUT));}
 }
 public static class Entry {
  [STAThread]public static int Main(string[] args){try{Application.EnableVisualStyles();if(args.Length!=4||args[0]!="--run")return 2;bool created; using(var single=new Mutex(false,"Local\\StrongholdHDCmdPause_"+args[1],out created)){if(!created)return 3;var p=Profiles.Load(args[2]);using(var runtime=new Runtime(int.Parse(args[1]),p)){using(var signal=EventWaitHandle.OpenExisting(args[3]))signal.Set();Application.Run(runtime);}}return 0;}catch(Exception ex){MessageBox.Show(ex.Message,"CmdPause hotkeys",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}}
 }
}


