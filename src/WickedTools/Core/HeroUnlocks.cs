namespace WickedTools.Core;

internal enum HeroUpgrade { Gear, Items, Resources, Food, MainHand, OffHand, Rings, Tools, Utility, Hunger, Misc }

internal sealed record UpgradeState(HeroUpgrade Kind, long Value, long? Limit, bool Available,
    long Minimum=0, long Step=0, int Used=0, bool Blocked=false, int RuneIndex=-1)
{
    internal const int BagStep=5;
    internal bool IsBag => Kind is HeroUpgrade.Gear or HeroUpgrade.Items or HeroUpgrade.Resources or HeroUpgrade.Food or HeroUpgrade.Misc;
    internal bool CanUpgrade => Available && Value>=0 && (Limit==null || Value<Limit);
    internal bool AboveMinimum => Step>0 && Minimum>=0 && Value>=Step && Value-Step>=Minimum &&
        (Limit==null || Value<=Limit);
    internal bool CanRemove => AboveMinimum && !Blocked && (!IsBag || Used>=0 && Used<=Value-Step);
    internal bool ConfirmsRemoval(UpgradeState? after) => CanRemove && after!=null && after.Kind==Kind &&
        after.Limit==Limit && after.Minimum==Minimum && after.Value==Value-Step && after.Used==Used;
    internal bool Confirms(UpgradeState? after) => CanUpgrade && after!=null && after.Kind==Kind &&
        after.Limit==Limit && after.Value>Value && (Limit==null || after.Value<=Limit);

    internal string Name => Title(Kind);
    internal static string Title(HeroUpgrade kind) => kind switch
    {
        HeroUpgrade.Gear => L.WeaponBag, HeroUpgrade.Items => L.Items, HeroUpgrade.Resources => L.Resources,
        HeroUpgrade.Misc => L.Misc,
        HeroUpgrade.Food => L.Food, HeroUpgrade.MainHand => L.RightHand, HeroUpgrade.OffHand => L.LeftHand,
        HeroUpgrade.Rings => L.Rings, HeroUpgrade.Tools => L.Tools, HeroUpgrade.Utility => L.UtilityRunes,
        HeroUpgrade.Hunger => L.Satiety, _ => throw new ArgumentOutOfRangeException()
    };
}

internal sealed record RecipeBook(HashSet<long> Learned, long[] Missing)
{
    internal int Total => Learned.Count + Missing.Length;

    internal static RecipeBook Read(IEnumerable<long> ids, Func<long,bool> known)
    {
        var learned=new HashSet<long>();
        var missing=new List<long>();
        foreach (long id in ids.Distinct())
        {
            if (known(id)) learned.Add(id);
            else missing.Add(id);
        }
        return new(learned,missing.ToArray());
    }
}

internal static partial class L
{
    internal static string Upgrades => Pick(
        "Upgrades","Улучшения","Améliorations","Migliorie","Upgrades","Mejoras",
        "Melhorias","Ulepszenia","強化","강화","升级","升級");
    internal static string Satiety => Pick(
        "Hunger capacity","Запас сытости","Capacité de satiété","Sazietà massima","Sättigung","Saciedad máxima",
        "Saciedade máxima","Limit sytości","満腹度上限","포만감 한도","饱食度上限","飽食度上限");
    internal static string Ichor => Pick(
        "Plague Ichor","Чумной ихор","Ichor de peste","Icore della peste","Pestsekret","Icor de plaga",
        "Icor da peste","Posoka zarazy","疫病の霊液","역병의 수액","瘟疫灵液","瘟疫靈液");
    internal static string WeaponBag => Pick(
        "Weapons & armor","Оружие и броня","Armes et armures","Armi e armature","Waffen & Rüstung","Armas y armaduras",
        "Armas e armaduras","Broń i zbroje","武器と防具","무기와 방어구","武器和护甲","武器和護甲");
    internal static string FreeUpgrade => Pick(
        "Add or remove one upgrade per click. Ichor stays unchanged.","«+» добавляет одно улучшение, «−» снимает. Количество ихора не меняется.",
        "Ajoutez ou retirez une amélioration par clic. L’ichor reste inchangé.","Aggiungi o rimuovi una miglioria per clic. L’icore non cambia.",
        "Pro Klick ein Upgrade hinzufügen oder entfernen. Pestsekret bleibt gleich.","Añade o quita una mejora por clic. El icor no cambia.",
        "Adicione ou remova uma melhoria por clique. O icor não muda.","Dodaj lub usuń jedno ulepszenie na kliknięcie. Ilość posoki się nie zmienia.",
        "クリックで強化を1段階追加・解除。霊液の量は変わりません。","클릭하면 한 단계 강화하거나 해제합니다. 수액은 변하지 않습니다.",
        "每次点击增加或移除一级强化，灵液数量不变。","每次點擊增加或移除一級強化，靈液數量不變。");
    internal static string FreeLastSlot => Pick(
        "Free the last slot first.","Сначала освободите последнюю ячейку.","Libérez le dernier emplacement.","Libera l’ultimo slot.",
        "Letzten Platz freimachen.","Libera la última ranura.","Libere o último espaço.","Zwolnij ostatnie miejsce.",
        "最後のスロットを空けてください。","마지막 슬롯을 비우세요.","请先清空最后一格。","請先清空最後一格。");
    internal static string FreeSlotsNeeded => Pick(
        "Free up slots","Освободите ячейки","Places à libérer","Slot da liberare","Plätze freigeben","Espacios que liberar",
        "Espaços a liberar","Zwolnij miejsca","空ける枠数","비울 슬롯 수","需腾出格数","需騰出格數");
    internal static string Learned => Pick(
        "Learned","Изучено","Appris","Appreso","Gelernt","Aprendido",
        "Aprendido","Poznano","習得済み","습득함","已学习","已學習");
    internal static string SkippedRecipes => Pick(
        "Skipped","Пропущено","Ignorés","Saltate","Übersprungen","Omitidas",
        "Ignoradas","Pominięto","スキップ","건너뜀","已跳过","已略過");
    internal static string LearnAll => Pick(
        "Learn all recipes","Изучить все рецепты","Apprendre toutes les recettes","Impara tutte le ricette",
        "Alle Rezepte lernen","Aprender todas las recetas","Aprender todas as receitas","Poznaj wszystkie przepisy",
        "全レシピを習得","모든 제작법 습득","学习全部配方","學習全部配方");
}
