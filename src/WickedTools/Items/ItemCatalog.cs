using Il2Cpp;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;
using GameCore = Il2CppMoon.Forsaken.Core;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace WickedTools.Items;

internal sealed class ItemCatalog
{
    internal readonly ItemNames Names = new();
    internal readonly ProjectCatalog Buildings = new();
    private readonly Dictionary<long, ItemRow> _rows = new();
    private readonly HashSet<long> _requiredRecipes = new();
    private long[]? _references;
    private int _referenceIndex;
    internal readonly HashSet<long> Enchantments=new();
    private int _index;
    private int _skipped;
    private IntPtr _context;
    private nint _session;
    private int _total;

    internal Snapshot? Result { get; private set; }
    internal string Progress => _total == 0 ? L.WaitingItems : $"{L.LookingForItems}   {_index:N0} / {_total:N0}";

    internal void Reset()
    {
        _context = IntPtr.Zero;
        _session = 0;
        _index = _skipped = _total = 0;
        _rows.Clear();
        Buildings.Reset();
        Names.ResetQueue();
        _requiredRecipes.Clear();
        _references = null;
        _referenceIndex = 0;
        Enchantments.Clear();
        Result = null;
    }

    internal void Advance()
    {
        var view = GameView.Ready();
        if (view == null) return;
        var resolver = GameCore.AssetCtx;
        if (resolver == null) return;
        var context = resolver.TryCast<RuntimeAssetResolutionContext>()
            ?? throw new InvalidOperationException("RuntimeAssetResolutionContext unavailable");
        var assets = context.m_allAssets;
        if (assets == null || assets.Count == 0) return;

        var frame = GameView.Verified(view);
        var session = frame?.Game.Session?.Pointer ?? IntPtr.Zero;
        if (_context != context.Pointer || _total != assets.Count || _session != session)
        {
            Reset();
            _context = context.Pointer;
            _session = session;
            _total = assets.Count;
        }
        if (Result != null) return;

        // Never keep an IL2CPP collection, item, or frame between updates.
        // Allow at least one asset per update, then yield after roughly one millisecond.
        long deadline = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 1000;
        var currency=frame!=null ? IchorId(frame) : default;
        int start = _index;
        var end = Math.Min(_index + 2048, _total);
        for (; _index < end; _index++)
        {
            if (_index > start && Stopwatch.GetTimestamp() >= deadline) return;
            try
            {
                var asset=assets[_index];
                var item = asset?.TryCast<HeroItemData>();
                if (item==null && asset?.TryCast<BuilderVendorProjectsData>() is { } vendor)
                    Buildings.Add(context,vendor);
                if (item==null && asset?.TryCast<EnchantmentData>() is { } enchant && enchant.Guid.IsValid)
                    Enchantments.Add(enchant.Guid.Value);
                if (item == null || !item.Guid.IsValid) continue;
                Add(context, item, frame, currency);
                var recipe=item.RequiredLearnedRecipe.Id;
                if (recipe.IsValid) _requiredRecipes.Add(recipe.Value);
            }
            catch (Exception error)
            {
                if (_skipped++ == 0) MelonLogger.Warning($"module=catalog index={_index} error={error}");
            }
        }
        if (_index < _total) return;

        // Some items are only reached through the economy or a craftable's recipe reference.
        if (frame!=null)
        {
            void Include(AssetGuid id,bool recipe)
            {
                if (!id.IsValid || _rows.ContainsKey(id.Value)) return;
                try
                {
                    if (frame.FindAsset<HeroItemData>(id) is not { } item || item.Guid.Value!=id.Value ||
                        recipe && item.TryCast<RecipeItemData>()==null) return;
                    Add(context, item, frame, currency);
                }
                catch (Exception e) { MelonLogger.Warning($"module=catalog referenced={id.Value} error={e}"); }
            }
            if (_references == null)
            {
                _references = _requiredRecipes.ToArray();
                Include(currency,false);
                foreach (long id in Buildings.Projects.SelectMany(p=>p.Costs).Select(c=>c.Id).Distinct())
                    Include(new AssetGuid { Value=id },false);
            }
            while (_referenceIndex < _references.Length)
            {
                Include(new AssetGuid { Value = _references[_referenceIndex++] }, true);
                if (Stopwatch.GetTimestamp() >= deadline) return;
            }
        }

        // ItemNames.Apply sorts the catalog once the localized names are available.
        var items = _rows.Values.ToArray();
        Result = new Snapshot(items, L.Definitions, _skipped);
        MelonLogger.Msg($"module=catalog assets={_total} items={items.Length} skipped={_skipped} projects={Buildings.Projects.Count()}");
    }

