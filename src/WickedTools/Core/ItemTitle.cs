namespace WickedTools.Core;

// One managed entry per item definition, shared by all its inventory instances.
internal sealed record ItemTitle(string Name, string SearchNames)
{
    internal static ItemTitle Create(string display, string? english, string? russian, params string?[] others)
    {
        var name = display.Trim();
        if (L.CurrentLanguage == UiLanguage.Russian)
        {
            if (!string.IsNullOrWhiteSpace(russian)) name = russian.Trim();
            else if (!string.IsNullOrWhiteSpace(english)) name = english.Trim();
        }

        // Separate translations so a substring cannot straddle two names.
        var names = string.Join('\n', english, russian, string.Join('\n', others));
        return new ItemTitle(name, SearchKey(names));
    }

    internal static string SearchKey(string text) => text.Replace('ё', 'е').Replace('Ё', 'Е')
        .Replace('’', '\'').Replace('‘', '\'').Replace('‑', '-').Replace('–', '-').ToUpperInvariant();

    internal ItemRow Apply(ItemRow row) => row.Name == Name && row.SearchNames == SearchNames
        ? row : row with { Name = Name, SearchNames = SearchNames };
}
