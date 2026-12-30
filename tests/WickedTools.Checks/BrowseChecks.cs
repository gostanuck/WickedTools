using WickedTools.Core;
using WickedTools.UI;

internal static class BrowseChecks
{
    internal static void Run(Action<bool,string> check)
    {
        L.SelectLanguage("Russian");
        CheckItemTranslations(check);
        CheckUnlocks(check);
        CheckFamilies(check);
        CheckDividers(check);
        CheckCatalogTree(check);
        var blade = new ItemRow(100, "Ржавый меч", "weapons/rust", "Gear", "OneHandedWeapon", "—", 1, Variants:true);
        var bow = new ItemRow(200,"Золотой лук","bows/bow","Gear","RangedWeapon","Gold",1);
        var helm = new ItemRow(300,"Железный шлем","armor/helm","Gear","HeadGear","Blue",1);
        var gem = new ItemRow(400,"Кварц","gems/quartz","Resources","Resources","—",99,IsGem:true);
        var locked = new ItemRow(500,"Письмо","quest/letter","Misc","QuestItem","—",1,SpawnRestriction:"квест");
        var cat = new Browser(BrowserKind.Catalog);
        cat.Load(new[] { blade,bow,helm,gem,locked });
        check(cat.Tree.Sum(g=>g.Header.Count)==5,"Each definition belongs to one display group");
        var weapons=cat.Tree.Single(x=>x.Header.Key=="Weapons");
        check(weapons.Children.Length==2 && weapons.Header.Count==2,"Two weapon branches");
        check(cat.Tree.All(g=>g.Children.Sum(c=>c.Count)==g.Header.Count),"Branch counts");
        check(cat.Tree.Any(g=>g.Header.Key=="Gems"),"Gem detection");
        cat.SelectCategory("Weapons",toggle:true);
        check(cat.Rows.Length==2 && cat.Expanded=="Weapons","Open category");
        cat.SelectCategory("Weapons","OneHandedWeapon");
        check(cat.Selected==blade && cat.Rows.Length==1,"Subcategory");
        var grades=cat.Choices(FilterKind.Rarity);
        check(grades.Length==4 && grades[0].Key==null && grades[0].Count==1,"Only real variants");
        check(grades.Skip(1).All(g=>g.Sample==blade),"Each grade has a matching representative");
        cat.Pick(FilterKind.Rarity,"Purple");
        check(cat.Rows.Single()==blade && blade.Rarity=="—","Filter does not apply a variant");
        cat.Pick(FilterKind.Rarity,null);
        cat.SelectCategory("Weapons",toggle:true);
        check(cat.Expanded==null && cat.Type==null && cat.Rows.Length==2,"Collapse category");
        cat.Pick(FilterKind.Type,"RangedWeapon");
        cat.SelectCategory("Armor",toggle:true);
        check(cat.Rows.Single()==helm && cat.Type==null,"No stale subtype on switch");
        cat.Reset();
        cat.Pick(FilterKind.Rarity,"Blue");
        check(cat.Rows.Length==2,"Natural and available blue");
        check(cat.Choices(FilterKind.Rarity).Single(c=>c.Key=="Blue").Sample==helm,"Prefer real blue icon");
        check(cat.Choices(FilterKind.Type).Length==3,"Only types that match rarity");
        cat.Reset();
        foreach (var query in new[] { "меч ржав", "МЕЧ ОРУЖИЕ", "одноруч", "100", "rust" })
        {
            cat.Query=query;
            cat.Filter();
            check(cat.Rows.Single()==blade,"Search "+query);
        }
        cat.Reset();
        cat.Pick(FilterKind.Scope,"2");
        check(cat.Rows.Length==4 && !cat.Rows.Contains(locked),"Spawnable filter");
        cat.Pick(FilterKind.Scope,"1");
        check(cat.Rows.Length==0,"Empty owned scope");
        cat.UpdateOwned(new[] { gem with { Count=2 }, gem with { Count=7 }, blade with { Count=1 } });
        check(cat.Owned(400)==9 && cat.Rows.Length==2,"All stacks in owned filter");
        cat.Pick(FilterKind.Sort,"6");
        check(cat.Rows.First()==gem,"Owned sorting");
        cat.UpdateOwned(Array.Empty<ItemRow>());
        check(cat.Selected==null && cat.Page==0,"Empty after session update");
        cat.Reset();
        cat.Pick(FilterKind.Sort,"4");
        check(cat.Rows.First()==bow,"Gold first");
        CheckWornCatalog(check);
        var key=new StackKey(1,2,new EntityId(22,2),new EntityId(25,1));
        var inventory=new Browser { Pending=k=>k==key, Size=1 };
        var left=blade with { Count=1, Rarity="White", Instance=new EntityId(23,1), Slot="#23" };
        var right=blade with { Count=1, Rarity="Purple", Instance=new EntityId(24,1), Slot="#24", Equipped=true };
        var stackable=gem with { Count=4, Instance=key.Item, Slot="#25", Stack=new StackState(key,400,"Resources","Resources","White",1,4,99) };
        inventory.Load(new[] { left,right,stackable });
        inventory.Pick(FilterKind.Rarity,"Purple");
        check(inventory.Rows.Single()==right,"Actual instance grade only");
        inventory.Reset(right);
        inventory.Load(new[] { stackable,right,left });
        check(inventory.Selected==right && inventory.Rows[0]==right && inventory.Page==0,
            "Refresh keeps the equipped copy selected at the start");
        CheckEquippedOrder(check);
        inventory.Pick(FilterKind.Scope,"1");
        check(inventory.Rows.Single()==right,"Equipped only");
        foreach (int scope in new[] { 3,4,5 })
        {
            inventory.Pick(FilterKind.Scope,scope.ToString());
            check(inventory.Rows.Single()==stackable,"Stack scope "+scope);
        }
        inventory.Reset();
        check(inventory.Rows.Length==3 && inventory.Expanded==null,"Clear filters");
        var editor = new Browser(BrowserKind.Editor) { Size=1 };
        var worn = right with { Rarity=left.Rarity };
        foreach (bool grid in new[] { false,true })
        {
            inventory.Grid=grid;
            inventory.Load(new[] { left,worn,stackable });
            inventory.Pick(FilterKind.Scope,"2");
            inventory.Reset(inventory.Selected,equippedOnly:!inventory.EquippedOnly);
            check(inventory.EquippedOnly && inventory.Rows.Single()==worn && inventory.Grid==grid,
                "Inventory shortcut shows only the worn copy in the current layout");
            inventory.Reset(inventory.Selected,equippedOnly:!inventory.EquippedOnly);
            check(!inventory.EquippedOnly && inventory.Rows.Length==3 && inventory.Selected==worn &&
                inventory.Page==Array.IndexOf(inventory.Rows,worn),"Inventory keeps the worn copy on return");
            inventory.Load(new[] { worn with { Equipped=false },left with { Equipped=true },stackable });
            check(inventory.Selected is { Equipped:false, SlotDetail:"#24" } && inventory.Page>0 &&
                inventory.Rows[0] is { Equipped:true, SlotDetail:"#23" },"Equipping another copy moves it first without changing selection");
            inventory.Pick(FilterKind.Scope,"1");
            inventory.Load(new[] { left });
            check(inventory.EquippedOnly && inventory.Rows.Length==0 && inventory.Selected==null,
                "No stale worn copy after unequipping in inventory");
            inventory.Reset(inventory.Selected,equippedOnly:!inventory.EquippedOnly);
            check(inventory.Selected==left && !inventory.EquippedOnly && inventory.Grid==grid,
                "Restore inventory from an empty equipped view");
        }
        cat.Reset(equippedOnly:true);
        check(!cat.EquippedOnly && cat.Location==0 && cat.Rows.Length==5,"Catalog has no equipment shortcut");
        inventory.Load(new[] { left,worn,stackable });
        editor.Load(inventory.All, inventory.Tree);
        check(ReferenceEquals(editor.Tree, inventory.Tree) && editor.EquippedCount == 1 &&
            inventory.EquippedCount == 1, "Inventory and editor share one category tree per snapshot");
        editor.Query="quartz";
        editor.DamagedOnly=true;
        editor.SelectCategory("Gems");
        editor.Pick(FilterKind.Scope,"1");
        check(!editor.EquippedOnly,"The repair view still offers a shortcut to all worn items");
        editor.Reset(editor.Selected,equippedOnly:!editor.EquippedOnly);
        check(editor.EquippedOnly && editor.Query=="" && !editor.DamagedOnly && editor.Category==null &&
            editor.Rows.Single()==worn && editor.Selected==worn,"Equipped shortcut finds the worn copy across filters");
        check(worn.SlotDetail=="#24" && worn.SlotTitle==$"{L.Equipped} · #24","Display the equipped state only once");
        editor.Reset(editor.Selected,equippedOnly:!editor.EquippedOnly);
        check(!editor.EquippedOnly && editor.Rows.Length==3 && editor.Selected==worn &&
            editor.Page==Array.IndexOf(editor.Rows,worn),"Show all keeps the selected copy and page");
        editor.Pick(FilterKind.Scope,"1");
        editor.Load(new[] { worn with {Equipped=false},left with {Equipped=true} });
        check(editor.EquippedOnly && editor.Rows.Single().Instance==left.Instance &&
            editor.Selected?.Equipped==true,"Equipped scope follows a swap between identical copies");
        editor.Load(new[] { left });
        check(editor.EquippedOnly && editor.Rows.Length==0 && editor.Selected==null,"Unequipping clears stale selection");
        editor.Reset(editor.Selected,equippedOnly:!editor.EquippedOnly);
        check(editor.Selected==left && !editor.EquippedOnly,"Exit an empty equipped view");
        var damaged = left with { Repair = new Gear(key, left.Id, 1, left.Rarity, 3, 10, false) };
        editor.Load(new[] { damaged, worn });
        editor.SelectCategory("Gems");
        check(editor.Rows.Length == 0 && editor.EquippedCount == 1 && editor.DamagedCount == 1,
            "Shortcut counts cover the whole snapshot even with no filter matches");
        editor.Load(Array.Empty<ItemRow>());
        check(editor.EquippedCount == 0 && editor.DamagedCount == 0, "Clear counts on empty inventory");
        check(SpawnRules.SupportsVariants("Gear","HeadGear",false,false,true),"Ordinary helmet");
        foreach (string type in new[] { "Ring","Tool","QuestItem","Unknown" })
            check(!SpawnRules.SupportsVariants("Gear",type,false,false,true),"Unverified grade "+type);
        check(!SpawnRules.SupportsVariants("Gear","HeadGear",true,false,true),"Unique fixed");
        check(!SpawnRules.SupportsVariants("Gear","HeadGear",false,true,true),"Stackable fixed");
        check(!SpawnRules.SupportsVariants("Gear","HeadGear",false,false,false),"Wrong equip type");
        check(!SpawnRules.SupportsVariants("Misc","HeadGear",false,false,true),"Wrong category");
        for (int grade=-1; grade<=4; grade++)
        {
            check(SpawnRules.ValidVariant(grade,true,1)==(grade>=0 && grade<=2),"Grade boundary "+grade);
            check(SpawnRules.ValidVariant(grade,false,1)==(grade==0),"Grade restriction "+grade);
            check(SpawnRules.ValidVariant(grade,true,2)==(grade==0),"Single gear only "+grade);
        }
        check(BrowseLabels.Plain("<color=#ABCD>Сталь</color><br/>  и &amp;  медь")=="Сталь и & медь","Description markup");
        check(BrowseLabels.Plain(null)=="" && BrowseLabels.Plain(new string('я',500)).Length==280,"Tooltip length");
        foreach (int height in new[] { 160,360,570,695 })
        foreach (int y in new[] { 12,224,420,795,839 })
        foreach (int x in new[] { 20,235,760,920,921,1024,1350 })
        {
            var pos=HoverLayout.Position(x,y,height);
            check(pos.X>=10 && pos.X+410<=1350 && pos.Y>=12 && pos.Y+height<=838 &&
                  (pos.X>x || pos.X+410<x),"Tooltip inside panel away from cursor");
            var gemTip=HoverLayout.Position(x,y,height,keepGemVisible:true);
            check((gemTip.X+410<=452 || gemTip.X>=930) && (gemTip.X>x || gemTip.X+410<x) &&
                  gemTip.Y==pos.Y,"Gem tooltip leaves the selected equipment bonus visible");
        }
        var hero = new HeroStats(1,20,0,Array.Empty<int>(),Array.Empty<string>(),30,50);
        check(hero.RemainingXp==30,"XP progress");
        check((hero with { Level=30 }).RemainingXp==null,"Level cap");
        check((hero with { Experience=51 }).RemainingXp==null,"Inconsistent XP");
        check((hero with { Threshold=0 }).RemainingXp==null,"Missing XP threshold");
        check(Preferences.Parse(new Preferences(Sort:6).Export()).Sort==6,"New sort persistence");
    }

