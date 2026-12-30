namespace WickedTools.Core;

internal static class EnchantmentRules
{
    internal static int QualityPercent(int reported,double interval)
    {
        if (!double.IsFinite(interval) || interval is <0 or >1) return -1;
        double scaled=interval*100;
        if (reported is >=0 and <=100 && Math.Abs(scaled-reported)<1) return reported;
        return (int)Math.Floor(scaled);
    }

    internal static Affix Preview(Affix a,ItemEdit? edit) => edit switch
    {
        { Kind:ItemChange.Exalt } when ValidExaltSlot(a,edit) =>
            a with { Exalt=checked((short)(a.Exalt+edit.ExaltSteps)) },
        { Kind:ItemChange.Boost, Boost:{ } target } => a with { Quality=target.Quality,Percent=target.Percent },
        { Kind:ItemChange.Quality } when a.CanSetQuality => a with { Quality=Raw(a.Ceiling,edit.Percent),Percent=edit.Percent },
        _ => a
    };

    internal static bool ValidBoost(Affix a,BoostTarget? target) =>
        a.CanBoost && !a.Golden && a.Percent is >=0 and <100 &&
        (target==null || target.Steps is >=1 and <=100 && target.Percent>a.Percent && target.Percent<=100 &&
            target.Quality>a.Quality && (a.Ceiling==0 || target.Quality<=a.Ceiling));

    // Keep native quality for the effect description. Rebuilding it from the displayed percent loses precision.
    internal static BoostTarget? NextBoost(Affix a,BoostTarget? pending,Func<ulong,ulong> step,Func<ulong,double> interval)
    {
        if (!ValidBoost(a,pending) || pending?.Percent==100) return null;
        ulong current=pending?.Quality??a.Quality;
        ulong next=step(current);
        if (next<=current) return null;
        int percent;
        if (pending==null && a.Boosted>a.Percent && a.Boosted<=100) percent=a.Boosted;
        else
        {
            double fraction=interval(next);
            if (!double.IsFinite(fraction) || fraction is <0 or >1) return null;
            // Anchor subsequent whole-percent steps to the game's first displayed value.
            double from=interval(current);
            if (!double.IsFinite(from) || from<0 || from>=fraction) return null;
            int delta=(int)Math.Round((fraction-from)*100);
            percent=fraction==1 ? 100 : Math.Min(99,(pending?.Percent??a.Percent)+delta);
        }
        var target=new BoostTarget((pending?.Steps??0)+1,next,percent);
        return percent>(pending?.Percent??a.Percent) && ValidBoost(a,target) ? target : null;
    }

    internal static ulong? ResolveBoost(Affix a,BoostTarget? target,Func<ulong,ulong> step)
    {
        if (!ValidBoost(a,target)) return null;
        ulong raw=a.Quality;
        for (int i=0;i<(target?.Steps??1);i++)
        {
            ulong next=step(raw);
            if (next<=raw || a.Ceiling!=0 && next>a.Ceiling) return null;
            raw=next;
        }
        return target==null || target.Quality==raw ? raw : null;
    }

    // Use an interior point of the displayed percent to avoid losing a unit to FP truncation.
    internal static ulong Raw(ulong ceiling,int percent)
    {
        if (percent is <0 or >100 || ceiling==0) throw new ArgumentOutOfRangeException(nameof(percent));
        if (percent==0) return 0;
        if (percent==100) return ceiling;
        ulong units=(ulong)(percent*4+1);
        return ceiling/400*units+ceiling%400*units/400;
    }

    private static bool ValidExaltSlot(Affix a,ItemEdit edit) =>
        a.Kind is "Blue" or "Purple" && a.Id!=0 && a.Id==edit.EffectId && a.Exalt>=0 &&
        edit.ExaltSteps!=0 && edit.ExaltSteps>=-a.Exalt && edit.ExaltSteps<=a.ExaltRoom &&
        edit.ExaltSteps<=short.MaxValue-a.Exalt;

