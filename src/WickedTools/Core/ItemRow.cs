using System.Globalization;

namespace WickedTools.Core;

internal sealed record ItemRow(long Id, string Name, string Path, string Category, string Type,
    string Rarity, int? Limit, int? Count = null, int? Level = null, string Slot = "",
    StackState? Stack = null, string? SpawnRestriction = null, bool Equipped = false, EntityId? Instance = null,
    Gear? Repair = null, string[]? Effects = null, string[]? Sockets = null, ItemSheet? Sheet = null, bool IsGem = false,
    bool Variants = false, DiscardEntry? Discard = null, bool RealmItem = false,
    bool IsIchor = false, bool IsRecipe = false, bool IsUnique = false)
{
    // A unique definition can have a non-gold rarity, even without an editor sheet.
    internal bool UsesFixedEffects => IsUnique || Type=="Ring" || Rarity=="Gold" || Sheet?.Revision.Protected==true;
    internal bool ShowsEnchantments => UsesFixedEffects || Sheet?.Affixes.Length>0 || Effects?.Length>0;
    internal string Identifier { get; } = Id.ToString(CultureInfo.InvariantCulture);
    internal string HexId { get; } = Id.ToString("X16", CultureInfo.InvariantCulture);
    internal string SearchNames { get; init; } = "";
    internal Coin? Denomination { get; init; }
    // More specific than the inventory filter. Never used for grants or edits.
    internal string Family { get; init; } = "";

    // Keep the original slot key for selection across localized inventory refreshes.
    internal string SlotTitle => !Equipped ? Slot : Instance != null ? $"{L.Equipped} · {Slot}" : SlotDetail ?? L.Equipped;

    // Inventory and editor badges show the equipped state separately from the instance or saved slot.
    internal string? SlotDetail => !Equipped || Instance != null ? Slot : Slot switch
    {
        "ArmourHelmet" => L.Head, "ArmourBody" => L.Chest,
        "ArmourPants" => L.Leggings, "ArmourGloves" => L.Gloves,
        "Arrows" => L.Arrows, "Bolts" => L.Bolts, "FoodItem" => L.Food, "SeedBagItem" => L.Seeds,
        _ when Slot.StartsWith("LeftHand",StringComparison.Ordinal) => L.LeftHand + SlotNumber(),
        _ when Slot.StartsWith("RightHand",StringComparison.Ordinal) => L.RightHand + SlotNumber(),
        _ when Slot.StartsWith("Ring",StringComparison.Ordinal) => L.Rings + SlotNumber(),
        _ when Slot.StartsWith("ToolItem",StringComparison.Ordinal) => L.Tools + SlotNumber(),
        _ => null
    };

    private string SlotNumber() => char.IsDigit(Slot[^1]) ? " " + Slot[^1] : "";

    internal bool Matches(string query, string? type, string? rarity, string? nameKey = null)
    {
        if (type != null && Type != type || rarity != null && Rarity != rarity)
            return false;

        return query.Length == 0 || Contains(Name) ||
               SearchNames.Contains(nameKey ?? ItemTitle.SearchKey(query), StringComparison.Ordinal) ||
               Contains(Path) || Contains(Type) ||
               IsIchor && (Contains(L.Ichor) || Contains("Plague Ichor ихор бутылёк бутылек бутыльки флакон")) ||
               Contains(Category) || Denomination == null && (Contains(Identifier) || Contains(HexId)) ||
               Contains(Slot) || (Equipped && Contains(SlotTitle));

        bool Contains(string text) => text.Contains(query, StringComparison.OrdinalIgnoreCase);
    }
}

internal sealed record Snapshot(ItemRow[] Items, string Source, int Skipped = 0, Capacity[]? Capacities = null,
    HeroStats? Hero = null, UpgradeState[]? Upgrades = null, HashSet<long>? SavedRecipes = null)
{
    internal bool SourceWarning { get; init; }
    internal Wallet? Balance { get; init; }
}
