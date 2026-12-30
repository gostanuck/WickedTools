using Il2CppMoon.Forsaken;
using Il2CppSteamworks;
using MelonLoader;
using UnityEngine;
using WickedTools.Core;
using GameCore=Il2CppMoon.Forsaken.Core;
using Button=Il2CppMoon.Forsaken.RevisedGamepadButtonCode;
using Axis=Il2CppMoon.Forsaken.RevisedCombinedAxisCode;
using State=Il2CppMoon.Forsaken.RevisedActionState;

namespace WickedTools.GameIntegration;

// The game's mapped actions may stop updating when MenuInput captures their categories.
internal static class PadInput
{
    private static nint _owner;
    private static bool _keyboard;
    private static long _retry;
    private static long _nextDeviceProbe;
    internal static bool CanOpen {get;private set;}
    private static readonly (Button Code, PadKey Key)[] Buttons={
        (Button.DPAD_UP,PadKey.Up),(Button.DPAD_DOWN,PadKey.Down),
        (Button.DPAD_LEFT,PadKey.Left),(Button.DPAD_RIGHT,PadKey.Right),
        (Button.A,PadKey.Accept),(Button.B,PadKey.Back),(Button.X,PadKey.Previous),(Button.Y,PadKey.Next),
        (Button.LEFT_SHOULDER,PadKey.PreviousTab),(Button.RIGHT_SHOULDER,PadKey.NextTab),
        (Button.LEFT_TRIGGER,PadKey.Decrease),(Button.RIGHT_TRIGGER,PadKey.Increase),
        (Button.LEFT_THUMB,PadKey.L3),(Button.RIGHT_THUMB,PadKey.R3)
    };

    private static bool FreeChord(RevisedInput input)
    {
        // Fail closed for missing mappings, remapping and any competing stick click.
        var groups=input.GetActionContainers();
        if(groups==null || groups.Count==0 || input.DoingRemap)return false;
        bool found=false;
        for(int i=0;i<groups.Count;i++)
        {
            var group=groups[i];
            if(group==null || group.category is not (InputActionCategory.Default or InputActionCategory.Gameplay
                or InputActionCategory.UI or InputActionCategory.Housing))continue;
            var actions=group.actions;
            if(actions==null)continue;
            for(int j=0;j<actions.Count;j++)
            {
                var mapped=actions[j]?.TryCast<RevisedActionTypeGamepadButton>();
                if(mapped==null)continue;
                found=true;
                var key=mapped.GamepadButtonRef;
                if(key==null || key.GamepadButtonCode is Button.LEFT_THUMB or Button.RIGHT_THUMB)return false;
            }
        }
        return found;
    }

