using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;
namespace WickedTools.GameIntegration
{
    static class Configuration
    {
        public static Preferences Saved=new(Scale:100);
        public static Preferences Read()=>Saved;
        public static bool Save(Preferences p){ Saved=p; return true; }
    }
    static class GameLanguage { public static bool TrySync()=>false; }
    static class HeroUnlocks
    {
        public static bool CanUpgrade=>true;
        public static bool CanLearn=>true;
    }
    static class HeroReader
    {
        public static bool ChangesAvailable=>true;
        public static string Display(long n)=>(n/65536d).ToString("0.##");
        // Illustrative fixture for the standalone renderer only.
        public static HeroPreview Preview(Snapshot snapshot,int[] delta)
        {
            var current=new HeroValues(120,90,80,new(41,68,LoadClass.Heavy));
            var next=new HeroValues(120+5*delta[0],90+3*delta[1],80+10*delta[7],
                new(41,68+2*delta[6],delta[6]>0 ? LoadClass.Medium : LoadClass.Heavy));
            return new(current,next,new GearScaling[] {
                new(snapshot.Items[0].Name,12,L.Damage,36,36+2*delta[2]+delta[3]),
                new("Щит дозорного",16,L.Block,24,24+delta[4]) });
        }
    }
    static class HeroRunes
    {
        public static RuneCost[] Costs(LocalTarget owner,long id)=>id switch
        {
            1018 => new RuneCost[]{new(50L<<16,0,0)},
            1019 => new RuneCost[]{new(0,12L<<16,3L<<16)},
            _ => Array.Empty<RuneCost>()
        };
        public static readonly RuneSlot[] Slots={
            new(0,true,false,false),new(1014,true,false,true),new(0,false,false,false),new(0,false,false,false)
        };
        public static readonly RuneSlot[] WeaponSlots={new(0,true,false,false,true),new(3001,true,false,true,true),
            new(0,false,false,false,true),new(3002,true,true,false,true)};
        public static (RuneSlot[],int,ItemRow[]) Browse(LocalTarget t,int i, ItemRow[] rows,ItemRevision? weapon=null)
        {
            i=Math.Max(0,i);
            var slots=weapon==null ? Slots : WeaponSlots;
            return (slots.ToArray(),i,rows.Where(x=>slots[i].Editable && x.Type==(weapon==null ? "UtilityRune" : "Rune") &&
                !slots.Any(slot=>slot.Id==x.Id)).ToArray());
        }
    }
    static class Gameplay
    {
        static bool active;
        public static bool Apply(LocalTarget? t,Rules r)=>active=t!=null;
        public static bool Enabled(LocalTarget? t)=>active;
        public static bool Available(Effect e)=>true;
        public static void Clear()=>active=false;
        public static Sample Sample(LocalTarget? t,Effect e)=>default;
        public static RuleEvents Events(LocalTarget? t)=>default;
    }
    class MockIcons { public object? Get(long id)=>null; public void Clear(){} }
    class SessionData
    {
        public LocalTarget? Target=new LocalTarget(1,1,new(1,1));
        public bool ChangedOwner=>false;
        public bool ChangedInventory,ChangedCatalog,InspectDiscard;
        public int Remaining;
        public void PauseCatalog(){}
        public void CatalogIndexed(){}
        public bool StatusWarning=>Remaining==0 && Inventory.SourceWarning;
        public string Status=>Remaining>0?L.LoadingCatalog:StatusWarning?Inventory.Source:L.NoMatches;
        public MockIcons Icons=new();
        public IEnumerable<long> EffectIds=>Enumerable.Range(21,24).Select(i=>(long)i);
        public ItemRow[] Catalog;
        public bool CatalogReady=>true;
        public bool ProjectsIncomplete=>false;
        public BuildingProject[] Projects={
            new(Builder.Danos,1,11,"Кузница",new MaterialCost[]{new(1002,7),new(1004,5)}),
            new(Builder.Danos,1,12,"Мастерская",new MaterialCost[]{new(1002,4)}),
            new(Builder.Danos,1,15,"Мост",new MaterialCost[]{new(1002,50)}),
            new(Builder.Danos,1,16,"Башня",new MaterialCost[]{new(1004,40)}),
            new(Builder.Danos,2,13,"Кузница",new MaterialCost[]{new(1006,9)}),
            new(Builder.Seneschal,1,14,"Испытания",new MaterialCost[]{new(CrucibleBalance.GloamseedId,20)})
        };
        public CrucibleBalance? SeneschalBalance=new CrucibleBalance(20,99);
        public bool CompletedRealm;
        public readonly HashSet<long> CompletedStages=new();
        public IReadOnlyDictionary<long,int>? ProjectStorage=new Dictionary<long,int>{{1002,2},{1004,0},{1006,0}};
        public ProjectProgress[]? ProjectStatus=>Target==null ? null : Projects.Select(p=>
            CompletedRealm || CompletedStages.Contains(p.Activity) ? ProjectProgress.Read(p,BuildingState.Complete) : p.Activity switch
        {
            11=>ProjectProgress.Read(p,BuildingState.Open,new Dictionary<long,int>{{1002,5},{1004,1}}),
            15=>ProjectProgress.Read(p,BuildingState.Complete),
            16=>ProjectProgress.Read(p,BuildingState.Building),
            _=>ProjectProgress.Read(p,BuildingState.Open)
        }).ToArray();
        public RecipeBook? Recipes=new(new(){2001},new long[]{2002});
        public Snapshot Inventory;
        bool pending=true;
        public void Tick(){ChangedInventory=ChangedCatalog=pending; pending=false;}
        public void Refresh()=>pending=true;
        public void LanguageChanged()=>Refresh();

