using WickedTools.Core;
using WickedTools.GameIntegration;

int count = 0;
void Check(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException(label);
    count++;
}

var row = new ItemRow(43981, "Железная руда", "Items/Ores/Iron", "Материалы", "Ore", "Blue", 20, 4, 1, "#3");
foreach (string term in new[] { "", "РУДА", "материалы", "ore", "s/ores/iron", "43981", "abcd", "#3" })
    Check(row.Matches(term, null, null), "Missing match for " + term);
Check(!row.Matches("золото", null, null), "Unexpected name match");
Check(row.Matches("iron", "Ore", "Blue"), "Combined filter");
Check(!row.Matches("", "Stone", "Blue"), "Different type");
Check(!row.Matches("", "Ore", "Gold"), "Different rarity");
var stacks = new Snapshot(new[] { row, row with { Count = 11, Slot = "#4" } }, "test");
Check(stacks.Items.Count(x => x.Matches("43981", null, null)) == 2, "Lost a stack");
Check(stacks.Items.Single(x => x.Matches("#4", null, null)).Count == 11, "Wrong stack");

var seedCost=new MaterialNeed(CrucibleBalance.GloamseedId,25,5);
Check(new CrucibleBalance(7,99).Grantable(seedCost)==13,"Deduct contributions and Crucible balance once");
Check(new CrucibleBalance(20,99).Grantable(seedCost)==0,"Do not credit twice");
Check(new CrucibleBalance(94,99).Grantable(seedCost with { Required=150 })==5,"Respect the game currency cap");
Check(new CrucibleBalance(99,99).Grantable(seedCost with { Required=150 })==0,"No credit at cap");
Check(new CrucibleBalance(-1,99).Grantable(seedCost)==0 && new CrucibleBalance(1,0).Grantable(seedCost)==0 &&
    new CrucibleBalance(1,99).Grantable(seedCost with { Id=37 })==0,"Reject invalid balances or unrelated items");
var forge = new BuildingProject(Builder.Danos,1,101,"Forge",new MaterialCost[]{new(row.Id,20),new(37,6)});
var mill = new BuildingProject(Builder.Danos,1,102,"Mill",new MaterialCost[]{new(row.Id,25)});
var partialForge=ProjectProgress.Read(forge,BuildingState.Open,new Dictionary<long,int>{{row.Id,8},{37,12}});
var openMill=ProjectProgress.Read(mill,BuildingState.Open);
var buildingCosts=BuildingProjects.Requirements(new[]{partialForge,openMill,partialForge});
Check(buildingCosts.SequenceEqual(new MaterialNeed[]{new(row.Id,45,8),new(37,6,6)}),
    "Merge materials once per activity and clamp contributions");
var chests=new Dictionary<long,int>{{row.Id,0},{37,0}};
Check(BuildingProjects.Shortfall(buildingCosts,id=>SpawnRules.Total(stacks,id),chests)
    .SequenceEqual(new MaterialCost[]{new(row.Id,22)}),"Subtract all bag stacks exactly once after contributions");
chests[row.Id]=9;
Check(BuildingProjects.Shortfall(buildingCosts,id=>SpawnRules.Total(stacks,id),chests)
    .SequenceEqual(new MaterialCost[]{new(row.Id,13)}),"Count chest reserves once across projects");
Check(BuildingProjects.Shortfall(buildingCosts,id=>28,chests).Length==0,"No repeat supply after filling bag");
Check(BuildingProjects.Shortfall(buildingCosts,id=>0,new Dictionary<long,int>{{row.Id,100},{37,0}}).Length==0,
    "Chest reserves alone cover the remainder");
var fundedForge=ProjectProgress.Read(forge,BuildingState.Open,new Dictionary<long,int>{{row.Id,50},{37,6}});
Check(fundedForge.Funded && BuildingProjects.Requirements(new[]{fundedForge,openMill})[0].Remaining==25,
    "Extra contributions cannot fund another project");
