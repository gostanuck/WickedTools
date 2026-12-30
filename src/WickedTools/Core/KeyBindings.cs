namespace WickedTools.Core;

internal enum Shortcut { Menu, Previous, Next, PreviousTip, NextTip, Spawn, Editor, Hero, Rules, Inventory, Settings, Projects }

internal sealed record KeyBindings(string Menu="F10", string Previous="UpArrow", string Next="DownArrow",
    string PreviousTip="PageUp", string NextTip="PageDown", string Spawn="", string Editor="", string Hero="",
    string Rules="", string Inventory="", string Settings="", string Projects="")
{
    internal static readonly KeyBindings Default=new();
    internal static readonly Shortcut[] Actions=Enum.GetValues<Shortcut>();
    internal static readonly string[] Supported=Enumerable.Range(1,12).Select(i=>"F"+i)
        .Concat(Enumerable.Range('A',26).Select(i=>((char)i).ToString()))
        .Concat(Enumerable.Range(0,10).Select(i=>"Alpha"+i))
        .Concat(Enumerable.Range(0,10).Select(i=>"Keypad"+i))
        .Concat(new[] { "UpArrow","DownArrow","LeftArrow","RightArrow","PageUp","PageDown","Home","End",
            "Insert","Delete","Tab","Space","BackQuote","Minus","Equals","LeftBracket","RightBracket",
            "Backslash","Semicolon","Quote","Comma","Period","Slash","KeypadPeriod","KeypadPlus","KeypadMinus",
            "KeypadMultiply","KeypadDivide","Mouse3","Mouse4" }).ToArray();

    internal string this[Shortcut action] => action switch
    {
        Shortcut.Menu=>Menu, Shortcut.Previous=>Previous, Shortcut.Next=>Next,
        Shortcut.PreviousTip=>PreviousTip, Shortcut.NextTip=>NextTip,
        Shortcut.Spawn=>Spawn, Shortcut.Editor=>Editor, Shortcut.Hero=>Hero,
        Shortcut.Rules=>Rules, Shortcut.Inventory=>Inventory, Shortcut.Settings=>Settings, Shortcut.Projects=>Projects,
        _=>throw new ArgumentOutOfRangeException(nameof(action))
    };

    internal KeyBindings Set(Shortcut action,string key) => action switch
    {
        Shortcut.Menu=>this with { Menu=key }, Shortcut.Previous=>this with { Previous=key },
        Shortcut.Next=>this with { Next=key }, Shortcut.PreviousTip=>this with { PreviousTip=key },
        Shortcut.NextTip=>this with { NextTip=key }, Shortcut.Spawn=>this with { Spawn=key },
        Shortcut.Editor=>this with { Editor=key }, Shortcut.Hero=>this with { Hero=key },
        Shortcut.Rules=>this with { Rules=key }, Shortcut.Inventory=>this with { Inventory=key },
        Shortcut.Settings=>this with { Settings=key }, Shortcut.Projects=>this with { Projects=key },
        _=>throw new ArgumentOutOfRangeException(nameof(action))
    };

    internal static string Chord(string key,bool ctrl,bool alt,bool shift) =>
        (ctrl?"Ctrl+":"")+(alt?"Alt+":"")+(shift?"Shift+":"")+key;

    internal static bool Allowed(string? chord)
    {
        if (string.IsNullOrEmpty(chord) || chord.Length>36) return false;
        string key=chord[(chord.LastIndexOf('+')+1)..];
        bool ctrl=chord.Contains("Ctrl+"), alt=chord.Contains("Alt+"), shift=chord.Contains("Shift+");
        return Supported.Contains(key) && Chord(key,ctrl,alt,shift)==chord &&
            !(alt && key is "F4" or "Tab" or "Space") && !(ctrl && alt && key=="Delete");
    }

    internal Shortcut? Conflict(Shortcut action,string key)
    {
        if (!string.IsNullOrEmpty(key))
            foreach (var other in Actions)
                if (other!=action && this[other]==key) return other;
        return null;
    }

    internal bool Valid() => Menu!="" && Actions.All(action=>
        this[action]=="" || Allowed(this[action]) && Conflict(action,this[action])==null);

    internal static bool InText(string chord)
    {
        string key=chord[(chord.LastIndexOf('+')+1)..];
        return key is "UpArrow" or "DownArrow" or "LeftArrow" or "RightArrow" or "Home" or "End" or
            "PageUp" or "PageDown" or "Insert" or "Mouse3" or "Mouse4" ||
            key.StartsWith("F",StringComparison.Ordinal) && key.Length>1;
    }

    internal static string Label(string chord)
    {
        if (chord=="") return L.Unbound;
        int start=chord.LastIndexOf('+')+1;
        string key=chord[start..];
        return chord[..start]+(key switch
        {
            "UpArrow"=>"↑","DownArrow"=>"↓","LeftArrow"=>"←","RightArrow"=>"→",
            "PageUp"=>"PgUp","PageDown"=>"PgDn","Space"=>L.Space,"Delete"=>"Del","Insert"=>"Ins",
            "Mouse3"=>L.Mouse4,"Mouse4"=>L.Mouse5,"BackQuote"=>"~","Minus"=>"−","Equals"=>"=",
            "LeftBracket"=>"[","RightBracket"=>"]","Backslash"=>"\\","Semicolon"=>";","Quote"=>"'",
            "Comma"=>",","Period"=>".","Slash"=>"/","KeypadPeriod"=>"Num .","KeypadPlus"=>"Num +",
            "KeypadMinus"=>"Num −","KeypadMultiply"=>"Num *","KeypadDivide"=>"Num /",
            _=>key.Replace("Alpha","").Replace("Keypad","Num ")
        });
    }
}
