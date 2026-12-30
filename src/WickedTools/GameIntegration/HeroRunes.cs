using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;
using Utility = Il2CppQuantum.RunesAPI.Utility;
using Weapon = Il2CppQuantum.RunesAPI.Weapon;

namespace WickedTools.GameIntegration;

internal static class HeroRunes
{
    private static bool _reported;
    private static bool _reportedCost;
    private static volatile bool _disabled;

    private static volatile bool _weaponsDisabled;

    internal static RuneSlot[] Read(Frame f,EntityRef hero) => new RuneBar(f,hero).Read();

    internal static (RuneSlot[] Slots, int Selected, ItemRow[] Items) Browse(LocalTarget owner,
        int index, ItemRow[] catalog, ItemRevision? weapon=null)
    {
        try
        {
            if (!(weapon==null ? _disabled : _weaponsDisabled) && GameView.Ready() is { } view && GameView.Verified(view) is { } f &&
                StackQueue.TryHero(f,owner,out var hero))
            {
                EntityRef? entity=null;
                if (weapon!=null)
                {
                    var k=weapon.Key;
                    var e=new EntityRef { Index=k.Item.Index, Version=k.Item.Version };
                    if (!weapon.Weapon || new LocalTarget(k.Session,k.Player,k.Hero)!=owner ||
                        !ComponentReader.Has<WeaponComponent>(f,e) ||
                        InventoryReader.Identity(InventoryAPI.GetInventoryOwner(f,e))!=k.Hero ||
                        !ComponentReader.Read<ItemComponent>(f,e,out var item) || item.Data.Id.Value!=weapon.Id)
                        return (Array.Empty<RuneSlot>(),-1,Array.Empty<ItemRow>());
                    entity=e;
                }
                var bar=new RuneBar(f,hero,entity);
                var slots=bar.Read();
                if ((uint)index>=(uint)slots.Length || weapon==null && !slots[index].Selectable(index))
                {
                    index=Array.FindIndex(slots,x=>x.Editable && x.Id==0);
                    if (index<0) index=Array.FindIndex(slots,x=>x.Editable);
                    if (index<0 && weapon!=null) index=Array.FindIndex(slots,x=>x.Id!=0);
                    if (index<0 && weapon!=null) index=0;
                }
                var options=new List<ItemRow>();
                if (index>=0 && slots[index].Editable)
                {
                    string type=bar.Type.ToString();
                    foreach (var row in catalog)
                    {
                        if (row.Type!=type || row.RealmItem || slots.Any(x=>x.Id==row.Id)) continue;
                        try
                        {
                            if (bar.Resolve(index,row.Id,slots[index].Id!=0,out _)) options.Add(row);
                        }
                        catch (Exception e)
                        {
                            if (!_reported) MelonLogger.Warning($"module=runes skip={row.Id} error={e.Message}");
                            _reported=true;
                        }
                    }
                }
                return (slots,index,options.OrderBy(x=>x.Name,StringComparer.CurrentCultureIgnoreCase).ToArray());
            }
        }
        catch (Exception e)
        {
            if (!_reported) MelonLogger.Warning($"module=runes read={e}");
            _reported=true;
        }
        return (Array.Empty<RuneSlot>(),-1,Array.Empty<ItemRow>());
    }

    // Costs depend on the current hero. Only the numbers are retained by the UI.
    internal static RuneCost[] Costs(LocalTarget owner,long id)
    {
        try
        {
            if (GameView.Ready() is not { } view || GameView.Verified(view) is not { } f ||
                !StackQueue.TryHero(f,owner,out var hero)) return Array.Empty<RuneCost>();
            var guid=new AssetGuid { Value=id };
            if (!guid.IsValid) return Array.Empty<RuneCost>();
            var reference=RunesAPI.GetRune(f,new AssetRefHeroItemData { Id=guid });
            if (reference.IsDefault || reference.Get(f) is not { } rune ||
                rune.OldData.Id.Value!=id || rune.Actions is not { Length:>0 } actions)
                return Array.Empty<RuneCost>();
            var resolver=Il2CppMoon.Forsaken.Core.AssetCtx?.TryCast<IAssetResolutionContext>();
            if (resolver==null) return Array.Empty<RuneCost>();
            var costs=new List<RuneCost>();
            for (int i=0;i<actions.Length;i++)
            {
                var asset=actions[i];
                if (!asset.Id.IsValid || asset.Get(resolver) is not { } action ||
                    action.Guid.Value!=asset.Id.Value) continue;
                var cost=action.GetTotalCost(f,hero);
                costs.Add(new(cost.Focus.RawValue,cost.Stamina.RawValue,cost.Health.RawValue));
            }
            return costs.Distinct().ToArray();
        }
        catch (Exception ex)
        {
            if (!_reportedCost) MelonLogger.Warning($"module=runes cost={id} error={ex.Message}");
            _reportedCost=true;
            return Array.Empty<RuneCost>();
        }
    }