    private static void CheckCatalogTree(Action<bool,string> check)
    {
        var types = new[] { "QuestItem", "Potion", "TwoHandedWeapon", "Ring", "Rune", "Furniture",
            "Ration", "OneHandedWeapon", "Arrows", "Tool", "Ingredients", "HeadGear", "FoodRecipe",
            "Shield", "Resources", "NewType" };
        var rows = types.Select((type,i) => new ItemRow(i+1,type,"",type=="NewType" ? "NewGroup" : "Misc",
            type,"White",1,IsGem:type=="Resources")).ToArray();
        var catalog = new Browser(BrowserKind.Catalog);
        foreach (var language in new[] { "English", "Russian" })
        {
            L.SelectLanguage(language);
            catalog.Load(rows);
            check(catalog.Tree.Select(g=>g.Header.Key).SequenceEqual(new[] {
                "Weapons", "Armor", "Jewelry", "Runes", "Gems", "Ammo", "Consumables", "Food",
                "Tools", "Resources", "Recipes", "Housing", "NewGroup", "Misc"
            }), "Spawner sidebar order in " + language);
            check(catalog.Tree.First().Children.Select(c=>c.Key).SequenceEqual(new[] {
                "OneHandedWeapon", "TwoHandedWeapon", "Shield"
            }), "Spawner weapon order in " + language);
            var titles = catalog.Choices(FilterKind.Type).Skip(1).Select(c=>c.Title);
            check(titles.SequenceEqual(titles.OrderBy(t=>t)), "Alphabetical type dropdown in " + language);
        }
    }

