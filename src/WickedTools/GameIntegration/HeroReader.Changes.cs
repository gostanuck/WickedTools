using Il2CppPhoton.Deterministic;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.GameIntegration;

internal static partial class HeroReader
{
    private static readonly object CurveGate=new();
    private static (nint Session, int Cap, long[] Table) _curve;
    private static bool _detailsReported;
    private static volatile bool _changesDisabled;
    internal static bool ChangesAvailable => !_changesDisabled;

    internal static string Display(long raw) => new FP { RawValue=raw }.AsDouble.ToString("0.##");
    private static int[] Values(AttributeComponent a) => new[]
        { a.Health,a.Stamina,a.Strength,a.Dexterity,a.Faith,a.Intelligence,a.Load,a.Focus };

    private static HeroDetails Details(Frame f,EntityRef hero,AttributeComponent a,LevelComponent level,
        Pool[] pools,bool alive,int cap,bool fresh)
    {
        long[] curve=Array.Empty<long>();
        int points=0,min=0,max=0;
        var computed=new List<string>();
        try
        {
            min=a.ClampValue(0);
            max=a.ClampValue(int.MaxValue);
            points=StatsSystem.Balance.GetHeroAttributesPerLevel(f);
            nint session=f.Game.Session.Pointer;
            lock (CurveGate)
            {
                if (fresh || _curve.Session!=session || _curve.Cap!=cap || _curve.Table==null)
                    _curve=(session,cap,HeroEdits.Curve(cap,n=>LevelSystem.GetExperienceToLevelUp(f,n,n+1).RawValue));
                curve=_curve.Table;
            }
            if (!fresh) ReadComputed(f,hero,computed);
        }
        catch (Exception error)
        {
            if (!_detailsReported) MelonLogger.Warning($"module=hero detail={error.Message}");
            _detailsReported=true;
        }
        return new(min,max,points,curve,pools,alive,computed.ToArray(),level.RestedBonusExperience.RawValue);
    }

    private static unsafe void ReadComputed(Frame f,EntityRef hero,List<string> result)
    {
        var buffer=ComponentReader.ReadBuffer<StatsComponent>(f,hero,StatsComponent.SIZE);
        if (buffer==null) return;
        fixed (byte* p=buffer)
        {
            var stats=(StatsComponent*)p;
            foreach (var (key,title) in new[] { (StatType.Armor,L.Armor),(StatType.PoiseDefense,L.Poise),
                (StatType.EquippedWeight,L.GearWeight),(StatType.EquipmentLoad,L.LoadCapacity),
                (StatType.StaminaRegen,L.StaminaRegen),(StatType.FocusGain,L.FocusGain) })
            {
                var data=stats->GetRawStatValue(f,hero,key,default);
                var value=stats->GetStat(f,hero,key,default);
                result.Add($"{title}    {Display(data.baseValue.RawValue)} → {Display(value.RawValue)}");
            }
        }
    }

    // Validate exactly the same native map on a detached value. Never use the live pointer for a preview.
    internal static bool CanSpend(Frame f,EntityRef hero,HeroStats h,int[] delta)
    {
        return ComponentReader.Read<AttributeComponent>(f,hero,out var copy) &&
            copy.TrySpentPointsOnAttributes(Allocation(delta)) && HeroEdits.Matches(h,delta,Values(copy),copy.UnspentPoints);
    }

    // Build the complete allocation on a detached value. A refund may leave points unspent.
    private static bool PrepareAllocation(AttributeComponent original, HeroStats h, int[] delta,
        out AttributeComponent candidate)
    {
        candidate=original;
        if (!HeroEdits.CanRedistribute(h,delta,out int free) || !Values(original).SequenceEqual(h.Attributes) ||
            original.UnspentPoints!=h.Points) return false;
        candidate=AllocationCopy(original,h.Attributes.Select((v,i)=>checked(v+delta[i])).ToArray(),free);
        return HeroEdits.Matches(h,delta,Values(candidate),candidate.UnspentPoints);
    }

    private static AttributeComponent AllocationCopy(AttributeComponent candidate,int[] values,int free)
    {
        var before=Values(candidate);
        for (int i=0;i<Attributes.Length;i++)
            if (before[i]!=values[i]) candidate.SetBaseCache(Attributes[i],values[i]);
        candidate.ClearUnspentPoints();
        if (free>0) candidate.AddUnspentPoints(free);
        return candidate;
    }

    private static void PublishAttributes(Frame f, EntityRef hero, AttributeComponent value)
    {
        ComponentReader.Set(f,hero,value);
        f.Signals.OnAttributesSpent(hero);
    }

    private static string Redistribute(Frame f,EntityRef hero,HeroStats h,int[] delta,out bool success)
    {
        success=false;
        if (!ComponentReader.Read<AttributeComponent>(f,hero,out var original) ||
            !PrepareAllocation(original,h,delta,out var candidate)) return L.PointsRejected;
        bool committed=false;
        try
        {
            PublishAttributes(f,hero,candidate);
            var after=Read(f,hero,true);
            committed=after!=null && h.Level==after.Level && h.Experience==after.Experience &&
                HeroEdits.Matches(h,delta,after.Attributes,after.Points);
            if (!committed) return L.CheckRespec;
            MelonLogger.Msg($"module=hero action=Redistribute verified=True points={h.Points}->{after!.Points}");
            success=true;
            return $"{L.RespecDone}   {after.Points}";
        }
        finally
        {
            if (!committed)
            {
                PublishAttributes(f,hero,original);
                if (Read(f,hero,true) is not { } restored || !h.SameBudget(restored))
                    throw new InvalidOperationException("Could not restore original allocation");
            }
        }
    }

