namespace WickedTools.Core;

[Flags]
internal enum PadKey
{
    None=0, Up=1, Down=2, Left=4, Right=8, Accept=16, Back=32, PreviousTab=64, NextTab=128,
    Previous=256, Next=512, Decrease=1024, Increase=2048, L3=4096, R3=8192,
    ScrollUp=16384, ScrollDown=32768, TipBack=65536, TipNext=131072, Open=262144
}
internal enum PadType { None, Generic, Xbox, PlayStation, Deck }
internal readonly record struct PadFrame(PadType Type, PadKey Keys, float X=0, float Y=0, float RX=0, float RY=0);

internal sealed class Controller
{
    private PadType _type;
    private PadKey _last, _repeat;
    private long _next, _chordAt;
    private bool _armed, _opened;
    internal bool Held => _last!=PadKey.None;

    // Time comes from the caller, so repeat is independent of frame rate and testable.
    internal PadKey Read(PadFrame input,long now,int deadzone,int interval)
    {
        if (input.Type!=_type || input.Type==PadType.None)
        {
            _type=input.Type;
            _armed=_opened=false;
            _last=_repeat=PadKey.None;
            _chordAt=-1;
            if (_type==PadType.None) return PadKey.None;
        }
        var keys=input.Keys;
        float threshold=deadzone/100f;
        PadKey Stick(float x,float y,PadKey left,PadKey right,PadKey up,PadKey down)
        {
            if(Math.Max(Math.Abs(x),Math.Abs(y))<threshold)return PadKey.None;
            return Math.Abs(x)>Math.Abs(y) ? x<0?left:right : y<0?down:up;
        }
        if((keys & (PadKey.Up|PadKey.Down|PadKey.Left|PadKey.Right))==0)
            keys|=Stick(input.X,input.Y,PadKey.Left,PadKey.Right,PadKey.Up,PadKey.Down);
        keys|=Stick(input.RX,input.RY,PadKey.TipBack,PadKey.TipNext,PadKey.ScrollUp,PadKey.ScrollDown);
        var pressed=keys & ~_last;
        _last=keys;
        if(keys==PadKey.None)
        {
            _armed=true;
            _repeat=PadKey.None;
            _chordAt=-1;
            _opened=false;
            return PadKey.None;
        }
        if(!_armed) return PadKey.None; // reconnect with held buttons
        if(keys==(PadKey.L3|PadKey.R3))
        {
            if(_chordAt<0) _chordAt=now;
            if(!_opened && now-_chordAt>=650){_opened=true;return PadKey.Open;}
            return PadKey.None;
        }
        _chordAt=-1;
        const PadKey single=PadKey.Accept|PadKey.Back|PadKey.NextTab|PadKey.PreviousTab;
        if((keys & single)!=0)
        {
            _repeat=PadKey.None;
            if((pressed & PadKey.Back)!=0)return PadKey.Back;
            if((keys & single)!=(pressed & single))return PadKey.None;
            return (pressed & single) switch
            {
                PadKey.Accept=>PadKey.Accept,PadKey.NextTab=>PadKey.NextTab,PadKey.PreviousTab=>PadKey.PreviousTab,
                _=>PadKey.None
            };
        }
        if(((int)keys & ((int)keys-1))!=0) return PadKey.None;
        if(keys is PadKey.L3 or PadKey.R3)return PadKey.None;
        if(_repeat!=keys){_repeat=keys;_next=now+390;return keys;}
        if(now<_next)return PadKey.None;
        _next=now+interval;
        return keys;
    }
}
