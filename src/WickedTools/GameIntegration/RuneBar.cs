using Il2CppQuantum;
using WickedTools.Core;
using Utility = Il2CppQuantum.RunesAPI.Utility;
using Weapon = Il2CppQuantum.RunesAPI.Weapon;

namespace WickedTools.GameIntegration;

// Scoped to one verified frame. Only the managed RuneSlot snapshots leave the frame.
internal sealed partial class RuneBar
{
    private readonly Frame _frame;
    private readonly EntityRef _entity;
    private readonly bool _weapon;
    internal SecondaryItemType Type => _weapon ? SecondaryItemType.Rune : SecondaryItemType.UtilityRune;

    internal RuneBar(Frame frame,EntityRef hero,EntityRef? weapon=null)
    {
        _frame=frame;
        _entity=weapon ?? hero;
        _weapon=weapon.HasValue;
    }

    private bool Has(int index) => _weapon ? Weapon.HasRune(_frame,_entity,index) : Utility.HasRune(_frame,_entity,index);
    internal bool CanExtract(int index) => _weapon ? Weapon.CanExtractRune(_frame,_entity,index) :
        Utility.CanExtractRune(_frame,_entity,index);
    internal bool CanInsert(int index,RuneDataRef rune) => _weapon ? Weapon.CanInsertRune(_frame,_entity,index,rune) :
        Utility.CanInsertRune(_frame,_entity,index,rune);
    private bool Find(RuneDataRef rune,out int index) => _weapon ? Weapon.TryFindRune(_frame,_entity,rune,out index) :
        Utility.TryFindRune(_frame,_entity,rune,out index);

    internal unsafe RuneSlot[] Read()
    {
        var f=_frame;
        var e=_entity;
        if (!f.IsVerified || !f.Exists(e) || (_weapon && !ComponentReader.Has<WeaponComponent>(f,e)))
            throw new InvalidOperationException("Missing rune owner");
        var array=_weapon ? Weapon.GetRuneSlots(f,e) : Utility.GetRuneSlots(f,e);
        if (array is null || array.Length is <1 or >32 || array.Buffer==null ||
            array.Stride!=sizeof(HeroRuneSlot) || HeroRuneSlot.SIZE!=array.Stride)
            throw new NotSupportedException("Unexpected rune slot layout");
        var result=new RuneSlot[array.Length];
        for (int i=0;i<result.Length;i++)
        {
            var slot=*(HeroRuneSlot*)(array.Buffer+i*array.Stride);
            bool filled=Has(i);
            long id=0;
            if (filled)
            {
                var rune=_weapon ? Weapon.GetRune(f,e,i) : Utility.GetRune(f,e,i);
                id=rune.Get(f).OldData.Id.Value;
                if (id==0) throw new InvalidOperationException("Unknown equipped rune");
            }
            bool extractable=filled && CanExtract(i);
            if (_weapon && extractable && f.FindAsset<HeroItemData>(new AssetGuid { Value=id })
                ?.TryCast<HeroRuneData>() is { IsUnextractable:true }) extractable=false;
            bool overwritten=slot.SlotOverwritten.Value!=0;
            result[i]=new(id,slot.Unlocked.Value!=0,slot.IsStaticSlot.Value!=0 || !_weapon && overwritten,
                extractable,_weapon,_weapon && overwritten);
        }
        return result;
    }

    internal bool Resolve(int index,long id,bool replacing,out RuneDataRef rune)
    {
        rune=default;
        var guid=new AssetGuid {Value=id};
        if (!guid.IsValid || _frame.FindAsset<HeroItemData>(guid) is not { } item ||
            item.Guid.Value!=id || item.FilterType!=Type || item.IsRealmInventoryItem) return false;
        if (_weapon && item.TryCast<HeroRuneData>() is not { IsUtility:false }) return false;
        rune=RunesAPI.GetRune(_frame,new AssetRefHeroItemData { Id=guid });
        if (rune.IsDefault || rune.Get(_frame) is not { } data || data.IsUtility==_weapon ||
            data.OldData.Id.Value!=id || Find(rune,out _)) return false;
        if (!(_weapon ? Weapon.IsRuneCompatible(_frame,_entity,data) : Utility.IsRuneCompatible(_frame,data))) return false;
        // The game can reject occupied slots. Always check CanInsert again on the empty slot.
        return replacing || CanInsert(index,rune);
    }

    private byte[] WeaponSnapshot() => ComponentReader.ReadBuffer<WeaponComponent>(_frame,_entity,WeaponComponent.SIZE)
        ?? throw new InvalidOperationException("Missing weapon");

    private void RestoreWeapon(byte[] original)
    {
        if (original.AsSpan().SequenceEqual(WeaponSnapshot())) return;
        ComponentReader.SetWeapon(_frame,_entity,original);
        if (!original.AsSpan().SequenceEqual(WeaponSnapshot()))
            throw new InvalidOperationException("Could not restore original weapon");
    }

    internal bool RearrangeWeapon(RuneEdit edit)
    {
        if (!_weapon || edit.Operation!=RuneOperation.Transfer || !edit.Matches(edit.Owner,Read())) return false;
        int from=edit.Index, to=edit.Destination;
        var source=Weapon.GetRune(_frame,_entity,from);
        bool swap=edit.Before[to].Id!=0;
        var target=swap ? Weapon.GetRune(_frame,_entity,to) : default;
        var original=WeaponSnapshot();
        bool Change()
        {
            // Use the game's reorder operation for occupied and empty destinations alike.
            // Neither rune passes through the bag, even when it cannot be extracted.
            Weapon.SwapRunes(_frame,_entity,from,to);
            return Has(to) && Weapon.GetRune(_frame,_entity,to).Equals(source) &&
                (swap ? Has(from) && Weapon.GetRune(_frame,_entity,from).Equals(target) : !Has(from));
        }
        return edit.TryChange(edit.Owner,Read,Change,()=>RestoreWeapon(original));
    }

    internal void Extract(int index)
    {
        if (_weapon) Weapon.ExtractRune(_frame,_entity,index);
        else Utility.ExtractRune(_frame,_entity,index);
    }

    internal bool SetAndVerify(int index,RuneDataRef rune)
    {
        if (_weapon) ComponentReader.SetWeaponRune(_frame,_entity,index,rune);
        else Utility.SetRune(_frame,_entity,index,rune);
        return Find(rune,out int assigned) && assigned==index;
    }

    internal void Clear(int index)
    {
        if (!Has(index)) return;
        if (_weapon) Weapon.ClearSlot(_frame,_entity,index);
        else Utility.ClearSlot(_frame,_entity,index);
    }
}