var projects=new[]{forge,mill};
var completed=projects.Select(p=>ProjectProgress.Read(p,BuildingState.Complete)).ToArray();
Check(partialForge.NeedsUpgrade && openMill.NeedsUpgrade && !fundedForge.NeedsUpgrade &&
    !completed[0].NeedsUpgrade && !ProjectProgress.Read(mill,BuildingState.Building).NeedsUpgrade,
    "Only stages still requiring contributions appear in the project list");
Check(BuildingProjects.AllComplete(projects,completed,false) &&
    !BuildingProjects.AllComplete(projects,completed,true) &&
    !BuildingProjects.AllComplete(projects,null,false) &&
    !BuildingProjects.AllComplete(projects,completed[..1],false) &&
    !BuildingProjects.AllComplete(Array.Empty<BuildingProject>(),Array.Empty<ProjectProgress>(),false),
    "Hide only for a complete nonempty catalog and matching progress");
Check(!BuildingProjects.AllComplete(projects,new[]{fundedForge,completed[1]},false) &&
    !BuildingProjects.AllComplete(projects,new[]{completed[0],ProjectProgress.Read(mill,BuildingState.Building)},false),
    "Funding and construction timers do not count as completion");
foreach (var state in new[]{BuildingState.Building,BuildingState.Complete})
{
    var finished=ProjectProgress.Read(forge,state);
    Check(BuildingProjects.Requirements(new[]{finished}).Length==0 &&
        BuildingProjects.Requirements(new[]{finished,openMill}).Single()==new MaterialNeed(row.Id,25,0),
        "Exclude projects without outstanding costs: "+state);
}
Check(BuildingProjects.SlotsNeeded(new(row.Id,25),20,stacks)==0 &&
    BuildingProjects.SlotsNeeded(new(row.Id,45),20,stacks)==1 &&
    BuildingProjects.SlotsNeeded(new(row.Id,46),20,stacks)==2,"Fill existing stacks before reserving slots");

var key = new StackKey((nint)9, 1, new EntityId(10, 2), new EntityId(20, 4));
var soup = new StackState(key, 23, "Food", "SimpleMeal", "White", 1, 4, 99);
var other = soup with { Key = key with { Item = new EntityId(21, 1) }, Count = 95 };
StackPlan Set(string value) => StackRules.Plan(StackAction.Set, soup, soup, value);
StackPlan Merge(StackState target, StackState donor) =>
    StackRules.Plan(StackAction.Merge, target, target, "", donor, donor);
Check(StackRules.LocalOnly(true, true, false, false, true, 1), "Solo session");
for (int bits = 0; bits < 32; bits++)
    Check(StackRules.LocalOnly((bits & 1) != 0, (bits & 2) != 0, (bits & 4) != 0,
        (bits & 8) != 0, (bits & 16) != 0, 1) == (bits == 19), "Session guard " + bits);
foreach (int players in new[] { 0, 2, 4 })
    Check(!StackRules.LocalOnly(true, true, false, false, true, players), "Multiple or missing players");
foreach (string invalid in new[] { "", "0", "-1", "+1", "4", "3.5", " 5", "100", "2147483648", "999999999999" })
    Check(Set(invalid).Error != null, "Invalid quantity " + invalid);
Check(Set("1").Count == 1 && Set("99").Count == 99, "Both inclusive bounds");
Check(Merge(soup, other).Count == 99, "Exact fit");
Check(Merge(soup with { Equipped = true }, other).Count == 99, "Keep food in quick slot");
Check(Merge(soup, other with { Equipped = true }).Error != null, "Never remove quick slot");
Check(StackRules.Plan(StackAction.Set, soup, soup with { Equipped = true }, "5").Error != null, "Slot changed");
Check(Merge(soup, other with { Count = 96 }).Error != null, "Over cap");
Check(Merge(soup with { Count = 10, Limit = int.MaxValue },
    other with { Count = int.MaxValue, Limit = int.MaxValue }).Error != null, "Overflow");
