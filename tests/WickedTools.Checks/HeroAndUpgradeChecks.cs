using WickedTools.Core;

internal static class HeroAndUpgradeChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var owner=new LocalTarget(21,1,new(7,4));
        var key=new StackKey(owner.Session,owner.Player,owner.Hero,new(88,3));
        foreach (bool equipped in new[]{false,true})
        foreach (int grade in new[]{0,1,2,3})
        {
            var r=new ItemRevision(key,32,equipped,16,30,grade,42,6,"raw",true,grade==3);
            var s=new ItemSheet(r,new[]{new Affix(77,81,false)},new long[]{800},true,259.558f,30f,
                WeaponValues:new[]{1.2f,0f,12f,1f,.1f,2f});
            var level=PropertyRules.Stage(s,null,ItemChange.Level,30)!;
            var up=s with {Revision=r with {Level=30},Power=345.25f};
            check(PropertyRules.ValidUpgrade(s,up,level),"Valid instance upgrade");
            check(PropertyRules.ValidUpgrade(s,up with {Weight=32},level),"Game may change mass with level");
            foreach (var invalid in new[]{up with {Revision=up.Revision with {Seed=123}},up with {Weight=float.NaN},
                up with {Power=float.PositiveInfinity},up with {Power=-1},up with {Gems=new long[]{0}},
                up with {Affixes=Array.Empty<Affix>()},up with {Revision=up.Revision with {Level=29}}})
                check(!PropertyRules.ValidUpgrade(s,invalid,level),"Wrong upgrade rejected");
            foreach (var (kind,value) in new[]{(ItemChange.Power,10000f),(ItemChange.Power,260f),
                (ItemChange.Weight,.01f),(ItemChange.Weight,31f),(ItemChange.CritDamage,10000f),
                (ItemChange.PoiseDamage,10000f),(ItemChange.Stagger,10000f)})
            {
                check(PropertyRules.GameCalculated(r,kind) && !PropertyRules.CanAdjust(s,kind),"Read-only weapon field");
                check(PropertyRules.StageTarget(s,level,kind,value)==level,"Number cannot displace level");
                check(PropertyRules.Stage(s,null,kind,1)==null,"No increment on derived weapon stat");
                var direct=new ItemEdit(r,kind,Expected:s.Stat(kind),Target:value);
                check(direct.Validate(s)!=null && (direct with {Value=1,Target=null}).Validate(s)!=null,
                    "No raw target or relative request");
                check(new ItemEdit(r,ItemChange.Properties,Steps:new[]{level,direct}).Validate(s)!=null,
                    "No weapon override in batch");
            }
            var baseValue=new WeaponReadout(s.Power,s.Weight);
            var target=new WeaponReadout(up.Power,up.Weight);
            WeaponReadout Example(int n)=>n==16 ? baseValue : target;
            check(WeaponReadout.Preview(s,30,Example)==target,"Preview calibrated against current item");
            check(WeaponReadout.Preview(s with {Power=259},30,Example)==null,"Unknown damage modifier");
            check(WeaponReadout.Preview(s with {Weight=29},30,Example)==null,"Unknown weight modifier");
            check(WeaponReadout.Preview(s,30,n=>n==16 ? baseValue : new(float.NaN,3))==null,"No invalid prediction");
            foreach (var n in new[]{0,5,16,31,10000})
                check(WeaponReadout.Preview(s,n,_=>throw new Exception("Invalid preview call"))==null,"Level outside bounds");
            check(WeaponReadout.Preview(s with {Revision=r with {CanUpgrade=false}},30,Example)==null,"Fixed item");
            check(!PropertyRules.UnchangedWeaponStats(s,s with {Power=260}) &&
                !PropertyRules.UnchangedWeaponStats(s,s with {Weight=1}),"Detect unrequested power or weight");
        }

        var h=new HeroStats(30,0,0,new[]{31,18,22,17,22,19,23,15},Array.Empty<string>(),30,0,
            new(10,99,3,Array.Empty<long>(),Array.Empty<Pool>(),true,Array.Empty<string>(),0));
        var zero=new int[8];
        check(HeroEdits.AttributeTarget(h,zero,0,99,true)==31,"No points available");
        var nine=new[]{-9,0,0,0,0,0,0,0};
        check(HeroEdits.CanRedistribute(h,nine,out int refund) && refund==9,
            "Return nine points without spending them");
        nine[1]=9;
        check(HeroEdits.IsRedistribution(nine) && HeroEdits.CanRedistribute(h,nine,out int remaining) &&
            remaining==0 && HeroEdits.Matches(h,nine,new[]{22,27,22,17,22,19,23,15},remaining),
            "Move nine points at zero balance");
        nine[1]=10;
        check(!HeroEdits.CanRedistribute(h,nine) &&
            HeroEdits.CanRedistribute(h with {Points=1},nine,out int mixed) && mixed==0,
            "Only a tenth point requires an unspent attribute point");
        check(!HeroEdits.IsRedistribution(new[]{0,1,0,0,0,0,0,0}),"Ordinary spending stays separate");
        for (int from=0;from<8;from++)
        for (int to=0;to<8;to++)
        {
            if (from==to) continue;
            var delta=new int[8];
            delta[from]=-5;
            check(HeroEdits.AttributeTarget(h,delta,to,99,true)==h.Attributes[to]+5,"Refund increases budget");
            delta[to]=5;
            var values=h.Attributes.Select((a,i)=>a+delta[i]).ToArray();
            check(HeroEdits.CanRedistribute(h,delta) && HeroEdits.Matches(h,delta,values,0),"Transfer with zero spare");
            check(!HeroEdits.Matches(h,delta,values,1),"No extra stat points");
            delta[to]++;
            check(!HeroEdits.CanRedistribute(h,delta),"No overspend");
        }
        var reset=h.Attributes.Select(x=>10-x).ToArray();
        check(HeroEdits.CanRedistribute(h,reset) && HeroEdits.Matches(h,reset,Enumerable.Repeat(10,8).ToArray(),87),
            "Level 30 full refund keeps 87 points");
        check(!HeroEdits.CanRedistribute(h with { Points=int.MaxValue },reset),"No overflow on refund");
        check(!HeroEdits.CanRedistribute(h with { Attributes=new[]{9,18,22,17,22,19,23,15} },reset),"Invalid source");

        var empty=new RuneSlot(0,true,false,false);
        var full=new RuneSlot(44,true,false,true);
        var installed=new RuneSlot(55,true,false,true);
        var slots=new[]{full,empty,new RuneSlot(0,false,false,false),new RuneSlot(32,true,true,true)};
        var rune=new RuneEdit(owner,slots,1,55);
        check(rune.Matches(owner,slots),"Install on open slot");
        foreach (var i in new[]{-1,2,3,4})
            check(!(rune with {Index=i}).Matches(owner,slots),"No locked or invalid slot");
        check(!(rune with {Id=44}).Matches(owner,slots) && !(rune with {Id=0}).Matches(owner,slots),"No duplicates or empty ID");
        check(!rune.Matches(owner with {Session=2},slots) && !rune.Matches(owner with {Player=2},slots) &&
            !rune.Matches(owner with {Hero=new(7,5)},slots),"Session, player, and hero binding");
        check(!rune.Matches(owner,slots.Reverse().ToArray()),"Stale slot snapshot");
        check(!(full with {Extractable=false}).Editable,"Nonextractable rune protected");
        check(!rune.Confirmed(new[]{empty,installed,slots[2],slots[3]}),"Other slots cannot change");

        var locked=empty with { Unlocked=false };
        var closed=new[]{full,empty,locked,locked};
        foreach (int index in new[]{2,3})
        {
            var unlock=new RuneEdit(owner,closed,index,0,RuneOperation.Unlock);
            var opened=closed.ToArray();
            opened[index]=empty;
            check(unlock.Matches(owner,closed) && unlock.Confirmed(opened),"Open requested utility slot "+index);
            check(!unlock.Matches(owner,opened) && !unlock.Matches(owner with {Session=2},closed) &&
                !unlock.Confirmed(closed) && !unlock.Confirmed(new[]{full,empty,empty,empty}),
                "Unlock validates owner and only one slot changes");
            check(!(unlock with { Id=55 }).Matches(owner,closed) &&
                !(locked with {Fixed=true}).CanOpen(index) && !(locked with {Id=44}).CanOpen(index),
                "Unlock cannot overwrite fixed or occupied slots");
            check((rune with {Before=opened,Index=index}).Matches(owner,opened),"Install after unlocking");
        }
        check(!locked.CanOpen(0) && !locked.CanOpen(1) && !locked.CanOpen(4),"Only slots three and four can open");

        var layout=new[]{full,installed,empty,locked};
        var remove=new RuneEdit(owner,layout,0,0,RuneOperation.Remove);
        var extract=remove with {Operation=RuneOperation.Extract};
        var extracted=new[]{empty,installed,empty,locked};
        check(extract.ConfirmedExtraction(extracted,2,3) && extract.ConfirmedExtraction(extracted,0,1) &&
            !remove.ConfirmedExtraction(extracted,0,1),"Only extraction returns one rune to the bag");
        check(!extract.ConfirmedExtraction(extracted,2,2) && !extract.ConfirmedExtraction(extracted,2,4) &&
            !extract.ConfirmedExtraction(layout,2,3) && !extract.ConfirmedExtraction(new[]{empty,empty,empty,locked},2,3),
            "Verify the exact inventory delta and all slots after extraction");
        check(!extract.Matches(owner,extracted) && !extract.Matches(owner with {Session=2},layout) &&
            !(extract with {Index=2}).Matches(owner,layout) && !(extract with {Id=55}).Matches(owner,layout) &&
            !(extract with {Destination=1}).Matches(owner,layout),"Reject stale, empty or redirected extraction");
        check(!extract.TryChange(owner,()=>layout,()=>throw new Exception("Slot-only extraction"),
            ()=>throw new Exception("Slot-only rollback")),"Extraction requires inventory verification");
        var swap=remove with { Operation=RuneOperation.Transfer,Destination=1 };
        var move=swap with { Destination=2 };
        check(remove.Confirmed(new[]{empty,installed,empty,locked}),"Remove only the selected rune");
        check(move.Confirmed(new[]{empty,installed,full,locked}),"Move into an open slot");
        check(swap.Confirmed(new[]{installed,full,empty,locked}),"Exchange both runes");
        check(!swap.Confirmed(new[]{installed,installed,empty,locked}) &&
            !move.Confirmed(new[]{full,installed,full,locked}) &&
            !remove.Confirmed(new[]{empty,empty,empty,locked}),"Reject loss or duplication");
        foreach (int destination in new[]{-1,0,3,4})
            check(!(swap with { Destination=destination }).Matches(owner,layout),"Invalid rune destination");
        foreach (var blocked in new[]{locked,full with {Fixed=true},full with {Extractable=false}})
        {
            var protectedSlots=new[]{blocked,installed,empty,locked};
            check(!(remove with {Before=protectedSlots}).Matches(owner,protectedSlots) &&
                !(extract with {Before=protectedSlots}).Matches(owner,protectedSlots) &&
                !(swap with {Before=protectedSlots,Index=1,Destination=0}).Matches(owner,protectedSlots),
                "No edits to a protected source or destination");
        }
        foreach (var operation in new[]{remove,swap,move})
        {
            var copy=layout.ToArray();
            bool touched=false;
            check(!operation.TryChange(owner with {Session=2},()=>copy,()=>touched=true,()=>touched=true) &&
                !touched,"No write on a different session");
            copy[1]=empty;
            check(!operation.TryChange(owner,()=>copy,()=>touched=true,()=>touched=true) && !touched,
                "Stale rune layout cannot be edited");
            copy=layout.ToArray();
            check(!operation.TryChange(owner,()=>copy,()=>{copy[0]=empty;return false;},
                ()=>layout.CopyTo(copy,0)) && copy.SequenceEqual(layout),"Restore after a rejected rune edit");
            check(!operation.TryChange(owner,()=>copy,()=>{copy[1]=empty;return true;},
                ()=>layout.CopyTo(copy,0)) && copy.SequenceEqual(layout),"Restore on failed slot verification");
            check(operation.TryChange(owner,()=>copy,()=>
            {
                int target=operation.Destination;
                if (target<0) copy[0]=empty;
                else (copy[0],copy[target])=(copy[target],copy[0]);
                return true;
            },()=>throw new Exception("Unexpected rollback")),"Commit a verified rune edit");
        }

        var replacement=rune with {Index=0};
        RuneEdit ForWeapon(RuneEdit edit)=>edit with { Before=edit.Before.Select(slot=>slot with {Weapon=true}).ToArray() };
        var builtIn=full with {Fixed=true,Extractable=false,Weapon=true};
        var ordinary=installed with {Weapon=true,Overwritten=true};
        var open=empty with {Weapon=true};
        var shut=locked with {Weapon=true};
        var weaponSlots=new[]{builtIn,ordinary,open,shut};
        var exchange=new RuneEdit(owner,weaponSlots,0,0,RuneOperation.Transfer,1);
        check(exchange.Confirmed(new[]{ordinary,builtIn,open,shut}) &&
            (exchange with {Destination=2}).Confirmed(new[]{open,ordinary,builtIn,shut}),
            "A non-extractable weapon rune can be swapped or moved");
        check(!(exchange with {Destination=3}).Matches(owner,weaponSlots) &&
            !(exchange with {Destination=0}).Matches(owner,weaponSlots) &&
            !exchange.Confirmed(new[]{ordinary,builtIn,shut,open}) &&
            !exchange.Confirmed(new[]{ordinary,ordinary,open,shut}) &&
            !exchange.Matches(owner,new[]{builtIn,ordinary with {Overwritten=false},open,shut}),
            "Reject locked, identical, stale, duplicated and collateral weapon moves");
        check(builtIn.Editable && ordinary.Editable && shut.CanOpen(0) && !locked.CanOpen(0) &&
            !(builtIn with {Weapon=false}).Editable && !(shut with {Fixed=true}).Editable,
            "Only occupied weapon slots allow built-in extraction");
        var returnBuiltIn=new RuneEdit(owner,weaponSlots,0,0,RuneOperation.Extract);
        var replaceBuiltIn=new RuneEdit(owner,weaponSlots,0,88);
        var freed=new[]{open,ordinary,open,shut};
        var replaced=new[]{ordinary with {Id=88},ordinary,open,shut};
        foreach (var original in new[]{builtIn,builtIn with {Unlocked=false},builtIn with {Fixed=false},
            builtIn with {Extractable=true},builtIn with {Overwritten=true}})
        {
            var initial=new[]{original,ordinary,open,shut};
            var take=returnBuiltIn with {Before=initial};
            var put=replaceBuiltIn with {Before=initial};
            check(take.ConfirmedBuiltIn(freed,0,1) && put.ConfirmedBuiltIn(replaced,3,4),
                "Built-in rune leaves one open slot or the verified replacement and returns one item");
            check(!take.ConfirmedBuiltIn(freed,2,2) && !put.ConfirmedBuiltIn(replaced,2,4) &&
                !take.ConfirmedBuiltIn(initial,0,1) && !put.ConfirmedBuiltIn(freed,0,1) &&
                !take.ConfirmedBuiltIn(new[]{shut,ordinary,open,shut},0,1) &&
                !put.ConfirmedBuiltIn(new[]{replaced[0],open,open,shut},0,1) &&
                !(put with {Id=ordinary.Id}).Matches(owner,initial) &&
                !(take with {Operation=RuneOperation.Remove}).Matches(owner,initial),
                "Reject loss, duplication, stale or collateral changes and destructive removal");
        }
        var weaponUnlock=new RuneEdit(owner,weaponSlots,3,0,RuneOperation.Unlock);
        check(weaponUnlock.Confirmed(new[]{builtIn,ordinary,open,open}),"Only unlock selected empty weapon slot");
        foreach (bool equipped in new[]{true,false})
        {
            var weapon=new ItemRevision(key,32,equipped,16,30,1,42,6,"raw",true);
            var sheet=new ItemSheet(weapon,Array.Empty<Affix>(),Array.Empty<long>(),false,36,8);
            var install=new ItemEdit(weapon,ItemChange.WeaponRune,Rune:ForWeapon(rune));
            foreach (var valid in new[]{ForWeapon(rune),ForWeapon(replacement),ForWeapon(extract),ForWeapon(move),
                ForWeapon(swap),exchange,weaponUnlock,returnBuiltIn,replaceBuiltIn,ForWeapon(rune with {Index=3})})
                check((install with {Rune=valid}).Validate(sheet)==null,"Weapon accepts a valid rune operation");
            foreach (var invalid in new[]{ForWeapon(remove),move,swap,ForWeapon(rune with {Index=2}),
                ForWeapon(rune with {Id=44}),ForWeapon(rune with {Owner=owner with {Player=2}}),
                weaponUnlock with {Index=0},exchange with {Destination=3}})
                check((install with {Rune=invalid}).Validate(sheet)!=null,"Reject invalid weapon rune operation");
            var armor=weapon with {Weapon=false};
            check((install with {Original=armor}).Validate(sheet with {Revision=armor})!=null &&
                (install with {Rune=null}).Validate(sheet)!=null,"Weapon rune needs a weapon and a snapshot");
            check(install.Validate(sheet with {Revision=weapon with {Key=key with {Item=new(88,4)}}})!=null &&
                install.Validate(sheet with {Revision=weapon with {Equipped=!equipped}})!=null,
                "Weapon rune cannot target another instance or changed equipment");
        }
        check(!replacement.TryInstall(owner,()=>slots,_=>false,()=>throw new Exception("Full bag"),
            ()=>throw new Exception("Unexpected write"),()=>throw new Exception("Unexpected clear")) &&
            slots[0]==full,"Rejected extraction keeps the original rune equipped");
        check(!replacement.TryChange(owner,()=>slots,()=>throw new Exception("Skipped extraction"),
            ()=>throw new Exception("Unexpected rollback")),"Cannot overwrite an occupied slot directly");
        check(!replacement.TryInstall(owner,()=>closed,_=>throw new Exception("Stale extraction"),
            ()=>true,()=>true,()=>{}),"Changed slots block extraction before any write");
        foreach (int i in new[]{0,1})
        foreach (string mode in new[]{"install","blocked","wrong","unassigned","exception"})
        {
            var change=rune with {Index=i};
            var live=slots.ToArray();
            bool committed=false;
            int restored=0,returned=0;
            try
            {
                committed=change.TryInstall(owner,()=>live,removal=>
                    {
                        check(removal.Matches(owner,live) && removal.Before[removal.Index].Id==44,
                            "Extract only the old rune from the selected slot");
                        live[i]=empty;
                        returned++;
                        return removal.ConfirmedExtraction(live,2,2+returned);
                    },()=>live[i]==empty && mode!="blocked",
                    ()=> { live[i]=mode=="wrong" ? installed with {Id=88} : installed;
                        if (mode=="exception") throw new InvalidOperationException("test");
                        return mode!="unassigned"; },
                    ()=>{ live[i]=empty; restored++; });
            }
            catch (InvalidOperationException e) when (e.Message=="test" && mode=="exception") { }
            var vacant=slots.ToArray();
            vacant[i]=empty;
            check(returned==(i==0 ? 1 : 0) && committed==(mode=="install") &&
                (committed ? restored==0 && change.Confirmed(live) :
                    restored==(mode=="blocked" ? 0 : 1) && live.SequenceEqual(vacant)),
                "Install or leave the original in the bag exactly once "+mode);
        }
    }
}
