using Il2Cpp;
using Il2CppQuantum;
using MelonLoader;
using System.Runtime.InteropServices;
using WickedTools.Core;
using WickedTools.GameIntegration;

namespace WickedTools.Inventory;

internal static class EquipmentReader
{
    private static bool _reported;

    internal static ItemRow Describe(Frame frame, EntityRef entity, ItemRow row, StackKey key,
        RuntimeAssetResolutionContext? context)
    {
        try
        {
            if (ComponentReader.Has<DurabilityComponent>(frame,entity))
            {
                int amount = DurabilityAPI.GetAmount(frame, entity);
                int max = DurabilityAPI.GetMax(frame, entity);
                if (max > 0)
                {
                    bool canRepair = amount >= 0 && amount < max && DurabilityAPI.IsRepairable(frame, entity)
                        && !DurabilityAPI.IsIndestructible(frame, entity);
                    row = row with { Repair = new Gear(key, row.Id, row.Level!.Value, row.Rarity,
                        amount, max, row.Equipped, canRepair) };
                }
            }
            if (context == null || !ComponentReader.Has<ItemEnchantmentComponent>(frame,entity)) return row;
            string Name(AssetGuid id) => context.FindName(id) ?? id.Value.ToString();
            var effects = new List<string>();
            int count = EnchantmentsAPI.GetEnchantmentCount(frame, entity);
            for (int i = 0; i < count; i++)
                if (EnchantmentsAPI.TryGetEnchantmentAtIndex(frame, entity, i, out var effect))
                    effects.Add($"{Name(effect.Asset.Id)}  ·  {EnchantmentsAPI.GetEnchantmentQualityPercent(frame, entity, i)}%");
            var gems = new List<string>();
            int slots = EnchantmentsAPI.GetGemSlotCount(frame, entity);
            for (int i = 0; i < slots; i++)
                gems.Add(EnchantmentsAPI.TryGetGemAtIndex(frame, entity, i, out var gem) && gem.GemRef.Id.IsValid
                    ? Name(gem.GemRef.Id) : "");
            return row with { Effects = effects.ToArray(), Sockets = gems.ToArray() };
        }
        catch (Exception error) { Report(error); return row; }
    }

    // The IL2CPP Nullable<int> wrapper can hide a valid limit. Read the inline
    // limits on the inventory entity, preserving the count and stack override.
    internal static bool ReadBags(Frame frame,EntityRef hero,out EntityRef entity,out InventoryComponent bags)
    {
        entity=ComponentReader.Has<InventoryComponent>(frame,hero) ? hero : InventoryAPI.GetInventoryEntity(frame,hero);
        return ComponentReader.Read(frame,entity,out bags);
    }

    internal static Span<int> BagLimits(ref InventoryComponent bags)
    {
        int count=Constants.InventoryCategoryCount;
        if (count!=6 || InventoryComponent.SIZE!=(count+2)*sizeof(int) ||
            Marshal.OffsetOf<InventoryComponent>(nameof(InventoryComponent.InventoryCategoryLimits))!=IntPtr.Zero ||
            Marshal.OffsetOf<InventoryComponent>(nameof(InventoryComponent.ItemCount)).ToInt32()!=count*sizeof(int))
            throw new NotSupportedException("Unexpected inventory limits layout");
        return MemoryMarshal.Cast<InventoryComponent,int>(MemoryMarshal.CreateSpan(ref bags,1))[..count];
    }

    internal static Capacity[] ReadCapacity(Frame frame, EntityRef hero)
    {
        var list = new List<Capacity>();
        try
        {
            int[]? limits=null;
            try
            {
                if (ReadBags(frame,hero,out _,out var bags))
                    limits=BagLimits(ref bags).ToArray();
            }
            catch (Exception error) { Report(error); }
            foreach (var category in new[] { InventoryCategory.Gear, InventoryCategory.Items,
                InventoryCategory.Resources, InventoryCategory.Food, InventoryCategory.Misc })
            {
                try
                {
                    int limit;
                    if (limits!=null) limit=limits[(int)category];
                    else
                    {
                        var fallback=InventoryAPI.GetLimitedInventoryCount(frame,hero,category);
                        if (fallback is not { HasValue:true }) continue;
                        limit=fallback.Value;
                    }
                    if (limit>0 && limit<=Constants.MaxInventorySlots)
                        list.Add(new(category.ToString(),InventoryAPI.GetNonEquippedItemCount(frame,hero,category),
                            limit,CanShrink:limits!=null));
                }
                catch (Exception error) { Report(error); }
            }
        }
        catch (Exception error) { Report(error); }
        return list.ToArray();
    }

    private static void Report(Exception error)
    {
        if (!_reported) MelonLogger.Warning($"module=equipment error={error}");
        _reported = true;
    }
}