Check(StackRules.Plan(StackAction.Merge, soup, soup, "", other, other with { Count = 90 }).Error != null, "Changed donor");
foreach (var invalid in new[] { soup, other with { Id = 5 }, other with { Level = 2 },
    other with { Category = "Items" }, other with { Type = "Other" }, other with { Rarity = "Gold" },
    other with { Key = other.Key with { Player = 2 } }, other with { Key = other.Key with { Session = 8 } },
    other with { Key = other.Key with { Hero = new EntityId(10, 3) } } })
    Check(Merge(soup, invalid).Error != null, "Reject incompatible " + invalid);
foreach (var stale in new StackState?[] { null, other, soup with { Count = 3 }, soup with { Limit = 20 },
    soup with { Key = key with { Item = new EntityId(20, 5) } }, soup with { Key = key with { Session = 10 } } })
    Check(StackRules.Plan(StackAction.Set, soup, stale, "6").Error != null, "Stale selection");
foreach (var invalid in new[] { soup with { Count = 0 }, soup with { Count = 100 },
    soup with { Count = 1, Limit = 1 }, soup with { Limit = 0 } })
    Check(StackRules.Plan(StackAction.Set, invalid, invalid, "1").Error != null, "Invalid current stack");
for (int i = 1; i < 99; i++)
{
    Check(Merge(soup with { Count = i }, other with { Count = 99 - i }).Count == 99, "Fit " + i);
    Check(Merge(soup with { Count = i }, other with { Count = 100 - i }).Error != null, "Reject overflow " + i);
}
Check(Merge(soup with { Count = 5, Equipped = true }, other with { Count = 5 }).Count == 10, "5 + 5");
foreach (string invalid in new[] { "", "0", "-1", "+1", "3.5", " 5", "100", "2147483648", "999999999999" })
    Check(SpawnRules.Plan(invalid, 99).Error != null, "Invalid grant " + invalid);
Check(SpawnRules.Plan("1", 1).Count == 1 && SpawnRules.Plan("2", 1).Error != null, "Gear quantity");
Check(SpawnRules.Plan("99", 99).Count == 99 && SpawnRules.Plan("1", 0).Error != null, "Food and missing limit");
Check(SpawnRules.Total(stacks, row.Id) == 15 && SpawnRules.Total(stacks, 1) == 0, "Total across all stacks");
foreach (string ember in new[] { "Ember", "FallenEmber" })
{
    Check(SpawnRules.Restriction("Misc",false,true,ember)==null, "Allow personal ember");
    Check(SpawnRules.Restriction("Misc",false,false,ember,true)==null, "Ordinary ember stack");
    Check(SpawnRules.Restriction("Misc",false,false,ember,false)==null, "Personal nonstackable ember");
    Check(SpawnRules.Restriction("Misc",true,true,ember,true)!=null, "Reject realm-bound ember");
    Check(SpawnRules.Restriction("Realm",false,true,ember,true)!=null, "Reject realm category");
    Check(SpawnRules.Restriction("Unknown",false,true,ember,true)!=null, "Reject unknown category");
    var emberRow = row with { Type=ember, Category="Misc", Name="Искра", Limit=99 };
    Check(emberRow.Matches("ember",null,null), "Search embers by internal name");
    Check(emberRow.Matches("искра",ember,null), "Search embers by localized name");
}
foreach (string miscType in new[] { "Key", "QuestItem", "Misc", "Undefined", "Ember", "FallenEmber", "Money", "Rune", "Unknown" })
{
    Check((SpawnRules.Restriction("Misc",false,false,miscType)==null)==(miscType!="Money"),
        "Currency cannot be granted as an item");
    Check((SpawnRules.Restriction("Misc",true,false,miscType)==null)==(miscType is "Key" or "QuestItem"),
        "Recognized realm Misc follows the story route");
    Check(SpawnRules.NeedsWarning("Misc",miscType)==(miscType is "Key" or "QuestItem" or "Misc" or "Undefined"),
        "Story confirmation by type");
    Check(SpawnRules.EditableStack("Misc",miscType,true)==SpawnRules.IsEmber(miscType),"Separate grants and stack permissions");
}
var nativeMoney = new ItemRow(315,"Coin","coin","Misc","Money","—",1);
var currencyRows = Wallet.Catalog(new[] { nativeMoney, row });
Check(currencyRows.Length == 4 && currencyRows.Contains(row) && !currencyRows.Contains(nativeMoney) &&
    currencyRows.Select(x=>x.Id).Distinct().Count()==4,"Replace Money with exactly three distinct grant options");
