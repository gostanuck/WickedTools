using System.Text.RegularExpressions;

namespace WickedTools.Core;

// Display groups only. Inventory permissions continue to use the game's original category.
internal static class BrowseLabels
{
    internal static string GroupKey(ItemRow row) => row.IsIchor ? "Misc" : row.IsRecipe ? "Recipes" :
        row.IsGem ? "Gems" : row.Type switch
    {
        "Money" => "Money",
        "OneHandedWeapon" or "TwoHandedWeapon" or "RangedWeapon" or "ArkaneWeapon" or
        "OffhandWeapon" or "Orb" or "Shield" or "Quiver" => "Weapons",
        "HeadGear" or "BodyArmor" or "Pants" or "Gloves" => "Armor",
        "Ring" or "Amulet" => "Jewelry",
        "Rune" or "UtilityRune" => "Runes",
        "Tool" => "Tools",
        "FoodRecipe" or "ItemBlueprint" or "ConsumableItemRecipe" => "Recipes",
        "SimpleMeal" or "Ration" or "ElegantPlatter" or "SucculentFeast" => "Food",
        "Ammo" or "Bolts" or "Arrows" => "Ammo",
        "Healing" or "AttackItem" or "Potion" or "ArmorWard" or "Trap" or "Totem" or
        "WeaponOil" or "Bomb" => "Consumables",
        "Furniture" or "Refinery" or "CraftingTable" or "Storage" => "Housing",
        "Seeds" or "Ingredients" or "Resources" or "HighQualityResources" or "EnchantmentResources"
            or "Component" or "Alloy" => "Resources",
        _ => row.Category
    };

    internal static string Group(ItemRow row) => GroupTitle(GroupKey(row));

    // Eels and jellyfish have the rare resource filter, but belong with the other catch.
    // Keep row.Type intact for the category tree, filters and inventory actions.
    internal static string SortType(ItemRow row) => row.Family == "SeaMeat" ? "Ingredients" : row.Type;

    private static string? ResourceLabel(ItemRow row) => row.Type is "Ingredients" or "Resources" or "HighQualityResources"
        ? row.Family switch
        {
            "SeaMeat" => L.Seafood, "LandMeat" => L.MeatAndEggs, "FarmedVegetation" => L.Vegetables,
            "Fruit" => L.Fruit, "Herb" => L.Herbs, "Root" => L.Roots, "Wood" => L.Wood,
            "Ore" => L.Ore, "Rock" => L.Rocks, "Hide" => L.Hides, "Parts" => L.CreatureParts,
            "Thread" => L.Threads, "Ingot" => L.Ingots, "Garment" => L.Fabrics, "Leather" => L.Leather,
            "Planks" => L.Planks, "Fertilizer" => L.Fertilizer, "Brick" => L.Bricks,
            "Readable" => L.Notes, _ => null
        } : null;

    internal static string Detail(ItemRow row) => row.Denomination != null ? L.Currency : ResourceLabel(row) ?? Type(row.Type);

    internal static string Section(ItemRow row)
    {
        string group=Group(row), detail=Detail(row);
        return group==detail || row.IsGem || row.IsIchor ? group : $"{group} · {detail}";
    }

    internal static string GroupTitle(string key) => key switch
    {
        "Gems" => L.Gems, "Weapons" => L.Weapons, "Armor" => L.Armor, "Jewelry" => L.Jewelry,
        "Runes" => L.Runes, "Tools" => L.Tools, "Recipes" => L.Recipes, "Food" => L.Food,
        "Ammo" => L.Ammo, "Consumables" => L.Consumables, "Housing" => L.Housing,
        "Resources" => L.Resources, _ => Type(key)
    };

