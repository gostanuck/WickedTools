using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;
using Effects=Il2CppQuantum.EnchantmentsAPI;

namespace WickedTools.Items;

internal static partial class ItemEditor
{
    private static bool _warnings;
    private static void ReportEffect(Exception ex)
    {
        if (!_warnings) MelonLogger.Warning($"module=effects error={ex.Message}");
        _warnings=true;
    }

    private static ulong _ceiling;
    internal static BoostTarget? NextBoost(Affix a,BoostTarget? pending)
    {
        try
        {
            return EnchantmentRules.NextBoost(a,pending,Effects.CalculateBoostedQuality,
                raw=>Effects.GetQualityInterval(raw).AsDouble);
        }
        catch (Exception ex) { ReportEffect(ex); return null; }
    }

    private static ulong QualityCeiling(ulong raw,int percent)
    {
        if (percent is <0 or >100 || Effects.GetQualityInterval(0).RawValue!=0 ||
            Math.Abs(Effects.GetQualityInterval(raw).AsDouble*100-percent)>1) return 0;
        ulong known=Volatile.Read(ref _ceiling);
        if (known>0 && raw<=known) return known;
        ulong top=raw;
        for (int i=0;i<128;i++)
        {
            ulong next=Effects.CalculateBoostedQuality(top);
            if (next<top) return 0;
            if (next==top)
            {
                if (top==0 || Effects.GetQualityInterval(top).AsDouble!=1) return 0;
                foreach (int test in new[] {25,50,75})
                    if (Math.Abs(Effects.GetQualityInterval(EnchantmentRules.Raw(top,test)).AsDouble*100-test)>.4)
                        return 0;
                Volatile.Write(ref _ceiling,top);
                return top;
            }
            top=next;
        }
        return 0;
    }

    private static Affix DescribeEffect(Frame f,EntityRef item,int i,Enchantment effect)
    {
        int percent=-1;
        bool boost=false;
        string kind="";
        int next=-1;
        ulong ceiling=0;
        try
        {
            kind=effect.Asset.Get(f.Cast<IAssetResolutionContext>())?.Type.ToString()??"";
            if (i>=0)
            {
                // Golden rolls use the same quality scale even when ember boosting is unavailable.
                try { percent=Effects.GetEnchantmentQualityPercent(f,item,i); }
                catch (Exception error) { ReportEffect(error); }
                if (kind is "Golden" or "Gold")
                    percent=EnchantmentRules.QualityPercent(percent,Effects.GetQualityInterval(effect.Quality).AsDouble);
                if (kind is "Golden" or "Gold" || effect.ExaltStacks==0 && kind is "Blue" or "Purple")
                    ceiling=QualityCeiling(effect.Quality,percent);
                boost=kind is "Blue" or "Purple" && Effects.CanBoostEnchantmentQuality(f,item,i);
                if (boost) next=Effects.GetBoostedEnchantmentQualityPercent(f,item,i);
            }
        }
        catch (Exception ex) { ReportEffect(ex); }
        return new(effect.Asset.Id.Value,percent,boost,effect.Quality,effect.ExaltStacks,kind,next,ceiling);
    }

    private static (int Total,int Limit) ReadExaltation(Frame f,EntityRef entity,Affix[] affixes)
    {
        if (affixes.Length==0) return default;
        try
        {
            int limit=Constants.MaxExaltStacks;
            int total=Effects.GetItemExaltStacks(f,entity);
            // The native item total also accounts for stacks outside the editable slots.
            if (limit is <1 or >32 || total<0 || total>limit || affixes.Any(a=>a.Exalt<0) ||
                affixes.Sum(a=>a.Exalt)>total) return default;
            // At the item cap CanBeExalted is always false. Allow a preview of a
            // transfer, then recheck native eligibility after the debit is applied.
            if (total==limit ? !Effects.CanManipulateEnchantments(f,entity) || Effects.CanAddEnchantment(f,entity)
                : !Effects.CanBeExalted(f,entity)) return (total,limit);
            for (int i=0;i<affixes.Length;i++)
            {
                var a=affixes[i];
                if (a.Kind is not ("Blue" or "Purple")) continue;
                var sample=new Enchantment
                {
                    Asset=new AssetRefEnchantmentData { Id=new AssetGuid { Value=a.Id } },
                    Quality=a.Quality, ExaltStacks=a.Exalt
                };
                // Probe successive steps on a local value, never call the random ExaltItem action.
                while (sample.ExaltStacks<limit && Effects.CanEnchantmentBeExalted(f,ref sample))
                    sample.ExaltStacks++;
                affixes[i]=a with { ExaltRoom=sample.ExaltStacks-a.Exalt };
            }
            return (total,limit);
        }
        catch (Exception ex) { ReportEffect(ex); return default; }
    }

