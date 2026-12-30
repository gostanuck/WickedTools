using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppPhoton.Deterministic;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.GameIntegration;

internal static partial class Gameplay
{
    private static readonly Dictionary<Effect,bool> Hooks = new();

    internal static bool Available(Effect effect) => effect switch
    {
        Effect.Experience => HasXp,
        Effect.Wear => HasWear,
        _ => _harmony != null && (!Hooks.TryGetValue(effect,out bool installed) || installed)
    };

    internal static Sample Sample(LocalTarget? target,Effect effect) =>
        _active is { } b && b.Owner == target ? b.Samples.Read(effect) : default;

    private static bool Prepare(Rules settings)
    {
        foreach (var effect in Enum.GetValues<Effect>())
        {
            if (!settings.Needs(effect)) continue;
            if (!Available(effect)) return false;
            if (effect is Effect.Experience or Effect.Wear || Hooks.ContainsKey(effect)) continue;
            try
            {
                Attach(effect);
                Hooks[effect]=true;
                MelonLogger.Msg($"module=rules enabledHook={effect}");
            }
            catch (Exception error)
            {
                Hooks[effect]=false;
                MelonLogger.Warning($"module=rules unavailable={effect} error={error}");
                return false;
            }
        }
        return true;
    }

    private static int NativeSize<T>() where T:unmanaged
    {
        uint alignment=0;
        var pointer=Il2CppClassPointerStore<T>.NativeClassPtr;
        if (pointer==IntPtr.Zero) throw new NotSupportedException(typeof(T).Name);
        return IL2CPP.il2cpp_class_value_size(pointer,ref alignment);
    }

    private static unsafe void Attach(Effect effect)
    {
        void Patch(Type type,string name,Type result,string method,bool after,params Type[] signature)
        {
            var original=AccessTools.DeclaredMethod(type,name,signature);
            bool isStatic = effect != Effect.Healing;
            if (original == null || original.IsStatic != isStatic || original.ReturnType != result)
                throw new MissingMethodException(type.Name,name);
            var patch=new HarmonyMethod(typeof(Gameplay),method);
            _harmony!.Patch(original,prefix:after ? null : patch,postfix:after ? patch : null);
        }
        var frame=typeof(Frame);
        var entity=typeof(EntityRef);
        switch (effect)
        {
            case Effect.Damage:
                // Proxy is a trailing inline buffer. The generated type may only describe its first
                // element. Keep the original references throughout, never copy or replace either struct.
                if (NativeSize<Damage>()!=Damage.SIZE || sizeof(Damage)>Damage.SIZE ||
                    sizeof(DamageResponse)!=DamageResponse.SIZE || NativeSize<DamageResponse>()!=DamageResponse.SIZE)
                    throw new NotSupportedException("Unexpected damage layout");
                Patch(typeof(DamageResolverSystem),nameof(DamageResolverSystem.ResolveDamage),typeof(void),
                    nameof(OnDamage),false,frame,typeof(Damage).MakeByRefType(),typeof(DamageResponse).MakeByRefType());
                break;
            case Effect.Healing:
                // ResolveRequest receives both structures by reference. RequestHealthPayload would
                // pass the variable-size proxy buffer by value through the generated wrapper.
                if (NativeSize<PayloadRequestMeta>()<sizeof(PayloadRequestMeta) ||
                    NativeSize<HealthPayloadRequest>()!=sizeof(HealthPayloadRequest) ||
                    NativeSize<PayloadResponse>()!=sizeof(PayloadResponse))
                    throw new NotSupportedException("Unexpected payload layout");
                Patch(typeof(PayloadsSystem.HealthPayloadSystem),"ResolveRequest",typeof(PayloadResponse),nameof(OnHealing),
                    false,frame,typeof(PayloadRequestMeta).MakeByRefType(),typeof(HealthPayloadRequest).MakeByRefType());
                break;
            case Effect.Cost:
                Patch(typeof(StatsSystem.Hero),nameof(StatsSystem.Hero.GetStaminaCost),typeof(FP),nameof(OnCost),
                    true,frame,entity,typeof(FP),typeof(ActionCostType));
                break;
            case Effect.Recovery:
                Patch(typeof(StaminaSystem),nameof(StaminaSystem.GetActionStaminaRecoveryMultiplier),typeof(FP),
                    nameof(OnRecovery),true,frame,entity);
                break;
            case Effect.Crafting:
                Patch(typeof(EconomyAPI),nameof(EconomyAPI.GetCraftingIngredients),
                    typeof(Il2CppReferenceArray<ItemReagentData>),nameof(OnRecipe),true,frame,typeof(HeroItemData),entity);
                break;
            case Effect.Resources:
                Patch(typeof(InventoryAPI),nameof(InventoryAPI.NotifyItemAdded),typeof(void),nameof(OnHarvest),
                    true,frame,entity,entity,entity,entity,typeof(int),typeof(NewInventoryItemSource),typeof(bool));
                break;
            default: throw new NotSupportedException(effect.ToString());
        }
    }

