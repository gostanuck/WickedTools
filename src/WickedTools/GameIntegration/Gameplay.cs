using HarmonyLib;
using Il2CppPhoton.Deterministic;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.GameIntegration;

internal static partial class Gameplay
{
    private sealed record Binding(LocalTarget Owner, CombatRules Combat)
    {
        internal readonly RuleSamples Samples = new();
        internal readonly HarvestQueue Harvest = new();
    }
    private static HarmonyLib.Harmony? _harmony;
    private static volatile Binding? _active;
    internal static bool HasXp { get; private set; }
    internal static bool HasWear { get; private set; }

    internal static void Install(HarmonyLib.Harmony harmony)
    {
        _harmony = harmony;
        bool Bind(Type type, string name, string handler, params Type[] signature)
        {
            try
            {
                harmony.Patch(AccessTools.DeclaredMethod(type, name, signature),
                    prefix: new HarmonyMethod(typeof(Gameplay), handler));
                return true;
            }
            catch (Exception error)
            {
                MelonLogger.Warning($"module=rules hook={name} error={error}");
                return false;
            }
        }
        HasXp = Bind(typeof(LevelSystem), nameof(LevelSystem.AddXP), nameof(OnXp),
            typeof(Frame), typeof(EntityRef), typeof(FP), typeof(ExpSource), typeof(bool));
        HasWear = Bind(typeof(DurabilityAPI), nameof(DurabilityAPI.TryApplyDamage), nameof(OnWear),
            typeof(Frame), typeof(EntityRef), typeof(int), typeof(DurabilityLossReason), typeof(int).MakeByRefType());
        MelonLogger.Msg($"module=rules xp={HasXp} wear={HasWear}");
    }

    private static long _nextOwnerCheck;

    // SessionData is idle while the overlay is closed. Expire the binding on a world transition
    // even if the player does not reopen the overlay until a later session.
    internal static void CheckHiddenOwner()
    {
        if (_active is not { } active || Environment.TickCount64 < _nextOwnerCheck) return;
        _nextOwnerCheck=Environment.TickCount64+1000;
        try
        {
            if (InventoryReader.CurrentTarget()!=active.Owner) Clear();
        }
        catch (Exception error) { Disable(error); }
    }

    internal static bool Apply(LocalTarget? owner, Rules rules)
    {
        if (_active is { } current && current.Owner == owner && current.Combat.Settings == rules) return true;
        if (owner == null || !rules.Valid || !Prepare(rules)) return false;
        _active = rules.Master ? new(owner.Value, new CombatRules(rules)) : null;
        return true;
    }

    internal static RuleEvents Events(LocalTarget? owner) =>
        _active is { } active && active.Owner == owner ? active.Combat.Read() : default;

    internal static bool Enabled(LocalTarget? owner) => _active is { } active && active.Owner == owner;
    internal static void Clear() => _active = null;

    internal static void OnXp(Frame __0, EntityRef __1, ref FP __2, ExpSource __3, bool __4)
    {
        var binding = _active;
        if (binding == null || !binding.Combat.Settings.Experience || __4 ||
            __3 is not (ExpSource.EnemyKill or ExpSource.ActivityReward)) return;
        try
        {
            if (StackQueue.TryHero(__0, binding.Owner, out var hero) &&
                InventoryReader.Identity(__1) == InventoryReader.Identity(hero))
                __2.RawValue = binding.Combat.Experience(__2.RawValue);
        }
        catch (Exception error) { Disable(error); }
    }

    internal static void OnWear(Frame __0, EntityRef __1, ref int __2, DurabilityLossReason __3)
    {
        var binding = _active;
        if (binding == null || !binding.Combat.Settings.Wear ||
            __3 is not (DurabilityLossReason.DamageTaken or DurabilityLossReason.DamageDealt)) return;
        try
        {
            if (StackQueue.TryHero(__0, binding.Owner, out var hero) && __0.Exists(__1) &&
                EquipmentAPI.IsItemEquipped(__0, hero, __1) &&
                InventoryReader.Identity(InventoryAPI.GetInventoryOwner(__0, __1)) == binding.Owner.Hero)
                __2 = binding.Combat.Wear(InventoryReader.Identity(__1), __2);
        }
        catch (Exception error) { Disable(error); }
    }

    private static void Disable(Exception error)
    {
        Clear();
        MelonLogger.Error($"module=rules disabled=true error={error}");
    }
}
