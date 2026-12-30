namespace WickedTools.Core;

internal readonly record struct LocalTarget(nint Session, int Player, EntityId Hero);

// An untouched field displays 1. An explicitly chosen 1 is already a running total.
internal readonly record struct GrantQuantity(string? Input)
{
    internal string Text => Input ?? "1";

    internal (string Label, string? Value) Preset(int step, int limit)
    {
        int current = Input == null ? 0 : SpawnRules.Plan(Input, limit).Count;
        string label = current == 0 ? step.ToString() : $"+{step}";
        return (label, step > 0 && step <= limit - current ? (current + step).ToString() : null);
    }
}

internal sealed record StoryGrant(LocalTarget Target, long Id, int Count)
{
    internal bool Matches(LocalTarget target, long id, int count) =>
        Target.Session != 0 && Target == target && Id == id && Count == count && count > 0;
}

internal static class SpawnRules
{
    internal static bool SupportsVariants(string category, string type, bool unique, bool stackable, bool equipment) =>
        category == "Gear" && !unique && !stackable && equipment &&
        type is "OneHandedWeapon" or "TwoHandedWeapon" or "RangedWeapon" or "ArkaneWeapon"
            or "OffhandWeapon" or "Shield" or "BodyArmor" or "HeadGear" or "Pants" or "Gloves";

    internal static bool ValidVariant(int grade, bool allowed, int amount) =>
        grade == 0 || (allowed && grade is 1 or 2 && amount == 1);

    internal static bool IsEmber(string type) => type is "Ember" or "FallenEmber";

    internal static bool NeedsWarning(string category, string type, bool ichor = false) =>
        ichor || type is "QuestItem" or "Key" || category == "Misc" && type is "Misc" or "Undefined";

    // A grant never implicitly enables stack edits on quest items or keys.
    internal static bool EditableStack(string category, string type, bool removable) =>
        type != "Money" && !NeedsWarning(category,type) &&
        (category == "Misc" ? IsEmber(type) : removable && category is "Items" or "Resources" or "Food");

    internal static string? Restriction(string category, bool realm, bool removable,
        string type = "", bool ordinaryStack = false, bool ichor = false)
    {
        if (type == "Money") return L.UseCurrency;
        if (ichor) return null;
        if (category == "Misc" && (!realm || type is "Key" or "QuestItem")) return null;
        if (realm || category == "Realm") return L.SharedItem;
        bool ember = IsEmber(type);
        if (category is not ("Items" or "Resources" or "Food" or "Gear"))
            return L.NotPersonal;
        if (!removable && !(ember && ordinaryStack))
            return L.LockedItem;
        return null;
    }

    internal static StackPlan Plan(string input, int limit)
    {
        if (limit < 1) return StackPlan.Reject(L.UnknownLimit);
        if (!int.TryParse(input, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out int amount) || amount < 1 || amount > limit)
            return StackPlan.Reject($"{L.EnterInteger} {limit}.");
        return new(amount, null);
    }

    internal static long Total(Snapshot snapshot, long id) => snapshot.Items.Where(x => x.Id == id)
        .Sum(x => (long)(x.Count ?? 0));
}