    private static void CheckDividers(Action<bool,string> check)
    {
        var fish=new ItemRow(1,"A","test","Items","Ingredients","White",99) { Family="SeaMeat" };
        var eel=fish with { Id=2, Name="B", Type="HighQualityResources" };
        var wood=new ItemRow(3,"C","test","Items","Resources","White",99) { Family="Wood" };
        var entries=new[] { fish,eel,wood }.Concat(
            new[] { "SimpleMeal","ElegantPlatter","HeadGear","Potion","Ring","Tool","QuestItem" }
                .Select((type,i)=>new ItemRow(i+4,$"D{i}","test","Items",type,"White",1)))
            .Concat(Enumerable.Range(0,19).Select(i=>wood with { Id=20+i,Name=$"Z{i:D2}" })).ToArray();
        check(BrowseLabels.Section(fish)=="Ресурсы · Рыба и морепродукты" &&
            BrowseLabels.Section(eel)==BrowseLabels.Section(fish),"One localized heading for the whole catch");
        foreach (var kind in Enum.GetValues<BrowserKind>())
        {
            var b=new Browser(kind);
            b.Load(entries);
            foreach (bool grid in kind==BrowserKind.Editor ? new[]{false} : new[]{false,true,false})
            {
                var chosen=b.Selected;
                b.Grid=grid;
                check(b.Selected==chosen && b.Visible.Contains(chosen!),"Layout change keeps the current item visible");
                var seen=new List<ItemRow>();
                for (int p=0; p<b.PageCount; p++)
                {
                    b.Select(b.PageStart(p));
                    check(b.Page==p && b.Start==seen.Count && b.Cell(b.Start).HeaderColumns>0,
                        "A page starts with a heading and the next real item");
                    seen.AddRange(b.Visible);
                    for (int i=b.Start; i<b.End; i++)
                    {
                        var cell=b.Cell(i);
                        int column=grid ? (i-b.Start)%3 : 0;
                        int before=i-column-(grid ? 3 : 1);
                        int bottom=before<b.Start ? 0 : b.Cell(before).Top+b.Cell(before).Height;
                        check(cell.Top-(cell.HeaderColumns>0 ? Browser.HeaderHeight : 0)>=bottom &&
                            cell.Top+cell.Height<=(kind==BrowserKind.Editor ? 416 : 464),"Divider and item fit above pager");
                        if (i==b.Start || BrowseLabels.Section(b.Rows[i-1])!=BrowseLabels.Section(b.Rows[i]))
                            check(cell.HeaderColumns>0,"Category change has a heading");
                        check(cell.HeaderColumns<=(grid ? 3-column : 1) && i+cell.HeaderColumns<=b.End &&
                            b.Rows.Skip(i).Take(cell.HeaderColumns).All(x=>BrowseLabels.Section(x)==BrowseLabels.Section(b.Rows[i])),
                            "No heading spans unrelated items");
                        b.Select(i);
                        check(b.Page==p && b.Selected==b.Rows[i],"Scrolling skips divider slots");
                    }
                }
                check(seen.SequenceEqual(b.Rows),"Visible page actions cover the items exactly once");
                check(b.Cell(0).HeaderColumns==(grid ? 2 : 1) && b.Cell(1).HeaderColumns==0 &&
                    b.Cell(2).HeaderColumns==1,"Shared fish heading followed by a wood heading");
            }
            b.Query="рыба";
            b.Filter();
            check(b.PageCount==1 && b.Visible.SequenceEqual(new[]{fish,eel}) &&
                b.Cell(0).HeaderColumns>0 && b.Cell(1).HeaderColumns==0,"Search rebuilds the section layout");
            b.Query="absent";
            b.Filter();
            check(b.PageCount==1 && b.Page==0 && !b.Visible.Any(),"Empty results have no phantom rows");
        }
    }

