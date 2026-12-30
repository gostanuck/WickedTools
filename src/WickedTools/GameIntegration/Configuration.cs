using MelonLoader;
using WickedTools.Core;

namespace WickedTools.GameIntegration;

internal static class Configuration
{
    private static string FileName => Path.Combine(Path.GetDirectoryName(Environment.ProcessPath!)!,
        "UserData", "WickedTools.json");

    internal static Preferences Read()
    {
        try { if (File.Exists(FileName)) return Preferences.Parse(File.ReadAllText(FileName)); }
        catch (Exception error) { MelonLogger.Warning($"module=settings read={error}"); }
        return new(Scale:100);
    }

    internal static bool Save(Preferences preferences)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FileName)!);
            File.WriteAllText(FileName + ".tmp", preferences.Export());
            File.Move(FileName + ".tmp", FileName, true);
            return true;
        }
        catch (Exception error)
        {
            MelonLogger.Warning($"module=settings save={error}");
            return false;
        }
    }
}
