using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;
using WickedTools.Items;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace WickedTools.GameIntegration;

internal sealed class SessionData
{
    private readonly ItemCatalog _catalog = new();
    private long _next;
    private bool _loaded;
    private readonly Stopwatch _catalogTime = new();
    private double _scanMs, _namesMs;
    private int _catalogFrames;
    internal bool CatalogReady => _loaded;
    internal void PauseCatalog() => _catalogTime.Stop();

    private void ResetCatalog()
    {
        _catalog.Reset();
        _loaded = false;
        Catalog = Array.Empty<ItemRow>();
        Projects = Array.Empty<BuildingProject>();
        ProjectStatus=null;
        _projectStorage=null;
        _storageRead=false;
        _catalogTime.Restart();
        _catalogFrames = 0;
        _scanMs = _namesMs = 0;
    }

    internal void CatalogIndexed()
    {
        if (!_loaded || !_catalogTime.IsRunning) return;
        _catalogTime.Stop();
        double total = _catalogTime.Elapsed.TotalMilliseconds;
        MelonLogger.Msg(FormattableString.Invariant(
            $"module=catalog event=ready items={Catalog.Length} frames={_catalogFrames} scanMs={_scanMs:F2} namesTailMs={_namesMs-_scanMs:F2} indexMs={total-_namesMs:F2} totalMs={total:F2}"));
    }
    internal readonly ItemIcons Icons = new();
    internal Snapshot Inventory { get; private set; } = new(Array.Empty<ItemRow>(), L.Loading);
    internal ItemRow[] Catalog { get; private set; } = Array.Empty<ItemRow>();
    internal BuildingProject[] Projects { get; private set; } = Array.Empty<BuildingProject>();
    internal bool ProjectsIncomplete => _catalog.Buildings.Incomplete;
    internal ProjectProgress[]? ProjectStatus { get; private set; }
    internal CrucibleBalance? SeneschalBalance { get; private set; }
    private Dictionary<long,int>? _projectStorage;
    private bool _storageRead;
    internal IReadOnlyDictionary<long,int>? ProjectStorage
    {
        get
        {
            if (!_storageRead && ProjectStatus is { } progress)
            {
                _projectStorage=ProjectReader.CurrentStorage(Target,progress);
                _storageRead=true;
            }
            return _projectStorage;
        }
    }
    private long[] _recipes=Array.Empty<long>();
    internal RecipeBook? Recipes { get; private set; }
    internal LocalTarget? Target { get; private set; }
    internal IEnumerable<long> EffectIds => _catalog.Enchantments;
    internal int Remaining => _catalog.Names.Remaining;
    internal string Status => _catalog.Result == null ? _catalog.Progress : Remaining > 0
        ? $"{L.LoadingNames}  ·  {L.RemainingCount} {Remaining}" : Inventory.Source;
    internal bool StatusWarning => _loaded && Remaining == 0 && Inventory.SourceWarning;
    internal bool ChangedOwner { get; private set; }
    internal bool ChangedCatalog { get; private set; }
    internal bool ChangedInventory { get; private set; }

    internal bool InspectDiscard;
    internal void Refresh() => _next = 0;

    internal void LanguageChanged()
    {
        _catalog.Names.Clear();
        ResetCatalog();
        _recipes=Array.Empty<long>();
        Recipes=null;
        Inventory = new(Array.Empty<ItemRow>(), L.Loading);
        Refresh();
    }

    internal void Tick()
    {
        if (!_loaded) _catalogTime.Start();
        UpdateItems();
        if (ChangedCatalog || ChangedInventory)
        {
            // The header needs completion in every tab. Query chests only for the materials view.
            _storageRead=false;
            _projectStorage=null;
            ProjectStatus=ProjectsIncomplete ? null : ProjectReader.Current(Target,Projects);
            SeneschalBalance=ProjectStatus!=null && Target is { } owner &&
                ProjectStatus.Any(p=>p.Project.Builder==Builder.Seneschal && p.NeedsUpgrade) ? CrucibleService.Current(owner) : null;
        }
        if (ChangedCatalog)
            _recipes=Catalog.Where(x=>x.IsRecipe).Select(x=>x.Id).ToArray();
        if (ChangedCatalog || ChangedInventory)
            Recipes=Target==null && Inventory.SavedRecipes is { } saved
                ? RecipeBook.Read(_recipes,saved.Contains)
                : HeroUnlocks.ReadRecipes(Target,_recipes);
    }

    private void UpdateItems()
    {
        ChangedOwner = ChangedInventory = ChangedCatalog = false;
        long now = Environment.TickCount64;
        if (now >= _next)
        {
            var target = InventoryReader.CurrentTarget();
            if (target != Target)
            {
                ChangedOwner = true;
                Target = target;
                if (!Gameplay.Enabled(target)) Gameplay.Clear();
                ResetCatalog();
                Icons.Clear();
                ChangedCatalog = true;
            }
            bool world = GameView.Ready() is { } view && GameView.Verified(view) != null;
            if (world || _next == 0 || Inventory.Hero != null || Inventory.Items.Length == 0)
            {
                Inventory = _catalog.Names.Apply(InventoryReader.Read(InspectDiscard));
                if (_next == 0 || ChangedOwner)
                    MelonLogger.Msg($"module=inventory rows={Inventory.Items.Length} stackUnits={Inventory.Items.Where(i => i.Stack != null).Sum(i => (long)i.Stack!.Count)} skipped={Inventory.Skipped} hero={Inventory.Hero != null} source={Inventory.Source}");
                ChangedInventory = true;
            }
            _next = now + (world ? 1000 : 2500);
        }

        if (_loaded) return;
        // Both bounded passes run on the Unity thread. Publish only the complete
        // catalog so filters, recipe checks and selection never see partial data.
        _catalogFrames++;
        if (_catalog.Result == null)
        {
            _catalog.Advance();
            if (_catalog.Result != null) _scanMs = _catalogTime.Elapsed.TotalMilliseconds;
        }
        _catalog.Names.Advance(_catalog.Result != null);
        if (_catalog.Result is not { } result || Remaining != 0) return;
        _namesMs = _catalogTime.Elapsed.TotalMilliseconds;
        Catalog = _catalog.Names.Apply(result).Items;
        Projects = _catalog.Buildings.Localized();
        Inventory = _catalog.Names.Apply(Inventory);
        _loaded = true;
        ChangedCatalog = ChangedInventory = true;
    }
}