var currencyBrowser = new WickedTools.UI.Browser(WickedTools.UI.BrowserKind.Catalog);
currencyBrowser.Load(currencyRows);
currencyBrowser.SelectCategory("Money");
Check(currencyBrowser.Rows.Length == 3 && currencyBrowser.Rows.All(r=>r.Denomination!=null && r.Stack==null),
    "Currency is separate from Misc");
Check(new Wallet(0).TryCredit(Coin.Bronze,101,out var coins) && coins.Count(Coin.Gold)==0 &&
    coins.Count(Coin.Silver)==1 && coins.Count(Coin.Bronze)==1,"101 bronze becomes 1 silver and 1 bronze");
currencyBrowser.UpdateOwned(new[] {nativeMoney with { Count=50 }},coins);
Check(currencyBrowser.Owned(Wallet.Key(Coin.Gold))==0 && currencyBrowser.Owned(Wallet.Key(Coin.Silver))==1 &&
    currencyBrowser.Owned(Wallet.Key(Coin.Bronze))==1,"Displayed balance excludes old coin items");
Check(new Wallet(9999).TryCredit(Coin.Bronze,1,out var carry) && carry == new Wallet(10000) &&
    carry.Count(Coin.Gold)==1 && carry.Count(Coin.Silver)==0 && carry.Count(Coin.Bronze)==0,"Carry both units");
Check(new Wallet(99).TryCredit(Coin.Silver,101,out var silver) && silver.Total==10199 &&
    silver.TryCredit(Coin.Gold,2,out var more) && more.Total==30199,"Preserve the existing balance");
foreach (var coin in Wallet.Coins)
{
    var start = new Wallet(9001);
    int limit = start.Limit(coin);
    Check(start.TryCredit(coin,limit,out _) && !start.TryCredit(coin,limit+1,out _) &&
        !start.TryCredit(coin,0,out _) && !start.TryCredit(coin,-1,out _) &&
        !new Wallet(int.MaxValue).TryCredit(coin,1,out _),"Reject invalid credits for "+coin);
}
Check(!coins.TryCredit((Coin)2,1,out _),"Reject unknown currency units");
var storyOwner = new LocalTarget((nint)43,3,new EntityId(7,2));
var story = new StoryGrant(storyOwner,55,1);
Check(story.Matches(storyOwner,55,1),"Confirmation matches");
Check(!story.Matches(storyOwner,55,2) && !story.Matches(storyOwner,54,1),"Reject changed item or amount");
Check(!story.Matches(storyOwner with { Session=(nint)44 },55,1),"Reject changed session");
Check(!story.Matches(storyOwner with { Hero=new EntityId(7,3) },55,1),"Reject changed hero");
Check(!story.Matches(storyOwner with { Player=1 },55,1),"Reject changed player");
foreach (string category in new[] { "None", "Realm", "Unknown" })
    Check(SpawnRules.Restriction(category, false, true) != null, "Unsupported " + category);
foreach (string category in new[] { "Gear", "Food", "Items", "Resources" })
{
    Check(SpawnRules.Restriction(category, false, true) == null, "Personal " + category);
    Check(SpawnRules.Restriction(category, true, true) != null, "Realm " + category);
    Check(SpawnRules.Restriction(category, false, false) != null, "Permanent " + category);
}

