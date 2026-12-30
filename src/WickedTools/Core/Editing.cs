namespace WickedTools.Core;

internal record Capacity(string Category, int Used, int Max, bool CanShrink=false);
internal record Gear(StackKey Key, long Id, int Level, string Rarity, int Amount, int Max, bool Equipped, bool Repairable = true);
internal record HeroStats(int Level, long Experience, int Points, int[] Attributes, string[] Resources, int LevelCap = 0, long Threshold = 0, HeroDetails? Details = null)
{
    internal long? RemainingXp => Level > 0 && Level < LevelCap && Experience >= 0 &&
        Threshold > Experience ? Threshold - Experience : null;
    internal bool SameBudget(HeroStats other) => Level == other.Level && Points == other.Points &&
        Attributes.SequenceEqual(other.Attributes);
    internal bool ConfirmsSpend(HeroStats after, int[] delta) =>
        CanSpend(delta) && after.Level == Level && after.Points == Points - delta.Sum() &&
        after.Attributes.SequenceEqual(Attributes.Select((value, i) => value + delta[i]));

    internal bool CanSpend(int[] delta) => Points > 0 && delta.Length == Attributes.Length &&
        delta.All(x => x >= 0) && delta.Sum(x => (long)x) is > 0 and <= int.MaxValue &&
        delta.Sum() <= Points && !Attributes.Where((x,i) => x < 0 || x > int.MaxValue - delta[i]).Any();
}
internal record Quantity(StackState Original, string Input)
{
    internal StackPlan Check(StackState? live) => StackRules.Plan(StackAction.Set, Original, live, Input);
    internal Quantity? Reverse(StackState? live) => live != null && Check(Original) is { Error: null } plan &&
        live == Original with { Count = plan.Count } ? new(live, Original.Count.ToString()) : null;
}

internal static class Editing
{
    internal static bool CanRepair(Gear gear, Gear? current) =>
        gear == current && gear.Repairable && gear.Max > 0 && gear.Amount >= 0 && gear.Amount < gear.Max;

    internal static bool ConfirmsRepair(Gear original, Gear? after) =>
        CanRepair(original, original) && after != null &&
        original with { Amount = original.Max, Repairable = after.Repairable } == after;

    internal static bool CanApply(Quantity[] edits, Snapshot latest)
    {
        if (latest.Skipped != 0 || edits.Length == 0) return false;
        var seen = new HashSet<StackKey>();
        var first = edits[0].Original.Key;
        foreach (var edit in edits)
        {
            var key = edit.Original.Key;
            if (!seen.Add(key) || key with { Item = first.Item } != first ||
                edit.Check(latest.Items.SingleOrDefault(x => x.Stack?.Key == key)?.Stack).Error != null)
                return false;
        }
        return true;
    }

    internal static ItemRow[] Query(ItemRow[] items, string term, string? category, string? type,
        string? rarity, int location, int sort)
    {
        var query = term.Trim();
        var nameKey = ItemTitle.SearchKey(query);
        var found = items.Where(x => (category == null || x.Category == category)
            && (location == 0 || x.Equipped == (location == 1)) && x.Matches(query, type, rarity, nameKey));
        return (sort switch
        {
            1 => found.OrderByDescending(x => x.Name, StringComparer.CurrentCultureIgnoreCase),
            2 => found.OrderBy(x => x.Type).ThenBy(x => x.Name),
            3 => found.OrderByDescending(x => x.Count ?? x.Limit).ThenBy(x => x.Name),
            _ => found.OrderBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase)
        }).ThenBy(x => x.Id).ToArray();
    }

    // The 10 px font floor otherwise clips two-line labels on 720p panels.
    internal static int MinimumScale(int width,int height) =>
        Math.Clamp((int)Math.Ceiling(.80f / Scale(width,height,100) * 20)*5,70,100);

    internal static float Scale(int width, int height, int percent) =>
        Math.Max(0.01f, Math.Min((width - 32) / 1360f, (height - 32) / 850f) * percent / 100f);
}
