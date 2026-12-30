global using System;
global using System.Linq;
global using System.Collections.Generic;
global using System.IO;

using WickedTools.Core;
namespace UnityEngine
{
    internal enum KeyCode { None,LeftControl,RightControl,LeftAlt,RightAlt,LeftShift,RightShift,Return,KeypadEnter,Backspace,Escape,LButton,RButton,UpArrow,DownArrow,LeftArrow,RightArrow,PageUp,PageDown,Home,End,
            Insert,Delete,Tab,Space,BackQuote,Minus,Equals,LeftBracket,RightBracket,
            Backslash,Semicolon,Quote,Comma,Period,Slash,KeypadPeriod,KeypadPlus,KeypadMinus,
            KeypadMultiply,KeypadDivide,Mouse3,Mouse4 ,F1,F2,F3,F4,F5,F6,F7,F8,F9,F10,F11,F12,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,Alpha0,Keypad0,Alpha1,Keypad1,Alpha2,Keypad2,Alpha3,Keypad3,Alpha4,Keypad4,Alpha5,Keypad5,Alpha6,Keypad6,Alpha7,Keypad7,Alpha8,Keypad8,Alpha9,Keypad9 }
    internal readonly record struct Vector2(float x, float y);
    internal readonly record struct Rect(float x,float y,float width,float height)
    {
        public bool Contains(Vector2 p)=>p.x>=x && p.y>=y && p.x<x+width && p.y<y+height;
    }
    internal readonly record struct Color(float r,float g,float b,float a=1)
    {
        public static Color white=>new(1,1,1);
    }
    internal static class Application { internal static bool isFocused=true; }
    internal static class Input
    {
        public static HashSet<KeyCode> Down=new(), Held=new();
        public static string inputString="";
        public static Vector2 mouseScrollDelta, Point=new(-99,-99);
        public static bool anyKeyDown=>Down.Count>0;
        public static bool GetKeyDown(KeyCode k)=>Down.Contains(k);
        public static bool GetKey(KeyCode k)=>Held.Contains(k);
        static KeyCode Mouse(int i)=>i==0?KeyCode.LButton:KeyCode.RButton;
        public static bool GetMouseButtonDown(int i)=>GetKeyDown(Mouse(i));
        public static bool GetMouseButton(int i)=>GetKey(Mouse(i));
        public static void Reset(){ Down.Clear(); inputString=""; mouseScrollDelta=default; }
    }
}
namespace MelonLoader
{
    static class MelonLogger
    {
        public static void Msg(string s){}
        public static void Error(string s)=>throw new Exception(s);
    }
}
namespace Il2CppPhoton.Deterministic
{
    struct FP { public const int Precision=16; public long RawValue; public double AsDouble=>RawValue/65536d; }
}
