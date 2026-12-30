namespace WickedTools.Core;

// These are arguments supplied to the game, before the game's own bonuses and caps.
internal readonly record struct RuleEvents(long XpCount, long XpBefore, long XpAfter,
    long WearCount, long WearBefore, long WearAfter, EntityId LastItem, int LastLoss, int LastApplied);

internal sealed class CombatRules
{
    private readonly object _gate = new();
    private readonly Dictionary<int, (int Version, int Remainder)> _carry = new();
    private RuleEvents _events;
    internal Rules Settings { get; }

    internal CombatRules(Rules settings) => Settings = settings;

    internal RuleEvents Read()
    {
        lock (_gate) return _events;
    }

    internal long Experience(long raw)
    {
        if (!Settings.Valid || !Settings.Master || !Settings.Experience || raw <= 0) return raw;
        long adjusted = Settings.Gain(raw);
        lock (_gate)
            _events = _events with { XpCount = _events.XpCount + 1, XpBefore = raw, XpAfter = adjusted };
        return adjusted;
    }

    internal int Wear(EntityId item, int loss)
    {
        if (!Settings.Valid || !Settings.Master || !Settings.Wear || loss <= 0) return loss;
        lock (_gate)
        {
            int carry = _carry.TryGetValue(item.Index, out var old) && old.Version == item.Version
                ? old.Remainder : 50;
            long scaled = (long)loss * Settings.WearPercent + carry;
            int adjusted = (int)(scaled / 100);
            _carry[item.Index] = (item.Version, (int)(scaled % 100));
            _events = _events with
            {
                WearCount = _events.WearCount + 1, WearBefore = _events.WearBefore + loss,
                WearAfter = _events.WearAfter + adjusted, LastItem = item,
                LastLoss = loss, LastApplied = adjusted
            };
            return adjusted;
        }
    }
}
