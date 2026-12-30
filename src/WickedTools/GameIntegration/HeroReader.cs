using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;

namespace WickedTools.GameIntegration;

internal static partial class HeroReader
{
    // This order matches the fields read below and the eight editor rows.
    private static readonly AttributeType[] Attributes =
    {
        AttributeType.Health, AttributeType.Stamina, AttributeType.Strength, AttributeType.Dexterity,
        AttributeType.Faith, AttributeType.Intelligence, AttributeType.ItemLoad, AttributeType.Focus
    };

    internal static AttributeMap<int> Allocation(int[] delta)
    {
        if (delta.Length != Attributes.Length) throw new ArgumentException(nameof(delta));
        var map = new AttributeMap<int>(0);
        for (int i = 0; i < Attributes.Length; i++) map[Attributes[i]] = delta[i];
        for (int i = 0; i < Attributes.Length; i++)
            if (map[Attributes[i]] != delta[i])
                throw new InvalidOperationException("Game attribute map does not match the preview");
        return map;
    }

    private static bool _reported, _progressFailed;
    private static (int Max, long Required) Progress(Frame frame, int level)
    {
        if (_progressFailed || level < 1) return default;
        try
        {
            int max = StatsSystem.Hero.GetMaxHeroLevel(frame);
            if (max < level) return default;
            return (max, level == max ? 0 : LevelSystem.GetExperienceToLevelUp(frame,level,level+1).RawValue);
        }
        catch (Exception error)
        {
            _progressFailed=true;
            MelonLogger.Warning($"module=hero progress=unavailable error={error.Message}");
            return default;
        }
    }
    internal static HeroStats? Read(Frame frame, EntityRef hero, bool fresh = false)
    {
        try
        {
            if (!ComponentReader.Read<LevelComponent>(frame,hero, out var level) ||
                !ComponentReader.Read<AttributeComponent>(frame,hero, out var a)) return null;
            var pools = new List<Pool>();
            var hp=ComponentReader.Copy(frame,hero,HealthComponent.SIZE,p=>new HealthComponent(p));
            if (hp!=null) pools.Add(new(L.Health,hp.Amount.RawValue,hp.MaxAmount.RawValue));
            if (ComponentReader.Copy(frame,hero,StaminaComponent.SIZE,p=>new StaminaComponent(p)) is { } stamina)
                pools.Add(new(L.Stamina,stamina.Amount.RawValue,stamina.MaxAmount.RawValue));
            if (ComponentReader.Read<FocusComponent>(frame,hero,out var focus))
                pools.Add(new(L.Focus,focus.Amount.RawValue,focus.MaxAmount.RawValue));
            var resources=pools.Select(p=>$"{p.Name}    {Display(p.Current)} / {Display(p.Max)}").ToArray();
            int currentLevel = LevelSystem.GetLevel(frame,hero);
            var progress=Progress(frame,currentLevel);
            return new(currentLevel, level.Experience.RawValue,
                LevelSystem.GetUnspentPoints(frame, hero),
                Values(a),resources,progress.Max,progress.Required,Details(frame,hero,a,level,
                    pools.ToArray(),hp!=null && !hp.IsDead,progress.Max,fresh));
        }
        catch (Exception error)
        {
            if (!_reported) MelonLogger.Warning($"module=hero error={error}");
            _reported = true;
            return null;
        }
    }
}
