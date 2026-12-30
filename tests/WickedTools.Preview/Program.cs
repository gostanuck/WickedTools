using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;
using Forms=System.Windows.Forms;
namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    internal bool Open=true;
    internal Overlay Canvas=>_ui;
    internal void Tick()
    {
        if(ReadPad(PadInput.Read(),Open)||ToggleRequested(Open)) VisibilityChanged(Open=!Open);
        if(Open){ Update(); if(Draw(null)) VisibilityChanged(Open=false); }
        Input.Reset();
    }

    internal void Scene(string name,int? scale)
    {
        if(scale!=null)_prefs=_prefs with{Scale=scale.Value};
        Tick();
        string[] parts=name.Split('-');
        Switch(Enum.Parse<Tab>(parts[0]));
        Tick();
        var mode=parts.Last();
        if(mode is "ring" or "ringEffects")
        {
            var ring=List.Rows.Single(r=>r.Type=="Ring") with {Sheet=null,Repair=null};
            List.Load(List.All.Select(row=>row.Id==ring.Id ? ring : row).ToArray());
            Choose(Array.FindIndex(List.Rows,r=>r.Id==ring.Id));
            Tick();
            _section=mode=="ring" ? 0 : 1;
        }
        if(int.TryParse(mode,out var index)) _section=_heroPage=_ruleGroup=index;
        if(mode=="scaling")
        {
            _delta[0]=_delta[2]=_delta[3]=_delta[6]=1;
            ReviewAllocation(_data.Inventory.Hero!);
        }
        if(mode is "max" or "reset")
        {
            _heroPage=1;
            var hero=_data.Inventory.Hero!;
            var max=hero with { Level=30,LevelCap=30,Experience=0,Threshold=0,Points=0,
                Attributes=new[]{31,18,22,17,22,19,23,15},
                Details=hero.Details! with {Curve=HeroEdits.Curve(30,n=>100L*n<<16)} };
            _data.Inventory=_data.Inventory with {Hero=max};
            if(mode=="reset") { _baseline=max; _targetXp=0; }
        }
        if(mode=="list") List.Grid=false;
        if(mode=="recipes") List.SelectCategory("Recipes");
        if(mode=="popup") _popup=new(FilterKind.Type,List.Choices(FilterKind.Type),228,0,0);
        if(mode=="empty"){List.Query="xyz";List.Filter();}
        if(mode=="loading"){_data.Remaining=100; _spawn.Load(Array.Empty<ItemRow>());}
        if(mode=="error") _error=new Notice(L.ReadPaused,NoticeKind.Failure,Environment.TickCount64-500);
        if(mode=="story"){Choose(Array.FindIndex(List.Rows,r=>r.Type=="Key")); RequestGrant(List.Selected!,1);}
        if(mode=="review"){_data.InspectDiscard=true; _review=List.Rows.Where(x=>x.Discard!=null).Take(8).ToArray();}
        if(mode=="pad") _controllerSettings=true;
        if(mode=="picker"){_section=1;OpenEffects(List.Selected!.Sheet!,ItemChange.AddEffect,0);}
        if(mode=="danger"){_data.InspectDiscard=true; _review=List.Rows.Where(x=>x.Discard!=null).Take(4).ToArray();}
        if(mode=="readonly"){_data.Target=null;_data.Inventory=_data.Inventory with{Hero=null};}
        if(mode=="confirm"){Choose(Array.FindIndex(List.Rows,r=>r.Type=="Key"));RequestGrant(List.Selected!,1);}
        if(mode=="hover")Input.Point=new(340,320);
        _dirty=true;
        Tick();
        if(mode=="hover"){System.Threading.Thread.Sleep(235);Tick();}
        if(mode=="picker")Tick();
        if(mode is "focus" or "pad" or "ps" or "slider" or "confirm" or "tip")
        {
            PadInput.Injected=new PadFrame(mode=="ps"?PadType.PlayStation:PadType.Xbox,PadKey.None);
            if(mode=="slider"){_section=1;_dirty=true;}
            Tick();
            PadInput.Injected=PadInput.Injected.Value with{Keys=PadKey.Right};
            Tick();
            if(mode=="tip"){System.Threading.Thread.Sleep(235); Tick();}
            if(mode=="slider"){_current=_targets.First(t=>t.Role==Role.Slider);_dirty=true;Tick();}
            PadInput.Injected=default(PadFrame);
        }
        Input.Point=new(-99,-99);
    }
}