    internal static bool ValidExalt(ItemSheet sheet,ItemEdit edit)
    {
        if (edit.Kind!=ItemChange.Exalt || (uint)edit.Value>=sheet.Affixes.Length) return false;
        var a=sheet.Affixes[edit.Value];
        return ValidExaltSlot(a,edit) && sheet.ExaltLimit is >0 and <=short.MaxValue &&
            sheet.ExaltTotal>=a.Exalt && sheet.ExaltTotal<=sheet.ExaltLimit &&
            edit.ExaltSteps<=sheet.ExaltLimit-sheet.ExaltTotal;
    }

    // Compare stored rolls after the entire transaction, including undo.
    internal static bool NeedsModifierRefresh(ItemSheet before,ItemSheet after)
    {
        if (!before.Revision.Equipped || !after.Revision.Equipped || before.Revision.Key!=after.Revision.Key ||
            !(before.IsExalted || after.IsExalted) || before.Affixes.Length!=after.Affixes.Length) return false;
        for (int i=0;i<before.Affixes.Length;i++)
            if (!before.Affixes[i].Same(after.Affixes[i])) return true;
        return false;
    }

    internal static bool CanGroup(ItemChange kind) => kind is ItemChange.Exalt or ItemChange.Quality or ItemChange.Boost or
        ItemChange.RemoveEffect or ItemChange.ReplaceEffect or ItemChange.AddEffect or ItemChange.Trait;

    internal static ItemEdit[] List(ItemEdit? draft) => draft?.Kind==ItemChange.Batch ?
        draft.Steps??Array.Empty<ItemEdit>() : draft!=null && CanGroup(draft.Kind) ? new[] { draft } : Array.Empty<ItemEdit>();

    internal static bool CanStageAddition(ItemSheet sheet,ItemEdit? draft) =>
        sheet.CanEditEffects && sheet.CanAdd &&
        List(draft).Count(x=>x.Kind==ItemChange.AddEffect)<sheet.MaxEffects-sheet.Affixes.Length;

    internal static int Position(ItemEdit edit) => edit.Kind switch
    {
        ItemChange.AddEffect => -2, ItemChange.Trait => -1, _=>edit.Value
    };

    internal static ItemEdit? Combine(IEnumerable<ItemEdit> entries)
    {
        var items=entries.ToArray();
        if (items.Length<2) return items.FirstOrDefault();
        return new(items[0].Original,ItemChange.Batch,Steps:items);
    }

    internal static ItemEdit? UndoBoost(ItemEdit? draft,int slot)
    {
        var changes=List(draft);
        int index=Array.FindIndex(changes,x=>x.CanUndoBoost && x.Value==slot);
        if (index<0) return draft;
        var previous=changes[index].BeforeBoost;
        if (previous==null) return Combine(changes.Where((_,i)=>i!=index));
        return Combine(changes.Select((change,i)=>i==index ? previous : change));
    }

    // Free capacity before using it, regardless of the order in which the draft was edited.
    internal static IEnumerable<ItemEdit> ExecutionOrder(ItemEdit[] entries) => entries.OrderBy(s=>s.Kind switch
    {
        ItemChange.Exalt when s.ExaltSteps<0 => -1,
        ItemChange.RemoveEffect => 1,
        ItemChange.AddEffect => 2,
        _ => 0
    });

