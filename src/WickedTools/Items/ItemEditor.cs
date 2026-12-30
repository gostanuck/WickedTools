using System.Collections.Concurrent;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;
using Effects = Il2CppQuantum.EnchantmentsAPI;
using Components = WickedTools.GameIntegration.ComponentReader;

namespace WickedTools.Items;

internal static partial class ItemEditor
{
    private sealed record Backup(ItemSheet Sheet, byte[]? Effects, byte[]? Stats);
    private sealed record History(Backup Before, ItemRevision After, History? Previous, int Depth, byte[]? AfterStats, bool EffectsEdit);
    private static readonly ConcurrentDictionary<StackKey, History> Undo = new();
    private static volatile bool _disabled;
    internal static void Clear() => Undo.Clear();

    internal static GemOption[] CompatibleGems(ItemRevision item, ItemRow[] catalog, ItemDescriptions descriptions,
        out bool retry)
    {
        retry=false;
        if (!item.CanUseGems) return Array.Empty<GemOption>();
        var k = item.Key;
        var e = new EntityRef { Index=k.Item.Index, Version=k.Item.Version };
        var options=new List<GemOption>();
        try
        {
            if (GameView.Ready() is not { } view || GameView.Verified(view) is not { } f ||
                !StackQueue.TryHero(f, new LocalTarget(k.Session,k.Player,k.Hero), out _) ||
                !f.Exists(e) || InventoryReader.Identity(InventoryAPI.GetInventoryOwner(f,e)) != k.Hero ||
                !Components.Read<ItemComponent>(f,e,out var target) || target.Data.Id.Value!=item.Id)
            {
                retry=true;
                return Array.Empty<GemOption>();
            }
            var type=ItemsAPI.GetItemType(f,e);
            foreach (var row in catalog)
            {
                if (!row.IsGem) continue;
                try
                {
                    if (!TrySocketEffect(f,e,target,type,new AssetGuid { Value=row.Id },out var effect)) continue;
                    var bonus=descriptions.DescribeGem(f,e,effect,out var effectName);
                    if (bonus=="") { retry=true; continue; }
                    options.Add(new(row,effect.Id.Value,bonus,effectName));
                }
                catch (Exception ex) { retry=true; ReportEffect(ex); }
            }
        }
        catch (Exception ex) { retry=true; ReportEffect(ex); }
        return GemOption.Sort(options);
    }

    private static unsafe bool TrySocketEffect(Frame f, EntityRef e, ItemComponent item, SecondaryItemType type,
        AssetGuid id, out AssetRefEnchantmentData effect)
    {
        effect=default;
        if (!id.IsValid || f.FindAsset<HeroItemData>(id)?.TryCast<EnchantGemItemData>() is not { } gem ||
            gem.Guid.Value != id.Value || gem.IsRealmInventoryItem || !gem.HasEnchantData() ||
            !gem.GetEnchantForItemType(type).Id.IsValid) return false;
        return Effects.CanAddGem(f,e,new AssetRefHeroItemData { Id=id }) &&
            Effects.TryGetGemEnchantment(f,&item,new AssetRefEnchantGemItemData { Id=id },out effect) &&
            GemEffects.ModifierCount(f.Cast<IAssetResolutionContext>(),effect)>0;
    }

    internal static ItemRow Describe(Frame f, EntityRef e, ItemRow row, StackKey key, HeroItemData data)
    {
        if (_disabled) return row;
        try { return row with { Sheet = Capture(f, e, row, key, data)?.Sheet }; }
        catch (Exception ex)
        {
            _disabled = true;
            MelonLogger.Error($"module=editor stage=read id={row.Id} disabled=true error={ex}");
            return row;
        }
    }

