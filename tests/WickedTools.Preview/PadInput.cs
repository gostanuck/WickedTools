using WickedTools.Core;
namespace WickedTools.GameIntegration;

internal static class PadInput
{
    public static bool CanOpen=>true;
    public static void ShowKeyboard(bool number,UnityEngine.Rect area,int scale){}
    public static void HideKeyboard(){}
    public static PadFrame? Injected;
    public static PadFrame Read()=>Injected??XInputPad.Read();
}