var liveRows = new Snapshot(new[] { row with { Stack = soup }, row with { Stack = other } }, "controlled");
var edits = new[] { new Quantity(soup, "7"), new Quantity(other, "94") };
Check(Editing.CanApply(edits, liveRows), "Valid batch");
Check(!Editing.CanApply(edits, liveRows with { Skipped = 1 }), "Partial snapshot");
Check(!Editing.CanApply(edits, stacks), "Missing instances");
Check(!Editing.CanApply(new[] { edits[0], edits[0] }, liveRows), "Duplicate instance");
Check(!Editing.CanApply(new[] { edits[0], new Quantity(other, "100") }, liveRows), "Preflight last row");
Check(!Editing.CanApply(new[] { edits[0], new Quantity(other with { Count = 3 }, "90") }, liveRows), "Stale batch");
Check(edits[0].Reverse(soup with { Count = 7 })?.Input == "4", "Undo verified quantity");
Check(edits[0].Reverse(soup with { Count = 8 }) == null, "Changed since apply");
Check(edits[0].Reverse(other with { Count = 7 }) == null, "Wrong instance undo");
var gear = new Gear(key, 41, 3, "White", 4, 10, true);
Check(Editing.CanRepair(gear, gear), "Repair equipped");
Check(!Editing.CanRepair(gear, gear with { Amount = 3 }), "Wear changed");
Check(!Editing.CanRepair(gear, gear with { Id = 14 }), "Definition changed");
foreach (int amount in new[] { -1, 10, 11 })
{
    var broken = gear with { Amount = amount };
    Check(!Editing.CanRepair(broken, broken), "Damaged only");
}
var hero = new HeroStats(1, 5, 3, new[] { 10, 15 }, Array.Empty<string>());
Check(hero.SameBudget(hero with { Attributes = hero.Attributes.ToArray() }), "Copied hero");
Check(hero.SameBudget(hero with { Experience = 6 }), "More XP within level keeps allocation valid");
Check(!hero.SameBudget(hero with { Level = 2 }), "New level invalidates draft");
Check(!hero.SameBudget(hero with { Points = 4 }), "New budget invalidates draft");
var leveled = hero with { Level = 2, Points = 3, Attributes = Enumerable.Repeat(10, 8).ToArray() };
var allocate = new[] { 1, 0, 0, 0, 0, 0, 1, 1 };
var spent = leveled with { Points = 0, Attributes = new[] { 11,10,10,10,10,10,11,11 } };
Check(leveled.ConfirmsSpend(spent, allocate), "Health, item load and focus confirmed");
Check(!leveled.ConfirmsSpend(spent with { Points = 1 }, allocate), "Mismatch remaining points");
Check(!leveled.ConfirmsSpend(spent with { Attributes = new[]{11,10,10,10,10,11,10,11} }, allocate), "Wrong attribute");
Check(!leveled.ConfirmsSpend(spent with { Level = 3 }, allocate), "Wrong level result");
Check(!spent.CanSpend(allocate), "Zero points");
Check(!leveled.CanSpend(new[]{ 0,0,0,0,0,0,0,4 }), "Overspending");
Check(!leveled.CanSpend(new[]{ 0,0,0,0,0,0,0,int.MaxValue }), "Overflow protection");
var damaged = gear with { Amount = 0 };
var whole = gear with { Amount = gear.Max, Repairable = false };
var protectedGear = damaged with { Repairable = false };
Check(Editing.CanRepair(damaged,damaged), "Broken but repairable");
Check(!Editing.CanRepair(protectedGear,protectedGear), "Repair denied by game");
Check(Editing.ConfirmsRepair(damaged, whole), "Full repair re-read");
Check(!Editing.ConfirmsRepair(damaged, null), "Missing after repair");
Check(!Editing.ConfirmsRepair(gear, whole with { Equipped = false }), "Equipment state changed");
Check(!Editing.ConfirmsRepair(gear, whole with { Amount = whole.Max-1 }), "Incomplete repair");
Check(!Editing.ConfirmsRepair(gear, whole with { Key = other.Key }), "Another instance");
var editor = new WickedTools.UI.Browser { DamagedOnly = true, Grid = false, Sort = 0 };
editor.Load(new[]{ row with { Repair = damaged }, row with { Repair = whole }, row with { Repair = protectedGear }, row });
Check(editor.Rows.Length == 1 && editor.Selected?.Repair == damaged, "Repairable only");
editor.Load(new[]{ row with { Repair = whole } });
Check(editor.Selected == null && editor.Rows.Length == 0, "Repaired item leaves filter");
editor.Reset();
Check(!editor.DamagedOnly && editor.Selected?.Repair == whole, "Reset filter");
Check(!hero.SameBudget(hero with { Attributes = new[]{ 11, 14 } }), "Redistribution");
Check(hero.CanSpend(new[] { 2, 1 }), "Exact budget");
foreach (var delta in new[] { new[]{ -1,1 }, new[]{ 0,0 }, new[]{ 3,1 }, new[]{ 1 }, new[]{ int.MaxValue,int.MaxValue } })
    Check(!hero.CanSpend(delta), "Bad point allocation");