    // RemoveXP alone does not specify a lower level or its attribute budget.
    // Prepare both components off-frame and verify the result in this tick.
    private static string LowerProgress(Frame f,EntityRef hero,HeroStats h,HeroProgress plan,out bool success)
    {
        success=false;
        if (!ComponentReader.Read<LevelComponent>(f,hero,out var original) ||
            !ComponentReader.Read<AttributeComponent>(f,hero,out var allocation) ||
            original.Level!=h.Level || original.Experience.RawValue!=h.Experience ||
            allocation.UnspentPoints!=h.Points || !Values(allocation).SequenceEqual(h.Attributes))
            return L.CharacterChanged;
        var level=original;
        level.m_level=checked(original.m_level+(plan.Level-h.Level));
        level.m_experience=new FP {RawValue=plan.InLevel};
        bool changed=plan.Level!=h.Level;
        var candidate=changed ? AllocationCopy(allocation,plan.Attributes,plan.Points) : allocation;
        if (level.Level!=plan.Level || level.Experience.RawValue!=plan.InLevel ||
            candidate.UnspentPoints!=plan.Points || !Values(candidate).SequenceEqual(plan.Attributes))
            return L.CheckProgress;

        bool notified=false;
        try
        {
            ComponentReader.Set(f,hero,level);
            if (changed)
            {
                if (LevelSystem.GetLevel(f,hero)!=plan.Level) return L.ProgressReverted;
                notified=true;
                f.Signals.OnLevelChanged(hero,h.Level,plan.Level);
                PublishAttributes(f,hero,candidate);
            }
            var after=Read(f,hero,true);
            success=after!=null && plan.Matches(after) && HeroEdits.Total(after)==plan.Total &&
                after.Details?.Rested==h.Details!.Rested;
            MelonLogger.Msg($"module=hero action=LowerProgress verified={success} level={h.Level}->{plan.Level} xp={h.Experience}->{plan.InLevel} points={h.Points}->{plan.Points}");
            return success ? ProgressResult(true,after!) : L.ProgressReverted;
        }
        finally
        {
            if (!success)
            {
                ComponentReader.Set(f,hero,original);
                if (notified)
                {
                    try { f.Signals.OnLevelChanged(hero,plan.Level,h.Level); }
                    finally { PublishAttributes(f,hero,allocation); }
                }
                if (Read(f,hero,true) is not { } restored || !HeroEdits.SameProgress(h,restored) ||
                    restored.Details?.Rested!=h.Details!.Rested)
                    throw new InvalidOperationException("Could not restore original progress");
            }
        }
    }

    private static string ProgressResult(bool exact,HeroStats after) =>
        (exact ? L.Applied : L.DifferentResult)+
        $" {L.Level} {after.Level}  ·  {L.Xp} {Display(after.Experience)}  ·  {L.Points} {after.Points}";

    internal static string Apply(Frame f,HeroEdit edit,out bool success)
    {
        success=false;
        string stale=L.CharacterChanged;
        if (_changesDisabled || !StackQueue.TryHero(f,edit.Owner,out var hero)) return L.CharacterUnavailable;
        bool writing=false;
        try
        {
            var h=Read(f,hero,true);
            if (h?.Details is not { Alive:true } d || !edit.Before.SameBudget(h)) return stale;
            HeroProgress? plan=null;
            switch (edit.Kind)
            {
                case HeroAction.Progress:
                    plan=HeroEdits.Preview(h,edit.Target);
                    if (!HeroEdits.SameProgress(edit.Before,h) || plan==null || plan.Difference==0) return stale;
                    if (plan.Difference>0 && LevelSystem.IsExperienceGainDisabled(f,hero,ExpSource.Cheat))
                        return L.XpDenied;
                    writing=true;
                    if (plan.Difference>0)
                        LevelSystem.AddXP(f,hero,new FP {RawValue=plan.Difference},ExpSource.Cheat,true);
                    else if (plan.Level<h.Level || h.Level==h.LevelCap)
                        return LowerProgress(f,hero,h,plan,out success);
                    else LevelSystem.RemoveXP(f,hero,new FP {RawValue=-plan.Difference});
                    break;
                case HeroAction.Redistribute:
                    if (edit.Delta is not { } delta) return L.PointsRejected;
                    writing=true;
                    return Redistribute(f,hero,h,delta,out success);
                case HeroAction.Restore:
                    if (!HeroEdits.CanRestore(h,edit.Focus)) return L.CannotRestore;
                    writing=true;
                    StatsSystem.Hero.FullyRestoreAllHeroStats(f,hero,edit.Focus);
                    break;
                default: return stale;
            }
            var after=Read(f,hero,true);
            if (after?.Details is not { } updated) throw new InvalidOperationException("Missing hero after operation");
            MelonLogger.Msg($"module=hero action={edit.Kind} level={h.Level}->{after.Level} xp={h.Experience}->{after.Experience} points={h.Points}->{after.Points}");
            if (plan!=null)
            {
                success=plan.Matches(after);
                return ProgressResult(success,after);
            }
            int count=edit.Focus?3:2;
            success=updated.Pools.Length>=count && updated.Pools.Take(count).All(p=>p.Max>0 && p.Current>=p.Max);
            return success ? L.Restored : L.PartialRestore;
        }
        catch (Exception error)
        {
            success=false;
            if (writing) _changesDisabled=true;
            MelonLogger.Error($"module=hero action={edit.Kind} writing={writing} error={error}");
            return writing ? L.Unconfirmed : L.HeroCheckFailed;
        }
    }
}
