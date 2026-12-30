namespace WickedTools.Core;

internal readonly record struct EntityId(int Index, int Version);
internal readonly record struct StackKey(nint Session, int Player, EntityId Hero, EntityId Item);
internal sealed record StackState(StackKey Key, long Id, string Category, string Type, string Rarity,
    int Level, int Count, int Limit, bool Equipped = false)
{
    internal bool Compatible(StackState other) =>
        !other.Equipped && Key.Item != other.Key.Item && Key with { Item = other.Key.Item } == other.Key &&
        Id == other.Id && Category == other.Category && Type == other.Type &&
        Rarity == other.Rarity && Level == other.Level;
}

internal enum StackAction { Set, Merge }

internal readonly record struct StackPlan(int Count, string? Error)
{
    internal static StackPlan Reject(string reason) => new(0, reason);
}

internal static class StackRules
{
    internal static bool LocalOnly(bool localMode, bool local, bool online, bool replay,
        bool running, int localPlayers) => localMode && local && !online && !replay && running && localPlayers == 1;

    internal static bool Valid(int count, int limit) => limit > 1 && count > 0 && count <= limit;

    internal static (StackState Receiver,StackState Donor)? Pair(StackState first,StackState second,
        StackState? preferred,StackState? liveFirst,StackState? liveSecond)
    {
        if (first != liveFirst || second != liveSecond) return null;
        bool forward = Plan(StackAction.Merge,first,first,"",second,second).Error == null;
        bool reverse = Plan(StackAction.Merge,second,second,"",first,first).Error == null;
        if (reverse && (preferred == second || !forward)) return (second,first);
        return forward ? (first,second) : null;
    }

    // Merge consumes the entire donor into the selected stack. No implicit overflow or partial moves.
    internal static StackPlan Plan(StackAction action, StackState selected, StackState? current,
        string input, StackState? donor = null, StackState? liveDonor = null)
    {
        if (current != selected || !Valid(selected.Count, selected.Limit))
            return StackPlan.Reject(L.StackChanged);
        if (action == StackAction.Merge)
        {
            if (donor == null || donor != liveDonor || !selected.Compatible(donor) ||
                !Valid(donor.Count, donor.Limit))
                return StackPlan.Reject(L.SecondStack);
            if (donor.Count > selected.Limit - selected.Count)
                return StackPlan.Reject($"{L.NoRoom} {selected.Limit - selected.Count} {L.Of} {selected.Limit}.");
            return new(selected.Count + donor.Count, null);
        }

        var plan = SpawnRules.Plan(input, selected.Limit);
        if (action != StackAction.Set || plan.Count == selected.Count)
            return StackPlan.Reject(L.Unchanged);
        return plan;
    }
}
