using MelonLoader;
using WickedTools.Core;
using GameCore = Il2CppMoon.Forsaken.Core;

namespace WickedTools.GameIntegration;

internal static class GameLanguage
{
    private static bool _reported;

    // Called on Unity's main thread only while the compatible overlay is open.
    // Reacquire the setting as the game can replace SettingsData on scene changes.
    internal static bool TrySync()
    {
        try
        {
            var setting = GameCore.SettingsData?.Language;
            if (setting == null) return false;
            var language = setting.GetValue();
            _reported = false;
            if (!L.SelectLanguage(language.ToString())) return false;
            MelonLogger.Msg($"module=ui language={L.CurrentLanguage}");
            return true;
        }
        catch (Exception error)
        {
            if (!_reported) MelonLogger.Warning($"module=language error={error.Message}");
            _reported = true;
            return false;
        }
    }
}