    private static void CheckFamilies(Action<bool,string> check)
    {
        ItemRow Item(int id,string name,string type,string family="") =>
            new ItemRow(id,name,"sample", "Items",type,id%2==0 ? "Gold" : "White",100-id) { Family=family };
        var carp=Item(1,"A","Ingredients","SeaMeat");
        var eel=Item(5,"E","HighQualityResources","SeaMeat");
        var trout=Item(9,"I","Ingredients","SeaMeat");
        var rows=new[] { carp,Item(2,"B","SimpleMeal"),Item(3,"C","Ingredients","Fruit"),
            Item(4,"D","OneHandedWeapon","StraightSword"),eel,Item(6,"F","Resources","Wood"),
            Item(7,"G","ElegantPlatter"),Item(8,"H","OneHandedWeapon","Axe"),trout,
            Item(10,"J","SimpleMeal"),Item(11,"K","OneHandedWeapon","StraightSword"),
            Item(12,"L","Resources","Ore"),Item(13,"M","Resources","Wood") };
        foreach (var kind in Enum.GetValues<BrowserKind>())
        foreach (bool grid in new[] { false,true })
        {
            var browser=new Browser(kind) { Grid=grid,Size=2 };
            browser.Load(rows.Reverse().ToArray());
            check(browser.Rows.Take(3).SequenceEqual(new[] { carp,eel,trout }),"Common and rare catch together");
            browser.Select(1);
            browser.Select(browser.NextIndex(1));
            check(browser.Page==1 && browser.Selected==trout,"Fish stay adjacent across page boundaries");
            foreach (var query in new[] { "", "sample" })
            {
                browser.Query=query;
                for (int sort=0;sort<browser.Sorts.Length;sort++)
                {
                    browser.Pick(FilterKind.Sort,sort.ToString());
                    var result=browser.Rows;
                    bool Together(Func<ItemRow,bool> match) =>
                        Array.FindLastIndex(result,x=>match(x))-Array.FindIndex(result,x=>match(x))+1==result.Count(match);
                    check(result.Length==rows.Length && rows.All(result.Contains) && browser.Selected==trout &&
                        Together(x=>BrowseLabels.GroupKey(x)=="Resources") && Together(x=>BrowseLabels.GroupKey(x)=="Food") &&
                        Together(x=>x.Type=="SimpleMeal") && Together(x=>x.Family=="SeaMeat") &&
                        Together(x=>x.Family=="StraightSword") && Together(x=>x.Family=="Wood"),
                        $"Contiguous families in {kind} grid={grid} sort={sort} query={query}");
                }
            }
            browser.Query="РЫБА";
            browser.Filter();
            check(browser.Rows.Length==3 && browser.Rows.All(x=>x.Family=="SeaMeat"),"Search by seafood label");
            browser.SelectCategory("Resources","HighQualityResources");
            check(browser.Rows.Single()==eel,"The rare material filter still uses the original type");
            browser.Reset();
            browser.Query="fish sample";
            browser.Filter();
            check(browser.Rows.Length==3,"Fish alias with a second term");
            browser.Query="Мечи";
            browser.Filter();
            check(browser.Rows.Length==2 && browser.Rows.All(x=>x.Family=="StraightSword"),"Search by weapon family");
            browser.Query="древесина";
            browser.Filter();
            check(browser.Rows.Length==2 && browser.Rows.All(x=>x.Family=="Wood"),"Search by material");
        }
    }