    internal static string Type(string key) => key switch
    {
        "Gear" => L.Gear, "Food" => L.Food, "Items" => L.Items, "Misc" => L.Misc,
        "OneHandedWeapon" => L.OneHanded, "TwoHandedWeapon" => L.TwoHanded,
        "RangedWeapon" => L.Ranged, "ArkaneWeapon" => L.Arcane, "Shield" => L.Shields,
        "OffhandWeapon" => L.Offhand, "Orb" => L.Orbs, "Quiver" => L.Quivers,
        "BodyArmor" => L.ChestArmor, "HeadGear" => L.Headgear, "Pants" => L.Leggings,
        "Gloves" => L.Gloves, "Ring" => L.Rings, "Amulet" => L.Amulets, "Tool" => L.Tools,
        "QuestItem" => L.Quests, "Key" => L.Keys, "Money" => L.Currency,
        "GoldCoin" => L.GoldCoin, "SilverCoin" => L.SilverCoin, "BronzeCoin" => L.BronzeCoin,
        "Seeds" => L.Seeds, "Ammo" => L.Ammo, "Arrows" => L.Arrows, "Bolts" => L.Bolts,
        "Healing" => L.Healing, "AttackItem" => L.Attack, "Potion" => L.Potions,
        "ArmorWard" => L.Defense, "Trap" => L.Traps, "Totem" => L.Totems,
        "WeaponOil" => L.WeaponOils, "Bomb" => L.Bombs, "Ration" => L.Rations,
        "SimpleMeal" => L.SimpleMeals, "ElegantPlatter" => L.FineMeals,
        "SucculentFeast" => L.Feasts, "Ingredients" => L.Ingredients, "Resources" => L.Materials,
        "HighQualityResources" => L.RareMaterials, "EnchantmentResources" => L.Enchanting,
        "Component" => L.Components, "Alloy" => L.Alloys, "FoodRecipe" => L.Cooking,
        "ItemBlueprint" => L.Blueprints, "ConsumableItemRecipe" => L.Consumables,
        "Furniture" => L.Furniture, "Refinery" => L.Refining, "CraftingTable" => L.Workbenches,
        "Storage" => L.Storage, "FoodBag" => L.FoodBags, "Rune" => L.Runes,
        "UtilityRune" => L.Utility, "Ember" => L.Embers, "FallenEmber" => L.FallenEmbers,
        "Readable" => L.Notes, "Undefined" => L.Other, "Realm" => L.Realm, _ => key
    };

    internal static string Grade(string key) => key switch
    {
        "White" => L.Common, "Blue" => L.Magical, "Purple" => L.Cursed,
        "Gold" => L.Unique, "—" => L.Unspecified, _ => key
    };

    internal static int Rank(string key) => key switch
    {
        "Gold" => 4, "Purple" => 3, "Blue" => 2, "White" => 1, _ => 0
    };

    internal static bool Matches(ItemRow row, string term, string? nameKey = null) => row.Matches(term, null, null, nameKey) ||
        Group(row).Contains(term, StringComparison.OrdinalIgnoreCase) ||
        Type(row.Type).Contains(term, StringComparison.OrdinalIgnoreCase) ||
        ResourceLabel(row)?.Contains(term, StringComparison.OrdinalIgnoreCase) == true ||
        MatchesFamily(row.Family, nameKey ?? ItemTitle.SearchKey(term)) ||
        Grade(row.Rarity).Contains(term, StringComparison.OrdinalIgnoreCase);

    // Match whole class names even when a named weapon or tool omits the noun.
    private static bool MatchesFamily(string family, string word) => word switch
    {
        "РЫБА" or "FISH" => family == "SeaMeat",
        "МЕЧ" or "МЕЧИ" or "SWORD" or "SWORDS" =>
            family is "StraightSword" or "CurvedSword" or "GreatSword" or "CurvedGreatsword",
        "ТОПОР" or "ТОПОРЫ" or "AXE" or "AXES" => family is "Axe" or "GreatAxe" or "WoodcuttingAxe",
        "ЛУК" or "ЛУКИ" or "BOW" or "BOWS" => family is "Bow" or "GreatBow",
        "МОЛОТ" or "МОЛОТЫ" or "HAMMER" or "HAMMERS" => family is "Hammer" or "GreatHammer",
        "КОПЬЕ" or "КОПЬЯ" or "SPEAR" or "SPEARS" => family == "Spear",
        "ПОСОХ" or "ПОСОХИ" or "STAFF" or "STAVES" => family == "Staff",
        "КИНЖАЛ" or "КИНЖАЛЫ" or "DAGGER" or "DAGGERS" => family is "Knife" or "DoubleDagger",
        "УДОЧКА" or "УДОЧКИ" => family == "FishingRod",
        "КИРКА" or "КИРКИ" => family == "Pickaxe",
        "ЛОПАТА" or "ЛОПАТЫ" => family == "Shovel",
        _ => string.Equals(family, word, StringComparison.OrdinalIgnoreCase)
    };

    internal static string Plain(string? value, int limit = 280)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var text = Regex.Replace(value, @"<br\s*/?>", " ", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"</?[a-zA-Z][^<>]*>", "");
        text = Regex.Replace(System.Net.WebUtility.HtmlDecode(text), @"\s+", " ").Trim();
        if (text.Length <= limit) return text;
        int cut = text.LastIndexOf(' ', limit-1);
        if (cut < limit*2/3) cut = limit-1;
        if (char.IsHighSurrogate(text[cut-1])) cut--;
        return text[..cut] + "…";
    }
}

internal static class HoverLayout
{
    internal static (int X,int Y) Position(float x,float y,int height,bool keepGemVisible=false)
    {
        bool showRight = x+430<=1350;
        int left = showRight ? (int)x+20 : (int)x-430;
        if (keepGemVisible) left = showRight ? 940 : 10;
        return (Math.Clamp(left,10,940),Math.Clamp((int)y-42,12,Math.Max(12,838-height)));
    }
}