editor.Sort = 1;
editor.Grid = true;
editor.Reset();
Check(editor.Grid && editor.Sort == 1, "Filter reset preserves display preferences");
var filterRows = new[] { row, row with { Name="A", Count=18, Equipped=true }, row with { Name="B", Category="Food" } };
Check(Editing.Query(filterRows,"",null,null,null,0,3).First().Count == 18,"Sort by quantity");
Check(Editing.Query(filterRows,"",null,null,null,1,0).Single().Equipped,"Equipped");
Check(Editing.Query(filterRows,"","Food",null,null,2,1).Single().Name=="B","Location and category");
var rules = new Rules(true,true,3,true,50);
Check(rules.Gain(10)==30 && rules.Gain(long.MaxValue)==long.MaxValue, "XP and overflow");
Check(rules.Loss(3)==2 && rules.Loss(2)==1 && rules.Loss(int.MaxValue)==1073741824, "Wear rounding");
Check((rules with { WearPercent=0 }).Loss(4)==0, "No wear");
foreach (var neutral in new[] { new Rules(), rules with { Master=false }, rules with { Experience=false,Wear=false },
    rules with { Xp=-1 }, rules with { WearPercent=13 } })
    Check(neutral.Gain(11)==11 && neutral.Loss(7)==7, "Neutral modifiers");
var combat = new CombatRules(rules);
var firstItem = gear.Key.Item;
var another = other.Key.Item;
Check(combat.Read() == default, "No phantom events");
Check(combat.Experience(0) == 0 && combat.Experience(-1) == -1 && combat.Read().XpCount == 0, "No negative XP events");
Check(combat.Experience(10) == 30 && combat.Read() is { XpCount:1, XpBefore:10, XpAfter:30 }, "XP previewed in events");
Check(combat.Wear(firstItem, 1) == 1 && combat.Wear(another, 1) == 1, "Independent instances");
Check(combat.Wear(firstItem, 1) == 0 && combat.Wear(another, 1) == 0, "Two hits cost one per item");
Check(combat.Read() is { WearBefore:4, WearAfter:2, WearCount:4, LastLoss:1, LastApplied:0 }, "Event counters");
Check(combat.Wear(firstItem,1)==1 && combat.Wear(firstItem with { Version = 99 },1)==1, "Reused index");
for (int percent = 0; percent <= 100; percent += 5)
{
    var series = new CombatRules(rules with { WearPercent=percent });
    long total = 0, observed = 0;
    foreach (int hit in new[] { 1,1,1,1,3,2,7,2,1,8,5,int.MaxValue,int.MaxValue })
    {
        total += hit;
        observed += series.Wear(firstItem,hit);
        Check(observed == (total*percent+50)/100, $"Accumulated wear {percent}% after {total}");
    }
    Check(series.Read().WearAfter == observed && series.Read().WearBefore == total, "Totals exceed Int32");
}
var off = new CombatRules(new Rules());
Check(off.Wear(firstItem,3)==3 && off.Experience(10)==10 && off.Read()==default, "No events while disabled");
var preferences = new Preferences(1,85,false,2,11,rules);
Check(Preferences.Parse(preferences.Export()) == preferences, "Round trip");
foreach (string json in new[] { "", "null", "{", "{\"Schema\":2}", "{\"Scale\":300}", "{\"Settings\":{\"Xp\":-5}}" })
    Check(Preferences.Parse(json)==new Preferences(), "Corrupt preferences");