    private static Binding? ForHero(Frame frame,EntityRef target,Effect effect)
    {
        var b = _active;
        return b != null && InventoryReader.Identity(target) == b.Owner.Hero &&
            b.Combat.Settings.Needs(effect) && StackQueue.TryHero(frame,b.Owner,out _) ? b : null;
    }

    private static void Adjust(Frame frame,EntityRef target,Effect effect,ref FP value)
    {
        try
        {
            if (value.RawValue <= 0 || ForHero(frame,target,effect) is not { } b) return;
            long raw=value.RawValue;
            long adjusted=b.Combat.Settings.Scale(effect,raw);
            b.Samples.Record(effect,raw,adjusted);
            value.RawValue=adjusted;
        }
        catch (Exception error) { Disable(error); }
    }

    private static void OnDamage(Frame __0,ref Damage __1)
    {
        const DamageFlags skip = DamageFlags.True | DamageFlags.InstaKill | DamageFlags.IgnoreInvincibility;
        if ((__1.Flags & skip)==0) Adjust(__0,__1.HitEntity,Effect.Damage,ref __1.Amount);
    }
    private static void OnHealing(Frame __0,ref PayloadRequestMeta __1,ref HealthPayloadRequest __2) =>
        Adjust(__0,__1.Target,Effect.Healing,ref __2.Amount);
    private static void OnCost(Frame __0,EntityRef __1,ref FP __result) =>
        Adjust(__0,__1,Effect.Cost,ref __result);
    private static void OnRecovery(Frame __0,EntityRef __1,ref FP __result) =>
        Adjust(__0,__1,Effect.Recovery,ref __result);

    private static bool Material(HeroItemData data) => data.CanBeStacked && !data.IsRealmInventoryItem &&
        data.UniqueItemConfig?.IsUnique != true &&
        data.ItemType.CustomItemType is not (CustomItemType.Key or CustomItemType.QuestItem or CustomItemType.Readable) &&
        data.FilterType is SecondaryItemType.Resources or SecondaryItemType.HighQualityResources or
            SecondaryItemType.Ingredients or SecondaryItemType.Component or SecondaryItemType.EnchantmentResources or
            SecondaryItemType.Alloy or SecondaryItemType.Seeds;

    private static void OnRecipe(Frame __0,EntityRef __2,ref Il2CppReferenceArray<ItemReagentData> __result)
    {
        try
        {
            if (__result == null || ForHero(__0,__2,Effect.Crafting) is not { } b ||
                __result.Length is < 1 or > 64) return;
            // A recipe may point at a shared array and shared entries. Never mutate either.
            var clone=new Il2CppReferenceArray<ItemReagentData>(__result.Length);
            long original=0, adjusted=0;
            for (int i=0;i<clone.Length;i++)
            {
                var old=__result[i];
                if (old == null || old.RequiredItemCount<1 || !old.RequiredItem.Id.IsValid ||
                    __0.FindAsset<HeroItemData>(old.RequiredItem.Id) is not { } data ||
                    data.Guid.Value!=old.RequiredItem.Id.Value || !Material(data)) return;
                int count=b.Combat.Settings.Reagent(old.RequiredItemCount);
                clone[i]=new ItemReagentData { RequiredItem=old.RequiredItem, RequiredItemCount=count };
                original+=old.RequiredItemCount;
                adjusted+=count;
            }
            b.Samples.Record(Effect.Crafting,original,adjusted);
            if (adjusted!=original) __result=clone;
        }
        catch (Exception error) { Disable(error); }
    }
}