    private static Backup? Capture(Frame f, EntityRef e, ItemRow row, StackKey key, HeroItemData data)
    {
        if (_disabled || key.Session == 0 || row.Category != "Gear" || row.Count != 1 ||
            data.IsRealmInventoryItem || data.CanBeStacked ||
            data.EquipType is not (EquippableItemType.Weapon or EquippableItemType.Gear) ||
            !Components.Read<ItemComponent>(f, e, out var item) || item.Data.Id.Value != row.Id ||
            item.Rarity is < ItemRarity.White or > ItemRarity.Gold || item.Level < 1) return null;

        bool weapon = data.EquipType == EquippableItemType.Weapon;
        bool unique=data.UniqueItemConfig?.IsUnique==true;
        bool locked=unique || item.Rarity==ItemRarity.Gold;
        var itemType=data.ItemType;
        bool canUpgrade=!(weapon || locked) || ItemTypeExtensions.IsUpgradable(ref itemType);
        bool canUseGems=true;
        if (locked)
        {
            if (data.FilterType is SecondaryItemType.Key or SecondaryItemType.QuestItem or SecondaryItemType.Money ||
                itemType.CustomItemType is CustomItemType.QuestItem or CustomItemType.Key or CustomItemType.Readable ||
                CommodityAPI.IsKeyItem(f,e)) return null;
            bool armor=ItemTypeExtensions.IsArmor(itemType) || row.Type is "BodyArmor" or "HeadGear" or "Pants" or "Gloves";
            if (!armor && !weapon) return null;
            canUseGems=ItemTypeExtensions.CanHaveGems(ref itemType);
        }
        else if (!(data.CanBeDropped || data.CanBeDestroyed)) return null;
        int limit = Math.Min(PropertyRules.MaxLevel, StatsSystem.Utils.ClampItemUpgradeLevel(f, 999));
        var ench = Components.ReadBuffer<ItemEnchantmentComponent>(f, e, ItemEnchantmentComponent.SIZE);
        bool enchanted = ench != null;
        int count = enchanted ? Effects.GetEnchantmentCount(f, e) : 0;
        int slots = enchanted ? Effects.GetGemSlotCount(f, e) : 0;
        if (count is < 0 or > 16 || slots is < 0 or > 16) return null;
        var affixes = new Affix[count];
        for (int i = 0; i < count; i++)
        {
            if (!Effects.TryGetEnchantmentAtIndex(f, e, i, out var effect) || !effect.Asset.Id.IsValid)
                return null;
            affixes[i] = DescribeEffect(f,e,i,effect);
        }
        var gems = new long[slots];
        var sockets=locked ? new SocketEffect?[slots] : null;
        for (int i = 0; i < slots; i++)
        {
            if (!Effects.TryGetGemAtIndex(f,e,i,out var gem) || !gem.GemRef.Id.IsValid) continue;
            gems[i]=gem.GemRef.Id.Value;
            if (sockets!=null)
            {
                var bonus=gem.Enchantment;
                sockets[i]=new(gems[i],bonus.Asset.Id.Value,bonus.Quality,bonus.ExaltStacks);
            }
        }
        var extra=Options(f,e,item,ench,count);
        var exalt=ReadExaltation(f,e,affixes);
        var trait=enchanted && Effects.TryGetTrait(f,e,out var t) && t.Asset.Id.IsValid ? DescribeEffect(f,e,-1,t) : null;
        string stamp = ench == null ? "" : Convert.ToBase64String(ench);
        var revision = new ItemRevision(key, row.Id, row.Equipped, item.Level, limit, (int)item.Rarity,
            item.Seed, item.CreationLevel, stamp, weapon,unique,canUpgrade,canUseGems);

        var stats = Components.ReadBuffer<ItemStatsComponent>(f, e, ItemStatsComponent.SIZE);
        bool canUndo = Undo.TryGetValue(key, out var history) && history.After == revision &&
            (history.AfterStats == null || history.AfterStats.AsSpan().SequenceEqual(stats));
        unsafe float Stat(ItemStatType type)
        {
            if (stats == null) return 0;
            fixed (byte* p = stats) return ((ItemStatsComponent*)p)->GetStat(type, default).AsFloat;
        }
        var values=weapon && stats!=null ? WeaponStats.Select(Stat).ToArray() : null;
        var sheet = new ItemSheet(revision, affixes, gems, canUndo,
            Stat(weapon ? ItemStatType.Damage : ItemStatType.Armor), Stat(ItemStatType.Weight),extra.Max,trait,extra.Add,sockets,
            locked && enchanted,values,extra.Manipulate,exalt.Total,exalt.Limit);
        return new Backup(sheet, ench, stats);
    }

