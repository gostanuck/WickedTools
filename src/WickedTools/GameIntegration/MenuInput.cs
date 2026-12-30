using MelonLoader;
using UnityEngine;
using Il2CppMoon.Forsaken;
using GameCore = Il2CppMoon.Forsaken.Core;

namespace WickedTools.GameIntegration;

internal sealed class MenuInput : IDisposable
{
    private static readonly InputActionCategory[] Categories={
        InputActionCategory.Default,InputActionCategory.Gameplay,InputActionCategory.UI,InputActionCategory.Housing
    };
    private readonly HashSet<InputActionCategory> _captured=new();
    private RevisedInput? _owner;
    private bool _keyboard;
    private int _releaseFrame;
    private long _deadline;
    internal bool Captured=>_owner!=null;

    internal void Update(bool visible,bool held)
    {
        if(!visible && !Captured)return;
        if(!Application.isFocused){Dispose();return;}
        if(!visible)
        {
            // Keep the closing press out of the game, with a deadline for lost releases.
            if(Environment.TickCount64<_deadline && (Time.frameCount<=_releaseFrame || held ||
                Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2)))return;
            Dispose();
            return;
        }
        var input=GameCore.Revised_Input;
        if(input==null || _owner!=null && input.Pointer!=_owner.Pointer)Dispose();
        if(input==null)return;
        bool world=GameView.Ready() is {} view && GameView.Verified(view)!=null;
        _owner=input;
        _releaseFrame=Time.frameCount+1;
        _deadline=Environment.TickCount64+400;
        if(!world && _keyboard)
        {
            if(input.KeyboardAndMouseDisabled)input.DisableGameplayKeyboardAndMouse(false);
            _keyboard=false;
        }
        if(world && !input.KeyboardAndMouseDisabled)
        {
            _keyboard=true;
            input.DisableGameplayKeyboardAndMouse(true);
        }
        // Menu ownership survives a missing pad frame, a disconnect or a change of device.
        foreach(var category in Categories)
        {
            if(!input.GetCategoryActiveState((int)category))continue;
            _captured.Add(category);
            input.SetCategoryActiveState(category,false);
        }
    }

    private void RestoreCategories(RevisedInput input)
    {
        foreach(var category in _captured)
        {
            try { if(!input.GetCategoryActiveState((int)category))input.SetCategoryActiveState(category,true); }
            catch(Exception ex){ MelonLogger.Error($"module=input restore={category} error={ex.Message}"); }
        }
        _captured.Clear();
    }

    public void Dispose()
    {
        if(_owner==null)return;
        var owner=_owner;
        _owner=null;
        RestoreCategories(owner);
        try { if(_keyboard && owner.KeyboardAndMouseDisabled)owner.DisableGameplayKeyboardAndMouse(false); }
        catch(Exception error){MelonLogger.Error($"module=input event=release error={error}");}
        finally{_keyboard=false;}
    }
}
