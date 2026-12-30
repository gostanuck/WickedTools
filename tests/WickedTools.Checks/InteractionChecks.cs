using WickedTools.Core;
using WickedTools.UI;

internal static class InteractionChecks
{
    internal static void Run(Action<bool,string> check)
    {
        GrantQuantity grant = default;
        check(grant.Text=="1" && grant.Preset(10,99)==("10","10"),"First preset replaces the default one");
        foreach (var (step,total) in new[] { (10,10),(10,20),(5,25),(1,26) })
        {
            var (label,next) = grant.Preset(step,99);
            check(label==(total==step ? step.ToString() : $"+{step}") && next==total.ToString(),
                "Grant preset total "+total);
            grant = new(next);
        }
        check(SpawnRules.Plan(grant.Text,99).Count==26,"Grant preview and request use the same total");
        check(grant.Preset(5,30).Value==null && grant.Preset(1,30).Value=="27","Only disable steps beyond the limit");
        grant=default;
        check(grant.Preset(5,5)==("5","5") && grant.Preset(10,5).Value==null,"Reset on a different item");
        grant=new(grant.Preset(1,5).Value);
        check(grant.Text=="1" && grant.Preset(1,5)==("+1","2"),"Explicit one starts accumulation");
        check(new GrantQuantity("7").Preset(5,12)==("+5","12"),"Add to a typed quantity up to the limit");
        check(new GrantQuantity("12").Preset(1,12).Value==null,"Stop at the stack limit");
        check(new GrantQuantity(int.MaxValue.ToString()).Preset(10,int.MaxValue).Value==null,"No overflow");
        foreach (string input in new[] { "", "0", "999", "9999999999" })
            check(new GrantQuantity(input).Preset(5,99)==("5","5"),"Recover from invalid quantity "+input);

        var r=new ItemRevision(new(77,1,new(2,3),new(6,7)),91,false,9,55,0,152,4,"base",false);
        var s=new ItemSheet(r,Array.Empty<Affix>(),new long[2],false,45,12);
        foreach (bool weapon in new[]{false,true})
        foreach (bool unique in new[]{false,true})
        {
            var item=r with { Weapon=weapon,Unique=unique,MaxLevel=24 };
            var gear=s with { Revision=item };
            foreach (var invalid in new[]{"","3","25","99","-5","4.5","4,5"," 9","1e1","4294967296"})
                check(!PropertyRules.TryLevel(item,invalid,out _),"Invalid gear level "+invalid);
            check(!PropertyRules.TryLevel(item with {CanUpgrade=false},"12",out _),"No level input on fixed gear");
            foreach (int value in new[]{4,9,15,24})
            {
                check(PropertyRules.TryLevel(item,value.ToString(),out int typed) && typed==value,"Typed gear level");
                var weight=PropertyRules.StageTarget(gear,null,ItemChange.Weight,8.5f);
                var combined=PropertyRules.Stage(gear,weight,ItemChange.Level,typed);
                check((combined==null)==(weapon && typed==item.Level) && combined?.Validate(gear)==null &&
                    PropertyRules.Value(combined,ItemChange.Level,item.Level)==typed &&
                    (weapon ? weight==null && PropertyRules.List(combined).All(x=>x.Kind!=ItemChange.Weight) :
                    PropertyRules.List(combined).Single(x=>x.Kind==ItemChange.Weight).Target==8.5f),
                    "Typed level keeps independent settings, never weapon mass");
            }
        }
        var kinds=new[] { ItemChange.Weight,ItemChange.Power,ItemChange.Rarity,ItemChange.Level };
        int Value(ItemChange kind) => kind switch
        {
            ItemChange.Level=>30, ItemChange.Rarity=>2,ItemChange.Power=>7,_=>-3
        };
        foreach (var a in kinds)
        foreach (var b in kinds.Except(new[] {a}))
        foreach (var c in kinds.Except(new[] {a,b}))
        {
            var order=new[]{a,b,c,kinds.Except(new[] {a,b,c}).Single()};
            ItemEdit? draft=null;
            for (int i=0;i<4;i++)
            {
                draft=PropertyRules.Stage(s,draft,order[i],Value(order[i]));
                check(draft!=null && draft.Validate(s)==null && PropertyRules.List(draft).Length==i+1,"Keep prior edits");
                check(order.Take(i+1).All(k=>PropertyRules.Value(draft,k)==Value(k)),"Visible selected values");
            }
            check(draft!.Validate(s with {Weight=13})!=null && draft.Validate(s with {Power=0})!=null,"Stale stat");
            check(draft.Validate(s with {Gems=new long[] {2,0}})!=null,"Prevent gem loss");
            check(draft.Validate(s with {Revision=r with {Seed=12}})!=null,"Stale revision");
            check(!PropertyRules.StatOnly(draft),"Mixed undo");
            var steps=draft.Steps!;
            check((draft with {Steps=steps.Reverse().ToArray()}).Validate(s)!=null,"Invalid order");
            check((draft with {Steps=new[]{steps[0],steps[0]}}).Validate(s)!=null,"Duplicate property");
            draft=PropertyRules.Stage(s,draft,ItemChange.Level,9);
            draft=PropertyRules.Stage(s,draft,ItemChange.Rarity,0);
            check(draft!=null && PropertyRules.StatOnly(draft) && draft.Validate(s)==null,"Stat pair");
            draft=PropertyRules.Stage(s,draft,ItemChange.Weight,0);
            check(draft?.Kind==ItemChange.Power && draft.Value==7,"Selective cancel");
            check(PropertyRules.Stage(s,draft,ItemChange.Power,0)==null,"Back to original");
        }
        check(new ItemEdit(r,ItemChange.Level,31).Validate(s)!=null,"Level 31 blocked");
        var details=new HeroDetails(5,17,3,HeroEdits.Curve(45,_=>100),Array.Empty<Pool>(),true,Array.Empty<string>(),0);
        var h=new HeroStats(25,15,4,Enumerable.Repeat(10,8).ToArray(),Array.Empty<string>(),45,100,details);
        check(HeroEdits.ToLevel(h,30,true)==2900 && HeroEdits.ToLevel(h,31,true)==null,"Cap at 30");
        check(HeroEdits.Preview(h,2900)?.Level==30 && HeroEdits.Preview(h,2901)==null,"XP cap");
        var delta=new int[8];
        check(HeroEdits.AttributeTarget(h,delta,0,12345678901,true)==14,"Respect available points");
        delta[1]=-5;
        check(HeroEdits.AttributeTarget(h,delta,0,19,true)==17,"Respect native maximum");
        check(HeroEdits.AttributeTarget(h,delta,0,0,true)==5,"Respect native minimum");
        check(HeroEdits.AttributeTarget(h,delta,0,0,false)==10,"No respec");
        delta[0]=3;
        check(HeroEdits.AttributeTarget(h,delta,0,15,true)==15,"Replace staged amount");
        var items=Enumerable.Range(1,22).Select(i=>new ItemRow(i,$"A{i:D2}","","Gear","Pants","White",1)).ToArray();
        var browser=new Browser(BrowserKind.Editor);
        browser.Load(items);
        foreach (int size in new[]{8,9})
        {
            browser.Size=size;
            browser.Select(0);
            for (int i=0;i<items.Length+2;i++)
            {
                int n=Math.Min(i,items.Length-1);
                check(browser.Page==n/size && browser.Selected==items[n],"Scroll forward");
                browser.Select(browser.NextIndex(1));
            }
            for (int i=items.Length-1;i>=-1;i--)
            {
                int n=Math.Max(0,i);
                check(browser.Page==n/size && browser.Selected==items[n],"Scroll backward");
                browser.Select(browser.NextIndex(-1));
            }
        }
        items[0]=items[0] with { Name="Драные церимские поножи" };
        items[1]=items[1] with { Name="Драный церимский плащ",Type="BodyArmor" };
        items[2]=items[2] with { Name="Iron Wolf Helm",Type="HeadGear" };
        items[3]=items[3] with { Name="Iron Wolf Gloves",Type="Gloves" };
        items[4]=items[4] with { Name="Iron Wolf Ring",Type="Ring" };
        items[5]=items[5] with { Path="Items/North_Pants.asset" };
        items[6]=items[6] with { Path="Items/North_Gloves.asset",Type="Gloves" };
        browser.Sets=ArmorSets.Index(items);
        browser.Load(items);
        browser.Pick(FilterKind.Set,"Iron Wolf");
        check(!browser.SupportsSetFilter && browser.Choices(FilterKind.Set).Length==0 &&
            browser.Set==null && browser.Category==null && browser.Rows.Length==items.Length &&
            browser.Sets[3]=="Iron Wolf","Editor keeps tooltip data without filtering by set");
        var inventory = new Browser(BrowserKind.Inventory) { Sets=browser.Sets };
        inventory.Load(items);
        inventory.Pick(FilterKind.Set,"Iron Wolf");
        check(!inventory.SupportsSetFilter && inventory.Choices(FilterKind.Set).Length==0 &&
            inventory.Set==null && inventory.Category==null && inventory.Rows.Length==items.Length,
            "Inventory ignores set selections even with a shared tooltip index");
        inventory.Query="Iron Wolf";
        inventory.Filter();
        check(inventory.Rows.Length==3 && inventory.Rows.Contains(items[4]),"Inventory still searches item names");
        browser = new Browser(BrowserKind.Catalog) { Sets=browser.Sets };
        browser.Load(items);
        browser.Pick(FilterKind.Set,"Iron Wolf");
        check(browser.SupportsSetFilter && browser.Rows.Length==2 && !browser.Rows.Contains(items[4]),
            "Catalog retains set filtering");
        check(browser.Sets.Count==6 && browser.Choices(FilterKind.Set).Length==4,"Identify sets by name and file");
        browser.Pick(FilterKind.Set,browser.Sets[1]);
        check(browser.Rows.Length==2 && browser.Rows.Contains(items[1]),"Russian adjective agreement");
        browser.SelectCategory("Armor","Pants");
        check(browser.Rows.Single()==items[0],"Filter by slot within group");
        browser.Reset();
        check(browser.Rows.Length==22 && browser.Set==null,"Reset set");
        browser.Load(new[]{items[3]});
        browser.Pick(FilterKind.Set,"Iron Wolf");
        check(browser.Rows.Single()==items[3],"Only one piece owned");
        browser.LanguageChanged();
        check(browser.Set==null,"Changing language clears the selected catalog set");
        check(new Preferences() is {Scale:70,Key:10},"Keyboard and size defaults");
    }
}
