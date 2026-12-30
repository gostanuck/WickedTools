using WickedTools.Core;

internal static class EditorChecks
{
    internal static void Run(Action<bool,string> check)
    {
        const int unit=65536;
        var curve=HeroEdits.Curve(6,n=>n*100L*unit);
        check(curve.SequenceEqual(new long[]{0,100,300,600,1000,1500}.Select(x=>x*unit)),"Game level thresholds");
        check(HeroEdits.Curve(3,n=>0).Length==0 && HeroEdits.Curve(4,n=>long.MaxValue).Length==0,"Broken curve");
        var pools=new Pool[] { new("hp",30,60),new("sp",40,40),new("fp",1,30) };
        var details=new HeroDetails(10,99,3,curve,pools,true,Array.Empty<string>(),0);
        var h=new HeroStats(2,50*unit,1,new[]{12,10,10,10,10,10,10,10},Array.Empty<string>(),6,200*unit,details);
        check(HeroEdits.Total(h)==150*unit,"Total from active level");
        for (int n=0;n<=1600;n+=5)
        {
            long raw=(long)n*unit;
            var p=HeroEdits.Preview(h,raw);
            if (n>1500)
            {
                check(p==null,"Cannot exceed cap");
                continue;
            }
            int level=curve.Count(v=>v<=raw);
            check(p!=null && p.Level==level && p.Total==raw && p.InLevel==raw-curve[level-1] &&
                p.Difference==raw-unit*150 && p.Points==Math.Max(0,1+(level-2)*3) &&
                p.Attributes.SequenceEqual(level==1 ? Enumerable.Repeat(10,8) : h.Attributes),"XP and budget projection");
        }
        check(HeroEdits.Preview(h,300*unit-1)?.Level==2 && HeroEdits.Preview(h,300*unit)?.Level==3,"Fractional boundary");
        check(HeroEdits.ToLevel(h,3,true)==375*unit && HeroEdits.ToLevel(h,3,false)==300*unit,"Preserve fraction");
        check(HeroEdits.ToLevel(h,6,true)==1500*unit,"No XP beyond last level");
        check(HeroEdits.ToLevel(h,1,true)==25*unit && HeroEdits.ToLevel(h,1,false)==0,"Preserve fraction downwards");
        check(HeroEdits.ToLevel(h,0,true)==null && HeroEdits.ToLevel(h,7,false)==null &&
            HeroEdits.Preview(h,-1)==null,"Invalid level or XP");
        check(HeroEdits.Preview(h,100*unit) is {Level:2,InLevel:0,Points:1} &&
            HeroEdits.Preview(h,100*unit-1) is {Level:1,Points:0},"Reset XP vs crossing level boundary");
        CheckLowering(check,h);
        check(HeroEdits.SameProgress(h,h) && !HeroEdits.SameProgress(h,h with {Experience=h.Experience+1}),"XP changed");
        foreach (var invalid in new[] {h with {Level=0},h with {Level=6,Experience=0},h with {Experience=-1},
            h with {Threshold=123},h with {Experience=h.Threshold},h with {Details=null},
            h with {Details=details with {Curve=Array.Empty<long>()}},h with {Points=int.MaxValue} })
            check(HeroEdits.Preview(invalid,400*unit)==null,"Invalid XP snapshot");
        var change=new[]{-2,2,1,0,0,0,0,0};
        check(HeroEdits.CanRedistribute(h,change),"Respec with free point");
        check(HeroEdits.Matches(h,change,new[]{10,12,11,10,10,10,10,10},0),"Exact attribute projection");
        check(!HeroEdits.Matches(h,change,new[]{10,12,11,10,10,10,10,10},1),"Inconsistent points");
        foreach (var d in new[]{Array.Empty<int>(),new int[8],new[]{-3,0,0,0,0,0,0,0},
            new[]{-2,3,1,0,0,0,0,0},new[]{-1,int.MaxValue,0,0,0,0,0,0},new[]{int.MinValue,1,0,0,0,0,0,0}})
            check(!HeroEdits.CanRedistribute(h,d),"Respec guards");
        check(HeroEdits.CanRestore(h,false) && !HeroEdits.CanRestore(h with {Details=details with{Alive=false}},true),"Alive only");
        var full=h with {Details=details with{Pools=new Pool[]{new("hp",60,60),pools[1],pools[2]}}};
        check(!HeroEdits.CanRestore(full,false) && HeroEdits.CanRestore(full,true),"Focus optional");

        var original=new ItemRevision(new(123,5,new(1,2),new(9,2)),555,false,3,30,1,44,1,"before",true);
        var a=new Affix(12,30,true,300,0,"Blue",40,1000);
        var b=a with { Id=13 };
        var c=a with { Id=14 };
        var trait=new Affix(150,-1,false,0,0,"Trait");
        var sheet=new ItemSheet(original,new[]{a,b},new long[]{2,0},true,15,3,3,trait,true);
        var post=sheet with {Revision=original with{ Effects="after" }};
        var add=new ItemEdit(original,ItemChange.AddEffect,EffectId:14);
        var replace=new ItemEdit(original,ItemChange.ReplaceEffect,1,EffectId:14);
        var remove=new ItemEdit(original,ItemChange.RemoveEffect,0);
        var facet=new ItemEdit(original,ItemChange.Trait,EffectId:151);
        var roll=new ItemEdit(original,ItemChange.Quality,1,Percent:45);
        CheckBoosts(check,sheet,post,roll);
        CheckExaltation(check,sheet);
        CheckUpgradedWeapon(check,sheet);
        check(EnchantmentRules.Confirmed(add,sheet,post with{ Affixes=new[]{a,c,b} }),"Reordered add");
        check(EnchantmentRules.Confirmed(replace,sheet,post with{ Affixes=new[]{a,c} }),"Replace chosen effect");
        check(EnchantmentRules.Confirmed(remove,sheet,post with{ Affixes=new[]{b} }),"Remove one");
        check(EnchantmentRules.Confirmed(facet,sheet,post with{ Trait=trait with{Id=151} }),"Replace trait");
        check(!EnchantmentRules.Confirmed(facet,sheet,post with{ Trait=trait with{Id=151},Gems=new long[]{0,0} }),"No collateral gem changes");
        check(!EnchantmentRules.Confirmed(add,sheet,post with{ Affixes=new[]{a,b with { Quality=4 },c} }),"Preserve other rolls");
        check(!EnchantmentRules.Confirmed(replace,sheet,post with{ Affixes=new[]{a,c with{Kind="Purple"}} }),"Effect type mismatch");
        check(!EnchantmentRules.Confirmed(remove,sheet,post with{ Affixes=new[]{a} }),"Wrong removal");
        check(!EnchantmentRules.Confirmed(add,sheet,post with{Affixes=new[]{a,c,b},Revision=post.Revision with{Seed=9}}),"Instance changed");
        check(remove.Validate(sheet with{Affixes=new[]{a with{Kind="PurpleTradeoff"},b}})!=null,"Protect drawback");
        check(remove.Validate(sheet with{Affixes=new[]{a with{Exalt=1},b}})!=null,"Protect exalted enchantment");
        check(add.Validate(sheet with{MaxEffects=2})!=null && add.Validate(sheet with{CanAdd=false})!=null,"Effect cap");
        check((add with {EffectId=12}).Validate(sheet)!=null,"No duplicate ID");
        check(EnchantmentRules.Confirmed(roll,sheet,post with {Affixes=new[]{a,b with {Percent=45,Quality=EnchantmentRules.Raw(1000,45)}}}),"Confirmed quality");
        check(!EnchantmentRules.Confirmed(roll,sheet,post with {Affixes=new[]{a,b with {Percent=46,Quality=450}}}),"Reject different quality");
        foreach (ulong cap in new[]{1000UL,65536UL,ulong.MaxValue})
        {
            ulong last=0;
            for(int i=0;i<=100;i++)
            {
                ulong raw=EnchantmentRules.Raw(cap,i);
                check(raw<=cap && (i==0 || raw>last) && Math.Abs((decimal)raw*100/cap-i)<0.4m,"Roll interpolation");
                last=raw;
            }
        }
        var batch=EnchantmentRules.Combine(new[]{remove,roll,facet})!;
        check(batch.Validate(sheet)==null && EnchantmentRules.List(batch).Length==3,"Distinct slots");
        foreach (var conflict in new[]{ new[]{replace,roll},new[]{add,replace},new[]{add,add with{EffectId=100}},
            new[]{remove,remove},new[]{facet,facet},new[]{roll,batch},new[]{add,new ItemEdit(original,ItemChange.Undo)},
            new[]{roll,remove with {Original=post.Revision}} })
            check(EnchantmentRules.Combine(conflict)!.Validate(sheet)!=null,"Batch conflict");
        for (int n=0;n<=40;n++)
        {
            var heights=Enumerable.Range(0,n).Select(i=>27+i%10*21).ToArray();
            var pages=TipPages.Split(heights,642);
            check(pages.Count>0 && pages.All(p=>heights.Skip(p.Start).Take(p.Count).Sum()<=642) &&
                pages.SelectMany(p=>Enumerable.Range(p.Start,p.Count)).SequenceEqual(Enumerable.Range(0,n)),"Tooltip pagination");
        }
    }

