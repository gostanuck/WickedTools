using Il2CppMoon.Forsaken;
using Il2CppQuantum;
using WickedTools.Core;
using FP=Il2CppPhoton.Deterministic.FP;

namespace WickedTools.Items;

internal sealed partial class ItemDescriptions
{
    // The localized description of a facet is its title. Its bonuses and penalties are
    // separate modifiers, even when two facets share the same asset name.
    private static string TraitChanges(EnchantmentData data,IAssetResolutionContext ctx,ScalingMeta scale)
    {
        var source=data.ModifierDataRef.Get(ctx);
        if (source==null || source.Guid.Value!=data.ModifierDataRef.Id.Value || source.Modifiers is not { } mods)
            return "";
        var changes=new List<string>();
        var interval=new Il2CppSystem.Nullable<FP>();
        for (int i=0;i<mods.Count;i++)
        {
            var mod=mods[i];
            if (mod?.TryCast<ItemStatModifier>() is { } item)
            {
                var change=item.GetStatModificationProbe(ctx,scale,interval);
                if (change.Value.RawValue==0) continue;
                string label=change.Type switch
                {
                    ItemStatType.Armor => L.Armor,
                    ItemStatType.ShieldArmor => L.ShieldArmor,
                    ItemStatType.PoiseDefense => L.Poise,
                    ItemStatType.PoiseDamage => L.PoiseDamage,
                    ItemStatType.PoiseDamageOnBlock => L.PoiseOnBlock,
                    ItemStatType.Weight => L.Weight,
                    ItemStatType.Durability => L.Durability,
                    ItemStatType.Damage => L.Damage,
                    ItemStatType.CriticalChance => L.CritChance,
                    ItemStatType.CriticalDamage => L.CritDamage,
                    ItemStatType.FocusGain => L.FocusGain,
                    ItemStatType.FocusGainOnHit => L.FocusOnHit,
                    ItemStatType.FocusGainOnBlock => L.FocusOnBlock,
                    ItemStatType.StaminaRegen => L.StaminaRegen,
                    ItemStatType.AttackStaminaCost => L.AttackCost,
                    _ => change.Type.ToString()
                };
                var value=ItemStatModificationExtension.GetStatModificationValuePreview(change,StatPreviewMode.Signed);
                changes.Add(label+" "+BrowseLabels.Plain(value,48));
            }
            else if (mod?.TryCast<StatModifier>() is { } stat)
            {
                var change=stat.GetStatModificationProbe(scale,interval);
                if (change.StatValue.RawValue==0) continue;
                string label=change.Type switch
                {
                    StatType.PlagueDamageTaken => L.PlagueTaken,
                    StatType.IceDamageTaken => L.IceTaken,
                    StatType.FireDamageTaken => L.FireTaken,
                    StatType.LightningDamageTaken => L.LightningTaken,
                    StatType.AttackSpeed => L.AttackSpeed,
                    StatType.MovementSpeed => L.MovementSpeed,
                    _ => change.Type.ToString()
                };
                if (change.Type is StatType.PlagueDamageTaken or StatType.IceDamageTaken or
                    StatType.FireDamageTaken or StatType.LightningDamageTaken)
                    changes.Add(TraitDescription.DamageTaken(label,change.StatValue.AsDouble));
                else
                {
                    var value=StatPreviewExtenstion.GetStatModificationValuePreview(change.Type,
                        change.ModificationType,change.StatValue,StatPreviewMode.Signed);
                    changes.Add(label+" "+BrowseLabels.Plain(value,48));
                }
            }
            else if (mod?.TryCast<DamageSchoolOverrideModifier>() is { } school)
                changes.Add(L.DamageType+" — "+BrowseLabels.Plain(InventoryHelper.GetDamageSchoolString(school.DamageSchool),60));
            else if (mod?.TryCast<ItemSpecialStateModifier>()?.ItemSpecialState==ItemSpecialState.Indestructible)
                changes.Add(L.Indestructible);
        }
        return TraitDescription.Join(changes);
    }
}
