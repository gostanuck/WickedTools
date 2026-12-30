using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;

namespace WickedTools.Items;

internal static partial class ItemEditor
{
    private static bool _upgradeWarning;

    // No SetLevel, UpdateItemStats, signals or writes to the frame from the view.
    // Keep the seed, creation level, effects, and the current owner's attributes.
    internal static WeaponReadout? PreviewUpgrade(ItemSheet sheet,int level)
    {
        var r=sheet.Revision;
        if (!r.Weapon || !r.AllowsLevel(level) || r.Level==level) return null;
        var k=r.Key;
        var entity=new EntityRef { Index=k.Item.Index,Version=k.Item.Version };
        try
        {
            if (GameView.Ready() is not { } view || GameView.Verified(view) is not { } frame ||
                !StackQueue.TryHero(frame,new(k.Session,k.Player,k.Hero),out var hero) ||
                !frame.Exists(entity) || InventoryReader.Identity(InventoryAPI.GetInventoryOwner(frame,entity))!=k.Hero ||
                StatsSystem.Utils.ClampItemUpgradeLevel(frame,level)!=level ||
                !ComponentReader.Read<ItemComponent>(frame,entity,out var item) || item.Data.Id.Value!=r.Id ||
                item.Seed!=r.Seed || item.CreationLevel!=r.CreationLevel || item.Level!=r.Level ||
                (int)item.Rarity!=r.Rarity || !ComponentReader.Read<AttributeComponent>(frame,hero,out var attributes))
                return null;
            var effects=ComponentReader.ReadBuffer<ItemEnchantmentComponent>(frame,entity,ItemEnchantmentComponent.SIZE);
            var stats=ComponentReader.ReadBuffer<ItemStatsComponent>(frame,entity,ItemStatsComponent.SIZE);
            if (effects==null || Convert.ToBase64String(effects)!=r.Effects || stats==null) return null;
            return WeaponReadout.Preview(sheet,level,
                n=>CalculateWeapon(frame,item,attributes,effects,stats,n));
        }
        catch (Exception error)
        {
            if (!_upgradeWarning) MelonLogger.Warning($"module=upgrade preview=unavailable error={error.Message}");
            _upgradeWarning=true;
            return null;
        }
    }

    private static unsafe WeaponReadout CalculateWeapon(Frame f, ItemComponent item, AttributeComponent attributes,
        byte[] effects,byte[] stats,int level)
    {
        item.Level=level;
        fixed (byte* buffer=(byte[])stats.Clone())
        fixed (byte* copy=(byte[])effects.Clone())
        {
            var result=(ItemStatsComponent*)buffer;
            var enchantments=(ItemEnchantmentComponent*)copy;
            result->Clean();
            ItemStatsSystem.ExtractUpgradedItemStats(f,&item,result,enchantments,false);
            ItemStatsSystem.ExtractTypeSpecificStats(f.Cast<IAssetResolutionContext>(),&item,result,false);
            ItemStatsSystem.ExtractAttributeScalingStats(f,&item,result,&attributes,false);
            ItemStatsSystem.ExtractPassiveItemStatModifiers(f,&item,result,enchantments,false);
            return new(result->GetStat(ItemStatType.Damage,default).AsFloat,
                result->GetStat(ItemStatType.Weight,default).AsFloat);
        }
    }
}