    private static void CheckEquippedOrder(Action<bool,string> check)
    {
        var rows = Enumerable.Range(1,22).Select(i => new ItemRow(23-i,$"Item-{i:D2}","","Gear","HeadGear",
            i%2==0 ? "Gold" : "White",99,Count:23-i,Level:i,Equipped:i>=6 && i<=16)).ToArray();
        foreach (var (kind,grid) in new[] { (BrowserKind.Inventory,false), (BrowserKind.Inventory,true), (BrowserKind.Editor,false) })
        {
            var browser = new Browser(kind) { Grid=grid, Size=kind==BrowserKind.Editor ? 8 : 9 };
            browser.Load(rows);
            check(browser.Selected==rows[5] && browser.Page==0,"First equipped item selected on opening");
            for (int sort=0;sort<browser.Sorts.Length;sort++)
            {
                browser.Pick(FilterKind.Sort,sort.ToString());
                var ordered = sort switch
                {
                    1 or 5 or 6 => rows.Reverse(),
                    4 => rows.OrderByDescending(item=>item.Rarity=="Gold"),
                    _ => rows.AsEnumerable()
                };
                var expected = ordered.Where(item=>item.Equipped).Concat(ordered.Where(item=>!item.Equipped));
                check(browser.Rows.SequenceEqual(expected),$"Equipped before bag across pages in {kind}, grid={grid}, sort={sort}");
            }
            browser.Query="Item-1";
            browser.Filter();
            check(browser.Rows.Length==10 && browser.Rows.Take(7).All(item=>item.Equipped) &&
                browser.Rows.Skip(7).All(item=>!item.Equipped),"Search keeps matching equipment first");
            browser.Pick(FilterKind.Scope,"2");
            check(browser.Rows.Length==3 && browser.Rows.All(item=>!item.Equipped),"Bag scope still excludes equipment");
        }
        var catalog = new Browser(BrowserKind.Catalog);
        catalog.Load(rows);
        check(catalog.Rows.SequenceEqual(rows),"Catalog equipment comes from the hero rather than definition flags");
    }

