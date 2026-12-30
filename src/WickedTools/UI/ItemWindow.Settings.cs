using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private static readonly (Shortcut Action,Tab Page)[] TabKeys =
    {
        (Shortcut.Spawn,Tab.Spawn), (Shortcut.Editor,Tab.Editor), (Shortcut.Hero,Tab.Hero),
        (Shortcut.Rules,Tab.Rules), (Shortcut.Inventory,Tab.Inventory), (Shortcut.Projects,Tab.Projects),
        (Shortcut.Settings,Tab.Settings)
    };
    private static readonly Dictionary<string,KeyCode> Codes =
        KeyBindings.Supported.ToDictionary(name=>name,name=>Enum.Parse<KeyCode>(name));
    private KeyBindings _keys=null!, _editedKeys=null!;
    private Shortcut? _listening;
    private Notice? _bindingError;
    private void BindingFailed(string text) => _bindingError = StartNotice(text, NoticeKind.Failure);
    internal string Key => KeyBindings.Label(_keys.Menu);

    private static string ActionName(Shortcut action) => action switch
    {
        Shortcut.Menu => L.ToggleMenu, Shortcut.Previous => L.PreviousItem, Shortcut.Next => L.NextItem,
        Shortcut.PreviousTip => L.PreviousTip, Shortcut.NextTip => L.NextTip,
        _ => TabTitle(TabKeys.Single(t => t.Action == action).Page)
    };

    private static string CurrentChord(string name) => KeyBindings.Chord(name,
        Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl),
        Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt),
        Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));

    private bool Pressed(Shortcut action)
    {
        string chord=_keys[action];
        if (chord.Length==0 || !Application.isFocused || (_focus!=Focus.None && !KeyBindings.InText(chord))) return false;
        string name=chord[(chord.LastIndexOf('+')+1)..];
        return Input.GetKeyDown(Codes[name]) && CurrentChord(name)==chord;
    }

    // Called before menu toggling, including when closed. Capture consumes the entire keystroke.
    internal bool ToggleRequested(bool visible)
    {
        if (!Application.isFocused)
        {
            if (_listening!=null) StopCapture();
            return false;
        }
        if (visible && _listening is { } action)
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(0))
                StopCapture();
            else if (Input.anyKeyDown || Input.GetKeyDown(KeyCode.Mouse3) || Input.GetKeyDown(KeyCode.Mouse4))
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
                    Input.GetKeyDown(KeyCode.Backspace))
                {
                    BindingFailed(L.TextKey);
                }
                foreach (var pair in Codes)
                {
                    if (!Input.GetKeyDown(pair.Value)) continue;
                    Assign(action,CurrentChord(pair.Key));
                    break;
                }
            }
            return false;
        }
        if (Pressed(Shortcut.Menu)) return true;
        if (!visible) return false;
        if (Input.GetKeyDown(KeyCode.Escape)) return Back();
        if ((Input.anyKeyDown || Input.GetKeyDown(KeyCode.Mouse3) || Input.GetKeyDown(KeyCode.Mouse4)) &&
            _focus==Focus.None && _popup==null && _picker==null &&
            _story==null && _review==null && !_heroConfirm)
            foreach (var (key,page) in TabKeys)
                if (Pressed(key)) { Switch(page); break; }
        return false;
    }

    private int _bindingIndex, _mods;
    private string Candidate=>KeyBindings.Chord(KeyBindings.Supported[_bindingIndex],(_mods&1)!=0,(_mods&2)!=0,(_mods&4)!=0);
    private void NavigateBinding(Shortcut action)
    {
        int count=KeyBindings.Supported.Length;
        _bindingError=null;
        switch(_command)
        {
            case PadKey.Left: _bindingIndex=(_bindingIndex+count-1)%count; break;
            case PadKey.Right: _bindingIndex=(_bindingIndex+1)%count; break;
            case PadKey.Up: _mods=(_mods+1)%8; break;
            case PadKey.Down: _mods=(_mods+7)%8; break;
            case PadKey.Accept: Assign(action,Candidate); break;
        }
    }

    private void Assign(Shortcut action,string chord)
    {
        if (!KeyBindings.Allowed(chord))
            BindingFailed(L.SystemKey);
        else if (_editedKeys.Conflict(action,chord) is { } conflict)
            BindingFailed($"{KeyBindings.Label(chord)} {L.AlreadyAssigned} «{ActionName(conflict)}».");
        else
        {
            _editedKeys=_editedKeys.Set(action,chord);
            StopCapture();
        }
    }

    private void StopCapture()
    {
        _listening=null;
        _bindingError=null;
        _dirty=true;
    }

    private void SaveKeys()
    {
        if (!_editedKeys.Valid()) { BindingFailed(L.CheckBindings); return; }
        var updated=_prefs with { Key=10, Bindings=_editedKeys };
        if (!Configuration.Save(updated))
        {
            BindingFailed(L.BindingSaveFailed);
            return;
        }
        _prefs=updated;
        _keys=_editedKeys;
        StopCapture();
        Notify($"{L.KeysSaved}   ·   {Key}", NoticeKind.Success);
    }

    private void BindingRow(Shortcut action,int x,int y)
    {
        bool listening=_listening==action;
        string chord=_editedKeys[action];
        bool changed=chord!=_keys[action];
        Box(x,y,475,66,listening ? Active : Surface,listening ? Accent : Border);
        if (changed) Fill(x,y,3,66,Accent);
        Label(x+16,y+4,208,ActionName(action),Ink,16,58);
        if (Button(x+231,y+12,action==Shortcut.Menu ? 232 : 183,42,listening ? _device==PadType.None ? L.PressKey : KeyBindings.Label(Candidate) : KeyBindings.Label(chord),listening || changed))
        {
            _bindingError=null;
            _bindingIndex=Math.Max(0,Array.IndexOf(KeyBindings.Supported,chord[(chord.LastIndexOf('+')+1)..]));
            _mods=(chord.Contains("Ctrl+")?1:0)|(chord.Contains("Alt+")?2:0)|(chord.Contains("Shift+")?4:0);
            _listening=action;
        }
        if (action!=Shortcut.Menu && Button(x+423,y+12,40,42,"×",false,chord!=""))
        {
            StopCapture();
            _editedKeys=_editedKeys.Set(action,"");
        }
    }

    private void DrawSettings()
    {
        Fill(1024,BodyTop,1,BodyHeight,Border);
        Fill(1025,BodyTop,334,BodyHeight,Rgb(0x1c211e));
        // Resolve the switch before drawing either page, including its heading.
        bool hover = Hot(new Rect(664,151,335,44),_controllerSettings?L.KeyBindings:L.PadSettings);
        if (Activate(hover))
        {
            StopCapture();
            _controllerSettings=!_controllerSettings;
        }
        Label(25,148,600,_controllerSettings?L.PadSettings:L.KeyBindings,Paper,25,50,false,true);
        PaintButton(664,151,335,44,_controllerSettings?L.KeyBindings:L.PadSettings,hover);
        if(_controllerSettings){ DrawControllerSettings(); return; }
        Label(26,208,474,L.Navigation,Muted,14,32);
        Label(524,208,474,L.TabShortcuts,Muted,14,32);
        for (int i=0;i<(int)Shortcut.Spawn;i++) BindingRow((Shortcut)i,25,251+i*78);
        for (int i=0;i<TabKeys.Length;i++) BindingRow(TabKeys[i].Action,524,251+i*68);

        Label(27,640,469,L.NavigationHint,Muted,15,76);
        Fill(25,730,974,1,Border);
        Label(26,741,971,$"Esc   {L.CancelOrClose}      ·      Enter   {L.FinishInput}      ·      ×   {L.Unbind}",Muted,15,42,true);

        int changes=KeyBindings.Actions.Count(action=>_keys[action]!=_editedKeys[action]);
        Label(1048,153,287,L.Controls,Muted,14,37);
        Label(1048,201,287,L.CurrentMenuKey,Ink,16,35);
        Box(1048,246,287,62,Active,Accent);
        Label(1055,246,273,Key,Paper,22,62,true);
        Label(1048,323,287,_listening is { } binding ? $"{L.Assigning}   ·   {ActionName(binding)}" :
            changes>0 ? $"{L.Changes}   ·   {changes}" : L.BindingHelp,Accent,16,53);
        Label(1048,380,287,_listening!=null ?
            L.CaptureHint :
            L.BindingHint,Ink,15,117);
        WarningLabel(1048,500,287,L.AvoidConflict,Muted,15,82);
        if (Button(1048,601,287,42,L.Defaults,false,_editedKeys!=KeyBindings.Default))
        { StopCapture(); _editedKeys=KeyBindings.Default; }
        if (Button(1048,680,287,44,L.Apply,false,changes>0,true)) SaveKeys();
        if (Button(1048,736,287,43,L.Cancel,false,changes>0))
        { StopCapture(); _editedKeys=_keys; }
    }

    private void DrawControllerSettings()
    {
        void Toggle(int y,string name,bool on,Action<bool> change,bool enabled=true)
        {
            Label(42,y,495,name,Ink,17,46);
            if(Button(706,y,272,46,on?"✓   "+L.On:L.Off,on,enabled))change(!on);
            Fill(26,y+59,972,1,Border);
        }
        void Step(int y,string title,int value,int min,int max,int step,string suffix,Action<int> change)
        {
            Label(42,y,495,title,Ink,17,46);
            if(Button(706,y,54,46,"−",false,value>min))change(Math.Max(min,value-step));
            Label(765,y,154,value+suffix,Paper,18,46,true);
            if(Button(924,y,54,46,"+",false,value<max))change(Math.Min(max,value+step));
            Fill(26,y+59,972,1,Border);
        }
        Toggle(226,L.PadSupport,_prefs.Controller,v=>Save(_prefs with {Controller=v}),_device==PadType.None);
        Toggle(300,L.PadHints,_prefs.Hints,v=>Save(_prefs with {Hints=v}));
        Step(374,L.PadDeadzone,_prefs.Deadzone,20,80,5,"%",v=>Save(_prefs with {Deadzone=v}));
        Step(448,L.PadRepeat,_prefs.RepeatMs,70,300,10," ms",v=>Save(_prefs with {RepeatMs=v}));
        Step(522,_ui.MinimumScale>70?$"{L.UiScale}   ·   {L.Min} {_ui.MinimumScale}%":L.UiScale,DisplayScale,_ui.MinimumScale,100,5,"%",v=>Save(_prefs with {Scale=v}));
        Toggle(596,L.LessMotion,_prefs.ReducedMotion,v=>Save(_prefs with {ReducedMotion=v}));
        Toggle(670,L.BlurBackground,_prefs.BlurBackground,v=>Save(_prefs with {BlurBackground=v}));
        Label(42,740,880,L.SaveAutomatic,Muted,15,36);
        Label(1048,153,287,L.Controls,Muted,14,37);
        Label(1048,205,287,L.ToggleMenu,Ink,16,45);
        Box(1048,260,287,60,Active,Accent);
        Label(1054,260,275,PadInput.CanOpen?$"L3 + R3   ·   650 ms":Key,Paper,17,60,true);
        if (PadInput.CanOpen) Label(1048,334,287,$"{L.CurrentMenuKey}   ·   {Key}",Muted,15,62);
        else WarningLabel(1048,334,287,$"{L.PadUnavailable}   →   {Key}",Muted,15,62);
        Label(1048,418,287,"D-Pad   /   LS      "+L.Navigation,Ink,15,62);
        Label(1048,488,287,"A / ×      "+L.Select,Ink,15,54);
        Label(1048,550,287,"B / ○      "+L.Back,Ink,15,54);
        Label(1048,612,287,"LB / RB      "+L.PadTabs,Ink,15,64);
        Label(1048,681,287,"RS   ↑ ↓      "+L.Page,Muted,15,44);
        Label(1048,731,287,"RS   ← →      "+L.PadDetails,Muted,15,44);
    }

    private string TipKeys()
    {
        if(_device!=PadType.None)return "RS  ← / →";
        var labels=new[]{_keys.PreviousTip,_keys.NextTip}.Where(k=>k!="").Select(KeyBindings.Label);
        return string.Join(" / ",labels);
    }
}