    private static unsafe (int Max,bool Add,bool Manipulate) Options(Frame f,EntityRef entity,
        ItemComponent item,byte[]? snapshot,int count)
    {
        if (snapshot==null) return default;
        try
        {
            // The EntityRef overload returns zero when it finds an enchantment component.
            // Use the same component overload as the game's HasMaxEnchantments check.
            int max;
            fixed (byte* p=snapshot)
            {
                var effects=(ItemEnchantmentComponent*)p;
                if (snapshot.Length!=ItemEnchantmentComponent.SIZE || snapshot.Length<sizeof(ItemEnchantmentComponent) ||
                    effects->m_count!=count) return (count,false,false);
                max=Effects.GetMaxEnchantments(f.Cast<IAssetResolutionContext>(),&item,effects);
            }
            bool can=Effects.CanManipulateEnchantments(f,entity);
            if (max<=count || max>Constants.MaxEnchantmentSlots) return (count,false,can);
            return (max,can && Effects.CanAddEnchantment(f,entity),can);
        }
        catch (Exception ex) { ReportEffect(ex); return default; }
    }

    private static bool Accepts(Frame f,IAssetResolutionContext ctx,EntityRef e,ItemSheet sheet,ItemChange kind,int index,
        AssetRefEnchantmentData reference)
    {
        if (!reference.Id.IsValid || reference.Get(ctx) is not { } data || data.Guid.Value!=reference.Id.Value ||
            !data.ModifierDataRef.Id.IsValid || !EnchantmentRules.Category(sheet,kind,index,data.Type.ToString()) ||
            sheet.Affixes.Any(x=>x.Id==reference.Id.Value) || sheet.Trait?.Id==reference.Id.Value) return false;
        var item=new AssetRefHeroItemData { Id=new AssetGuid { Value=sheet.Revision.Id } };
        if (!Effects.IsEnchantmentTypeMatchingItem(ctx,item,reference)) return false;
        if (kind==ItemChange.Trait) return true;
        var rarity=(ItemRarity)sheet.Revision.Rarity;
        if (!Effects.IsEnchantmentTypeCompatibleWithRarity(data.Type,rarity) ||
            !Effects.IsEnchantmentBelongsToItemRarity(ctx,reference,rarity) ||
            data.GroupType!=EnchantmentGroupType.None &&
                Effects.ItemHasEnchantmentGroup(f,e,data.GroupType,kind==ItemChange.ReplaceEffect ? index : -1))
            return false;
        return kind!=ItemChange.AddEffect || Effects.CanAddEnchantment(f,e,reference);
    }

    // Only asset IDs and text cross to the UI. The candidate is checked again during the write.
    internal static long[] Choices(ItemSheet sheet,ItemChange kind,int index,IEnumerable<long> ids)
    {
        var k=sheet.Revision.Key;
        var e=new EntityRef { Index=k.Item.Index,Version=k.Item.Version };
        var values=new List<long>();
        try
        {
            if (GameView.Ready() is not { } view || GameView.Verified(view) is not { } f ||
                !StackQueue.TryHero(f,new(k.Session,k.Player,k.Hero),out _) || !f.Exists(e) ||
                InventoryReader.Identity(InventoryAPI.GetInventoryOwner(f,e))!=k.Hero ||
                ItemsAPI.GetOldData(f,e)?.Guid.Value!=sheet.Revision.Id ||
                kind!=ItemChange.Trait && (!sheet.CanEditEffects || !Effects.CanManipulateEnchantments(f,e)))
                return Array.Empty<long>();
            var ctx=f.Cast<IAssetResolutionContext>();
            foreach (long id in ids)
            {
                try
                {
                    if (Accepts(f,ctx,e,sheet,kind,index,new AssetRefEnchantmentData { Id=new AssetGuid { Value=id } }))
                        values.Add(id);
                }
                catch (Exception ex) { ReportEffect(ex); }
            }
        }
        catch (Exception ex) { ReportEffect(ex); }
        return values.ToArray();
    }