foreach ((int width,int height) in new[] { (1280,720),(1920,1080),(2560,1440),(3840,2160) })
    for (int scale=70; scale<=100; scale+=5)
    {
        float factor = Editing.Scale(width,height,scale);
        Check(factor > 0 && 1360*factor < width && 850*factor < height, "Canvas inside screen");
        Check(Math.Abs((width/2f + 655*factor - width/2f)/factor - 655) < .001, "Pointer inverse");
    }

var root = Path.Combine(Path.GetTempPath(), "WickedTools-" + Guid.NewGuid().ToString("N"));
var game = Path.Combine(root, "common", "NoRestForTheWicked");
var metadata = Path.Combine(game, "NoRestForTheWicked_Data", "il2cpp_data", "Metadata");
Directory.CreateDirectory(metadata);
try
{
    void Manifest(string build, string branch = "public") =>
        File.WriteAllText(Path.Combine(root, "appmanifest_1371980.acf"),
            $"\"appid\" \"1371980\"\n\"installdir\" \"NoRestForTheWicked\"\n\"buildid\" \"{build}\"\n\"BetaKey\" \"{branch}\"");
    Manifest("0");
    Check(Compatibility.Check(game) != null, "Rejected build");
    Manifest(Compatibility.Build, "test");
    Check(Compatibility.Check(game) != null, "Rejected beta");
    Manifest(Compatibility.Build);
    File.WriteAllText(Path.Combine(metadata, "global-metadata.dat"), "test");
    Check(Compatibility.Check(game) != null, "Rejected metadata");
}
finally
{
    Directory.Delete(root, true);
}
var revision = new ItemRevision(key, 91, false, 9, 30, 0, 1234, 9, "original", false);
var sheet = new ItemSheet(revision, new[] { new Affix(101,35,true), new Affix(102,100,false) },
    new long[] { 0, 111 },false,195,60);
bool Accept(ItemChange kind, int value, long gem = 0, float? expected = null, ItemSheet? live = null) =>
    new ItemEdit(revision,kind,value,gem,expected,EffectId:kind==ItemChange.Socket ? 105 : 0).Validate(live ?? sheet)==null;
for (int i=-2;i<=32;i++)
{
    Check(Accept(ItemChange.Level,i)==(i>=10 && i<=30),"Gear upgrade range");
    Check(Accept(ItemChange.Boost,i)==(i==0),"Affix quality bounds");
    Check(PropertyRules.TryLevel(revision,i.ToString(),out _)==(i>=9 && i<=30),"Typed level bounds");
    Check(Accept(ItemChange.Socket,i,5)==(i==0),"Empty slot");
    Check(Accept(ItemChange.Clear,i)==(i==1),"Occupied slot");
    Check(Accept(ItemChange.Power,i,expected:195)==(i>=-10 && i<=10 && i!=0),"Stat increment range");
}
Check(!Accept(ItemChange.Socket,0,0),"Missing gem");
Check(new ItemEdit(revision,ItemChange.Socket,0,5).Validate(sheet)!=null,"Missing gem effect");
var ruby = new ItemRow(5,"Чистый рубин","clearRuby.asset","Resources","Gem","—",99,IsGem:true);
var selectedGem=new GemOption(ruby,105,"+5% к броне");
var stagedGem=new ItemEdit(revision,ItemChange.Socket,0,ruby.Id,EffectId:105);
Check(selectedGem.Matches(stagedGem) && !selectedGem.Matches(stagedGem with { Gem=6 }) &&
    !selectedGem.Matches(stagedGem with { EffectId=106 }),"A staged gem requires the same stone and item effect");
