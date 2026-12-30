using WickedTools.Core;

internal static class UniqueChecks
{
    internal static void Run(Action<bool,string> check)
    {
        foreach (bool weapon in new[]{true,false})
        foreach (var (grade,unique) in new[]{(3,true),(3,false),(2,true)})
        {
            var revision=new ItemRevision(new(1,1,new(2,1),new(88,3)),32,true,9,30,grade,42,6,"orig",weapon,unique);
            var perk=new Affix(124,73,false,879,2,unique ? "Golden" : "Gold",Ceiling:1200);
            var second=new Affix(987,50,true,815,0,"Blue",75,1000);
            var trait=new Affix(738,0,false,576,0,"Trait");
            var originalGem=new SocketEffect(71,199,141,2);
            var s=new ItemSheet(revision,new[]{perk,second},new long[]{0,71},true,77,12,4,trait,true,
                new SocketEffect?[]{null,originalGem});
            var level=new ItemEdit(revision,ItemChange.Level,30);
            var up=s with {Revision=revision with {Level=30}};
            var power=new ItemEdit(revision,ItemChange.Power,2,Expected:s.Power);
            var weight=new ItemEdit(revision,ItemChange.Weight,-1,Expected:s.Weight);
            var group=new ItemEdit(revision,ItemChange.Properties,Steps:new[]{level,power,weight});
            check(level.Validate(s)==null,"Protected upgrade remains available");
            foreach (var edit in new[]{power,weight,group})
                check((edit.Validate(s)!=null)==weapon,"No direct weapon damage/weight, including combined edits");
            check(UniqueRules.Preserved(level,s,up) &&
                (weapon ? PropertyRules.ValidUpgrade(s,up with {Power=79,Weight=11},level) :
                    UniqueRules.Preserved(group,s,up with {Power=79,Weight=11})), "Keep enchantments on upgrade");
            check(UniqueRules.Preserved(level,s,up with {Affixes=new[]{perk with { Percent=75 },second}}),
                "Displayed strength can scale");
            check(!UniqueRules.Preserved(level,s,up with {Revision=up.Revision with {Effects="changed"}}),"Raw effects changed");
            check((level with {Value=31}).Validate(s)!=null && (level with {Value=5}).Validate(s)!=null,"Level bounds");
            var locked=revision with {CanUpgrade=false,CanUseGems=false};
            var noSupport=s with { Revision=locked };
            check((level with {Original=locked}).Validate(noSupport)!=null &&
                ((power with {Original=locked}).Validate(noSupport)!=null)==weapon,
                "Independent upgrade permission");
            check(new ItemEdit(locked,ItemChange.Socket,0,88,EffectId:344).Validate(noSupport)!=null &&
                new ItemEdit(locked,ItemChange.Clear,1).Validate(noSupport)!=null,"No gem permission");
            var rarity=new ItemEdit(revision,ItemChange.Rarity,1);
            var empty=s with {Gems=new long[2],SocketEffects=new SocketEffect?[2]};
            check(rarity.Validate(empty)!=null && (group with { Steps=new[]{level,rarity} }).Validate(empty)!=null,
                "No downgrade or hidden rarity request");
            foreach (var op in new[]{ItemChange.RemoveEffect,ItemChange.ReplaceEffect,ItemChange.Boost})
                check(new ItemEdit(revision,op,0,EffectId:111).Validate(s)!=null,"Keep signature effect "+op);
            var quality=new ItemEdit(revision,ItemChange.Quality,0,Percent:91);
            var alter=new ItemEdit(revision,ItemChange.Trait,EffectId:315);
            var batch=EnchantmentRules.Combine(new[]{quality,alter})!;
            var stronger=perk with { Quality=EnchantmentRules.Raw(perk.Ceiling,91),Percent=91 };
            var improved=s with { Revision=revision with {Effects="new"},Affixes=new[]{ stronger,second } };
            var combined=improved with { Trait=trait with { Id=315 } };
            check(quality.Validate(s)==null && UniqueRules.Preserved(quality,s,improved),"Edit golden quality without native ember");
            check(!UniqueRules.Preserved(quality,s,improved with { Affixes=new[]{stronger with { Id=4 },second} }),
                "No switching a signature effect");
            check(!UniqueRules.Preserved(quality,s,combined) && !UniqueRules.Preserved(alter,s,combined),"No implicit second edit");
            check(batch.Validate(s)==null && UniqueRules.Preserved(batch,s,combined),"Quality and trait together");
            check(!UniqueRules.Preserved(batch,s,combined with {Affixes=new[]{stronger with {Exalt=1},second}}) &&
                !UniqueRules.Preserved(batch,s,combined with {SocketEffects=null}),"Keep exaltation and gem data");
            check(!UniqueRules.Preserved(batch,s,combined with {Revision=combined.Revision with {Rarity=0}}),"Keep rarity");
            var replaced=combined with {Affixes=s.Affixes};
            check(alter.Validate(s)==null && EnchantmentRules.Category(s,ItemChange.Trait,0,"Trait") &&
                UniqueRules.Preserved(alter,s,replaced),"Replace trait only");
            check(!UniqueRules.Preserved(alter,s,replaced with {Trait=trait with {Id=315,Quality=777}}),"Trait retains quality");
            check(!UniqueRules.Preserved(alter,s,replaced with {Trait=trait with {Id=315,Exalt=1}}),"Trait retains exaltation");
            check((alter with {EffectId=trait.Id}).Validate(s)!=null && (alter with {EffectId=perk.Id}).Validate(s)!=null,
                "Reject duplicate or unchanged trait");
            check(alter.Validate(s with { Trait=null,HasTraitSlot=true })==null &&
                alter.Validate(s with { Trait=null,HasTraitSlot=false })!=null,"Only use real trait slots");
            check(quality.Validate(s with {Affixes=new[]{perk with {Ceiling=0}}})!=null &&
                (quality with {Percent=101}).Validate(s)!=null,"Only verified quality range");
            check(UniqueRules.Preserved(new(combined.Revision,ItemChange.Undo),combined,s,true),
                "Undo a confirmed quality and trait edit");
            var target=PropertyRules.StageTarget(s,null,ItemChange.Power,246.25f);
            target=PropertyRules.StageTarget(s,target,ItemChange.Weight,2.5f);
            check(weapon ? target==null : target?.Validate(s)==null && target?.Steps?.Length==2 && target.Validate(s with {Power=4})!=null,
                "Typed stat values and stale check");
            var stats=s with { WeaponValues=new[]{14f,3f,19f,4f,.15f,2f} };
            for(var kind=ItemChange.PoiseDamage;kind<=ItemChange.CritDamage;kind++)
                target=PropertyRules.StageTarget(stats,target,kind,1.5f);
            check(target?.Steps?.Length==(weapon ? 3 : 2) && target.Validate(stats)==null,
                "Additional values are weapon specific");
            check(!weapon || target!.Validate(stats with {WeaponValues=null})!=null,"Lost stats invalidate the draft");
            var zero=stats with {WeaponValues=new float[6]};
            var zeroEdit=PropertyRules.StageTarget(zero,null,ItemChange.CritChance,.35f);
            check(weapon ? zeroEdit!=null && zeroEdit.Validate(zero)==null : zeroEdit==null,
                "Existing zero-valued weapon stat can be edited but armor gets no weapon stats");

            var socket=new ItemEdit(revision,ItemChange.Socket,0,88,EffectId:344);
            var inserted=s with {Revision=revision with {Effects="socketed"},Gems=new long[]{88,71},
                SocketEffects=new SocketEffect?[]{new(88,344,989,0),originalGem}};
            check(socket.Validate(s)==null && UniqueRules.Preserved(socket,s,inserted),"Compatible gem can be added");
            check((socket with { Value=1 }).Validate(s)!=null && (socket with { Value=2 }).Validate(s)!=null,
                "Occupied and missing slots blocked");
            var clear=new ItemEdit(inserted.Revision,ItemChange.Clear,0);
            check(clear.Validate(inserted)==null && UniqueRules.Preserved(clear,inserted,s),"Clear exactly one gem");
            foreach (var bad in new[]{
                inserted with {Revision=inserted.Revision with {Seed=43}},
                inserted with {Revision=inserted.Revision with {Rarity=0}},
                inserted with {Revision=inserted.Revision with {Level=20}},
                inserted with {Revision=inserted.Revision with {Id=30}},
                inserted with {Revision=inserted.Revision with {Equipped=false}},
                inserted with {Affixes=new[]{second,perk}},
                inserted with {Affixes=new[]{second}},
                inserted with {Affixes=new[]{perk with {Quality=877},second}},
                inserted with {Affixes=new[]{perk with {Exalt=0},second}},
                inserted with {Trait=null},
                inserted with {Trait=trait with {Id=5}},
                inserted with {Gems=new long[]{88,0}},
                inserted with {Gems=new long[]{88}},
                inserted with {SocketEffects=null},
                inserted with {SocketEffects=new SocketEffect?[]{new(88,0,989,0),originalGem}},
                inserted with {SocketEffects=new SocketEffect?[]{new(88,344,989,0),originalGem with {Quality=1}}}
            }) check(!UniqueRules.Preserved(socket,s,bad),"Reject changed identity, perk or other socket");
            var undo=new ItemEdit(inserted.Revision,ItemChange.Undo);
            check(undo.Validate(inserted)==null && UniqueRules.Preserved(undo,inserted,s) &&
                !UniqueRules.Preserved(undo,inserted,s with {Trait=null}),"Undo must preserve innate effects");
            check(socket.Validate(inserted)!=null && power.Validate(up)!=null,"Reject stale edits");
        }
        foreach(string input in new[] {"2.5","2,5","2.500"})
            check(PropertyRules.TryTarget(ItemChange.Weight,input,out float target) && target==2.5f,"Typed decimal "+input);
        foreach(string input in new[] {"", "NaN", "Infinity", "-1", "0", "10001", "1,1.1", "0.0001"})
            check(!PropertyRules.TryTarget(ItemChange.Weight,input,out _),"Invalid target "+input);
        check(EnchantmentRules.QualityPercent(0,.7325)==73 && EnchantmentRules.QualityPercent(-1,1)==100 &&
            EnchantmentRules.QualityPercent(0,double.NaN)==-1,"Quality fallback uses verified game interval");
        for (int percent=0;percent<=100;percent++)
        {
            ulong raw=EnchantmentRules.Raw(65536,percent);
            check(EnchantmentRules.QualityPercent(-1,raw/65536d)==percent,"Golden quality percent "+percent);
        }
    }
}