    internal static bool ValidBatch(ItemEdit batch, ItemSheet current)
    {
        if (batch.Steps is not { Length:>=2 and <=33 } entries) return false;
        var positions=new HashSet<int>();
        var ids=new HashSet<long>();
        int adds=0;
        bool exalting=entries[0].Kind==ItemChange.Exalt;
        foreach (var edit in ExecutionOrder(entries))
        {
            if ((edit.Kind==ItemChange.Exalt)!=exalting || !CanGroup(edit.Kind) ||
                edit.Steps!=null || edit.Original!=batch.Original || edit.Validate(current)!=null)
                return false;
            if (edit.Kind==ItemChange.AddEffect) adds++;
            else if (!positions.Add(Position(edit))) return false;
            // Each slot occurs once, so only the shared total affects the remaining slots.
            if (exalting) current=current with { ExaltTotal=current.ExaltTotal+edit.ExaltSteps };
            if (edit.EffectId!=0 && !ids.Add(edit.EffectId)) return false;
        }
        return adds==0 || adds<=current.MaxEffects-current.Affixes.Length;
    }

    internal static bool Category(ItemSheet sheet,ItemChange kind,int index,string type)
    {
        if (kind==ItemChange.Trait) return type=="Trait" && sheet.CanChooseTrait;
        if (!sheet.CanEditEffects) return false;
        if (kind==ItemChange.AddEffect) return type is "Blue" or "Purple" && sheet.CanAdd &&
            sheet.Affixes.Length<sheet.MaxEffects;
        return kind==ItemChange.ReplaceEffect && (uint)index<sheet.Affixes.Length &&
            sheet.Affixes[index].Editable && sheet.Affixes[index].Kind==type;
    }

    internal static bool Confirmed(ItemEdit edit,ItemSheet before,ItemSheet after)
    {
        if (edit.Validate(before)!=null || before.Revision with { Effects=after.Revision.Effects }!=after.Revision ||
            !before.Gems.SequenceEqual(after.Gems) || before.Revision.Effects==after.Revision.Effects) return false;
        var unchanged=before.Affixes.ToList();
        var result=after.Affixes.ToList();
        if (edit.Kind is ItemChange.Quality or ItemChange.Boost or ItemChange.Exalt)
        {
            int i=edit.Value;
            if (before.Trait!=after.Trait || unchanged.Count!=result.Count ||
                !unchanged.Select((a,n)=>n==i || a.Same(result[n])).All(ok=>ok)) return false;
            var old=unchanged[i];
            var updated=result[i];
            if (edit.Kind==ItemChange.Exalt)
                return updated.Kind==old.Kind && Preview(old,edit).Same(updated) &&
                    after.ExaltTotal==before.ExaltTotal+edit.ExaltSteps && after.ExaltLimit==before.ExaltLimit &&
                    UniqueRules.SameSockets(before,after);
            if (updated.Exalt!=old.Exalt || updated.Kind!=old.Kind) return false;
            if (updated.Id!=old.Id) return false;
            return edit.Kind==ItemChange.Boost ? updated.Percent>old.Percent &&
                (edit.Boost==null || updated.Quality==edit.Boost.Quality) :
                updated.Percent==edit.Percent && updated.Quality==Raw(old.Ceiling,edit.Percent);
        }
        if (edit.Kind==ItemChange.Trait)
        {
            if (after.Trait?.Id!=edit.EffectId || after.Trait.Kind!="Trait" ||
                after.Trait.Exalt!=(before.Trait?.Exalt??0)) return false;
            if (before.Revision.Protected && before.Trait!=null && before.Trait.Quality!=after.Trait.Quality) return false;
            return unchanged.Count==result.Count && unchanged.Select((a,n)=>a.Same(result[n])).All(ok=>ok);
        }
        else
        {
            if (before.Trait!=after.Trait) return false;
            if (edit.Kind is ItemChange.RemoveEffect or ItemChange.ReplaceEffect) unchanged.RemoveAt(edit.Value);
            if (edit.Kind is ItemChange.AddEffect or ItemChange.ReplaceEffect)
            {
                int i=result.FindIndex(a=>a.Id==edit.EffectId);
                if (i<0 || !Category(before,edit.Kind,edit.Value,result[i].Kind)) return false;
                result.RemoveAt(i);
            }
        }
        return unchanged.Count==result.Count && unchanged.All(a=>result.RemoveAll(x=>x.Same(a))==1);
    }
}