    private static void Restore(Frame f, EntityRef e, Backup original, bool statsOnly = false)
    {
        if (statsOnly && original.Stats != null)
        {
            Components.SetStats(f, e, original.Stats);
            return;
        }
        var rev = original.Sheet.Revision;
        if (!Components.Read<ItemComponent>(f, e, out var item) || item.Data.Id.Value != rev.Id ||
            item.CreationLevel != rev.CreationLevel) throw new InvalidOperationException("Item replaced");
        if (item.Level != rev.Level) ItemsAPI.SetLevel(f, e, rev.Level);
        if (!Components.Read<ItemComponent>(f, e, out item)) throw new InvalidOperationException("Missing item");
        item.Seed = rev.Seed;
        item.Rarity = (ItemRarity)rev.Rarity;
        Components.Set(f, e, item);
        if (original.Effects is { } effects) Components.SetEffects(f, e, effects);
        else Components.RemoveEffects(f, e);
        ItemStatsSystem.RequestStatsUpdate(f, e);
    }

    // Change a checked, typed copy. The game's fixed array is embedded in the component.
    private static unsafe bool ChangeRoll(Frame f,EntityRef e,ItemEdit edit,Backup before)
    {
        int index=edit.Value;
        var affix=before.Sheet.Affixes[index];
        if (before.Effects is not { } saved || saved.Length!=ItemEnchantmentComponent.SIZE ||
            saved.Length<sizeof(ItemEnchantmentComponent) || sizeof(Enchantment)!=Enchantment.SIZE ||
            !Effects.TryGetEnchantmentAtIndex(f,e,index,out var live) || live.Asset.Id.Value!=affix.Id ||
            live.Quality!=affix.Quality || live.ExaltStacks!=affix.Exalt) return false;
        var copy = (byte[])saved.Clone();
        fixed (byte* p = copy)
        {
            var component=(ItemEnchantmentComponent*)p;
            if (component->m_count!=before.Sheet.Affixes.Length) return false;
            var array = component->Enchantments;
            if ((uint)index >= array.Length) return false;
            var value = array.GetPointer(index);
            if ((byte*)value < p || (byte*)value > p + copy.Length - sizeof(Enchantment) ||
                value->Asset.Id.Value != live.Asset.Id.Value || value->Quality != live.Quality ||
                value->ExaltStacks != live.ExaltStacks) return false;
            if (edit.Kind==ItemChange.Exalt)
            {
                if (!EnchantmentRules.ValidExalt(before.Sheet,edit) || (edit.ExaltSteps>0 && !Effects.CanBeExalted(f,e)) ||
                    Effects.GetItemExaltStacks(f,e)!=before.Sheet.ExaltTotal) return false;
                value->ExaltStacks=EnchantmentRules.Preview(affix,edit).Exalt;
            }
            else if (edit.Kind==ItemChange.Boost)
            {
                if (!Effects.CanBoostEnchantmentQuality(f,e,index) ||
                    EnchantmentRules.ResolveBoost(affix,edit.Boost,Effects.CalculateBoostedQuality) is not { } resolved)
                    return false;
                value->Quality=resolved;
            }
            else
            {
                int percent=edit.Percent;
                if (edit.Kind!=ItemChange.Quality || !before.Sheet.CanAdjustQuality(affix)) return false;
                ulong top=QualityCeiling(live.Quality,affix.Percent);
                if (top==0 || top!=affix.Ceiling) return false;
                ulong quality=EnchantmentRules.Raw(top,percent);
                if (quality==live.Quality || Math.Abs(Effects.GetQualityInterval(quality).AsDouble*100-percent)>.4) return false;
                value->Quality=quality;
            }
        }
        Components.SetEffects(f, e, copy);
        return edit.Kind!=ItemChange.Exalt ||
            copy.AsSpan().SequenceEqual(Components.ReadBuffer<ItemEnchantmentComponent>(f,e,copy.Length));
    }

