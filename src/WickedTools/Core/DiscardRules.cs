namespace WickedTools.Core;

internal sealed record DiscardEntry(StackKey Key, long Id, int Count, int Level, string Rarity,
    string Category, string Type, int Seed, long Changed);

internal static class DiscardRules
{
    internal static bool Eligible(ItemRow row) =>
        !row.RealmItem && row.Instance is not null && row.Id != 0 && !row.Equipped && row.Count > 0 && row.Level != null &&
        row.Rarity is "White" or "Blue" or "Purple" &&
        (row.Category is "Food" or "Resources" or "Gear" or "Items" ||
            row.Category == "Misc" && SpawnRules.IsEmber(row.Type)) &&
        row.Type is not ("Key" or "QuestItem" or "Money" or "Readable" or "Undefined" or "");

    internal static bool Validate(LocalTarget owner, IReadOnlyCollection<DiscardEntry> selection, Snapshot current)
    {
        if (current.Skipped != 0 || owner.Session == 0 || selection.Count == 0) return false;
        var expected = new Dictionary<EntityId,DiscardEntry>();
        foreach (var item in selection)
        {
            var key=item.Key;
            if (key.Session!=owner.Session || key.Player!=owner.Player || key.Hero!=owner.Hero ||
                !expected.TryAdd(key.Item,item)) return false;
        }
        var seen = new HashSet<EntityId>();
        foreach (var row in current.Items)
        {
            if (row.Instance is not { } id || !seen.Add(id)) return false;
            if (!expected.Remove(id,out var entry)) continue;
            if (entry!=row.Discard || !Eligible(row) || entry.Id!=row.Id || entry.Count!=row.Count ||
                entry.Level!=row.Level || entry.Rarity!=row.Rarity || entry.Type!=row.Type ||
                entry.Category!=row.Category) return false;
        }
        return expected.Count==0;
    }

    internal static bool Confirm(Snapshot before, Snapshot after, HashSet<EntityId> removed)
    {
        if (before.Skipped!=0 || after.Skipped!=0 || removed.Count==0) return false;
        var expected = new Dictionary<EntityId,ItemRow>();
        foreach (var row in before.Items)
            if (row.Instance is not { } id || !expected.TryAdd(id,row)) return false;
        if (!removed.All(expected.ContainsKey)) return false;
        foreach (var row in after.Items)
        {
            if (row.Instance is not { } id || !expected.Remove(id,out var previous) || row.Id!=previous.Id)
                return false;
            // The game may defer destruction of a zero-count entity until the end of the tick.
            if (removed.Contains(id))
            {
                if (row.Count!=0 || row.Equipped) return false;
            }
            else if (row.Count!=previous.Count || row.Equipped!=previous.Equipped ||
                row.Rarity!=previous.Rarity || row.Level!=previous.Level || row.Type!=previous.Type ||
                row.Category!=previous.Category) return false;
        }
        return expected.Keys.All(removed.Contains);
    }
}
