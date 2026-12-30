using Il2CppQuantum;

namespace WickedTools.Items;

internal static class GemEffects
{
    // A valid enchantment ID can point to an empty modifier list (clear ruby on weapons).
    // Keep missing data distinct from a confirmed empty effect on an installed gem.
    internal static int? ModifierCount(IAssetResolutionContext ctx,AssetRefEnchantmentData effect)
    {
        if (!effect.Id.IsValid || effect.Get(ctx) is not { } data || data.Guid.Value!=effect.Id.Value ||
            !data.ModifierDataRef.Id.IsValid) return null;
        var modifier=data.ModifierDataRef.Get(ctx);
        return modifier!=null && modifier.Guid.Value==data.ModifierDataRef.Id.Value
            ? modifier.Modifiers?.Count : null;
    }
}