    private static void CheckExaltation(Action<bool,string> check,ItemSheet sample)
    {
        foreach (bool weapon in new[]{true,false})
        {
            var r=sample.Revision with {Weapon=weapon};
            var a=sample.Affixes[0] with {Exalt=1,ExaltRoom=3,Ceiling=0};
            var b=sample.Affixes[1] with {Kind="Purple",ExaltRoom=2};
            var sheet=sample with {Revision=r,Affixes=new[]{a,b},ExaltTotal=1,ExaltLimit=4,CanManipulate=false};
            var edit=new ItemEdit(r,ItemChange.Exalt,0,EffectId:a.Id,ExaltSteps:3);
            var other=new ItemEdit(r,ItemChange.Exalt,1,EffectId:b.Id,ExaltSteps:2);
            var upgraded=EnchantmentRules.Preview(a,edit);
            check(edit.Validate(sheet)==null && upgraded==a with {Exalt=4},"Target one stat without changing quality");
            var after=sheet with {Revision=r with {Effects="exalted"},Affixes=new[]{upgraded,b},ExaltTotal=4};
            check(EnchantmentRules.Confirmed(edit,sheet,after),"Confirm targeted exaltation on weapon or armor");
            foreach (var invalid in new[]{after with {ExaltTotal=3},after with {Affixes=new[]{a,b with {Exalt=3}}},
                after with {Affixes=new[]{upgraded with {Quality=12},b}},after with {Affixes=new[]{upgraded,b with {Exalt=1}}},
                after with {Trait=null},after with {Gems=new long[]{0,0}}})
                check(!EnchantmentRules.Confirmed(edit,sheet,invalid),"Reject wrong or collateral exaltation");
            foreach (var bad in new[]{edit with {ExaltSteps=0},edit with {ExaltSteps=-2},edit with {ExaltSteps=4},
                edit with {Value=-1},edit with {EffectId=b.Id},edit with {Original=after.Revision},other with {ExaltSteps=3}})
                check(bad.Validate(sheet)!=null,"Exaltation requires a matching slot, revision and capacity");
            foreach (var kind in new[]{"PurpleTradeoff","Golden","Trait",""})
                check(edit.Validate(sheet with {Affixes=new[]{a with {Kind=kind},b}})!=null,"Protected effect");
            var one=edit with {ExaltSteps=1};
            check(EnchantmentRules.Combine(new[]{one,other})!.Validate(sheet)==null &&
                EnchantmentRules.Combine(new[]{edit,other})!.Validate(sheet)!=null &&
                EnchantmentRules.Combine(new[]{one,one})!.Validate(sheet)!=null &&
                EnchantmentRules.Combine(new[]{one,new ItemEdit(r,ItemChange.Quality,1,Percent:50)})!.Validate(sheet)!=null,
                "Share the item limit across distinct slots and separate exaltation from other edits");
            check(one.Validate(sheet with {ExaltTotal=4})!=null &&
                one.Validate(sheet with {Affixes=new[]{a with {ExaltRoom=0},b}})!=null,"Respect item and slot locks");

            // CanManipulateEnchantments can stay true after the first exalt.
            var locked=sheet with {CanManipulate=true,CanAdd=true,Gems=Array.Empty<long>()};
            var fresh=locked with {ExaltTotal=0,Affixes=new[]{sample.Affixes[0],b}};
            var replace=new ItemEdit(r,ItemChange.ReplaceEffect,1,EffectId:999);
            var boost=new ItemEdit(r,ItemChange.Boost,0);
            var rarity=new ItemEdit(r,ItemChange.Rarity,2);
            foreach (var blocked in new[]{replace,new ItemEdit(r,ItemChange.RemoveEffect,1),
                new ItemEdit(r,ItemChange.AddEffect,EffectId:999),new ItemEdit(r,ItemChange.Quality,1,Percent:50),rarity})
                check(blocked.Validate(fresh)==null && blocked.Validate(locked)!=null &&
                    blocked.Validate(locked with {ExaltTotal=0})!=null &&
                    blocked.Validate(fresh with {ExaltTotal=1})!=null,"Item-wide exalt lock for "+blocked.Kind);
            check(!EnchantmentRules.CanStageAddition(locked,null) &&
                !EnchantmentRules.Category(locked,ItemChange.ReplaceEffect,1,b.Kind) &&
                !EnchantmentRules.Category(locked,ItemChange.AddEffect,0,b.Kind) &&
                EnchantmentRules.Combine(new[]{boost,replace})!.Validate(locked)!=null &&
                new ItemEdit(r,ItemChange.Properties,Steps:new[]{new ItemEdit(r,ItemChange.Level,4),rarity}).Validate(locked)!=null,
                "No picker, batch or rarity bypass");
            check(boost.Validate(locked)==null && (boost with {Value=1}).Validate(locked)==null &&
                other.Validate(locked)==null && new ItemEdit(r,ItemChange.Undo).Validate(locked)==null,
                "Radiant boost, further exaltation and undo remain available");

            ItemSheet Worn(ItemSheet item) => item with {Revision=item.Revision with {Equipped=true}};
            var full=locked with {Affixes=new[]{upgraded with {ExaltRoom=0},b},ExaltTotal=4};
            var take=edit with {ExaltSteps=-2};
            var reduced=full with {Revision=after.Revision,Affixes=new[]{a with {Exalt=2},b},ExaltTotal=2};
            check(take.Validate(full)==null && EnchantmentRules.Preview(full.Affixes[0],take).Same(reduced.Affixes[0]) &&
                EnchantmentRules.Confirmed(take,full,reduced) && !reduced.CanEditEffects &&
                !EnchantmentRules.Confirmed(take,full,reduced with {ExaltTotal=3}) &&
                !EnchantmentRules.Confirmed(take,full,reduced with {Affixes=new[]{a with {Exalt=2,Quality=0},b}}),
                "Remove applied stacks at cap, preserve quality and keep lock while any remain");
            check(EnchantmentRules.Confirmed(take with {ExaltSteps=-4},full,fresh with {Revision=after.Revision}) &&
                fresh.CanEditEffects && fresh.CanChangeRarity && (take with {ExaltSteps=-5}).Validate(full)!=null &&
                (other with {ExaltSteps=-1}).Validate(full)!=null && (take with {ExaltSteps=int.MinValue}).Validate(full)!=null,
                "Removing the final stack unlocks the item without underflow");
            var transfer=EnchantmentRules.Combine(new[]{other,take})!;
            check(other.Validate(full)!=null && transfer.Validate(full)==null &&
                EnchantmentRules.ExecutionOrder(transfer.Steps!).First()==take &&
                EnchantmentRules.Combine(new[]{take with {ExaltSteps=-1},other})!.Validate(full)!=null &&
                EnchantmentRules.Combine(new[]{take,boost})!.Validate(full)!=null &&
                EnchantmentRules.Combine(new[]{take,other,boost})!.Validate(full)!=null,
                "Transfer at cap, reject overspending and mixed edits even at zero net change");
            var moved=full with {Revision=after.Revision,Affixes=new[]{a with {Exalt=2},b with {Exalt=2}}};
            check(EnchantmentRules.NeedsModifierRefresh(Worn(full),Worn(moved)) &&
                EnchantmentRules.NeedsModifierRefresh(Worn(full),Worn(reduced)) &&
                EnchantmentRules.NeedsModifierRefresh(Worn(full),Worn(fresh)),
                "Refresh equipped bonuses for transfers, partial removal and complete removal");
            foreach (var kind in new[]{"PurpleTradeoff","Golden","Trait",""})
                check(take.Validate(full with {Affixes=new[]{upgraded with {Kind=kind},b}})!=null,
                    "Cannot take stacks from protected effects");
            var worn=Worn(locked);
            check(EnchantmentRules.NeedsModifierRefresh(Worn(fresh),worn) &&
                EnchantmentRules.NeedsModifierRefresh(worn,Worn(fresh)) &&
                EnchantmentRules.NeedsModifierRefresh(worn,Worn(after)) &&
                EnchantmentRules.NeedsModifierRefresh(worn,worn with {Affixes=new[]{a,b with {Quality=400}}}),
                "Refresh equipped effects on first exalt, undo, repeat and quality boost");
            check(!EnchantmentRules.NeedsModifierRefresh(fresh,locked) &&
                !EnchantmentRules.NeedsModifierRefresh(worn,worn with {Affixes=new[]{a with {Percent=55},b}}),
                "Skip unequipped items and display-only changes");
        }
    }

