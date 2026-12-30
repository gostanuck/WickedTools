using WickedTools.Core;

internal static class BindingChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var initial=KeyBindings.Default;
        check(initial.Valid() && initial.Menu=="F10" && initial.Previous=="UpArrow" && initial.Next=="DownArrow" &&
            initial.PreviousTip=="PageUp" && initial.NextTip=="PageDown","Default keys");
        check(KeyBindings.Supported.Distinct().Count()==KeyBindings.Supported.Length,"Capture table unique");
        foreach (string name in KeyBindings.Supported)
        {
            check(KeyBindings.Allowed(name) && KeyBindings.Label(name).Length!=0,"Supported "+name);
            string combo=KeyBindings.Chord(name,true,false,true);
            check(KeyBindings.Allowed(combo) && KeyBindings.Label(combo).StartsWith("Ctrl+Shift+"),"Modified "+name);
        }
        foreach (string bad in new[] { "Escape","Return","KeypadEnter","Backspace","Mouse0","Mouse1","None",
            "Alt+Tab","Alt+F4","Ctrl+Alt+Delete","Ctrl+Ctrl+F7","Shift+Ctrl+H","Ctrl+","f10","123","F17","" })
            check(!KeyBindings.Allowed(bad),"Reserved or malformed key "+bad);
        var map=initial;
        foreach (var action in KeyBindings.Actions)
        {
            string key="Ctrl+F"+(1+(int)action);
            var next=map.Set(action,key);
            check(next.Valid() && next[action]==key && map[action]!=key,"Rebind "+action);
            check(KeyBindings.Actions.All(a=>a==action || map[a]==next[a]),"Unchanged other bindings");
            check(next.Set(action,"").Valid()==(action!=Shortcut.Menu),"Keep menu bound");
            map=next;
        }
        check(!initial.Set(Shortcut.Next,initial.Menu).Valid() &&
            initial.Conflict(Shortcut.Next,initial.Menu)==Shortcut.Menu,"Reject duplicate");
        check(initial.Set(Shortcut.Hero,"Alt+F10").Valid() && initial.Conflict(Shortcut.Menu,"F10")==null,
            "Exact modifier match");
        check(!KeyBindings.InText("F") && !KeyBindings.InText("Shift+Alpha5") && !KeyBindings.InText("Space") &&
            KeyBindings.InText("F10") && KeyBindings.InText("Ctrl+PageDown"),"Protect typing");
        var old=new Preferences(Scale:75,Grid:false,Sort:2,Key:11,Settings:new Rules(true,true,4));
        check(Preferences.Parse(old.Export()).ActiveKeys.Menu=="F11","Legacy menu key");
        var custom=old with { Key=10,Bindings=map };
        check(Preferences.Parse(custom.Export())==custom,"All assignments and rules persist");
        check(Preferences.Parse((custom with { Bindings=map with { Menu=map.Next } }).Export())==
            custom with { Bindings=null },"Corrupt duplicate restores keys only");
        var partial=Preferences.Parse("{\"Bindings\":{\"Menu\":\"Alt+Mouse3\"}}");
        check(partial.ActiveKeys.Menu=="Alt+Mouse3" && partial.ActiveKeys.NextTip=="PageDown","Partial saved mapping");
        var invalid=Preferences.Parse("{\"Grid\":false,\"Bindings\":{\"Menu\":null}}");
        check(invalid.ActiveKeys==initial && !invalid.Grid,"Recover from null menu");
    }
}