    private static string Extract(Frame f,EntityRef hero,RuneBar bar,RuneEdit edit,out long? bagCount)
    {
        bagCount=null;
        int index=edit.Index;
        long id=edit.Before[index].Id;
        var guid=new AssetGuid { Value=id };
        if (!guid.IsValid || f.FindAsset<HeroItemData>(guid) is not { } item ||
            item.Guid.Value!=id || item.FilterType!=bar.Type || item.IsRealmInventoryItem ||
            !bar.CanExtract(index)) return L.InvalidSlot;
        var category=ItemsAPI.ItemToInventoryCategory(f,item);
        if (!InventoryAPI.HasRoomForItem(f,hero,item,1,out int overflow,category) || overflow!=0)
            return L.BatchTooLarge;
        var player=f.Game.Session.LocalPlayers[0];
        var before=InventoryReader.ReadItems(f,player,hero);
        if (before.Skipped!=0) return L.IncompleteInventory;
        long held=SpawnRules.Total(before,id);

        // The game owns this transfer. Never spawn a second copy or blindly restore the slot.
        bar.Extract(index);
        var slots=bar.Read();
        var after=InventoryReader.ReadItems(f,player,hero);
        long count=SpawnRules.Total(after,id);
        if (after.Skipped==0 && held==count && edit.Before.SequenceEqual(slots)) return L.OriginalKept;
        if (after.Skipped!=0 || !edit.ConfirmedExtraction(slots,held,count))
            throw new InvalidOperationException($"Unconfirmed rune extraction slot={index} id={id} count={held}->{count} skipped={after.Skipped}");
        MelonLogger.Msg($"module=runes verified=True action=Extract type={bar.Type} slot={index} id={id} count={held}->{count}");
        bagCount=count;
        return $"{L.Applied}  ·  {L.InInventory}   {held} → {count}";
    }

    private static bool Rearrange(Frame f,EntityRef hero,RuneEdit edit)
    {
        int from=edit.Index, to=edit.Destination;
        var source=Utility.GetRune(f,hero,from);
        bool swap=to>=0 && edit.Before[to].Id!=0;
        var target=swap ? Utility.GetRune(f,hero,to) : default;

        bool Change()
        {
            if (swap)
            {
                Utility.SwapRunes(f,hero,from,to);
                return Utility.TryFindRune(f,hero,target,out int other) && other==from &&
                    Utility.TryFindRune(f,hero,source,out int assigned) && assigned==to;
            }
            Utility.ClearSlot(f,hero,from);
            if (Utility.HasRune(f,hero,from)) return false;
            if (to<0) return true;
            // Only check insertion after detaching the original, to avoid the duplicate check.
            if (!Utility.CanInsertRune(f,hero,to,source)) return false;
            Utility.SetRune(f,hero,to,source);
            return Utility.TryFindRune(f,hero,source,out int moved) && moved==to;
        }

        void Restore()
        {
            // Clear mismatches on both sides before putting either original back.
            if (Utility.HasRune(f,hero,from) && !Utility.GetRune(f,hero,from).Equals(source))
                Utility.ClearSlot(f,hero,from);
            if (to>=0 && Utility.HasRune(f,hero,to) && (!swap || !Utility.GetRune(f,hero,to).Equals(target)))
                Utility.ClearSlot(f,hero,to);
            if (!Utility.HasRune(f,hero,from)) Utility.SetRune(f,hero,from,source);
            if (swap && !Utility.HasRune(f,hero,to)) Utility.SetRune(f,hero,to,target);
        }
        return edit.TryChange(edit.Owner,()=>Read(f,hero),Change,Restore);
    }

    internal static string ApplyWeapon(Frame f,EntityRef hero,EntityRef weapon,RuneEdit edit,out bool success)
    {
        success=false;
        if (_weaponsDisabled || !ComponentReader.Has<WeaponComponent>(f,weapon) ||
            edit.Operation is not (RuneOperation.Extract or RuneOperation.Install or RuneOperation.Transfer or RuneOperation.Unlock))
            return L.InvalidSlot;
        return ApplyToBar(f,hero,weapon,edit,out success);
    }

