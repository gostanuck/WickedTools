using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.Items;

internal readonly record struct ProjectStack(long Id,int Count,long Expected);

internal static class ProjectGrant
{
    // Reserve the bag space for all materials together before the first pickup.
    internal static string? Prepare(Frame frame,LocalTarget target,MaterialNeed[] requirements,
        IReadOnlyDictionary<long,int> storage,MaterialCost[] requested,
        out ProjectStack[] stacks)
    {
        stacks=Array.Empty<ProjectStack>();
        try
        {
            if (ItemSpawner.Disabled) return L.SpawnDisabled;
            if (!StackQueue.TryHero(frame,target,out var hero)) return L.WorldChanged;
            var bag=InventoryReader.ReadItems(frame,frame.Game.Session.LocalPlayers[0],hero);
            if (bag.Skipped!=0) return L.IncompleteInventory;
            var costs=BuildingProjects.Shortfall(requirements,id=>SpawnRules.Total(bag,id),storage);
            // Never give more than the player saw, even if they spent materials after clicking.
            if (costs.Any(c=>!requested.Any(r=>r.Id==c.Id && r.Count>=c.Count))) return L.StackChanged;
            var free=EquipmentReader.ReadCapacity(frame,hero).ToDictionary(c=>c.Category,c=>(long)c.Max-c.Used);
            var plan=new List<ProjectStack>();
            foreach (var cost in costs)
            {
                long owned=SpawnRules.Total(bag,cost.Id);
                int count=cost.Count;
                var guid=new AssetGuid { Value=cost.Id };
                if (!guid.IsValid || frame.FindAsset<HeroItemData>(guid) is not { } item ||
                    item.Guid.Value!=cost.Id || item.IsRealmInventoryItem || item.UniqueItemConfig?.IsUnique==true ||
                    item.TryCast<RecipeItemData>()!=null || ItemCatalog.IchorId(frame).Value==cost.Id)
                    return L.ItemUnavailable;
                var bagType=ItemsAPI.ItemToInventoryCategory(frame,item);
                string category=bagType.ToString();
                string type=item.FilterType.ToString();
                if (!SpawnRules.EditableStack(category,type,item.CanBeDropped || item.CanBeDestroyed))
                    return L.ItemUnavailable;
                int limit=item.CanBeStacked && ItemsAPI.CanBeStacked(item)
                    ? ItemsAPI.GetMaxItemsInStack(frame,item,hero) : 1;
                if (limit<1) return L.UnknownLimit;
                if (!free.TryGetValue(category,out long slots)) return L.IncompleteInventory;
                long needed=BuildingProjects.SlotsNeeded(new(cost.Id,count),limit,bag);
                if (needed>slots || !InventoryAPI.HasRoomForItem(frame,hero,item,Math.Min(count,limit),out int overflow,bagType)
                    || overflow!=0) return L.BatchTooLarge;
                free[category]=slots-needed;
                while (count>0)
                {
                    int chunk=Math.Min(count,limit);
                    plan.Add(new(cost.Id,chunk,owned));
                    count-=chunk;
                    owned+=chunk;
                }
            }
            stacks=plan.ToArray();
            return null;
        }
        catch (Exception error)
        {
            MelonLogger.Warning($"module=projects check={error}");
            return L.ItemCheckFailed;
        }
    }
}
