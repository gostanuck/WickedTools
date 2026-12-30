namespace WickedTools.Core;

internal static class UniqueRules
{
    // The level can change the displayed effect strength. Compare the game's
    // stored quality and exaltation stacks, not the derived description.
    internal static bool SameEnchantments(ItemSheet before,ItemSheet after)
    {
        if (before.Affixes.Length!=after.Affixes.Length) return false;
        for (int i=0;i<before.Affixes.Length;i++)
            if (!before.Affixes[i].Same(after.Affixes[i])) return false;
        return before.Trait==null ? after.Trait==null :
            after.Trait!=null && before.Trait.Same(after.Trait);
    }

    internal static bool SameSockets(ItemSheet before,ItemSheet after) =>
        before.Gems.SequenceEqual(after.Gems) && (before.SocketEffects==null ? after.SocketEffects==null :
            after.SocketEffects!=null && before.SocketEffects.SequenceEqual(after.SocketEffects));

    private static bool SameGold(ItemSheet before,ItemSheet after) =>
        before.Affixes.Where(a=>a.Golden).Select(a=>(a.Id,a.Exalt))
            .SequenceEqual(after.Affixes.Where(a=>a.Golden).Select(a=>(a.Id,a.Exalt)));

    internal static bool Preserved(ItemEdit edit,ItemSheet before,ItemSheet after,bool undoEffects=false)
    {
        var r=before.Revision;
        var post=after.Revision;
        if (!r.Protected) return !post.Protected;
        if (edit.Original!=r || before.Gems.Length!=after.Gems.Length || !SameGold(before,after))
            return false;
        if (edit.Kind==ItemChange.Undo && undoEffects)
            return (r with { Effects=post.Effects })==post && SameSockets(before,after);
        if (EnchantmentRules.CanGroup(edit.Kind) || edit.Kind==ItemChange.Batch)
        {
            if ((r with { Effects=post.Effects })!=post || !SameSockets(before,after) || r.Effects==post.Effects)
                return false;
            if (edit.Kind!=ItemChange.Batch) return EnchantmentRules.Confirmed(edit,before,after);
            // Each operation in a batch is also checked against its immediate result.
            if (!EnchantmentRules.ValidBatch(edit,before)) return false;
            var trait=edit.Steps!.FirstOrDefault(s=>s.Kind==ItemChange.Trait);
            if (trait==null ? before.Trait!=after.Trait : after.Trait?.Id!=trait.EffectId) return false;
            foreach (var (effect,index) in before.Affixes.Select((a,i)=>(a,i)).Where(pair=>pair.a.Golden))
            {
                var quality=edit.Steps!.FirstOrDefault(s=>s.Kind==ItemChange.Quality && s.Value==index);
                ulong raw=quality==null ? effect.Quality : EnchantmentRules.Raw(effect.Ceiling,quality.Percent);
                if (!after.Affixes.Any(a=>a.Golden && a.Id==effect.Id && a.Quality==raw && a.Exalt==effect.Exalt)) return false;
            }
            return true;
        }
        if (!SameEnchantments(before,after)) return false;
        // Undo is separately matched to the full original snapshot from history.
        if (edit.Kind==ItemChange.Undo)
            return (r with { Level=post.Level,Effects=post.Effects })==post;
        if (edit.Kind is not (ItemChange.Socket or ItemChange.Clear))
            return (r with { Level=PropertyRules.Value(edit,ItemChange.Level,r.Level) })==post &&
                SameSockets(before,after);

        if ((r with { Effects=post.Effects })!=post || r.Effects==post.Effects ||
            before.SocketEffects is not { } old || after.SocketEffects is not { } current ||
            old.Length!=before.Gems.Length || old.Length!=current.Length || (uint)edit.Value>=old.Length)
            return false;
        for (int i=0;i<old.Length;i++)
        {
            if (i!=edit.Value)
            {
                if (before.Gems[i]!=after.Gems[i] || old[i]!=current[i]) return false;
                continue;
            }
            if (edit.Kind==ItemChange.Socket)
            {
                if (old[i]!=null || before.Gems[i]!=0 || current[i] is not { Id:not 0 } effect ||
                    effect.Gem!=edit.Gem || after.Gems[i]!=edit.Gem) return false;
            }
            else if (before.Gems[i]==0 || old[i]?.Gem!=before.Gems[i] || current[i]!=null || after.Gems[i]!=0)
                return false;
        }
        return true;
    }
}
