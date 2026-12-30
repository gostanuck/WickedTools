using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;

namespace WickedTools.Inventory;

internal static class DiscardService
{
    private static volatile bool _disabled;
    internal static bool Available => !_disabled;

    internal static DiscardEntry? Inspect(Frame frame, EntityRef hero, EntityRef entity,
        HeroItemData data, StackKey key, ItemRow row)
    {
        if (_disabled || key.Session==0 || !DiscardRules.Eligible(row)) return null;
        try
        {
            var type=ItemsAPI.GetItemType(frame,entity);
            if (!Enum.IsDefined(type) || type.ToString()!=row.Type ||
                ItemsAPI.ItemToInventoryCategory(frame,data).ToString()!=row.Category ||
                data.IsRealmInventoryItem || !data.CanBeDestroyed || data.UniqueItemConfig?.IsUnique==true ||
                data.FilterType is SecondaryItemType.Key or SecondaryItemType.QuestItem or SecondaryItemType.Money ||
                data.ItemType.CustomItemType is CustomItemType.QuestItem or CustomItemType.Key or CustomItemType.Readable ||
                InventoryReader.Identity(InventoryAPI.GetInventoryOwner(frame,entity))!=key.Hero ||
                !ComponentReader.Read<InventoryItemComponent>(frame,entity,out var location) ||
                InventoryReader.Identity(location.Owner)!=key.Hero ||
                !ComponentReader.Read<ItemComponent>(frame,entity,out var item) || item.Data.Id.Value!=row.Id ||
                CommodityAPI.IsKeyItem(frame,entity) || !CommodityAPI.CanBeDiscarded(frame,entity) ||
                EquipmentAPI.IsItemEquipped(frame,hero,entity)) return null;
            return new(key,row.Id,row.Count!.Value,row.Level!.Value,row.Rarity,row.Category,row.Type,
                item.Seed,location.LastInventoryChangeTime.Ticks);
        }
        catch (Exception error)
        {
            _disabled=true;
            MelonLogger.Warning($"module=discard disabled=true error={error.Message}");
            return null;
        }
    }

    internal static string Execute(Frame frame,LocalTarget owner,DiscardEntry[] entries,out bool success)
    {
        success=false;
        if (_disabled || !StackQueue.TryHero(frame,owner,out var hero))
            return L.CheckRealm;
        var player=frame.Game.Session.LocalPlayers[0];
        var before=InventoryReader.ReadItems(frame,player,hero,inspectDiscard:true);
        if (_disabled || !DiscardRules.Validate(owner,entries,before))
            return L.ItemsChanged;
        var removed=new HashSet<EntityId>();
        long units=0;
        try
        {
            foreach (var entry in entries)
            {
                var id=entry.Key.Item;
                var entity=new EntityRef { Index=id.Index,Version=id.Version };
                // Each call can affect the next item. Re-read its live permissions and identity.
                if (!StackQueue.TryHero(frame,owner,out hero) || !frame.Exists(entity) ||
                    ItemsAPI.GetOldData(frame,entity) is not { } data || data.Guid.Value!=entry.Id ||
                    ItemsAPI.GetCount(frame,entity)!=entry.Count || ItemsAPI.GetLevel(frame,entity)!=entry.Level ||
                    ItemsAPI.GetRarity(frame,entity).ToString()!=entry.Rarity ||
                    Inspect(frame,hero,entity,data,entry.Key,before.Items.Single(r=>r.Instance==id))!=entry)
                    break;
                VendorAPI.DiscardItem(frame,hero,entity,entry.Count);
                if (frame.Exists(entity) && ItemsAPI.GetCount(frame,entity)!=0) break;
                removed.Add(id);
                units+=entry.Count;
            }
            var after=InventoryReader.ReadItems(frame,player,hero);
            if (removed.Count==0 || !DiscardRules.Confirm(before,after,removed))
                throw new InvalidOperationException("Could not verify discard result");
            success=removed.Count==entries.Length;
            return $"{L.Removed}   {removed.Count} {L.Of} {entries.Length}   ·   {L.UnitsLower}   {units}" +
                (success ? "" : $". {L.CheckSkipped}");
        }
        catch (Exception error)
        {
            _disabled=true;
            MelonLogger.Error($"module=discard disabled=true processed={removed.Count} error={error}");
            return L.CheckRemoval;
        }
    }
}
