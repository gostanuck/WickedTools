using WickedTools.Core;

namespace WickedTools.UI;

internal enum FilterKind { Group, Type, Rarity, Sort, Scope, Set, Gem }
internal enum BrowserKind { Inventory, Catalog, Editor }
internal sealed record Choice(string? Key, string Title, int Count = -1, ItemRow? Sample = null,
    string? Bonus = null, string? GroupLabel = null);
internal sealed record Branch(Choice Header, Choice[] Children);
internal readonly record struct ItemCell(int Top, int Height, int HeaderColumns);

internal sealed class Browser
{
    internal ItemRow[] All = Array.Empty<ItemRow>(), Rows = Array.Empty<ItemRow>();
    internal Branch[] Tree = Array.Empty<Branch>();
    internal int EquippedCount { get; private set; }
    internal int DamagedCount { get; private set; }
    internal string Query = "";
    internal string? Category, Type, Rarity, Expanded;
    internal string? Set { get; private set; }
    internal Dictionary<long,string> Sets = new();
    internal int Location, Sort, CategoryOffset;
    internal int Page { get; private set; }
    private readonly List<int> _starts = new() { 0 };
    private ItemCell[] _cells = Array.Empty<ItemCell>();
    internal const int HeaderHeight = 24;
    internal int PageCount => _starts.Count;
    internal int PageStart(int page) => _starts[page];
    internal int Start => _starts[Page];
    internal int End => Page+1 < PageCount ? _starts[Page+1] : Rows.Length;
    internal IEnumerable<ItemRow> Visible => Rows.Skip(Start).Take(End-Start);
    internal ItemCell Cell(int index) => _cells[index];
    private int _selectedIndex;
    internal ItemRow? Selected => Rows.ElementAtOrDefault(_selectedIndex);
    internal bool DamagedOnly;
    private bool _grid;
    internal bool Grid
    {
        get => _grid;
        set { if (_grid != value) { _grid = value; LayoutPages(); } }
    }
    private int _size;
    internal int Size
    {
        get => _size;
        set
        {
            if (value is < 1 or > 9) throw new ArgumentOutOfRangeException(nameof(value));
            if (_size != value) { _size = value; LayoutPages(); }
        }
    }
    private readonly BrowserKind _kind;
    internal Browser(BrowserKind kind = BrowserKind.Inventory)
    {
        _kind = kind;
        _size = kind == BrowserKind.Editor ? 8 : 9;
    }
    internal bool Catalog => _kind == BrowserKind.Catalog;
    internal bool SupportsSetFilter => Catalog;
    internal Func<StackKey,bool>? Pending { get; set; }
    private Dictionary<long,long> _owned = new();
    // The catalog has one row per definition, even if the hero wears multiple copies.
    private Dictionary<long,int> _equipped = new();
    internal long Owned(long id) => _owned.GetValueOrDefault(id);
    private HashSet<long> _learned = new();
    internal bool Learned(ItemRow row) => Catalog && row.IsRecipe && _learned.Contains(row.Id);
    internal void UpdateRecipes(RecipeBook? book)
    {
        var latest=book?.Learned ?? new HashSet<long>();
        if (_learned.SetEquals(latest)) return;
        _learned=latest;
        if (Location==2) Filter(Selected);
    }
    internal bool IsEquipped(ItemRow row) => Catalog ? _equipped.ContainsKey(row.Id) : row.Equipped;

    private static int EquipmentRank(ItemRow item) => BrowseLabels.GroupKey(item) switch
    {
        "Weapons" => 0,
        "Armor" => 1,
        _ when item.Type=="Ring" => 2,
        _ => 3
    };

    private int DisplayRank(ItemRow row) => Catalog
        ? _equipped.GetValueOrDefault(row.Id, 4)
        : row.Equipped ? 0 : 1;

    internal void UpdateOwned(ItemRow[] items, Wallet? balance = null)
    {
        var current = new Dictionary<long,long>(items.Length);
        var equipped = new Dictionary<long,int>();
        foreach (var item in items)
        {
            current[item.Id] = current.GetValueOrDefault(item.Id) + (item.Count ?? 0);
            if (item.Equipped) equipped[item.Id] = EquipmentRank(item);
        }
        if (balance is { } wallet)
            foreach (var coin in Wallet.Coins) current[Wallet.Key(coin)] = wallet.Count(coin);
        bool changed = equipped.Count != _equipped.Count ||
            equipped.Any(kv => _equipped.GetValueOrDefault(kv.Key,-1) != kv.Value);
        if (!changed && current.Count == _owned.Count && current.All(kv => Owned(kv.Key) == kv.Value)) return;
        _owned = current;
        _equipped = equipped;
        if (changed || Sort == 6 || Location == 1) Filter(Selected);
    }

