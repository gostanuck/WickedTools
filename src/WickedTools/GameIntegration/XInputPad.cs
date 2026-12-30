using WickedTools.Core;
using System.Runtime.InteropServices;
namespace WickedTools.GameIntegration;

internal static class XInputPad
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct State
    {
        public uint Packet;
        public ushort Buttons;
        public byte LT,RT;
        public short X,Y,RX,RY;
    }
    [DllImport("xinput1_4.dll")]
    private static extern uint XInputGetState(uint index,out State state);

    private static int _slot=-1;
    private static long _scanAt;
    internal static bool NeedsScan=>_slot<0 && Environment.TickCount64>=_scanAt;
    internal static void Release()=>_slot=-1;
    internal static PadFrame Read(int preferred=-1)
    {
        long now=Environment.TickCount64;
        if(now<_scanAt)return default;
        try
        {
            if(_slot>=0)
            {
                if(XInputGetState((uint)_slot,out var current)==0)return Decode(current);
                _slot=-1;
                return default;
            }
            int start=preferred is >=0 and <4?preferred:0;
            for(int i=0;i<4;i++)
            {
                int index=(start+i)%4;
                if(XInputGetState((uint)index,out var state)!=0)continue;
                _slot=index;
                return Decode(state);
            }
            _scanAt=now+500;
        }
        catch(Exception ex) when(ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        { _scanAt=long.MaxValue; }
        return default;
    }

    internal static PadFrame Decode(State s)
    {
        var keys=(PadKey)(s.Buttons&15);
        void Add(int mask,PadKey key){if((s.Buttons&mask)!=0)keys|=key;}
        Add(0x1000,PadKey.Accept);Add(0x2000,PadKey.Back);
        Add(0x4000,PadKey.Previous);Add(0x8000,PadKey.Next);
        Add(0x100,PadKey.PreviousTab);Add(0x200,PadKey.NextTab);
        Add(64,PadKey.L3);Add(128,PadKey.R3);
        if(s.LT>100)keys|=PadKey.Decrease;
        if(s.RT>100)keys|=PadKey.Increase;
        return new(PadType.Xbox,keys,s.X/32768f,s.Y/32768f,s.RX/32768f,s.RY/32768f);
    }
}
