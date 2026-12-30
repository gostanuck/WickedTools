using WickedTools.Core;
using MelonLoader;
using UnityEngine;
using WickedTools.GameIntegration;
using WickedTools.Inventory;
using WickedTools.UI;

[assembly: MelonInfo(typeof(WickedTools.WickedToolsMod), "WickedTools", WickedTools.WickedToolsMod.ReleaseVersion,
    "gostanuck", "https://github.com/gostanuck/WickedTools")]
[assembly: MelonGame("Moon Studios", "NoRestForTheWicked")]

namespace WickedTools;

public sealed class WickedToolsMod : MelonMod
{
    internal const string ReleaseVersion = "0.0.1-beta";
    private readonly ItemWindow _window = new();
    private readonly MenuInput _input = new();
    private bool _visible;
    private bool _cursor;
    private CursorLockMode _lock;
    private bool _disabled;
    private string? _incompatible;

    public override void OnInitializeMelon()
    {
        try
        {
            _incompatible = Compatibility.Check(Path.GetDirectoryName(Environment.ProcessPath!)!);
        }
        catch (Exception error)
        {
            MelonLogger.Warning($"module=compatibility error={error}");
            _incompatible = L.VersionCheckFailed;
        }
        if (_incompatible == null)
        {
            StackQueue.Install(HarmonyInstance);
            Gameplay.Install(HarmonyInstance);
            MenuBlur.Install(HarmonyInstance);
        }
        MelonLogger.Msg($"event=ready build={Compatibility.Build} compatible={_incompatible == null} key={_window.Key} version={ReleaseVersion}");
    }

    public override void OnUpdate()
    {
        if (_disabled) return;
        try
        {
            if (_visible) _window.BeginUiFrame();
            var pad=_incompatible==null && _window.UsePad ? PadInput.Read(_visible || _input.Captured) : default;
            if (_window.ReadPad(pad,_visible) || _window.ToggleRequested(_visible)) Toggle();
            if (_incompatible == null) _input.Update(_visible,_window.PadHeld);
            if (!_visible)
            {
                if (_incompatible == null) Gameplay.CheckHiddenOwner();
                return;
            }
            if (Application.isFocused)
            {
                if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
                if (!Cursor.visible) Cursor.visible = true;
            }
            if (_incompatible == null) _window.Update();
            if (_window.Draw(_incompatible)) Toggle();
            else MenuBlur.Visible = _window.BlurBackground;
        }
        catch (Exception error)
        {
            _disabled = true;
            MenuBlur.Visible = false;
            Gameplay.Clear();
            if (_visible) RestoreCursor();
            _input.Dispose();
            MelonLogger.Error($"module=ui disabled=true error={error}");
            PadInput.HideKeyboard();
            _window.Dispose();
        }
    }

    private void Toggle()
    {
        if (_visible)
        {
            MenuBlur.Visible = false;
            RestoreCursor();
        }
        else { _window.BeginUiFrame(); _cursor = Cursor.visible; _lock = Cursor.lockState; }
        _visible = !_visible;
        _window.VisibilityChanged(_visible);
        MelonLogger.Msg($"event=menu visible={_visible}");
    }

    private void RestoreCursor()
    {
        Cursor.lockState = _lock;
        Cursor.visible = _cursor;
    }

    public override void OnDeinitializeMelon()
    {
        MenuBlur.Visible = false;
        Gameplay.Clear();
        if (_visible) RestoreCursor();
        _input.Dispose();
        PadInput.HideKeyboard();
        _window.Dispose();
    }
}