    // Only the spawner sidebar has a fixed order. Keep dropdowns and inventory alphabetical.
    private static int CatalogGroupOrder(string? key) => key switch
    {
        "Weapons" => 0, "Armor" => 1, "Jewelry" => 2, "Gear" => 3,
        "Runes" => 4, "Gems" => 5,
        "Ammo" => 6, "Consumables" => 7, "Food" => 8,
        "Tools" => 9, "Resources" => 10, "Recipes" => 11, "Housing" => 12,
        "Items" => 13, "Realm" => 14, "Misc" => 16, _ => 15
    };

    private static readonly string[] CatalogTypes =
    {
        "OneHandedWeapon", "TwoHandedWeapon", "RangedWeapon", "ArkaneWeapon",
        "OffhandWeapon", "Shield", "Orb", "Quiver",
        "HeadGear", "BodyArmor", "Gloves", "Pants", "Ring", "Amulet",
        "Rune", "UtilityRune", "Arrows", "Bolts", "Ammo",
        "Healing", "Potion", "ArmorWard", "WeaponOil", "AttackItem", "Bomb", "Trap", "Totem",
        "Ration", "SimpleMeal", "ElegantPlatter", "SucculentFeast", "FoodBag",
        "Resources", "HighQualityResources", "Component", "Alloy", "EnchantmentResources", "Ingredients", "Seeds",
        "ItemBlueprint", "ConsumableItemRecipe", "FoodRecipe",
        "CraftingTable", "Refinery", "Storage", "Furniture",
        "QuestItem", "Key", "Readable", "Money", "Ember", "FallenEmber"
    };

    private static int CatalogTypeOrder(string? key)
    {
        int index = Array.IndexOf(CatalogTypes, key);
        return index < 0 ? int.MaxValue : index;
    }

    private static Choice[] Types(IEnumerable<ItemRow> rows, bool catalogTree = false) => rows.GroupBy(x => x.Type)
        .Select(g => new Choice(g.Key, BrowseLabels.Type(g.Key), g.Count(), g.First()))
        .OrderBy(c => catalogTree ? CatalogTypeOrder(c.Key) : 0)
        .ThenBy(c => c.Title).ToArray();

    private long? _reloadingId;

    internal void LanguageChanged()
    {
        // Queries and set names are free text in the previous language.
        if (Catalog && Selected != null) _reloadingId = Selected.Id;
        Query = "";
        Set = null;
        Sets = new();
        CategoryOffset = 0;
    }

    internal void Load(ItemRow[] items, Branch[]? sharedTree = null)
    {
        All = items;
        Tree = sharedTree ?? items.GroupBy(BrowseLabels.GroupKey)
            .Select(g => new Branch(new Choice(g.Key,BrowseLabels.GroupTitle(g.Key),g.Count(),g.First()),Types(g,Catalog)))
            .OrderBy(g => Catalog ? CatalogGroupOrder(g.Header.Key) : 0)
            .ThenBy(g => g.Header.Title).ToArray();
        if (!Catalog) EquippedCount = items.Count(row => row.Equipped);
        if (_kind == BrowserKind.Editor)
            DamagedCount = items.Count(row => row.Repair is { } gear && Editing.CanRepair(gear, gear));
        if (items.Length > 0)
        {
            if (!Tree.Any(c => c.Header.Key == Category)) Category = null;
            if (!Tree.Any(c => c.Header.Key == Expanded)) Expanded = null;
            if (Type != null && !items.Any(x => x.Type == Type && (Category == null || BrowseLabels.GroupKey(x) == Category))) Type = null;
            if (Rarity != null && !items.Any(x => Grades(x).Contains(Rarity))) Rarity = null;
        }
        var preferred = Selected;
        if (items.Length > 0 && _reloadingId is { } id)
        {
            preferred = items.FirstOrDefault(row => row.Id == id);
            _reloadingId = null;
        }
        Filter(preferred);
    }

    internal void SelectCategory(string? group, string? type = null, bool toggle = false)
    {
        Expanded = toggle && group == Expanded ? null : group;
        Category = group;
        Type = type;
        if (group!="Armor") Set=null;
        if (group == null) CategoryOffset = 0;
        Filter();
    }

    internal bool EquippedOnly => !Catalog && Location == 1 && !DamagedOnly;

    internal void Reset(ItemRow? preferred = null, bool equippedOnly = false)
    {
        Query = "";
        _reloadingId = null;
        Category = Type = Rarity = Expanded = Set = null;
        CategoryOffset = 0;
        Location = !Catalog && equippedOnly ? 1 : 0;
        DamagedOnly = false;
        Filter(preferred);
    }

