namespace WickedTools.Core;

internal readonly record struct WeaponReadout(float Damage,float Weight)
{
    internal bool Valid => float.IsFinite(Damage) && float.IsFinite(Weight) && Damage>=0 && Weight>=0;

    internal static WeaponReadout? Preview(ItemSheet current,int level,Func<int,WeaponReadout> calculate)
    {
        var r=current.Revision;
        if (!r.Weapon || !r.AllowsLevel(level) || level==r.Level || !r.AllowsLevel(r.Level)) return null;
        var baseline=calculate(r.Level);
        if (!baseline.Valid || baseline.Damage!=current.Power || baseline.Weight!=current.Weight) return null;
        var target=calculate(level);
        return target.Valid ? target : null;
    }
}

internal static class PropertyRules
{
    internal const int MaxLevel = 30;

    internal static bool TryLevel(ItemRevision item,string input,out int level) =>
        int.TryParse(input,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out level)
        && item.AllowsLevel(level);

    internal static bool IsExtra(ItemChange kind) => kind is >=ItemChange.PoiseDamage and <=ItemChange.CritDamage;
    internal static bool IsStat(ItemChange kind) => kind is ItemChange.Power or ItemChange.Weight || IsExtra(kind);
    internal static bool IsProperty(ItemChange kind) => kind is ItemChange.Level or ItemChange.Rarity || IsStat(kind);

    // Weapon damage, including the critical multiplier, and mass come from this instance's game stats.
    internal static bool GameCalculated(ItemRevision item,ItemChange kind) =>
        item.Weapon && kind is ItemChange.Power or ItemChange.Weight or ItemChange.CritDamage
            or ItemChange.PoiseDamage or ItemChange.Stagger;

    internal static bool CanAdjust(ItemSheet sheet,ItemChange kind) =>
        !GameCalculated(sheet.Revision,kind) && sheet.HasStat(kind);

    internal static bool HasLevelChange(ItemEdit edit) => List(edit).Any(x=>x.Kind==ItemChange.Level);

    internal static bool UnchangedWeaponStats(ItemSheet before,ItemSheet after) =>
        !before.Revision.Weapon || before.Power==after.Power && before.Weight==after.Weight &&
        before.Stat(ItemChange.PoiseDamage)==after.Stat(ItemChange.PoiseDamage) &&
        before.Stat(ItemChange.Stagger)==after.Stat(ItemChange.Stagger) &&
        before.Stat(ItemChange.CritDamage)==after.Stat(ItemChange.CritDamage);

    internal static bool ValidUpgrade(ItemSheet before,ItemSheet after,ItemEdit edit)
    {
        var r=before.Revision;
        int level=Value(edit,ItemChange.Level,r.Level);
        var post=after.Revision;
        if (!r.Weapon || edit.Validate(before)!=null || !r.AllowsLevel(level) || level==r.Level ||
            post.Level!=level || post.Key!=r.Key || !post.Weapon || post.Id!=r.Id ||
            post.CreationLevel!=r.CreationLevel || post.Equipped!=r.Equipped) return false;
        if (post.Rarity!=Value(edit,ItemChange.Rarity,r.Rarity)) return false;
        bool rarityChange=post.Rarity!=r.Rarity;
        if (!rarityChange && (post!=r with { Level=level } || !before.Gems.SequenceEqual(after.Gems) ||
            !UniqueRules.SameEnchantments(before,after))) return false;
        return new WeaponReadout(after.Power,after.Weight).Valid;
    }

    internal static string StatTitle(ItemChange kind,bool weapon) => kind switch
    {
        ItemChange.Power => weapon ? L.Damage : L.Armor,
        ItemChange.Weight => L.Weight,
        ItemChange.PoiseDamage => L.PoiseDamage,
        ItemChange.Stagger => L.Stagger,
        ItemChange.StaminaCost => L.StaminaCost,
        ItemChange.FocusOnHit => L.FocusOnHit,
        ItemChange.CritChance => L.CritChance,
        ItemChange.CritDamage => L.CritDamage,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    internal static float Minimum(ItemChange kind) => IsExtra(kind) ? 0 : kind==ItemChange.Weight ? .01f : 1f;
    internal static float Maximum(ItemChange kind) => kind==ItemChange.CritChance ? 100f : 10000f;
    internal static bool InRange(ItemChange kind,float target) => IsStat(kind) && target>=Minimum(kind) && target<=Maximum(kind);

    internal static bool TryTarget(ItemChange kind,string input,out float target) =>
        float.TryParse(input.Replace(',','.'),System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.InvariantCulture,out target) && InRange(kind,target) &&
        MathF.Round(target,3)==target;

    internal static ItemEdit? StageTarget(ItemSheet sheet,ItemEdit? draft,ItemChange kind,float target)
    {
        float initial=sheet.Stat(kind);
        if (!InRange(kind,target) || !CanAdjust(sheet,kind)) return draft;
        var steps=List(draft).Where(x=>x.Kind!=kind).ToList();
        if (Math.Abs(initial-target)>.0001f)
            steps.Add(new(sheet.Revision,kind,Expected:initial,Target:target));
        return Combine(sheet.Revision,steps);
    }

    internal static ItemEdit[] List(ItemEdit? draft) => draft switch
    {
        { Kind:ItemChange.Properties, Steps:{} steps } => steps,
        { } change when IsProperty(change.Kind) => new[] { change },
        _ => Array.Empty<ItemEdit>()
    };

    internal static int Value(ItemEdit? draft, ItemChange kind, int original = 0) =>
        List(draft).FirstOrDefault(x=>x.Kind==kind)?.Value ?? original;

    internal static ItemEdit? Stage(ItemSheet sheet,ItemEdit? draft,ItemChange kind,int value)
    {
        var r=sheet.Revision;
        if (!IsProperty(kind) || GameCalculated(r,kind)) return draft;
        int initial=kind==ItemChange.Level ? r.Level : kind==ItemChange.Rarity ? r.Rarity : 0;
        var steps=List(draft).Where(x=>x.Kind!=kind).ToList();
        if (value!=initial)
            steps.Add(new(r,kind,value,Expected:kind==ItemChange.Power ? sheet.Power :
                kind==ItemChange.Weight ? sheet.Weight : null));
        return Combine(r,steps);
    }

    private static ItemEdit? Combine(ItemRevision r,List<ItemEdit> steps) => steps.Count switch
        {
            0 => null,
            1 => steps[0],
            _ => new(r,ItemChange.Properties,Steps:steps.OrderBy(x=>x.Kind).ToArray())
        };

    internal static bool Valid(ItemEdit edit,ItemSheet sheet) =>
        edit.Steps is { Length:>=2 and <=10 } steps &&
        steps.All(x=>x!=null && IsProperty(x.Kind) && x.Steps==null && x.Validate(sheet)==null) &&
        steps.Select(x=>x.Kind).Distinct().Count()==steps.Length &&
        steps.SequenceEqual(steps.OrderBy(x=>x.Kind));

    internal static bool StatOnly(ItemEdit edit) =>
        edit.AdjustStat || edit.Kind==ItemChange.Properties && List(edit).All(x=>x.AdjustStat);
}