    private static void CheckUpgradedWeapon(Action<bool,string> check,ItemSheet sample)
    {
        var revision=sample.Revision with { Level=16,CreationLevel=4,Rarity=2 };
        var bonus=sample.Affixes[0] with { Kind="Purple" };
        var weapon=sample with { Revision=revision,MaxEffects=5,
            Affixes=new[]{bonus,bonus with {Id=13},bonus with {Id=14,Kind="PurpleTradeoff"}} };
        var fourth=new ItemEdit(revision,ItemChange.AddEffect,EffectId:15);
        var fifth=fourth with { EffectId=16 };
        var both=EnchantmentRules.Combine(new[]{fourth,fifth})!;
        check(EnchantmentRules.CanStageAddition(weapon,null) && EnchantmentRules.CanStageAddition(weapon,fourth) &&
            both.Validate(weapon)==null && !EnchantmentRules.CanStageAddition(weapon,both),"Two free slots after upgrade");
        check(!EnchantmentRules.CanStageAddition(weapon with { CanAdd=false },null) &&
            !EnchantmentRules.CanStageAddition(weapon with { MaxEffects=3 },null),"Respect native enchantment limits");
        var four=weapon with { Revision=revision with { Effects="four" },Affixes=weapon.Affixes.Append(bonus with {Id=15}).ToArray() };
        var five=four with { Revision=revision with { Effects="five" },Affixes=four.Affixes.Append(bonus with {Id=16}).ToArray() };
        check(EnchantmentRules.Confirmed(fourth,weapon,four) && EnchantmentRules.CanStageAddition(four,null) &&
            EnchantmentRules.Confirmed(fifth with { Original=four.Revision },four,five) &&
            !EnchantmentRules.CanStageAddition(five,null),"Add fourth and fifth effects separately and stop at five");
    }