foreach (var missing in new[]{"", "  ", "???", "Description not implemented!", "DESCRIPTION NOT IMPLEMENTED",
    "<color=#fff>Description<br/>not implemented!</color>", "Урон {0}%", "heatDamage.asset"})
{
    string clean=BrowseLabels.Plain(missing);
    Check(EffectDescription.GemText(clean,clean,"heatDamage.asset",false)=="","Skip missing gem description "+missing);
    Check(EffectDescription.GemText(clean,selectedGem.Bonus,"heatDamage.asset",false)==selectedGem.Bonus,
        "Try the modifier when the item description is missing");
}
Check(!EffectDescription.Usable("Item flavour text not set in scarletRing!") &&
    !EffectDescription.Usable("Item description not set in featherRing!") &&
    EffectDescription.Usable("Меняет местами максимальные значения здоровья и фокуса."),
    "Keep ring effects and discard missing game text");
Check(EffectDescription.GemText("+10%","+5%","name",false)=="+10%","Prefer value for this item");
Check(EffectDescription.GemText("","Keyword help","name",true)=="","Keyword help alone is not a bonus");
Check(!Accept(ItemChange.Undo,0) && Accept(ItemChange.Undo,0,live:sheet with { CanUndo=true }),"Undo availability");
Check(!Accept(ItemChange.Rarity,1),"Prevent gem loss");
var emptyGear = sheet with { Gems=new long[4] };
Check(Accept(ItemChange.Rarity,1,live:emptyGear) && Accept(ItemChange.Rarity,2,live:emptyGear),"Allowed grades");
Check(!Accept(ItemChange.Rarity,3,live:emptyGear),"Reject unique grade");
Check(!Accept(ItemChange.Weight,-1,expected:61) && Accept(ItemChange.Weight,-1,expected:60),"Stale stat");
Check(!Accept(ItemChange.Weight,-1,expected:1,live:sheet with { Weight=1 }),"Nonpositive weight");
foreach (var changed in new[] { revision with { Seed=0 }, revision with { Effects="other" },
    revision with { Equipped=true }, revision with { Key=key with { Session=0 } },
    revision with { Key=key with { Item=new EntityId(20,5) } }, revision with { Id=92 } })
    Check(!Accept(ItemChange.Level,10,live:sheet with { Revision=changed }),"Reject stale item");
if (args.Length == 1) Check(Compatibility.Check(args[0]) == null, "Installed public build");
Check(StackRules.Pair(soup,other,other,soup,other)?.Receiver==other, "Prefer selected target");
var hotbar=soup with { Equipped=true };
Check(StackRules.Pair(other,hotbar,other,other,hotbar)?.Receiver==hotbar, "Preserve hotbar receiver");
Check(StackRules.Pair(other,hotbar,other,other,soup)==null, "Recheck both marked stacks");
var full=other with { Count=99 };
Check(StackRules.Pair(soup,full,soup,soup,full)==null, "No room to combine selection");
Check(StackRules.Pair(soup,soup,soup,soup,soup)==null, "Distinct receivers");
BrowseChecks.Run(Check);
GemOrderChecks.Run(Check);
EffectListChecks.Run(Check);
RuleChecks.Run(Check);
EditorChecks.Run(Check);
InteractionChecks.Run(Check);
BindingChecks.Run(Check);
AlignmentChecks.Run(Check);
UniqueChecks.Run(Check);
HeroAndUpgradeChecks.Run(Check);
LocalizationChecks.Run(Check);
Console.WriteLine($"Passed {count} checks.");