        public SessionData()
        {
            string[] names={"Алебарда дозорного","Аметист","Берёзовая ветвь","Волчья шкура","Горная руда","Древний ключ","Еловая смола","Железный шлем","Зелье здоровья","Кожаные перчатки","Льняная ткань","Медное кольцо","Обед охотника","Перо ворона","Рунный камень","Стрелы","Тёплый плащ","Факел"};
            string[] types={"TwoHandedWeapon","Component","Resources","Ingredients","HighQualityResources","Key","Resources","HeadGear","Potion","Gloves","Component","Ring","Ration","Ingredients","UtilityRune","Arrows","BodyArmor","Tool"};
            ItemRow Make(int n)
            {
                var key=new StackKey(1,1,new(1,1),new(n+10,1));
                long id=1000+n;
                bool gear=n is 0 or 7 or 9 or 11 or 16;
                string category=gear?"Gear":n==5?"Misc":"Items";
                string rarity=gear?"Blue":"White";
                int count=gear?1:3, limit=gear?1:99;
                var type=n<types.Length?types[n]:"UtilityRune";
                var sheet=new ItemSheet(new(key,id,n==0,4,15,1,1,1,"",n==0),
                    new[]{new Affix(20,48,true,Quality:48,Kind:"Blue",Ceiling:100)},new long[]{0,0},false,36,8,3,CanAdd:true,HasTraitSlot:true);
                return new(id,n<names.Length?names[n]:"Руна странника "+n,"Preview/"+type,category,type,rarity,limit,count,4,
                    $"#{key.Item.Index}", gear||n==5?null:new(key,id,category,type,rarity,4,count,limit),
                    Equipped:n==0,Instance:key.Item,Repair:gear?new(key,id,4,rarity,42,80,n==0):null,
                    Sheet:gear?sheet:null,IsGem:n==1,Variants:gear,
                    Discard:gear||n==5?null:new(key,id,count,4,rarity,category,type,1,1));
            }
            Catalog=Enumerable.Range(0,32).Select(Make).Concat(new ItemRow[]{
                new(2000,L.Ichor,"Ichor","Misc","QuestItem","—",99,IsIchor:true),
                new(2001,"Чертёж щита","ShieldPlan","Items","ItemBlueprint","—",1,IsRecipe:true),
                new(2002,"Рецепт супа","SoupRecipe","Items","FoodRecipe","—",1,IsRecipe:true),
                new(3001,"Удар с разворота","Spin","Items","Rune","White",1),
                new(3002,"Выпад","Lunge","Items","Rune","White",1),
                new(3003,"Ледяной удар","Ice","Items","Rune","White",1),
                new(CrucibleBalance.GloamseedId,"Сумеречное семя","Gloamseed","Misc","Ember","White",99)
            }).ToArray();
            var hero=new HeroStats(6,125L<<16,4,new[]{14,12,12,11,11,11,10,10},
                new[]{"Здоровье   90 / 120","Выносливость   60 / 90","Концентрация   50 / 80"},20,500L<<16,
                new(10,99,3,Enumerable.Range(0,20).Select(i=>500L*i<<16).ToArray(),
                new[]{new Pool(L.Health,90L<<16,120L<<16),new Pool(L.Stamina,60L<<16,90L<<16),new Pool(L.Focus,50L<<16,80L<<16)},true,
                new[]{"Урон   36","Вес   8"},0));
            Inventory=new(Catalog.Take(18).ToArray(),"Preview",Hero:hero,Upgrades:new UpgradeState[]{
                new(HeroUpgrade.Gear,25,35,true,20,5,16),new(HeroUpgrade.Items,20,35,true,20,5,12),
                new(HeroUpgrade.Resources,35,35,true,20,5,31),new(HeroUpgrade.Food,20,35,true,20,5,8),
                new(HeroUpgrade.MainHand,1,3,true,1,1),new(HeroUpgrade.OffHand,2,3,true,1,1),
                new(HeroUpgrade.Rings,3,3,true,1,1,Blocked:true),new(HeroUpgrade.Tools,4,6,true,4,1),
                new(HeroUpgrade.Hunger,5L<<16,null,false,0,1L<<16),new(HeroUpgrade.Utility,2,4,true,2,1)
            }) { Balance = new Wallet(12999) };
        }
    }
}
namespace WickedTools.Inventory
{
    static class DiscardService { public static bool Available=>true; }
    static class StackEditor { public static bool Disabled=>false; }
    static class WalletService { public static bool Disabled=>false; }
    static class StackQueue
    {
        public static bool Installed=>true;
        public static bool Fail;
        static long until;
        public static bool Busy=>until!=0;
        static void Queue()=>until=Environment.TickCount64+350;
        public static string? Poll(out int confirmed,out bool success)
        {
            confirmed=0;
            success=false;
            if (!Busy||Environment.TickCount64<until) return null;
            until=0;
            success=!Fail;
            return Fail?"Preview · ошибка операции":"Preview · запрос принят";
        }
        public static void Submit(StackAction a,StackState s,string text,StackState? donor)=>Queue();
        public static void Credit(LocalTarget target,Coin coin,int count)=>Queue();
        public static void SupplyProjects(LocalTarget target,BuildingProject[] projects,MaterialCost[] requested)=>Queue();
        public static void SubmitBatch(LocalTarget t,Quantity[] e)=>Queue();
        public static void ChangeHero(HeroEdit e)=>Queue();
        public static (HeroUpgrade Kind,bool Remove) LastUpgrade;
        public static void Upgrade(LocalTarget t,UpgradeState upgrade,bool remove)
        {
            LastUpgrade=(upgrade.Kind,remove);
            Queue();
        }
        public static void LearnAll(LocalTarget t,RecipeBook book)=>Queue();
        public static readonly List<long> ReturnedRunes=new();
        public static void InstallRune(RuneEdit e)=>ApplyRune(e,HeroRunes.Slots);
        private static void ApplyRune(RuneEdit e,RuneSlot[] slots)
        {
            bool Extract(RuneEdit removal)
            {
                if (!removal.Matches(e.Owner,slots)) return false;
                ReturnedRunes.Add(slots[removal.Index].Id);
                slots[removal.Index]=new(0,true,false,false,slots[removal.Index].Weapon);
                return true;
            }
            if (!Fail && e.Matches(e.Owner,slots))
            {
                if (e.Operation==RuneOperation.Install)
                    e.TryInstall(e.Owner,()=>slots,Extract,()=>slots[e.Index].Id==0,
                        ()=>{ slots[e.Index]=slots[e.Index] with {Id=e.Id,Extractable=e.Id!=3002}; return true; },
                        ()=>slots[e.Index]=slots[e.Index] with {Id=0,Extractable=false});
                else if (e.Operation==RuneOperation.Extract) Extract(e);
                else if (e.Operation==RuneOperation.Transfer)
                    (slots[e.Index],slots[e.Destination])=(slots[e.Destination],slots[e.Index]);
                else slots[e.Index]=new(e.Id,true,false,e.Id!=0,slots[e.Index].Weapon);
            }
            Queue();
        }
        public static void Allocate(LocalTarget t,HeroStats h,int[] d)=>Queue();
        public static void Repair(LocalTarget t,Gear g)=>Queue();
        public static void ModifyItem(ItemEdit e)
        {
            if (e is { Kind:ItemChange.WeaponRune, Rune:{ } rune }) ApplyRune(rune,HeroRunes.WeaponSlots);
            else Queue();
        }
        public static void Remove(LocalTarget t,DiscardEntry[] e)=>Queue();
        public static (long Id,string Count,int Grade,StoryGrant? Approval) LastSpawn;
        public static void Spawn(LocalTarget t,long id,string count,int grade=0,StoryGrant? approval=null)
        {
            LastSpawn=(id,count,grade,approval);
            Queue();
        }
    }
}
namespace WickedTools.Items
{
    static class ItemSpawner { public static bool Disabled=>false; }
    class ItemDescriptions
    {
        public void Clear(){}
        public ItemText Get(long id)=>new("Предмет из тестового каталога.","",50,2,"","",Array.Empty<string>(),
            id switch
            {
                1011 => new ItemEffect[]{new(30,"Здоровье +5–10%"),new(31,"Выносливость −5%",false)},
                9001 => new ItemEffect[]{new(32,"Урон +10–15%"),new(33,"Скорость −3%",false)},
                9002 => new ItemEffect[]{new(34,"Броня +12%")},
                _ => Array.Empty<ItemEffect>()
            });
        public (string Stats,ItemEffect[] Effects,string Requirements) Instance(ItemRow r,ItemRow[] rows)=>
            ("",r.Instance==null ? Array.Empty<ItemEffect>() : r.Id switch
            {
                1011 => new ItemEffect[]{new(30,"Здоровье +8%",Quality:60),new(31,"Выносливость −5%",false)},
                9001 => new ItemEffect[]{new(32,"Урон +13%"),new(33,L.NoBonus)},
                9002 => new ItemEffect[]{new(35,"Камень +4%",FromTraitOrGem:true)},
                9010 => new ItemEffect[]{new(20,"Урон огнём +7%",Quality:48),new(41,"Защита −4%",false,72)},
                _ => Array.Empty<ItemEffect>()
            },"");
        public EffectText Effect(long id,Affix? a=null)=>new($"+{id}% к запасу здоровья",true,"Стойкость "+id);
        public string AffixLabel(Affix a)=>Effect(a.Id).Text;
        public string GemBonus(ItemRevision r,long id,int slot)=>"+8% к защите";
    }
    static class ItemEditor
    {
        public static void Clear(){}
        public static long[] Choices(ItemSheet s,ItemChange k,int index,IEnumerable<long> ids)=>ids.ToArray();
        public static BoostTarget? NextBoost(Affix a,BoostTarget? t)=>EnchantmentRules.NextBoost(a,t,n=>Math.Min(100,n+1),n=>n/100d);
        public static WeaponReadout? PreviewUpgrade(ItemSheet s,int l)=>null;
        public static GemOption[] CompatibleGems(ItemRevision r,ItemRow[] rows,ItemDescriptions d,out bool retry)
        { retry=false; return rows.Where(x=>x.IsGem).Select(x=>new GemOption(x,31,"+8% к защите")).ToArray(); }
    }
}
