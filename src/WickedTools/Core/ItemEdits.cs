namespace WickedTools.Core;

internal enum ItemChange { Level, Rarity, Power, Weight, Boost, Socket, Clear, Undo, AddEffect, ReplaceEffect, RemoveEffect, Trait, Quality, Batch, Properties,
    PoiseDamage, Stagger, StaminaCost, FocusOnHit, CritChance, CritDamage, WeaponRune, Exalt }
internal sealed record ItemRevision(StackKey Key, long Id, bool Equipped, int Level, int MaxLevel,
    int Rarity, int Seed, int CreationLevel, string Effects, bool Weapon,
    bool Unique=false, bool CanUpgrade=true, bool CanUseGems=true)
{
    internal bool Protected => Unique || Rarity==3;
    internal int MinimumLevel => Math.Max(1,CreationLevel);
    internal int MaximumLevel => Math.Min(MaxLevel,PropertyRules.MaxLevel);
    internal bool AllowsLevel(int value) => CanUpgrade && value>=MinimumLevel && value<=MaximumLevel;
}
internal sealed record SocketEffect(long Gem,long Id,ulong Quality,short Exalt);
internal sealed record Affix(long Id, int Percent, bool CanBoost, ulong Quality=0, short Exalt=0,
    string Kind="", int Boosted=-1, ulong Ceiling=0, int ExaltRoom=0)
{
    internal bool Editable => Exalt==0 && Kind is "Blue" or "Purple" or "PurpleTradeoff";
    internal bool CanRemoveExalt => Exalt>0 && Kind is "Blue" or "Purple";
    internal bool Golden => Kind is "Golden" or "Gold";
    internal bool CanSetQuality => Ceiling>0 && (Golden || Kind is "Blue" or "Purple");
    internal bool Same(Affix other) => Id==other.Id && Quality==other.Quality && Exalt==other.Exalt;
}
internal sealed record ItemSheet(ItemRevision Revision, Affix[] Affixes, long[] Gems,
    bool CanUndo, float Power, float Weight, int MaxEffects=0, Affix? Trait=null, bool CanAdd=false,
    SocketEffect?[]? SocketEffects=null, bool HasTraitSlot=false, float[]? WeaponValues=null, bool CanManipulate=true,
    int ExaltTotal=0, int ExaltLimit=0)
{
    // CanManipulateEnchantments only checks the definition and rarity. A single
    // exalt locks the entire set, even if the native total could not be read.
    internal bool IsExalted => ExaltTotal>0 || Affixes.Any(a=>a.Exalt>0);
    internal bool CanEditEffects => CanManipulate && !IsExalted;
    internal bool CanChangeRarity => !Revision.Protected && !IsExalted && Gems.All(x=>x==0);
    internal bool CanAdjustQuality(Affix a) => a.CanSetQuality && (a.Golden || !IsExalted);
    internal bool CanChooseTrait => Trait is { Kind:"Trait" } t ? t.Exalt==0 || Revision.Protected :
        Trait==null && HasTraitSlot;
    internal bool HasStat(ItemChange kind) => PropertyRules.IsExtra(kind) ?
        Revision.Weapon && WeaponValues!=null && (int)kind-(int)ItemChange.PoiseDamage<WeaponValues.Length &&
        float.IsFinite(Stat(kind)) && Stat(kind)>=0 :
        PropertyRules.IsStat(kind) && float.IsFinite(Stat(kind)) && Stat(kind)>0;
    internal float Stat(ItemChange kind) => kind switch
    {
        ItemChange.Power => Power,
        ItemChange.Weight => Weight,
        _ when Revision.Weapon && WeaponValues!=null && PropertyRules.IsExtra(kind) =>
            WeaponValues.ElementAtOrDefault((int)kind-(int)ItemChange.PoiseDamage),
        _ => 0
    };
}
internal sealed record BoostTarget(int Steps,ulong Quality,int Percent);
internal sealed record ItemEdit(ItemRevision Original, ItemChange Kind, int Value = 0, long Gem = 0,
    float? Expected = null, long EffectId=0, int Percent=-1, ItemEdit[]? Steps=null, float? Target=null,
    BoostTarget? Boost=null, ItemEdit? BeforeBoost=null, RuneEdit? Rune=null, int ExaltSteps=0)
{
    internal bool CanUndoBoost => Kind==ItemChange.Boost || Kind==ItemChange.Quality && BeforeBoost!=null;
    internal bool AdjustStat => PropertyRules.IsStat(Kind);
    private bool Accepts(float current) => Expected == current &&
        (Target is { } target ? Value==0 && target!=current && PropertyRules.InRange(Kind,target) :
        !PropertyRules.IsExtra(Kind) && Value is >= -10 and <= 10 and not 0 && current + Value is >= 1 and <= 10000);

    internal string? Validate(ItemSheet current)
    {
        var r = current.Revision;
        if (r.Key.Session == 0 || r != Original) return L.ReopenItem;
        if (r.Rarity is < 0 or > 3 || r.Level < 1) return L.CannotEdit;
        if (r.Protected && Kind==ItemChange.Rarity) return L.ProtectedProperties;
        if (Kind is ItemChange.Rarity or ItemChange.AddEffect or ItemChange.ReplaceEffect or ItemChange.RemoveEffect &&
            current.IsExalted) return L.ExaltLocked;
        bool effect = Value >= 0 && Value < current.Affixes.Length;
        bool slot = Value >= 0 && Value < current.Gems.Length;
        bool allowed = Kind switch
        {
            ItemChange.WeaponRune => r.Weapon && Rune is { Operation:RuneOperation.Install or RuneOperation.Extract
                or RuneOperation.Transfer or RuneOperation.Unlock } edit && edit.Before.All(slot=>slot.Weapon) &&
                edit.Matches(new LocalTarget(r.Key.Session,r.Key.Player,r.Key.Hero),edit.Before),
            ItemChange.Properties => PropertyRules.Valid(this,current),
            ItemChange.Batch => EnchantmentRules.ValidBatch(this,current),
            ItemChange.Level => r.AllowsLevel(Value) && Value != r.Level,
            ItemChange.Rarity => Value is >= 0 and <= 2 && Value != r.Rarity && current.CanChangeRarity,
            _ when AdjustStat => PropertyRules.CanAdjust(current,Kind) && Accepts(current.Stat(Kind)),
            ItemChange.Quality => effect && current.Affixes[Value] is { } a && current.CanAdjustQuality(a) &&
                Percent is >=0 and <=100 && Percent!=a.Percent,
            ItemChange.Boost => effect && EnchantmentRules.ValidBoost(current.Affixes[Value],Boost),
            ItemChange.Exalt => EnchantmentRules.ValidExalt(current,this),
            ItemChange.Socket => r.CanUseGems && slot && Gem != 0 && EffectId != 0 && current.Gems[Value] == 0,
            ItemChange.Clear => r.CanUseGems && slot && current.Gems[Value] != 0,
            ItemChange.AddEffect => EffectId!=0 && current.CanEditEffects && current.CanAdd && current.Affixes.Length<current.MaxEffects &&
                current.Affixes.All(a=>a.Id!=EffectId),
            ItemChange.ReplaceEffect => effect && current.CanEditEffects && current.Affixes[Value].Editable && EffectId!=0 &&
                current.Affixes.All(a=>a.Id!=EffectId),
            ItemChange.RemoveEffect => effect && current.CanEditEffects && current.Affixes[Value].Editable &&
                current.Affixes[Value].Kind!="PurpleTradeoff",
            ItemChange.Trait => Value==0 && current.CanChooseTrait && EffectId!=0 && current.Trait?.Id!=EffectId &&
                current.Affixes.All(a=>a.Id!=EffectId),
            ItemChange.Undo => current.CanUndo,
            _ => false
        };
        return allowed ? null : L.InvalidSlot;
    }
}