    internal static AssetGuid IchorId(Frame frame) => frame.SimulationConfig?.Economy?.PlagueIchorItemData.Id ?? default;

    private void Add(RuntimeAssetResolutionContext context, HeroItemData item, Frame? frame, AssetGuid currency)
    {
        if (_rows.ContainsKey(item.Guid.Value)) return;
        var row = Describe(context, item, frame, currency, Names);
        _rows.Add(row.Id, row);
    }

    // Read the native classification once, before names and translations arrive.
    // Some ingredients are also edible, and some refined materials are components.
    internal static string Family(ItemType type)
    {
        if (type.IngredientType == IngredientType.ForagedVegetation)
            return type.UsableType == UsableType.RawMeal ? "Fruit" : "Herb";
        if (type.IngredientType != 0) return type.IngredientType.ToString();
        if (type.RefinedResourceType != 0) return type.RefinedResourceType.ToString();
        if (type.ResourceType != 0) return type.ResourceType.ToString();
        if (type.WeaponType != 0) return type.WeaponType.ToString();
        if (type.ShieldType != 0) return type.ShieldType.ToString();
        if (type.QuiverType != 0) return type.QuiverType.ToString();
        if (type.MaterialType != 0) return type.MaterialType.ToString();
        if (type.ToolType != 0) return type.ToolType.ToString();
        if (type.HouseItemType != 0) return type.HouseItemType.ToString();
        if (type.CustomItemType != 0) return type.CustomItemType.ToString();
        return "";
    }

    internal static ItemRow Describe(RuntimeAssetResolutionContext context, HeroItemData item, Frame? frame,
        AssetGuid currency=default, ItemNames? names=null)
    {
        var id = item.Guid;
        var path = item.Path ?? "";
        var wrapper = context.m_loadedWrappers.TryGetValue(id, out var asset) && asset != null
            ? asset.TryCast<HeroItemDataAsset>() : null;
        // Inventory refreshes reuse the catalog index through ItemNames.Apply.
        var name = names != null ? names.Discover(id.Value, wrapper) : wrapper?.GetName();
        if (string.IsNullOrWhiteSpace(name))
            name = context.FindName(id);
        if (string.IsNullOrWhiteSpace(name))
            name = System.IO.Path.GetFileNameWithoutExtension(path);
        if (string.IsNullOrWhiteSpace(name))
            name = id.Value.ToString();

        var unique = item.UniqueItemConfig;
        var rarity = unique != null && unique.IsUnique ? unique.UniqueRarity.ToString() : "—";
        var category = frame != null
            ? ItemsAPI.ItemToInventoryCategory(frame, item).ToString()
            : item.GetIl2CppType().Name.Replace("ItemData", "");
        var type = item.FilterType == SecondaryItemType.Undefined ? category : item.FilterType.ToString();
        int? limit = item.CanBeStacked ? item.MaxItemsInStack : 1;
        if (limit <= 0) limit = null;
        bool ichor=currency.IsValid && currency.Value==id.Value;
        bool recipe=item.TryCast<RecipeItemData>()!=null;
        var gem = item.TryCast<EnchantGemItemData>();
        if (ichor && limit==null) limit=1;
        var reason = SpawnRules.Restriction(category, item.IsRealmInventoryItem,
            item.CanBeDropped || item.CanBeDestroyed, type, item.CanBeStacked && unique?.IsUnique != true, ichor);
        return new ItemRow(id.Value, name.Trim(), path, category, type, rarity, limit, SpawnRestriction: reason,
            IsIchor: ichor, IsRecipe: recipe, IsUnique: unique?.IsUnique==true,
            IsGem: gem != null, RealmItem: item.IsRealmInventoryItem,
            Variants: frame != null && reason == null && category == "Gear" &&
                SpawnRules.SupportsVariants(category, type, unique?.IsUnique == true, item.CanBeStacked,
                    item.EquipType is EquippableItemType.Weapon or EquippableItemType.Gear))
        { Family = gem != null ? gem.FamilyType.ToString() : Family(item.ItemType) };
    }
}