    private static readonly ItemStatType[] WeaponStats = { ItemStatType.PoiseDamage,ItemStatType.StaggerDamage,
        ItemStatType.AttackStaminaCost,ItemStatType.FocusGainOnHit,ItemStatType.CriticalChance,ItemStatType.CriticalDamage };

    private static unsafe bool Adjust(Frame f, EntityRef e, ItemEdit change, Backup before)
    {
        if (before.Stats == null || !PropertyRules.CanAdjust(before.Sheet,change.Kind)) return false;
        var stat = change.Kind switch
        {
            ItemChange.Weight => ItemStatType.Weight,
            ItemChange.Power => ItemStatType.Armor,
            _ => WeaponStats[(int)change.Kind-(int)ItemChange.PoiseDamage]
        };
        double original=change.Expected!.Value;
        double amount=change.Target is { } desired ? desired-original : change.Value;
        var data = (byte[])before.Stats.Clone();
        // Stat multipliers can make an additive base change differ from the displayed change.
        // Refine the base delta on a fresh copy. Only commit a verified result.
        for (int attempt=0;attempt<3;attempt++)
        {
            if (!double.IsFinite(amount) || Math.Abs(amount)>10000) return false;
            before.Stats.CopyTo(data,0);
            float updated;
            fixed (byte* p = data)
            {
                var stats=(ItemStatsComponent*)p;
                var delta=new Il2CppPhoton.Deterministic.FP
                {
                    RawValue=(long)Math.Round(amount*(1L<<Il2CppPhoton.Deterministic.FP.Precision))
                };
                stats->AddBase(stat,delta);
                updated=stats->GetStat(stat,default).AsFloat;
            }
            if (!float.IsFinite(updated) || updated==original || Math.Sign(updated-original)!=Math.Sign(amount)) return false;
            if (change.Target is { } target && Math.Abs(updated-target)>.001f)
            {
                amount*=(target-original)/(updated-original);
                continue;
            }
            if (change.Target==null && updated is <1 or >10000) return false;
            Components.SetStats(f,e,data);
            return true;
        }
        return false;
    }

    private static bool Change(Frame f, EntityRef e, ItemEdit change, Backup before, History? history)
    {
        int value = change.Value;
        switch (change.Kind)
        {
            case ItemChange.Undo:
                if (history?.After != change.Original || (change.Original.Protected &&
                    !UniqueRules.Preserved(change,before.Sheet,history.Before.Sheet,history.EffectsEdit))) return false;
                Restore(f, e, history.Before, history.AfterStats != null && history.After==history.Before.Sheet.Revision);
                if (history.AfterStats!=null && history.After!=history.Before.Sheet.Revision && history.Before.Stats!=null)
                    Components.SetStats(f,e,history.Before.Stats);
                return true;
            case ItemChange.Level:
                if (StatsSystem.Utils.ClampItemUpgradeLevel(f, value) != value) return false;
                ItemsAPI.SetLevel(f, e, value);
                return true;
            case ItemChange.Rarity:
                return before.Sheet.CanChangeRarity &&
                    Effects.TryChangeItemRarity(f, e, (ItemRarity)value, ItemEnchantmentSource.EnchantExisting);
            case var _ when change.AdjustStat:
                return Adjust(f, e, change, before);
            case ItemChange.AddEffect:
            case ItemChange.ReplaceEffect:
            case ItemChange.RemoveEffect:
            case ItemChange.Trait:
                return ChangeEffect(f,e,change,before);
            case ItemChange.Quality:
            case ItemChange.Boost:
            case ItemChange.Exalt:
                return ChangeRoll(f,e,change,before);
            case ItemChange.Socket:
                var id = new AssetGuid { Value = change.Gem };
                if (!Components.Read<ItemComponent>(f,e,out var target) || target.Data.Id.Value!=change.Original.Id ||
                    !TrySocketEffect(f,e,target,ItemsAPI.GetItemType(f,e),id,out var effect) ||
                    effect.Id.Value!=change.EffectId) return false;
                return Effects.TrySetGemSlot(f,e,new AssetRefEnchantGemItemData { Id=id },value) &&
                    Effects.TryGetGemAtIndex(f,e,value,out var installed) && installed.GemRef.Id.Value==change.Gem &&
                    installed.Enchantment.Asset.Id.Value==change.EffectId;
            case ItemChange.Clear:
                return Effects.TryClearGemSlot(f, e, value, out _);
            default: return false;
        }
    }