    private static PadType _style;
    private static long _styleAt;
    private static string? _source;
    internal static PadFrame Read(bool visible)
    {
        bool focused=Application.isFocused;
        if((!visible || !focused) && _source!=null)
        {
            XInputPad.Release();
            _source=null;
        }
        if(!focused)return default;
        long now=Environment.TickCount64;
        if(now<_retry)return visible?XInputPad.Read():default;
        // Poll connected devices every frame so releases and the opening chord stay accurate.
        if(!visible && now<_nextDeviceProbe)return default;
        _nextDeviceProbe=0;
        try
        {
            var input=GameCore.Revised_Input;
            if(input!=null && input.DoingRemap)
            { _owner=0;CanOpen=false;return default; }
            if(visible)
            {
                int preferred=XInputPad.NeedsScan
                    ? input?.m_revisedInputControl?.RevisedControllerUnbuffered?.gamepadIndex??-1 : -1;
                var raw=XInputPad.Read(preferred);
                if(raw.Type!=PadType.None)
                {
                    ReportSource("XInput");
                    if(input==null)return raw;
                    if(_owner!=input.Pointer)CheckMapping(input);
                    RefreshStyle(input);
                    return raw with {Type=_style is PadType.PlayStation or PadType.Deck?_style:PadType.Xbox};
                }
                // A stale game buffer must not carry a held button across a hot unplug.
                if(_source=="XInput"){ReportSource("none");return default;}
            }
            if(input==null || input.gamepadsConnected<=0)
            {
                if(visible)ReportSource("none");
                else _nextDeviceProbe=now+250;
                _owner=0;CanOpen=false;return default;
            }
            var pad=input.GetGamepadBuffered();
            var buttons=pad?.m_buttons;
            if(pad==null || buttons==null || buttons.Length<16)
            {
                if(visible)ReportSource("none");
                CanOpen=false;_owner=0;return default;
            }
            if(visible)ReportSource("game");
            bool Down(Button code)=>buttons[(int)code]?.current is State.DOWN or State.PRESSED or State.HELD or State.HELD_REPEATING or State.ACTIVE;
            bool chord=Down(Button.LEFT_THUMB) && Down(Button.RIGHT_THUMB);
            if(_owner!=input.Pointer || (!visible && chord && !_checking))
                CheckMapping(input);
            _checking=chord;
            if(!visible && !CanOpen)return default;
            RefreshStyle(input);
            if(!visible)return new(_style,_checking?PadKey.L3|PadKey.R3:PadKey.None);
            PadKey keys=PadKey.None;
            foreach(var (code,key) in Buttons)if(Down(code))keys|=key;
            return new(_style,keys,pad.GetAxisDirect(Axis.AXIS_LEFT_HORIZONTAL),pad.GetAxisDirect(Axis.AXIS_LEFT_VERTICAL),
                pad.GetAxisDirect(Axis.AXIS_RIGHT_HORIZONTAL),pad.GetAxisDirect(Axis.AXIS_RIGHT_VERTICAL));
        }
        catch(Exception ex)
        {
            _retry=Environment.TickCount64+5000;
            CanOpen=false; _owner=0;
            MelonLogger.Warning($"module=pad read={ex.Message}");
            return visible?XInputPad.Read():default;
        }
    }
    private static void ReportSource(string source)
    {
        if(_source==source)return;
        _source=source;
        MelonLogger.Msg($"module=pad source={source}");
    }
    private static void CheckMapping(RevisedInput input)
    {
        _owner=input.Pointer;
        _styleAt=0;
        CanOpen=false;
        try { CanOpen=FreeChord(input); }
        catch(Exception ex){ MelonLogger.Warning($"module=pad mapping={ex.Message}"); }
    }
    private static void RefreshStyle(RevisedInput input)
    {
        if(Environment.TickCount64<_styleAt)return;
        _styleAt=Environment.TickCount64+1000;
        var mode=input.GetCurrentVisualInputMode(false);
        string name=input.GetGamepadBuffered()?.inputName??"";
        _style=mode is Il2Cpp.RevisedHintInputMode.GAMEPAD_PS4 or Il2Cpp.RevisedHintInputMode.GAMEPAD_PS5 ||
            name.Contains("Dual",StringComparison.OrdinalIgnoreCase)?PadType.PlayStation:
            mode==Il2Cpp.RevisedHintInputMode.GAMEPAD_XBOX || name.Contains("Xbox",StringComparison.OrdinalIgnoreCase)?
            PadType.Xbox:PadType.Generic;
        try { if(SteamUtils.IsSteamRunningOnSteamDeck())_style=PadType.Deck; } catch { }
    }
    private static bool _checking;
    internal static void ShowKeyboard(bool number,Rect area,int scale)
    {
        try
        {
            if(!SteamUtils.IsOverlayEnabled())return;
            float factor=Editing.Scale(Screen.width,Screen.height,scale);
            _keyboard=SteamUtils.ShowFloatingGamepadTextInput(number?
                EFloatingGamepadTextInputMode.k_EFloatingGamepadTextInputModeModeNumeric:
                EFloatingGamepadTextInputMode.k_EFloatingGamepadTextInputModeModeSingleLine,
                (int)(Screen.width/2+(area.x-680)*factor),(int)(Screen.height/2+(area.y-425)*factor),
                (int)(area.width*factor),(int)(area.height*factor));
        }
        catch(Exception ex){MelonLogger.Warning($"module=pad keyboard={ex.Message}");}
    }
    internal static void HideKeyboard()
    {
        if(!_keyboard)return;
        _keyboard=false;
        try { SteamUtils.DismissFloatingGamepadTextInput(); } catch(Exception ex){MelonLogger.Warning(ex.Message);}
    }
}