    private static void CheckWornCatalog(Action<bool,string> check)
    {
        var other = new ItemRow(1,"A","","Items","Potion","White",99);
        var food = new ItemRow(2,"B","","Food","SimpleMeal","White",99);
        var amulet = new ItemRow(3,"C","","Gear","Amulet","Gold",1);
        var ring = new ItemRow(4,"D","","Gear","Ring","Blue",1);
        var armor = new ItemRow(5,"E","","Gear","BodyArmor","White",1);
        var bow = new ItemRow(6,"F","","Gear","RangedWeapon","White",1);
        var sword = new ItemRow(7,"G","","Gear","OneHandedWeapon","White",1);
        var definitions = new[] { other,food,amulet,ring,armor,bow,sword };
        var owned = definitions.Select(row=>row with { Count=1,Equipped=row!=other && row!=sword })
            .Append(ring with { Count=1,Equipped=true }).ToArray();
        foreach (bool grid in new[] { false,true })
        {
            var catalog = new Browser(BrowserKind.Catalog) { Grid=grid,Size=3 };
            catalog.UpdateOwned(owned);
            catalog.Load(definitions);
            check(catalog.Selected==bow && catalog.Page==0 && catalog.Rows.SequenceEqual(
                new[] { bow,armor,ring,food,amulet,other,sword }),"Open with weapons, armor, rings, other equipped, then catalog");
            check(catalog.Owned(ring.Id)==2 && catalog.Rows.Count(x=>x.Id==ring.Id)==1 &&
                catalog.IsEquipped(ring) && !catalog.IsEquipped(sword),"Worn catalog definitions are unique and separate from bag items");
            for (int sort=0;sort<catalog.Sorts.Length;sort++)
            {
                catalog.Pick(FilterKind.Sort,sort.ToString());
                check(catalog.Rows.Take(3).SequenceEqual(new[] { bow,armor,ring }) &&
                    catalog.Rows.Take(5).All(catalog.IsEquipped) && catalog.Rows.Skip(5).All(x=>!catalog.IsEquipped(x)),
                    $"Catalog equipment priority across pages in sort {sort}");
            }
            catalog.Pick(FilterKind.Sort,"1");
            check(catalog.Rows.SequenceEqual(new[] { bow,armor,ring,amulet,food,sword,other }),
                "Chosen catalog sort applies within each group");
            catalog.UpdateOwned(owned.Select(row=>row.Id==bow.Id || row.Id==sword.Id
                ? row with { Equipped=!row.Equipped } : row).ToArray());
            check(catalog.Rows[0]==sword && !catalog.IsEquipped(bow) && catalog.Selected==bow,
                "Changing weapons at constant counts refreshes priority and preserves the selected definition");
            catalog.SelectCategory("Weapons");
            check(catalog.Rows.SequenceEqual(new[] { sword,bow }),"Category filter still excludes unrelated equipment");
            catalog.Query="F";
            catalog.Filter();
            check(catalog.Rows.Single()==bow,"Search can exclude all equipped items");
            catalog.Reset();
            catalog.UpdateOwned(Array.Empty<ItemRow>());
            check(!catalog.Rows.Any(catalog.IsEquipped) && catalog.Rows.SequenceEqual(definitions.Reverse()),
                "Changing heroes clears previous equipment and restores the selected sort");
        }
    }
    private static void CheckItemTranslations(Action<bool,string> check)
    {
        const string en = "Molten Clutch", ru = "Опаленный захват";
        var title = ItemTitle.Create(en, en, ru, "Baguette en fusion", "熔火之爪");
        var wand = new ItemRow(101, "internal", "gear/1", "Gear", "OneHandedWeapon", "Gold", 1);
        var ring = new ItemRow(202, "Кольцо", "gear/2", "Gear", "Ring", "Gold", 1);
        foreach (var kind in Enum.GetValues<BrowserKind>())
        {
            var browser = new Browser(kind);
            var row = title.Apply(kind == BrowserKind.Catalog ? wand :
                wand with { Count = 1, Instance = new EntityId(17, 2), Slot = "#17" });
            browser.Load(new[] { row, ring });
            foreach (var query in new[] { en, ru, "ОПАЛЁННЫЙ захват", "clu MOL", "molten захват",
                         "fusion", "熔火", "Clutch 101" })
            {
                browser.Query = query;
                browser.Filter();
                check(browser.Rows.Single() == row && browser.Selected?.Name == ru,
                    $"{kind} keeps Russian display for {query}");
            }
            browser.Query = "clutch";
            browser.SelectCategory("Jewelry");
            check(browser.Rows.Length == 0, "Translation respects category filters");
            browser.SelectCategory(null);
            browser.Load(new[] { ring, title.Apply(row) });
            check(browser.Selected == row, "Translation survives refresh with the same instance");
        }
        check(ItemTitle.Create("asset", "Wanderer's Tea", " ").Name == "Wanderer's Tea",
            "Empty Russian translation uses English");
        check(ItemTitle.Create("asset", null, null).Name == "asset", "Keep fallback when translations are absent");
        check(ItemTitle.Create("Кузнец", "Blacksmith’s Folly", "Кузнец").Apply(wand)
            .Matches("blacksmith's", null, null), "Straight apostrophe matches typographic apostrophe");
        L.SelectLanguage("English");
        var english = ItemTitle.Create(en, en, ru).Apply(wand);
        check(english.Name == en && english.Matches("опалённый", null, null),
            "Russian search also works with English display");
        L.SelectLanguage("Russian");
    }

