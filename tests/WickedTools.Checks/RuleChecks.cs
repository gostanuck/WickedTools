using WickedTools.Core;

internal static class RuleChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var prev = Preferences.Parse("{\"Schema\":1,\"Scale\":75,\"Settings\":{\"Master\":true,\"Experience\":true,\"Xp\":3,\"Wear\":true,\"WearPercent\":50}}");
        check(prev.Scale==75 && prev.Applied==new Rules(true,true,3,true,50),"0.6.1 configuration");
        var rules = new Rules(true,true,1.25,true,35,true,2,1,3,4,true,25,true,60,250,true,45,150);
        var exported = new Preferences(Settings:rules);
        check(Preferences.Parse(exported.Export())==exported,"Rule round trip");
        foreach (var effect in Enum.GetValues<Effect>())
        {
            check(!new Rules().Needs(effect) && rules.Needs(effect),"Default and active "+effect);
            var off=rules with { Master=false };
            check(!off.Needs(effect) && off.Scale(effect,10)==10,"Master off "+effect);
            check(rules.Scale(effect,-100)==-100 && rules.Scale(effect,0)==0,"Nonpositive "+effect);
            foreach (var n in new[] {1L,33L,65536L,long.MaxValue/3,long.MaxValue})
            {
                decimal calc=decimal.Round(n*(decimal)rules.Rate(effect)/100,0,MidpointRounding.AwayFromZero);
                check(rules.Scale(effect,n)==(calc>long.MaxValue ? n : (long)calc),"Overflow guard "+effect);
            }
        }
        foreach (var bad in new[] { rules with { Xp=0.3 },rules with { Xp=10.25 },rules with { Xp=double.NaN },
            rules with { Harvest=0 },rules with { Rare=11 },rules with { Ingredients=-1 },rules with { Materials=11 },
            rules with { Recovery=105 },rules with { Healing=525 },rules with { Cost=101 },rules with { Damage=205 },
            rules with { Price=0 },rules with { Price=25,Damage=7 } })
            check(!bad.Valid && bad.Gain(100)==100 && bad.Reagent(10)==10 && bad.Multiplier("Resources")==1,"Invalid rule");
        for (int i=0;i<=40;i++)
            check((rules with { Xp=i/4d }).Gain(65536)==16384L*i,"XP quarter");
        check(rules.Scale(Effect.Healing,100)==250 && rules.Scale(Effect.Damage,100)==60,"Health pair");
        check(rules.Scale(Effect.Recovery,100)==150 && rules.Scale(Effect.Cost,100)==45,"Stamina pair");
        for (int price=5;price<=100;price+=5)
        foreach (int n in new[] { 1,2,3,4,7,100,101,int.MaxValue })
            check((rules with { Price=price }).Reagent(n)==(int)Math.Ceiling(n*(decimal)price/100),"Recipe rounding");
        check((rules with { Crafting=false }).Reagent(7)==7,"Inactive recipe");
        check(rules.Bonus("Ingredients",2,3,99)==4 && rules.Bonus("Resources",2,3,99)==0,"Override");
        check(rules.Bonus("HighQualityResources",2,5,7)==2 && rules.Bonus("Seeds",1,4,99)==1,"Capacity");
        check(rules.Bonus("Money",2,4,99)==0 && rules.Bonus("QuestItem",1,4,99)==0,"Other types");
        check(rules.Bonus("Ingredients",5,4,99)==0 && rules.Bonus("Seeds",4,4,4)==0,"Missing space");
        check(rules.Bonus("HighQualityResources",int.MaxValue-1,int.MaxValue-1,int.MaxValue)==1,"Bonus overflow");
        check((rules with { Harvest=1 }).Needs(Effect.Resources),"Category can be active alone");
        var samples=new RuleSamples();
        samples.Record(Effect.Cost,50,40);
        samples.Record(Effect.Cost,60,48);
        check(samples.Read(Effect.Cost)==new Sample(2,60,48) && samples.Read(Effect.Recovery)==default,"Only latest sample for each rule");
        var queue=new HarvestQueue();
        var item=new HarvestItem(5,new(16,2),42,3,2);
        queue.Enqueue(item);
        queue.Enqueue(item);
        check(queue.Pending && queue.Take(5).Length==0,"Wait for next frame");
        check(queue.Take(6).Single()==item && !queue.Pending && queue.Take(6).Length==0,"No repeated credit");
        queue.Enqueue(item);
        check(!queue.Pending,"Old event");
        queue.Enqueue(item with { Frame=8 });
        check(queue.Take(10).Length==0 && !queue.Pending,"Expired event");
        queue.Enqueue(item with { Frame=11,Count=1 });
        check(!queue.Pending,"Reject over-credit");
        for (int i=1;i<=50;i++) queue.Enqueue(item with { Frame=12,Item=new(i,1) });
        check(queue.Take(13).Length==32,"Limit pending stacks");
        var key=new StackKey(900,1,new(12,9),new(8,2));
        var owner=new LocalTarget(key.Session,key.Player,key.Hero);
        var first=new DiscardEntry(key,250,3,1,"White","Resources","Resources",99,700);
        var next=first with { Key=key with { Item=new(10,1) },Count=6 };
        ItemRow Row(DiscardEntry e) => new(e.Id,"A","",e.Category,e.Type,e.Rarity,99,e.Count,e.Level,
            Instance:e.Key.Item,Discard:e);
        var a=Row(first);
        var b=Row(next);
        Snapshot Bag(params ItemRow[] rows) => new(rows,"");
        var before=Bag(a,b);
        var one=new[] { first };
        check(DiscardRules.Validate(owner,one,before) && DiscardRules.Validate(owner,new[] { next,first },before),"Distinct instances");
        check(!DiscardRules.Validate(owner,Array.Empty<DiscardEntry>(),before) &&
            !DiscardRules.Validate(owner,new[] { first,first },before),"Empty or duplicate");
        foreach (var wrong in new[] { owner with { Player=2 },owner with { Session=901 },owner with { Hero=new(12,8) } })
            check(!DiscardRules.Validate(wrong,one,before),"Foreign selection");
        foreach (var changed in new[] { a with { Equipped=true },a with { RealmItem=true },a with { Count=0 },a with { Count=4 },
            a with { Id=55 },a with { Rarity="Gold" },a with { Level=2 },a with { Discard=null },
            Row(first with { Seed=5 }),Row(first with { Changed=17 }),Row(first with { Key=key with { Item=new(8,3) } }) })
            check(!DiscardRules.Validate(owner,one,Bag(changed,b)),"Stale selection");
        foreach (var protectedItem in new[] { first with { Rarity="Gold" },first with { Category="Realm" },
            first with { Type="QuestItem" },first with { Type="Key" },first with { Type="Money" },first with { Type="Readable" } })
            check(!DiscardRules.Eligible(Row(protectedItem)),"Protected");
        check(!DiscardRules.Validate(owner,one,before with { Skipped=1 }),"Incomplete scan");
        var removed=new HashSet<EntityId>{key.Item};
        check(DiscardRules.Confirm(before,Bag(b),removed),"Exact removal");
        check(DiscardRules.Confirm(before,Bag(a with { Count=0 },b),removed),"Pending destruction");
        foreach (var after in new[] { before,Bag(a),Bag(),Bag(b with { Count=1 }),Bag(b,b),Bag(b with { Equipped=true }),
            Bag(a with { Count=0 },a with { Count=0 },b),Bag(b with { Level=9 }),Bag(b) with { Skipped=1 } }) check(!DiscardRules.Confirm(before,after,removed),"Unconfirmed removal");
    }
}