    private static ItemRevision? Batch(Frame f,EntityRef e,ItemEdit edit,Backup before,Func<Backup?> read)
    {
        if (!EnchantmentRules.ValidBatch(edit,before.Sheet)) return null;
        var current=before;
        // After a removal the game can compact or reorder the remaining slots. Resolve the
        // original effect again by ID and quality, never reuse an index after the first edit.
        foreach (var step in EnchantmentRules.ExecutionOrder(edit.Steps!))
        {
            int index=step.Value;
            if (EnchantmentRules.Position(step)>=0)
            {
                var original=before.Sheet.Affixes[index];
                var active=current.Sheet.Affixes;
                index=Array.FindIndex(active,original.Same);
                if (index<0 || Array.FindLastIndex(active,original.Same)!=index) return null;
            }
            var activeStep=step with { Original=current.Sheet.Revision,Value=index };
            if (activeStep.Validate(current.Sheet)!=null || !Change(f,e,activeStep,current,null) ||
                read() is not { } next || !UniqueRules.Preserved(activeStep,current.Sheet,next.Sheet) ||
                !Confirm(activeStep,current.Sheet,next.Sheet,null)) return null;
            current=next;
        }
        return current.Sheet.Revision;
    }

    private static unsafe bool ChangeEffect(Frame f,EntityRef e,ItemEdit edit,Backup before)
    {
        var sheet=before.Sheet;
        if (edit.Kind!=ItemChange.Trait && (!sheet.CanEditEffects || !Effects.CanManipulateEnchantments(f,e) ||
            Effects.GetItemExaltStacks(f,e)!=0)) return false;
        if (edit.Kind==ItemChange.RemoveEffect)
        {
            Effects.RemoveEnchantment(f,e,edit.Value);
            return true;
        }
        var reference=new AssetRefEnchantmentData { Id=new AssetGuid { Value=edit.EffectId } };
        if (!Accepts(f,f.Cast<IAssetResolutionContext>(),e,sheet,edit.Kind,edit.Value,reference)) return false;
        if (edit.Kind==ItemChange.Trait && sheet.Revision.Protected)
        {
            // Change only the dedicated trait reference. Native rarity rerolls can rebuild the entire item.
            if (before.Effects is not { } saved || saved.Length!=ItemEnchantmentComponent.SIZE ||
                sizeof(Enchantment)!=Enchantment.SIZE || sizeof(ItemEnchantmentComponent)>saved.Length) return false;
            var copy=(byte[])saved.Clone();
            fixed (byte* p=copy)
            {
                var trait=&((ItemEnchantmentComponent*)p)->m_trait;
                if ((byte*)trait<p || (byte*)trait>p+copy.Length-sizeof(Enchantment)) return false;
                if (sheet.Trait is { } old)
                {
                    if (trait->Asset.Id.Value!=old.Id || trait->Quality!=old.Quality || trait->ExaltStacks!=old.Exalt)
                        return false;
                }
                else if (trait->Asset.Id.IsValid || trait->Quality!=0 || trait->ExaltStacks!=0) return false;
                trait->Asset=reference;
            }
            ComponentReader.SetEffects(f,e,copy);
            return true;
        }
        if (edit.Kind==ItemChange.AddEffect) Effects.AddEnchantment(f,e,reference);
        else Effects.ReplaceEnchantment(f,e,reference,edit.Value,edit.Kind==ItemChange.Trait);
        return true;
    }
}