    private static void CheckLowering(Action<bool,string> check,HeroStats sample)
    {
        const long unit=65536;
        var curve=HeroEdits.Curve(30,n=>n*100*unit);
        var values=new[]{31,18,22,17,22,19,23,15};
        var max=sample with { Level=30,LevelCap=30,Threshold=0,Experience=0,Points=0,
            Attributes=values.ToArray(),Details=sample.Details! with { Curve=curve } };
        check(HeroEdits.ToLevel(max,29,true)==curve[28],"Max level has no XP fraction");
        check(HeroEdits.Preview(max,curve[29]-100*unit) is { Level:29,InLevel:2800*unit,Points:0 },
            "Quick subtraction from maximum level");
        for (int level=1;level<=30;level++)
        {
            var plan=HeroEdits.Preview(max,curve[level-1])!;
            check(plan.Level==level && plan.Points==0 && plan.Attributes.Sum(v=>v-10)==3*(level-1) &&
                plan.Attributes.Select((v,i)=>v>=10 && v<=values[i]).All(x=>x),"Fully allocated level budget");
            var after=max with {Level=level,Attributes=plan.Attributes,Threshold=level<30 ? curve[level]-curve[level-1] : 0};
            check(plan.Matches(after) && !plan.Matches(after with {Points=1}) &&
                HeroEdits.Preview(after,curve[29])?.Points==3*(30-level),"Round trip cannot duplicate points");
        }
        check(max.Attributes.SequenceEqual(values),"Preview never mutates the hero");
        var spare=max with { Points=6,Attributes=new[]{25,18,22,17,22,19,23,15} };
        check(HeroEdits.Preview(spare,curve[28]) is { Points:3 } first &&
            first.Attributes.SequenceEqual(spare.Attributes),"Take free points first");
        check(HeroEdits.Preview(spare,curve[26]) is { Points:0 } mixed &&
            mixed.Attributes.Sum()==158,"Only reclaim missing points");
        var residual=max with {Experience=50*unit};
        check(HeroEdits.Total(residual)==curve[29]+50*unit &&
            HeroEdits.Preview(residual,curve[29]) is {Level:30,InLevel:0,Points:0} &&
            HeroEdits.Preview(residual,curve[29]+51*unit)==null &&
            HeroEdits.Preview(residual,0) is {Level:1,InLevel:0},"Residual XP at cap");
        check(HeroEdits.Preview(max with {Attributes=Enumerable.Repeat(10,8).ToArray()},0)==null &&
            HeroEdits.Preview(max with {Details=max.Details! with {PerLevel=int.MaxValue}},0)==null,
            "Reject insufficient and overflowing budgets");
        check(!HeroEdits.SameProgress(max,max with {Details=max.Details! with {Minimum=9}}),
            "Changed attribute limits invalidate preview");
    }