static partial class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        L.SelectLanguage(Environment.GetEnvironmentVariable("WT_LANGUAGE")??"Russian");
        if(args.Length==0){ Forms.Application.Run(new Preview()); return; }
        if(args[0]=="--smoke")
        {
            PadInput.Injected=default(PadFrame);
            using var preview=new Preview();
            using var smoke=new Forms.Timer{Interval=200};
            int step=0;
            smoke.Tick+=(_,_)=>{
                if(step==0)preview.Simulate(Forms.Keys.F9,true);
                if(step==1)preview.Simulate(Forms.Keys.E,true);
                if(step==2)preview.Simulate(Forms.Keys.E,false);
                if(step==3)
                {
                    if(!preview.EditorVisible)throw new Exception("Window smoke test failed");
                    preview.Close();
                }
                step++;
            };
            smoke.Start();
            Forms.Application.Run(preview);
            Console.WriteLine("WinForms preview opened, switched to editor and closed");
            return;
        }
        if(args[0].StartsWith("--") && args[0] is not ("--probe" or "--test"))
            throw new ArgumentException("Unknown preview mode");
        PadInput.Injected=default(PadFrame);
        if(args[0]=="--test"){ L.SelectLanguage("Russian"); ItemWindow.SelfTest(); return; }
        if(args[0]=="--probe"){PadInput.Injected=null; Console.WriteLine("XInput: "+PadInput.Read().Type); return;}
        Directory.CreateDirectory(args[0]);
        var scenes=new[]{"Spawn","Editor","Hero","Hero-scaling","Rules","Inventory","Projects","Settings","Spawn-popup","Spawn-story","Inventory-review",
            "Inventory-list","Spawn-empty","Spawn-loading","Spawn-error","Spawn-hover","Editor-1","Editor-2","Editor-3","Editor-ring","Editor-ringEffects",
            "Hero-1","Hero-max","Hero-reset","Hero-2","Hero-3","Rules-1","Rules-2","Rules-3","Rules-4","Rules-5","Spawn-focus","Hero-ps","Settings-pad","Editor-picker","Editor-slider","Inventory-danger","Hero-readonly","Spawn-confirm","Spawn-tip"};
        scenes=scenes.Concat(new[]{"Hero-4","Spawn-recipes"}).ToArray();
        using var log=new StreamWriter(Path.Combine(args[0],"frames.csv"));
        log.WriteLine("screen,width,height,scale,labels,fitWarnings");
        foreach(var (w,h) in new[]{(1280,720),(1280,800),(1920,1080),(2560,1440),(3440,1440),(3840,2160)})
        {
            Overlay.Width=w; Overlay.Height=h;
            foreach(string name in scenes.Concat(new[]{"Spawn-scale70","Spawn-scale85","Spawn-scale100"}))
            {
                using var window=new ItemWindow();
                var scale=name.Contains("scale") ? int.Parse(name.Split("scale")[1]) : (int?)null;
                window.Scene(name,scale);
                var ui=window.Canvas;
                if(ui.Labels.Count==0 || Overlay.Origin.x<0 || Overlay.Origin.y<0)throw new Exception(name);
                if(ui.Overflow!=0)Console.WriteLine($"{name} {w}x{h}: {ui.Overflow} fit warnings");
                log.WriteLine(FormattableString.Invariant($"{name},{w},{h},{Overlay.Scale:0.000},{ui.Labels.Count},{ui.Overflow}"));
                ui.Frame.Save(Path.Combine(args[0],$"{name}-{w}x{h}.png"),System.Drawing.Imaging.ImageFormat.Png);
            }
            Console.WriteLine($"{w}x{h} OK");
        }
    }
}