    private static void CheckUnlocks(Action<bool,string> check)
    {
        var ichor=new ItemRow(1,"Unknown","Currency","Items","Undefined","—",10,IsIchor:true);
        check(BrowseLabels.GroupKey(ichor)=="Misc" && new[]{"ихор","бутылёк","бутылек","флакон","ichor"}
            .All(term=>BrowseLabels.Matches(ichor,term)),"Ichor aliases independent of the game's display name");
        check(SpawnRules.Restriction("Items",false,false,"Undefined",true,true)==null &&
            SpawnRules.Restriction("Items",false,false,"Undefined",true)!=null &&
            SpawnRules.NeedsWarning("Items","Undefined",true),"Only the configured ichor bypasses the locked grant check");
        var plan=new ItemRow(2,"Plan","a","Items","ItemBlueprint","—",1,IsRecipe:true);
        var meal=new ItemRow(3,"Soup","b","Food","FoodRecipe","—",1,IsRecipe:true);
        var flask=new ItemRow(4,"Potion","c","Items","ConsumableItemRecipe","—",1,IsRecipe:true);
        var browser=new Browser(BrowserKind.Catalog);
        browser.Load(new[]{ichor,plan,meal,flask});
        browser.UpdateOwned(new[]{plan with {Count=1},flask with {Count=1}});
        var book=RecipeBook.Read(new long[]{2,3,4,3},id=>id==2 || id==3);
        check(book.Total==3 && book.Missing.SequenceEqual(new long[]{4}),"Only distinct unknown recipes are queued");
        browser.UpdateRecipes(book);
        check(browser.Learned(plan) && browser.Learned(meal) && !browser.Learned(flask) && !browser.Learned(ichor),
            "Recipe knowledge is independent of owning the item");
        browser.SelectCategory("Recipes");
        check(browser.Rows.Length==3,"All recipe groups remain visible");
        browser.Pick(FilterKind.Scope,"2");
        check(browser.Rows.Single()==flask,"Learned recipes are not grantable");
        browser.UpdateRecipes(RecipeBook.Read(new long[]{2,3,4},_=>true));
        check(browser.Rows.Length==0,"Completing the book refilters the catalog");
        browser.UpdateRecipes(null);
        check(browser.Rows.Length==3 && !browser.Learned(plan),"No learned status leaks between heroes");

        var bag=new UpgradeState(HeroUpgrade.Items,30,35,true,20,5,25);
        var full=bag with {Value=35};
        check(bag.Confirms(full) && !full.CanUpgrade && !bag.Confirms(bag) &&
            !bag.Confirms(full with {Kind=HeroUpgrade.Food}) && !bag.Confirms(full with {Value=36}),
            "A reward must increase the selected capacity within bounds");
        check(full.CanRemove && full.ConfirmsRemoval(bag) && bag.ConfirmsRemoval(bag with {Value=25}) &&
            !(bag with {Value=20,Used=0}).CanRemove && !(bag with {Used=26}).CanRemove &&
            !full.ConfirmsRemoval(bag with {Kind=HeroUpgrade.Food}) && !full.ConfirmsRemoval(bag with {Value=25}) &&
            !full.ConfirmsRemoval(bag with {Used=24}),"Remove exactly one bag upgrade without losing items");
        var ring=new UpgradeState(HeroUpgrade.Rings,3,3,true,1,1);
        check(ring.CanRemove && !(ring with {Blocked=true}).CanRemove && !(ring with {Value=1}).CanRemove,
            "Equipment requires an empty extra slot");
        var hunger=new UpgradeState(HeroUpgrade.Hunger,0,null,true);
        check(hunger.Confirms(hunger with {Value=65536,Available=false}) &&
            !(hunger with {Available=false}).CanUpgrade,"The game decides when hunger is capped");
    }
}