    internal static string Apply(Frame f,RuneEdit edit,out bool success)
    {
        success=false;
        if (_disabled || !StackQueue.TryHero(f,edit.Owner,out var hero) ||
            HeroReader.Read(f,hero,true)?.Details is not { Alive:true }) return L.CharacterUnavailable;
        return ApplyToBar(f,hero,null,edit,out success);
    }

    private static string ApplyToBar(Frame f,EntityRef hero,EntityRef? weapon,RuneEdit edit,out bool success)
    {
        success=false;
        var bar=new RuneBar(f,hero,weapon);
        int i=edit.Index;
        try
        {
            var before=bar.Read();
            if (!edit.Matches(edit.Owner,before)) return weapon.HasValue ? L.ItemChanged : L.CharacterChanged;
            if (before[i].BuiltIn && edit.Operation is RuneOperation.Extract or RuneOperation.Install)
                return bar.EditBuiltIn(hero,edit,out success);
            if (edit.Operation==RuneOperation.Extract)
            {
                string result=Extract(f,hero,bar,edit,out var count);
                success=count.HasValue;
                return result;
            }
            if (edit.Unlock)
            {
                if (weapon is { } item)
                {
                    if (!Weapon.CanUnlockSlot(f,item,i)) return L.RuneUnlockDenied;
                    Weapon.UnlockSlot(f,item,i);
                }
                else
                {
                    if (!Utility.CanUnlockSlot(f,hero,i)) return L.RuneUnlockDenied;
                    Utility.UnlockSlot(f,hero,i);
                }
                var after=bar.Read();
                if (before.SequenceEqual(after)) return L.RuneUnlockDenied;
                if (!edit.Confirmed(after)) throw new InvalidOperationException("Unexpected rune slots after unlock");
                MelonLogger.Msg($"module=runes verified=True type={bar.Type} unlocked={i}");
                success=true;
                return L.Applied;
            }
            if (edit.Operation is RuneOperation.Remove or RuneOperation.Transfer)
            {
                bool changed=weapon.HasValue ? bar.RearrangeWeapon(edit) : Rearrange(f,hero,edit);
                if (!changed)
                {
                    if (!weapon.HasValue) return L.OriginalKept;
                    MelonLogger.Warning($"module=runes action=RearrangeWeapon refused from={i} {before[i]} to={edit.Destination} {before[edit.Destination]}");
                    return L.WeaponReorderDenied;
                }
                MelonLogger.Msg($"module=runes verified=True type={bar.Type} action={edit.Operation} slot={i} destination={edit.Destination}");
                success=true;
                if (weapon.HasValue) return $"{L.Applied}  ·  {L.WeaponRunes} №{i+1} {(before[edit.Destination].Id==0 ? "→" : "↔")} №{edit.Destination+1}";
                return $"{L.Applied}  ·  {L.UtilityRunes} №{(edit.Destination<0 ? i : edit.Destination)+1}";
            }
            bool replacing=before[i].Id!=0;
            if (!bar.Resolve(i,edit.Id,replacing,out var rune)) return L.InvalidSlot;
            string? extraction=null;
            long? bagCount=null;
            bool verified=edit.TryInstall(edit.Owner,bar.Read,
                removal=>
                {
                    extraction=Extract(f,hero,bar,removal,out bagCount);
                    return bagCount.HasValue;
                },
                ()=>bar.CanInsert(i,rune),()=>bar.SetAndVerify(i,rune),()=>bar.Clear(i));
            if (bagCount is long expected)
            {
                var inventory=InventoryReader.ReadItems(f,f.Game.Session.LocalPlayers[0],hero);
                if (inventory.Skipped!=0 || SpawnRules.Total(inventory,before[i].Id)!=expected)
                    throw new InvalidOperationException("Returned rune count changed during replacement");
                if (!verified) return L.RuneReturnedOnly;
            }
            if (!verified) return extraction ?? L.OriginalKept;
            MelonLogger.Msg($"module=runes verified=True type={bar.Type} slot={i} old={before[i].Id} new={edit.Id}");
            success=true;
            return $"{L.Applied}  ·  {(weapon.HasValue ? L.Runes : L.UtilityRunes)} №{i+1}";
        }
        catch (Exception e)
        {
            if (weapon.HasValue) _weaponsDisabled=true;
            else _disabled=true;
            MelonLogger.Error($"module=runes type={bar.Type} slot={i} error={e}");
            return L.Unconfirmed;
        }
    }
}