sealed class Preview : Forms.Form
{
    readonly ItemWindow window=new();
    readonly Forms.Timer clock=new(){Interval=16};
    protected override bool IsInputKey(Forms.Keys keyData)=>true;
    bool simulate, f9Held;
    PadKey simulated;
    internal bool EditorVisible=>window.Canvas.Labels.Contains(L.Attributes) || window.Canvas.Labels.Contains(L.Overview);
    internal bool Simulate(Forms.Keys key,bool pressed)
    {
        if(key==Forms.Keys.F9)
        {
            if(!pressed){f9Held=false;return true;}
            if(!f9Held)
            {
                f9Held=true;
                simulate=!simulate;
                simulated=PadKey.None;
                Text=simulate?"Wicked Tools · Pad simulator   |   Arrows · Enter / Esc · Q / E · Z / X · PgUp / PgDn · [ / ]   |   F9 off":Title;
                PadInput.Injected=simulate?new PadFrame(PadType.Xbox,0):null;
            }
            return true;
        }
        if(!simulate)return false;
        var action=key switch
        {
            Forms.Keys.Up=>PadKey.Up,Forms.Keys.Down=>PadKey.Down,Forms.Keys.Left=>PadKey.Left,Forms.Keys.Right=>PadKey.Right,
            Forms.Keys.Enter=>PadKey.Accept,Forms.Keys.Escape=>PadKey.Back,Forms.Keys.Q=>PadKey.PreviousTab,Forms.Keys.E=>PadKey.NextTab,
            Forms.Keys.Z=>PadKey.Previous,Forms.Keys.X=>PadKey.Next,Forms.Keys.PageUp=>PadKey.ScrollUp,Forms.Keys.PageDown=>PadKey.ScrollDown,
            Forms.Keys.OemOpenBrackets=>PadKey.Decrease,Forms.Keys.OemCloseBrackets=>PadKey.Increase,
            _=>PadKey.None
        };
        if(action==PadKey.None)return false;
        simulated=pressed?simulated|action:simulated&~action;
        PadInput.Injected=new PadFrame(PadType.Xbox,simulated);
        return true;
    }
    const string Title="Wicked Tools · Preview   |   F9 — pad simulator   |   F10 — menu   |   F8 — simulate failure";
    public Preview()
    {
        Text=Title;
        ClientSize=new(1280,800);
        DoubleBuffered=true;
        KeyPreview=true;
        MouseMove+=(_,e)=>Input.Point=new((e.X-Overlay.Origin.x)/Overlay.Scale,(e.Y-Overlay.Origin.y)/Overlay.Scale);
        MouseDown+=(_,e)=>Press(MouseKey(e.Button));
        MouseUp+=(_,e)=>Input.Held.Remove(MouseKey(e.Button));
        MouseWheel+=(_,e)=>Input.mouseScrollDelta=new(0,e.Delta);
        KeyDown+=(_,e)=>{
            if(Simulate(e.KeyCode,true)){e.SuppressKeyPress=true;return;}
            Press(Key(e.KeyCode));
            if(e.KeyCode==Forms.Keys.F8)Inventory.StackQueue.Fail=!Inventory.StackQueue.Fail;
        };
        KeyUp+=(_,e)=>{if(!Simulate(e.KeyCode,false))Input.Held.Remove(Key(e.KeyCode));};
        KeyPress+=(_,e)=>Input.inputString+=e.KeyChar;
        Deactivate+=(_,_)=>{Input.Reset(); Input.Held.Clear(); f9Held=false; Application.isFocused=false;
            simulated=0; if(simulate)PadInput.Injected=new PadFrame(PadType.Xbox,0);};
        Activated+=(_,_)=>Application.isFocused=true;
        Paint+=(_,e)=>{if(window.Open && window.Canvas!=null)e.Graphics.DrawImageUnscaled(window.Canvas.Frame,0,0);};
        clock.Tick+=(_,_)=>{
            if(ClientSize.Width<32||ClientSize.Height<32)return;
            Overlay.Width=ClientSize.Width;Overlay.Height=ClientSize.Height;
            int before=window.Canvas?.Paints??0;bool open=window.Open;
            window.Tick();
            if(open!=window.Open||before!=window.Canvas?.Paints)Invalidate();
        };
        FormClosed+=(_,_)=>{clock.Dispose();window.Dispose();};
        clock.Start();
    }
    static KeyCode MouseKey(Forms.MouseButtons b)=>b==Forms.MouseButtons.Left?KeyCode.LButton:KeyCode.RButton;
    static void Press(KeyCode k){if(Input.Held.Add(k))Input.Down.Add(k);}
    static KeyCode Key(Forms.Keys k)=>k switch{
        Forms.Keys.Left=>KeyCode.LeftArrow,Forms.Keys.Right=>KeyCode.RightArrow,Forms.Keys.Up=>KeyCode.UpArrow,
        Forms.Keys.Down=>KeyCode.DownArrow,Forms.Keys.Enter=>KeyCode.Return,Forms.Keys.ShiftKey=>KeyCode.LeftShift,
        Forms.Keys.ControlKey=>KeyCode.LeftControl,Forms.Keys.Menu=>KeyCode.LeftAlt,Forms.Keys.Back=>KeyCode.Backspace,
        _=>Enum.TryParse<KeyCode>(k.ToString(),out var result)?result:KeyCode.None};
}