    private static void CheckBoosts(Action<bool,string> check,ItemSheet sheet,ItemSheet post,ItemEdit roll)
    {
        var a=sheet.Affixes[0];
        ulong Step(ulong raw) => Math.Min(1000UL,raw+100);
        double Interval(ulong raw) => raw/1000d;
        BoostTarget? pending=null;
        ItemEdit? prior=null;
        for (int click=1;click<=7;click++)
        {
            pending=EnchantmentRules.NextBoost(a,pending,Step,Interval);
            var edit=new ItemEdit(sheet.Revision,ItemChange.Boost,0,Boost:pending,BeforeBoost:prior);
            prior=edit;
            var sample=EnchantmentRules.Preview(a,edit);
            check(pending?.Steps==click && sample.Percent==30+click*10 && sample.Quality==(ulong)(300+click*100),
                "Every click advances the same preview through the cap");
            check(sheet.Affixes[0].Quality==300 && EnchantmentRules.Preview(a,null)==a,
                "Preview and cancel leave the item unchanged");
            check(edit.Validate(sheet)==null && EnchantmentRules.ResolveBoost(a,pending,Step)==sample.Quality,
                "Apply reproduces the native steps in one edit");
            var after=post with { Affixes=new[]{sample,sheet.Affixes[1]} };
            check(EnchantmentRules.Confirmed(edit,sheet,after),"Confirm the exact preview");
            check(!EnchantmentRules.Confirmed(edit,sheet,after with { Affixes=new[]{sample with { Quality=sample.Quality-1 },sheet.Affixes[1]} }),
                "Reject a different raw roll even at the same displayed percent");
            check(EnchantmentRules.Combine(new[]{roll,edit})!.Validate(sheet)==null,"Boost alongside a second slot");
        }
        var draft=EnchantmentRules.Combine(new[]{prior!,roll});
        for (int remain=6;remain>=0;remain--)
        {
            draft=EnchantmentRules.UndoBoost(draft,0);
            var slot=EnchantmentRules.List(draft).FirstOrDefault(x=>x.Value==0);
            check(EnchantmentRules.Preview(a,slot).Percent==30+10*remain && EnchantmentRules.List(draft).Contains(roll),
                "Undo a single boost without touching another slot");
        }
        check(draft==roll && EnchantmentRules.UndoBoost(draft,1)==roll,"Do not undo an unrelated slider change");
        var manualBoost=roll with {Percent=55,BeforeBoost=roll};
        check(EnchantmentRules.UndoBoost(manualBoost,1)==roll,"Return to the value set before boosting");
        var single=new ItemEdit(sheet.Revision,ItemChange.Boost,0,Boost:EnchantmentRules.NextBoost(a,null,Step,Interval));
        check(EnchantmentRules.UndoBoost(single,0)==null,
            "Undo the only staged boost");
        check(EnchantmentRules.NextBoost(a,pending,Step,Interval)==null,"No boost past 100%");
        check(EnchantmentRules.ResolveBoost(a,pending,x=>x+10)==null,"Reject a changed game step");
        check(EnchantmentRules.NextBoost(a,null,x=>x,Interval)==null,"Reject a stalled step");
        check(EnchantmentRules.NextBoost(a with {CanBoost=false},null,Step,Interval)==null,"Respect native boost permissions");
        var noSlider=a with { Quality=307,Ceiling=0 };
        var first=EnchantmentRules.NextBoost(noSlider,null,Step,Interval);
        check(first==new BoostTarget(1,407,40) && EnchantmentRules.ResolveBoost(noSlider,first,Step)==407,
            "Use native boost percent and exact quality without a slider");
        check(EnchantmentRules.NextBoost(noSlider,first,Step,Interval)==new BoostTarget(2,507,50),
            "Fractional quality does not add a spurious point on the second click");
        var nearCap=a with { Percent=97,Quality=978,Boosted=100 };
        check(EnchantmentRules.NextBoost(nearCap,null,Step,Interval)==new BoostTarget(1,1000,100),
            "Last boost can be smaller than the normal step");
        check(EnchantmentRules.Preview(sheet.Affixes[1],roll).Percent==45,"Switch back to manual quality");
    }
}
