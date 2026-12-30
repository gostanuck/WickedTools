namespace WickedTools.Core;

internal sealed record GemOption(ItemRow Gem, long EffectId, string Bonus, string? EffectName = null)
{
    internal EffectOrder Order { get; } = EffectOrder.From(EffectName,Bonus);
    internal static GemOption[] Sort(IEnumerable<GemOption> choices) => choices
        .OrderBy(c => c.Order)
        .ThenBy(c => c.Gem.Name, StringComparer.OrdinalIgnoreCase)
        .ThenBy(c => c.Gem.Id).ToArray();
    internal bool Matches(ItemEdit edit) => Gem.Id==edit.Gem && EffectId==edit.EffectId;
}

internal static class EffectDescription
{
    // The game can return English placeholders even with another language selected.
    internal static bool Usable(string text,string name="") =>
        !string.IsNullOrWhiteSpace(text) && text!=name && !text.Contains('{') && !text.Contains('}') &&
        text.Any(char.IsLetterOrDigit) &&
        !text.Contains("description not implemented",StringComparison.OrdinalIgnoreCase) &&
        !text.StartsWith("Item flavour text not set",StringComparison.OrdinalIgnoreCase) &&
        !text.StartsWith("Item flavor text not set",StringComparison.OrdinalIgnoreCase) &&
        !text.StartsWith("Item description not set",StringComparison.OrdinalIgnoreCase);

    internal static string GemText(string contextual,string resolved,string name,bool keywordOnly)
    {
        if (Usable(contextual,name)) return contextual;
        return !keywordOnly && Usable(resolved,name) ? resolved : "";
    }
}