    internal bool InScope(ItemRow row, int scope) => scope switch
    {
        0 => true,
        1 => Catalog ? Owned(row.Id) > 0 : row.Equipped,
        2 => Catalog ? row.SpawnRestriction == null && !Learned(row) : !row.Equipped,
        3 => row.Limit > 1,
        4 => row.Stack is { } stack && Pending?.Invoke(stack.Key) == true,
        5 => row.Stack != null,
        _ => false
    };

    internal static IEnumerable<string> Grades(ItemRow row)
    {
        if (row is { Variants:true, Count:null }) { yield return "White"; yield return "Blue"; yield return "Purple"; }
        else yield return row.Rarity;
    }

    private IEnumerable<ItemRow> Matching(FilterKind? except = null)
    {
        // Normalize once per word, retaining original text for labels, paths and slots.
        var terms = Array.ConvertAll(Query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries),
            word => (word, ItemTitle.SearchKey(word)));
        foreach (var x in All)
        {
            if (except != FilterKind.Set && Set!=null && Sets.GetValueOrDefault(x.Id)!=Set) continue;
            if (except != FilterKind.Group && Category != null && BrowseLabels.GroupKey(x) != Category) continue;
            if (except != FilterKind.Type && Type != null && x.Type != Type) continue;
            if (except != FilterKind.Rarity && Rarity != null && !Grades(x).Contains(Rarity)) continue;
            if (except != FilterKind.Scope && !InScope(x,Location)) continue;
            if (DamagedOnly && (x.Repair is not { } gear || !Editing.CanRepair(gear,gear))) continue;
            bool matches = true;
            foreach (var (word, nameKey) in terms)
                if (!BrowseLabels.Matches(x,word,nameKey) && (!SupportsSetFilter ||
                    Sets.GetValueOrDefault(x.Id)?.Contains(word,StringComparison.OrdinalIgnoreCase)!=true))
                { matches = false; break; }
            if (matches) yield return x;
        }
    }

    internal string[] Scopes => Catalog
        ? new[] { L.AllItems,L.Owned,L.Spawnable,L.Stacks }
        : new[] { L.AllSlots,L.Equipped,L.InBag,L.Stacks,L.Pending,L.Editable };

    internal string[] Sorts => new[] { $"{L.ByName} ↑",$"{L.ByName} ↓",L.ByType, Catalog ? L.ByLimit : L.ByQuantity,
        L.ByRarity,L.ById, Catalog ? L.ByOwnership : L.ByLevel };

    internal Choice[] Choices(FilterKind kind)
    {
        if (kind == FilterKind.Sort) return Sorts.Select((x,i)=>new Choice(i.ToString(),x)).ToArray();
        if (kind == FilterKind.Group)
            return Tree.Select(g=>g.Header).Prepend(new Choice(null,L.AllCategories,All.Length)).ToArray();
        if (kind==FilterKind.Set)
        {
            if (!SupportsSetFilter) return Array.Empty<Choice>();
            return All.Where(x=>Sets.ContainsKey(x.Id)).GroupBy(x=>Sets[x.Id])
                .Select(g=>new Choice(g.Key,g.Key,g.Count(),g.First())).OrderBy(c=>c.Title)
                .Prepend(new Choice(null,L.AllSets)).ToArray();
        }
        var hits = Matching(kind).ToArray();
        if (kind == FilterKind.Scope)
            return Scopes.Select((x,i) => new Choice(i.ToString(),x,hits.Count(r=>InScope(r,i)),hits.FirstOrDefault(r=>InScope(r,i)))).ToArray();
        if (kind == FilterKind.Rarity)
            return hits.SelectMany(row=>Grades(row).Select(grade=>(row,grade))).GroupBy(x=>x.grade)
                .OrderBy(g=>BrowseLabels.Rank(g.Key))
                .Select(g=>new Choice(g.Key,BrowseLabels.Grade(g.Key),g.Count(),g.OrderBy(x=>x.row.Variants).First().row))
                .Prepend(new Choice(null,L.AnyRarity,hits.Length)).ToArray();
        return Types(hits).Prepend(new Choice(null,L.AllTypes,hits.Length)).ToArray();
    }

    internal void Pick(FilterKind kind, string? key)
    {
        switch (kind)
        {
            case FilterKind.Group: SelectCategory(key); return;
            case FilterKind.Set:
                if (!SupportsSetFilter) return;
                if (key!=null)
                {
                    Query="";
                    Location=0;
                    Type=Rarity=null;
                    DamagedOnly=false;
                    Category=Expanded="Armor";
                }
                Set=key;
                break;
            case FilterKind.Type: Type = key; break;
            case FilterKind.Rarity: Rarity = key; break;
            case FilterKind.Scope: Location = int.Parse(key!); break;
            case FilterKind.Sort: Sort = int.Parse(key!); Filter(Selected); return;
        }
        Filter();
    }

    internal void Filter(ItemRow? preferred = null)
    {
        var matches = Matching().OrderBy(DisplayRank);
        var ordered = (Sort switch
        {
            1 => matches.ThenByDescending(x=>x.Name,StringComparer.CurrentCultureIgnoreCase),
            2 => matches.ThenBy(BrowseLabels.Group).ThenBy(x=>BrowseLabels.Type(BrowseLabels.SortType(x)))
                .ThenBy(BrowseLabels.Detail).ThenBy(x=>x.Name),
            3 => matches.ThenByDescending(x=>x.Count ?? x.Limit).ThenBy(x=>x.Name),
            4 => matches.ThenByDescending(x=>BrowseLabels.Rank(x.Rarity)).ThenBy(x=>x.Name),
            5 => matches.ThenBy(x=>x.Id),
            6 => matches.ThenByDescending(x=>Catalog ? Owned(x.Id) : x.Level ?? 0).ThenBy(x=>x.Name),
            _ => matches.ThenBy(x=>x.Name,StringComparer.CurrentCultureIgnoreCase)
        }).ThenBy(x=>x.Id).ThenBy(x=>x.Instance?.Index);

        // GroupBy preserves first appearance. The best match in each category determines
        // its position, so sorting by quantity, rarity, etc. still puts the leader first.
        // Do this before paging, including during a search, and keep equipped items separate.
        Rows = ordered.GroupBy(x => (DisplayRank(x), BrowseLabels.GroupKey(x)))
            .SelectMany(category => category.GroupBy(BrowseLabels.SortType))
            .SelectMany(type => type.GroupBy(x => x.Family))
            .SelectMany(family => family).ToArray();
        var index = preferred == null ? 0 : Array.FindIndex(Rows, x =>
            x.Id == preferred.Id && x.Instance == preferred.Instance &&
            (x.Instance != null || x.Slot == preferred.Slot));
        _selectedIndex = Math.Max(0,index);
        LayoutPages();
    }

    private bool SameSection(int a, int b) =>
        IsEquipped(Rows[a]) == IsEquipped(Rows[b]) &&
        BrowseLabels.GroupKey(Rows[a]) == BrowseLabels.GroupKey(Rows[b]) &&
        BrowseLabels.Detail(Rows[a]) == BrowseLabels.Detail(Rows[b]);

    // Headings take space but never become rows, controller targets or selectable stacks.
    private void LayoutPages()
    {
        _starts.Clear();
        if (_cells.Length != Rows.Length) _cells = new ItemCell[Rows.Length];
        for (int start = 0; start < Rows.Length;)
        {
            _starts.Add(start);
            int end = Math.Min(start + Size, Rows.Length);
            if (Grid) LayoutGrid(start,end);
            else
            {
                const int step = 49;
                int top = 0, available = Size*step + HeaderHeight;
                for (int i=start; i<end; i++)
                {
                    bool header = i==start || !SameSection(i-1,i);
                    if (header) top += HeaderHeight;
                    if (top+step > available) { end=i; break; }
                    _cells[i] = new ItemCell(top,47,header ? 1 : 0);
                    top += step;
                }
            }
            start=end;
        }
        if (_starts.Count==0) _starts.Add(0);
        Select(_selectedIndex);
    }

    private void LayoutGrid(int start,int end)
    {
        // A mixed row shares one heading band. Each title spans just its own cards.
        Span<bool> headers=stackalloc bool[3];
        int bands=0;
        for (int first=start; first<end; first+=3)
        {
            int limit=Math.Min(first+3,end);
            bool band=first==start;
            for (int i=first; !band && i<limit; i++) band=!SameSection(i-1,i);
            headers[(first-start)/3]=band;
            if (band) bands++;
        }
        const int gap=7;
        int height=(458-2*gap-bands*HeaderHeight)/3;
        int top=0;
        for (int first=start; first<end; first+=3)
        {
            int limit=Math.Min(first+3,end);
            bool band=headers[(first-start)/3];
            if (band) top+=HeaderHeight;
            for (int i=first; i<limit;)
            {
                int next=i+1;
                while (band && next<limit && SameSection(i,next)) next++;
                _cells[i]=new ItemCell(top,height,band ? next-i : 0);
                for (int j=i+1; j<next; j++) _cells[j]=new ItemCell(top,height,0);
                i=next;
            }
            top+=height+gap;
        }
    }

    internal int NextIndex(int move) =>
        Math.Clamp(_selectedIndex+move,0,Math.Max(0,Rows.Length-1));

    internal void Select(int index)
    {
        index = Math.Clamp(index,0,Math.Max(0,Rows.Length-1));
        _selectedIndex = index;
        int page = _starts.BinarySearch(index);
        Page = page >= 0 ? page : ~page - 1;
    }
}
