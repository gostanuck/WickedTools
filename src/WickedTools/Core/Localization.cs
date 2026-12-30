namespace WickedTools.Core;

// Match game enum names, so a reordered or new value never selects a different translation.
internal enum UiLanguage
{
    English, Russian, French, Italian, German, Spanish, BrazilianPortuguese,
    Polish, Japanese, Korean, SimplifiedChinese, TraditionalChinese
}

internal static partial class L
{
    private static volatile UiLanguage _current = UiLanguage.English;
    internal static UiLanguage CurrentLanguage => _current;
    internal static bool EastAsian => CurrentLanguage is UiLanguage.Japanese or UiLanguage.Korean
        or UiLanguage.SimplifiedChinese or UiLanguage.TraditionalChinese;

    internal static bool SelectLanguage(string? name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        if (!char.IsLetter(name[0]) || !Enum.TryParse<UiLanguage>(name, out var next) || next.ToString() != name)
            next = UiLanguage.English;
        if (next == _current) return false;
        _current = next;
        return true;
    }

    // AttributeMap uses the same order in the character editor and equipment tooltips.
    internal const int AttributeCount = 8;
    internal static string AttributeName(int index) => index switch
    {
        0 => Health, 1 => Stamina, 2 => Strength, 3 => Dexterity,
        4 => Faith, 5 => Intelligence, 6 => EquipLoad, 7 => Focus,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };

    internal static string XpUnit => CurrentLanguage == UiLanguage.Russian ? "XP" : Xp;

    internal static string LeftHand => Pick(
        "Left hand", "Левая рука", "Main gauche", "Mano sinistra", "Linke Hand", "Mano izquierda",
        "Mão esquerda", "Lewa ręka", "左手", "왼손", "左手", "左手");
    internal static string RightHand => Pick(
        "Right hand", "Правая рука", "Main droite", "Mano destra", "Rechte Hand", "Mano derecha",
        "Mão direita", "Prawa ręka", "右手", "오른손", "右手", "右手");

    private static string Pick(string en, string ru, string fr, string it, string de, string es,
        string ptBR, string pl, string ja, string ko, string zhCN, string zhTW) => CurrentLanguage switch
    {
        UiLanguage.Russian => ru,
        UiLanguage.French => fr,
        UiLanguage.Italian => it,
        UiLanguage.German => de,
        UiLanguage.Spanish => es,
        UiLanguage.BrazilianPortuguese => ptBR,
        UiLanguage.Polish => pl,
        UiLanguage.Japanese => ja,
        UiLanguage.Korean => ko,
        UiLanguage.SimplifiedChinese => zhCN,
        UiLanguage.TraditionalChinese => zhTW,
        _ => en
    };
}