    private static bool Confirm(ItemEdit change, ItemSheet before, ItemSheet after, History? history)
    {
        var post = after.Revision;
        int i = change.Value;
        if (change.AdjustStat)
        {
            float actual=after.Stat(change.Kind);
            return before.Revision == post && PropertyRules.UnchangedWeaponStats(before,after) &&
                float.IsFinite(actual) && (change.Target is { } target ?
                Math.Abs(actual-target)<=.001f : Math.Sign(actual-before.Stat(change.Kind))==Math.Sign(i));
        }
        if (change.Kind == ItemChange.Undo && history?.AfterStats != null)
            return history.Before.Sheet.Power == after.Power && history.Before.Sheet.Weight == after.Weight &&
                history.Before.Sheet.WeaponValues.AsSpan().SequenceEqual(after.WeaponValues) &&
                history.Before.Sheet.Revision == post;
        if (before.Revision == post) return false;
        return change.Kind switch
        {
            ItemChange.Undo => history?.Before.Sheet.Revision == post,
            ItemChange.Level => post.Level == i,
            ItemChange.Rarity => post.Rarity == i,
            ItemChange.Socket => after.Gems.ElementAtOrDefault(i) == change.Gem,
            ItemChange.Clear => i < after.Gems.Length && after.Gems[i] == 0,
            ItemChange.AddEffect or ItemChange.ReplaceEffect or ItemChange.RemoveEffect or ItemChange.Trait or
                ItemChange.Quality or ItemChange.Boost or ItemChange.Exalt =>
                EnchantmentRules.Confirmed(change,before,after),
            _ => false
        };
    }

    private static Backup? Properties(Frame f, EntityRef entity, ItemEdit edit, Backup before, Func<Backup?> read)
    {
        var previous=before;
        bool recalculate=false;
        int level=edit.Original.Level, rarity=edit.Original.Rarity;
        foreach (var step in edit.Steps!)
        {
            if (step.AdjustStat && recalculate)
            {
                if (!Components.Recalculate(f,entity) || read() is not { } fresh ||
                    fresh.Sheet.Revision!=previous.Sheet.Revision) return null;
                previous=fresh;
                recalculate=false;
            }
            var sheet=previous.Sheet;
            if (step.AdjustStat && step.Target==sheet.Stat(step.Kind)) continue;
            var actual=step with { Original=sheet.Revision, Expected=step.AdjustStat ? sheet.Stat(step.Kind) : null };
            if (actual.Validate(sheet)!=null || !Change(f,entity,actual,previous,null) ||
                read() is not { } next || !UniqueRules.Preserved(actual,sheet,next.Sheet) ||
                !Confirm(actual,sheet,next.Sheet,null)) return null;
            if (step.Kind==ItemChange.Level) level=step.Value;
            if (step.Kind==ItemChange.Rarity) rarity=step.Value;
            if (next.Sheet.Revision.Level!=level || next.Sheet.Revision.Rarity!=rarity ||
                (step.Kind==ItemChange.Weight && next.Sheet.Power!=sheet.Power)) return null;
            previous=next;
            recalculate|=!step.AdjustStat;
        }
        return edit.Steps!.All(step=>step.Target is not { } target ||
            Math.Abs(previous.Sheet.Stat(step.Kind)-target)<=.001f) ? previous : null;
    }

