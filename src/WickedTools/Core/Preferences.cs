using System.Text.Json;

namespace WickedTools.Core;

internal record Preferences(int Schema = 1, int Scale = 70, bool Grid = true, int Sort = 0,
    int Key = 10, Rules? Settings = null, KeyBindings? Bindings = null,
    bool Controller = true, bool Hints = true, int Deadzone = 35, int RepeatMs = 120, bool ReducedMotion = false,
    bool BlurBackground = true)
{
    internal KeyBindings ActiveKeys => Bindings ?? (Key==10 ? KeyBindings.Default : new KeyBindings(Menu:"F"+Key));
    internal Rules Applied => Settings ?? new();
    internal static Preferences Parse(string json)
    {
        try
        {
            var p = JsonSerializer.Deserialize<Preferences>(json);
            if (p is { Schema: 1, Scale: >= 70 and <= 100, Sort: >= 0 and <= 6, Key: 10 or 11 or 12 }
                && p.Applied.Valid)
            {
                p=p with { Deadzone=Math.Clamp(p.Deadzone,20,80), RepeatMs=Math.Clamp(p.RepeatMs,70,300) };
                return p.ActiveKeys.Valid() ? p : p with { Key=10,Bindings=null };
            }
        }
        catch (JsonException) { }
        return new();
    }
    internal string Export() => JsonSerializer.Serialize(this,
        new JsonSerializerOptions { WriteIndented = true, IgnoreReadOnlyProperties = true });
}
