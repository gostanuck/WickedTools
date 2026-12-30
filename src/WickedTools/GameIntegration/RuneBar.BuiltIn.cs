using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;
using Weapon = Il2CppQuantum.RunesAPI.Weapon;

namespace WickedTools.GameIntegration;

internal sealed partial class RuneBar
{
    // Work on a checked copy of this weapon only. Never change the shared HeroRuneData.
    private static unsafe bool PrepareBuiltInSlot(byte[] copy,int index,int length,RuneDataRef expected)
    {
        if (copy.Length!=WeaponComponent.SIZE || copy.Length<sizeof(WeaponComponent) ||
            sizeof(HeroRuneSlot)!=HeroRuneSlot.SIZE || (uint)index>=(uint)length) return false;
        fixed (byte* start=copy)
        {
            var slots=((WeaponComponent*)start)->RuneSlots;
            if (slots is null || slots.Length!=length || slots.Stride!=sizeof(HeroRuneSlot) ||
                length>copy.Length/sizeof(HeroRuneSlot) || slots.Buffer==null ||
                slots.Buffer<start || slots.Buffer>start+copy.Length-length*slots.Stride)
                return false;
            var slot=(HeroRuneSlot*)(slots.Buffer+index*slots.Stride);
            if (slot->Rune.IsDefault || !slot->Rune.Equals(expected)) return false;
            slot->Unlocked.Value=1;
            slot->IsStaticSlot.Value=0;
            slot->SlotOverwritten.Value=0;
            // A protected rune can also reject ClearSlot. Use the game's empty
            // reference on the copy only if the runtime confirms its meaning.
            if (default(RuneDataRef).IsDefault) slot->Rune=default;
            return true;
        }
    }

    internal string EditBuiltIn(EntityRef hero,RuneEdit edit,out bool success)
    {
        success=false;
        var f=_frame;
        int index=edit.Index;
        if (!_weapon || edit.Operation is not (RuneOperation.Install or RuneOperation.Extract) ||
            !edit.Matches(edit.Owner,Read()) || !edit.Before[index].BuiltIn) return L.InvalidSlot;
        long id=edit.Before[index].Id;
        var guid=new AssetGuid { Value=id };
        if (!guid.IsValid || f.FindAsset<HeroItemData>(guid)?.TryCast<HeroRuneData>() is not { } data ||
            data.Guid.Value!=id || data.IsUtility || data.FilterType!=SecondaryItemType.Rune || data.IsRealmInventoryItem)
            return L.ItemUnavailable;
        var source=Weapon.GetRune(f,_entity,index);
        if (source.IsDefault || !source.Equals(RunesAPI.GetRune(f,new AssetRefHeroItemData { Id=guid })))
            return L.ItemUnavailable;
        bool replace=edit.Operation==RuneOperation.Install;
        RuneDataRef candidate=default;
        if (replace && !Resolve(index,edit.Id,true,out candidate)) return L.InvalidSlot;
        var category=ItemsAPI.ItemToInventoryCategory(f,data);
        if (!InventoryAPI.HasRoomForItem(f,hero,data,1,out int overflow,category) || overflow!=0)
            return L.BatchTooLarge;
        var player=f.Game.Session.LocalPlayers[0];
        var before=InventoryReader.ReadItems(f,player,hero);
        if (before.Skipped!=0) return L.IncompleteInventory;
        long held=SpawnRules.Total(before,id);
        var original=WeaponSnapshot();
        var copy=(byte[])original.Clone();
        if (!PrepareBuiltInSlot(copy,index,edit.Before.Length,source)) return L.InvalidSlot;

        // Stage the complete slot change first. Until the transfer starts the whole
        // weapon can be restored, including its original static and overwrite flags.
        const NewInventoryItemSource origin=NewInventoryItemSource.RuneExtraction;
        var rarity=data.UniqueItemConfig is { IsUnique:true } config ? config.UniqueRarity : ItemRarity.White;
        var item=ItemsAPI.Create(f,data,1,rarity,origin);
        if (!item.IsValid || !f.Exists(item)) return L.SpawnFailed;
        bool Detached() => f.Exists(item) &&
            (!InventoryAPI.TryGetItemOwner(f,item,out var owner) || !owner.IsValid);
        bool writing=false, transferStarted=false;
        try
        {
            if (!Detached() || ItemsAPI.GetOldData(f,item)?.Guid.Value!=id || ItemsAPI.GetCount(f,item)!=1)
                return L.SpawnFailed;
            if (!original.AsSpan().SequenceEqual(WeaponSnapshot()) || !edit.Matches(edit.Owner,Read()))
                return L.ItemChanged;
            writing=true;
            ComponentReader.SetWeapon(f,_entity,copy);
            if (Has(index)) Weapon.ClearSlot(f,_entity,index);
            var removal=edit with { Operation=RuneOperation.Extract, Id=0 };
            if (!removal.Confirmed(Read())) return L.OriginalKept;
            if (replace && (!CanInsert(index,candidate) || !SetAndVerify(index,candidate) || !edit.Confirmed(Read())))
                return L.OriginalKept;

            // ClearSlot does not issue inventory items. Transfer exactly the one staged
            // item and never combine this path with Weapon.ExtractRune or a grant retry.
            transferStarted=true;
            try { InventoryAPI.TransferAll(f,hero,item,origin,false,false,true); }
            catch
            {
                // A thrown transfer is reversible only if the exact staged item
                // is still unattached and the complete bag count is unchanged.
                var check=InventoryReader.ReadItems(f,player,hero);
                if (check.Skipped==0 && SpawnRules.Total(check,id)==held && Detached() &&
                    ItemsAPI.GetCount(f,item)==1) transferStarted=false;
                throw;
            }
            var after=InventoryReader.ReadItems(f,player,hero);
            long count=SpawnRules.Total(after,id);
            if (after.Skipped==0 && held==count && Detached())
            {
                transferStarted=false;
                return L.OriginalKept;
            }
            if (after.Skipped!=0 || !edit.ConfirmedBuiltIn(Read(),held,count))
                throw new InvalidOperationException($"Unconfirmed built-in rune slot={index} id={id} count={held}->{count}");
            success=true;
            MelonLogger.Msg($"module=runes verified=True action=BuiltIn slot={index} old={id} new={edit.Id} count={held}->{count}");
            return $"{L.Applied}  ·  {L.WeaponRunes} №{index+1}  ·  {L.InInventory}   {held} → {count}";
        }
        finally
        {
            // An exception during delivery can occur after the bag changed. Do not
            // recreate the rune on the weapon when the inventory outcome is unknown.
            if (!transferStarted)
            {
                try { if (writing) RestoreWeapon(original); }
                finally { if (Detached()) ItemsAPI.Destroy(f,item); }
            }
        }
    }
}