    private static void RefreshEquippedBonuses(Frame f,EntityRef hero,EntityRef item,bool exaltChanged)
    {
        // OnItemExalted rebuilds the active equipment modifiers. A quality edit
        // or rollback needs the same refresh without reporting a new exalt.
        if (exaltChanged) f.Signals.OnItemExalted(item);
        else ModifierSystem.RefreshModifiersForEquipment(f,hero,item);
        StatsSystem.RequestStatsUpdate(f,hero);
    }

    internal static string Apply(Frame f, ItemEdit change, out bool success)
    {
        success = false;
        var key = change.Original.Key;
        var entity = new EntityRef { Index = key.Item.Index, Version = key.Item.Version };
        Backup? writing = null;
        EntityRef hero=default;
        bool refreshing=false;
        bool statsOnly = false, restoreStats=false;
        try
        {
            if (_disabled || !StackQueue.TryHero(f, new LocalTarget(key.Session, key.Player, key.Hero), out hero))
                return L.EditorUnavailable;
            var all = InventoryReader.ReadItems(f, f.Game.Session.LocalPlayers[0], hero);
            var row = all.Items.SingleOrDefault(x => x.Instance == key.Item);
            if (all.Skipped != 0 || row == null || row.Id != change.Original.Id || !f.Exists(entity) ||
                InventoryReader.Identity(InventoryAPI.GetInventoryOwner(f, entity)) != key.Hero ||
                ItemsAPI.GetOldData(f, entity) is not { } data)
                return L.MissingItem;
            Backup? Read() => Capture(f, entity, row, key, data);
            if (Read() is not { } before) return L.EditDenied;
            if (change.Validate(before.Sheet) is { } reason) return reason;
            if (change.Kind==ItemChange.WeaponRune)
            {
                // Effect/stat snapshots cannot undo an inventory transfer.
                string result=HeroRunes.ApplyWeapon(f,hero,entity,change.Rune!,out success);
                if (!success) return result;
                Undo.TryRemove(key,out _);
                if (Read()?.Sheet.Revision!=change.Original)
                    throw new InvalidOperationException("Weapon properties changed during rune edit");
                return result;
            }
            Undo.TryGetValue(key, out var history);
            if (!before.Sheet.CanUndo) history = null;
            statsOnly = PropertyRules.StatOnly(change) || (change.Kind == ItemChange.Undo && history?.AfterStats != null &&
                history.After==history.Before.Sheet.Revision);
            bool properties=change.Kind==ItemChange.Properties;
            bool offsets=properties && change.Steps!.Any(x=>x.AdjustStat);
            restoreStats=offsets || change.Kind==ItemChange.Undo && history?.AfterStats!=null;
            var r = change.Original;
            MelonLogger.Msg($"module=editor event=before id={r.Id} entity={key.Item.Index} action={change.Kind} level={r.Level} rarity={r.Rarity} seed={r.Seed} effects={before.Sheet.Affixes.Length}");
            writing = before;
            var batch=change.Kind==ItemChange.Batch ? Batch(f,entity,change,before,Read) : null;
            var combined=properties ? Properties(f,entity,change,before,Read) : null;
            bool ok = properties ? combined!=null : change.Kind==ItemChange.Batch ? batch!=null :
                Change(f, entity, change, before, history);
            bool weaponUpgrade=r.Weapon && PropertyRules.HasLevelChange(change);
            // Mixed edits already recomputed the base between level and offsets in Properties().
            if (ok && !statsOnly && !offsets && change.Kind != ItemChange.Undo)
            {
                if (weaponUpgrade) ok=Components.Recalculate(f,entity);
                else ItemStatsSystem.RequestStatsUpdate(f,entity);
            }
            var after = Read();
            if (!ok || after == null || (weaponUpgrade && (after.Stats==null ||
                !PropertyRules.ValidUpgrade(before.Sheet,after.Sheet,change))) ||
                !UniqueRules.Preserved(change,before.Sheet,after.Sheet,history?.EffectsEdit==true) ||
                (combined!=null ?
                combined.Sheet.Revision!=after.Sheet.Revision || (offsets && !combined.Stats.AsSpan().SequenceEqual(after.Stats)) :
                batch!=null ? batch!=after.Sheet.Revision : !Confirm(change, before.Sheet, after.Sheet, history)))
            {
                if (after?.Sheet.Revision != r || ((statsOnly || restoreStats) && !before.Stats.AsSpan().SequenceEqual(after.Stats)))
                {
                    bool onlyStats=statsOnly && after?.Sheet.Revision==r;
                    Restore(f, entity, before, onlyStats);
                    if (statsOnly && !onlyStats && before.Stats!=null) Components.SetStats(f,entity,before.Stats);
                    if (restoreStats && !statsOnly && before.Stats!=null) Components.SetStats(f,entity,before.Stats);
                    var restored = Read();
                    if (restored?.Sheet.Revision != r ||
                        ((statsOnly || restoreStats) && !before.Stats.AsSpan().SequenceEqual(restored.Stats)))
                        throw new InvalidOperationException("Rollback mismatch");
                }
                writing = null;
                if (r.Protected)
                {
                    MelonLogger.Warning($"module=editor event=unique-rejected id={r.Id} action={change.Kind}");
                    return L.UniqueUnchanged;
                }
                return L.OriginalKept;
            }
            var post = after.Sheet.Revision;
            if (EnchantmentRules.NeedsModifierRefresh(before.Sheet,after.Sheet))
            {
                // Publish only verified changes, once even for a multi-slot batch.
                refreshing=true;
                RefreshEquippedBonuses(f,hero,entity,after.Sheet.ExaltTotal>before.Sheet.ExaltTotal);
            }
            if (change.Kind == ItemChange.Undo)
            {
                if (history!.Previous != null) Undo[key] = history.Previous;
                else Undo.TryRemove(key, out _);
            }
            else
            {
                if (history?.Depth >= 32 || (!statsOnly && history?.AfterStats != null)) history = null;
                Undo[key] = new(before, post, history, 1 + (history?.Depth ?? 0), statsOnly || offsets ? after.Stats : null,
                    EnchantmentRules.CanGroup(change.Kind) || change.Kind==ItemChange.Batch);
            }
            writing = null;
            MelonLogger.Msg($"module=editor event=verified id={r.Id} action={change.Kind} level={post.Level} rarity={post.Rarity} power={after.Sheet.Power} weight={after.Sheet.Weight} effects={after.Sheet.Affixes.Length} gems={after.Sheet.Gems.Count(x=>x!=0)} maxEffects={after.Sheet.MaxEffects} canAdd={after.Sheet.CanAdd}");
            success = true;
            if (weaponUpgrade) return $"{L.Level} {post.Level}   ·   {L.Damage} {after.Sheet.Power:0.###}   ·   {L.Weight} {after.Sheet.Weight:0.###}";
            if (offsets) return $"{L.ChangesApplied} {(post.Weapon ? L.Damage : L.Armor)} {after.Sheet.Power:0.##}   ·   {L.Weight} {after.Sheet.Weight:0.##}   ·   {L.UntilRecalculation}";
            if (change.AdjustStat)
            {
                float actual = after.Sheet.Stat(change.Kind);
                return $"{L.Stat}   {change.Expected:0.##} → {actual:0.##}   ·   {L.UntilItemUpdate}";
            }
            return change.Kind == ItemChange.Undo ? L.PropertiesRestored : L.ItemEdited;
        }
        catch (Exception ex)
        {
            success = false;
            _disabled = true;
            MelonLogger.Error($"module=editor disabled=true error={ex}");
            if (writing != null)
            {
                try
                {
                    bool onlyStats=statsOnly && !writing.Sheet.Revision.Protected;
                    Restore(f, entity, writing, onlyStats);
                    if ((restoreStats || statsOnly) && !onlyStats && writing.Stats!=null) Components.SetStats(f,entity,writing.Stats);
                    if (refreshing) RefreshEquippedBonuses(f,hero,entity,false);
                }
                catch (Exception failure) { MelonLogger.Error($"module=editor event=rollback error={failure}"); }
            }
            return L.CheckItem;
        }
    }
}
