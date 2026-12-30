using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;

namespace WickedTools.Inventory;

internal static class StackEditor
{
    internal static bool Disabled { get; private set; }
    private static string Blocked => L.WritesDisabled;

    internal static string Apply(Frame frame, StackAction action, StackState selected, string input, StackState? donor, out bool success)
    {
        success = false;
        if (Disabled) return Blocked;
        bool writing = false;
        try
        {
            var session = frame.Game.Session;
            if (!frame.IsVerified || session == null || session.IsDestroyed || session.Pointer != selected.Key.Session ||
                session.LocalPlayers.Count != 1 || InventoryReader.LocalSession(frame, session.LocalPlayers[0]) != selected.Key.Session)
                return L.SessionChanged;
            var player = session.LocalPlayers[0];
            var hero = frame.GetPlayerHero(player);
            if (player._index != selected.Key.Player || !hero.IsValid || !frame.Exists(hero) ||
                InventoryReader.Identity(hero) != selected.Key.Hero) return L.PlayerChanged;
            // Rebuild the personal inventory, including local session, owner and equipment checks.
            var snapshot = InventoryReader.ReadItems(frame, player, hero);
            if (snapshot.Skipped != 0) return L.Incomplete;
            StackState? Find(StackState expected) =>
                snapshot.Items.SingleOrDefault(x => x.Stack?.Key == expected.Key)?.Stack;
            var plan = StackRules.Plan(action, selected, Find(selected), input, donor,
                donor == null ? null : Find(donor));
            if (plan.Error != null) return plan.Error;
            var item = Entity(selected.Key.Item);
            if (action == StackAction.Merge && !InventoryAPI.MatchesData(frame, item, Entity(donor!.Key.Item)))
                return L.IncompatibleStacks;

            var originals = snapshot.Items.Where(x => x.Id == selected.Id && x.Stack != null)
                .Select(x => x.Stack!).ToArray();
            MelonLogger.Msg($"module=stacks event=begin action={action} frame={frame.Number} id={selected.Id} stack={item.Index} before={selected.Count} limit={selected.Limit} target={plan.Count} donor={donor?.Key.Item.Index} donorCount={donor?.Count}");
            writing = true;
            var message = Execute(frame, hero, item, action, selected, plan, donor, originals, out success);
            MelonLogger.Msg($"module=stacks event=result action={action} result={message}");
            return message;
        }
        catch (Exception error)
        {
            MelonLogger.Error($"module=stacks action={action} writing={writing} error={error}");
            if (writing) Disabled = true;
            return writing ? Blocked : L.StackCheckFailed;
        }
    }

    private static EntityRef Entity(EntityId id) => new() { Index = id.Index, Version = id.Version };

    private static void Resize(Frame frame, EntityRef item, int count, int limit)
    {
        int before = ItemsAPI.GetCount(frame, item);
        if (!StackRules.Valid(before, limit) || !StackRules.Valid(count, limit))
            throw new InvalidOperationException($"Invalid count {before} -> {count} / {limit}");
        if (before < count) InventoryAPI.AddToStack(frame, item, count - before, limit);
        if (before > count) InventoryAPI.RemoveCountFromStack(frame, item, before - count);
        if (!frame.Exists(item) || ItemsAPI.GetCount(frame, item) != count)
            throw new InvalidOperationException($"Unexpected count after resize of #{item.Index}");
    }

    private static string Execute(Frame frame, EntityRef hero, EntityRef item, StackAction action,
        StackState selected, StackPlan plan, StackState? donor, StackState[] originals, out bool success)
    {
        success = false;
        var expected = originals.ToDictionary(x => x.Key.Item, x => x.Count);
        expected[selected.Key.Item] = plan.Count;
        try
        {
            Resize(frame, item, plan.Count, selected.Limit);
            if (action == StackAction.Merge)
            {
                var source = Entity(donor!.Key.Item);
                // Removal can leave an empty entity with its old owner until the end of this tick.
                if (!InventoryAPI.RemoveItem(frame, source) ||
                    (frame.Exists(source) && ItemsAPI.GetCount(frame, source) != 0))
                    throw new InvalidOperationException("Donor stack was not consumed");
                expected.Remove(donor.Key.Item);
            }
            Verify(frame, hero, selected, expected);
        }
        catch (Exception error)
        {
            if (donor != null)
            {
                var source = Entity(donor.Key.Item);
                // Never subtract the credit if the game has already consumed the donor.
                if (!frame.Exists(source) || ItemsAPI.GetCount(frame, source) != donor.Count)
                    throw new InvalidOperationException("Donor changed. Refusing unsafe rollback.", error);
            }
            MelonLogger.Warning($"module=stacks event=rollback cause={error}");
            // Never try to recreate a removed original or write to an unknown owner.
            foreach (var original in originals)
            {
                var entity = Entity(original.Key.Item);
                if (!frame.Exists(entity) || InventoryReader.Identity(InventoryAPI.GetInventoryOwner(frame, entity)) != selected.Key.Hero)
                    throw new InvalidOperationException("Original stack no longer available", error);
            }
            foreach (var original in originals)
                Resize(frame, Entity(original.Key.Item), original.Count, original.Limit);
            Verify(frame, hero, selected, originals.ToDictionary(x => x.Key.Item, x => x.Count));
            return L.Rejected;
        }

        success = true;
        return action switch
        {
            StackAction.Merge => $"{L.Merged} · {selected.Count} + {donor!.Count} = {plan.Count} {L.Into} #{item.Index}",
            _ => $"{L.Stack} #{item.Index} · {L.Was} {selected.Count}{L.NowCount} {plan.Count} {L.Of} {selected.Limit}"
        };
    }

    private static void Verify(Frame frame, EntityRef hero, StackState selected, Dictionary<EntityId, int> expected)
    {
        var snapshot = InventoryReader.ReadItems(frame, frame.Game.Session.LocalPlayers[0], hero);
        var actual = snapshot.Items.Where(x => x.Stack != null && x.Id == selected.Id)
            .Select(x => x.Stack!).ToArray();
        if (snapshot.Skipped != 0 || actual.Length != expected.Count ||
            actual.Any(x => x.Key.Session != selected.Key.Session || x.Key.Hero != selected.Key.Hero ||
                !expected.TryGetValue(x.Key.Item, out int count) || count != x.Count))
            throw new InvalidOperationException("Inventory does not match the requested distribution");
    }
}
