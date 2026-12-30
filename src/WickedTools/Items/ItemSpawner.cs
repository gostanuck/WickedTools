using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.Items;

internal static class ItemSpawner
{
    internal static bool Disabled { get; private set; }

    // Read the live realm inventory, which is separate from both the bag and storage.
    internal static long RealmTotal(Frame frame, long id)
    {
        long total = 0;
        var items = InventoryAPI.GetRealmItems(frame).GetEnumerator();
        while (items.MoveNext())
        {
            var entity = items.Current.Entity;
            if (!entity.IsValid || !frame.Exists(entity) || ItemsAPI.GetOldData(frame,entity) is not { } data)
                throw new InvalidOperationException("Incomplete realm inventory");
            if (data.Guid.Value == id) total += ItemsAPI.GetCount(frame,entity);
        }
        return total;
    }

    // Only called by the verified simulation tick. Never pass a view asset or frame to this method.
    internal static string Apply(Frame frame, LocalTarget target, long id, string input, int grade, StoryGrant? approval,
        out bool success, long? expectedOwned=null)
    {
        success = false;
        const NewInventoryItemSource source = NewInventoryItemSource.Loot;
        bool writing = false;
        try
        {
            var session = frame.Game.Session;
            if (!frame.IsVerified || session == null || session.IsDestroyed || target.Session == 0 ||
                session.Pointer != target.Session || session.LocalPlayers.Count != 1)
                return L.SpawnSessionChanged;
            var player = session.LocalPlayers[0];
            if (player._index != target.Player || InventoryReader.LocalSession(frame, player) != target.Session)
                return L.SpawnSolo;
            var hero = frame.GetPlayerHero(player);
            if (!hero.IsValid || !frame.Exists(hero) || InventoryReader.Identity(hero) != target.Hero)
                return L.SpawnPlayerChanged;

            var guid = new AssetGuid { Value = id };
            if (!guid.IsValid) return L.UnknownId;
            var data = frame.FindAsset<HeroItemData>(guid);
            if (data == null || data.Guid.Value != id) return L.ItemUnavailable;
            var category = ItemsAPI.ItemToInventoryCategory(frame, data);
            string type = data.FilterType.ToString();
            bool ichor = ItemCatalog.IchorId(frame).Value==id;
            if (data.TryCast<RecipeItemData>()!=null && GameIntegration.HeroUnlocks.Known(frame,hero,id))
                return L.Learned;
            var reason = SpawnRules.Restriction(category.ToString(), data.IsRealmInventoryItem,
                data.CanBeDropped || data.CanBeDestroyed, type,
                data.CanBeStacked && data.UniqueItemConfig?.IsUnique != true, ichor);
            if (reason != null) return reason;
            int limit = data.CanBeStacked && ItemsAPI.CanBeStacked(data)
                ? ItemsAPI.GetMaxItemsInStack(frame, data, hero) : 1;
            if (ichor && limit<=0) limit=1;
            var plan = SpawnRules.Plan(input, limit);
            if (plan.Error != null) return plan.Error;
            if (SpawnRules.NeedsWarning(category.ToString(),type,ichor) &&
                approval?.Matches(target,id,plan.Count) != true)
                return L.ConfirmQuest;
            bool shared = data.IsRealmInventoryItem;
            if (!shared && (!InventoryAPI.HasRoomForItem(frame, hero, data, plan.Count, out int overflow, category) || overflow != 0))
                return L.BatchTooLarge;

            var before = InventoryReader.ReadItems(frame, player, hero);
            if (before.Skipped != 0) return L.IncompleteInventory;
            long total = shared ? RealmTotal(frame, id) : SpawnRules.Total(before, id);
            if (expectedOwned.HasValue && expectedOwned.Value!=total) return L.StackChanged;
            if (shared && total + plan.Count > limit)
                return $"{L.AlreadyInRealm} ×{total}. {L.ItemLimit} {limit}.";
            var config = data.UniqueItemConfig;
            bool variants = grade != 0 && SpawnRules.SupportsVariants(category.ToString(), type,
                config?.IsUnique == true, data.CanBeStacked,
                data.EquipType is EquippableItemType.Weapon or EquippableItemType.Gear);
            if (!SpawnRules.ValidVariant(grade,variants,plan.Count)) return L.UnsupportedRarity;
            var rarity = config != null && config.IsUnique ? config.UniqueRarity : (ItemRarity)grade;
            MelonLogger.Msg($"module=spawn event=begin frame={frame.Number} id={id} category={category} type={type} rarity={rarity} count={plan.Count} limit={limit} before={total}");
            writing = true;
            var item = ItemsAPI.Create(frame, data, plan.Count, rarity, source);
            if (!item.IsValid || !frame.Exists(item)) return L.SpawnFailed;
            if (ItemsAPI.GetOldData(frame, item)?.Guid.Value != id || ItemsAPI.GetCount(frame, item) != plan.Count ||
                (variants && ItemsAPI.GetRarity(frame,item) != rarity))
            {
                if (!InventoryAPI.TryGetItemOwner(frame, item, out var owner) || !owner.IsValid)
                    ItemsAPI.Destroy(frame, item);
                throw new InvalidOperationException("Created item does not match request");
            }

            // Loot transfer emits the game's pickup notification. Never emit a second event or drop excess.
            if (shared)
            {
                RealmInventoryAPI.AwardItem(frame, item, plan.Count, source, false);
                long inRealm = RealmTotal(frame, id);
                if (inRealm != total + plan.Count)
                    throw new InvalidOperationException($"Expected {total + plan.Count} in realm, got {inRealm}");
                MelonLogger.Msg($"module=spawn event=result id={id} added={plan.Count} realmAfter={inRealm} source={source}");
                success = true;
                return $"{L.Added} × {plan.Count}     ·     {L.InRealm}   {total} → {inRealm}";
            }
            InventoryAPI.TransferAll(frame, hero, item, source, false, false, true);
            var after = InventoryReader.ReadItems(frame, player, hero);
            long actual = SpawnRules.Total(after, id);
            if (after.Skipped != 0 || actual != total + plan.Count)
                throw new InvalidOperationException($"Expected {total + plan.Count}, got {actual}, skipped {after.Skipped}");
            if (variants && !after.Items.Any(x=>x.Id == id && x.Rarity == rarity.ToString() &&
                x.Instance != null && !before.Items.Any(old=>old.Instance==x.Instance)))
                throw new InvalidOperationException("Cannot confirm created variant");
            MelonLogger.Msg($"module=spawn event=result id={id} added={plan.Count} after={actual} source={source}");
            success = true;
            return $"{L.Added} × {plan.Count}     ·     {L.InInventory}   {total} → {actual}";
        }
        catch (Exception error)
        {
            MelonLogger.Error($"module=spawn id={id} writing={writing} error={error}");
            if (writing) Disabled = true;
            return writing ? L.SpawnDisabled :
                L.ItemCheckFailed;
        }
    }
}
