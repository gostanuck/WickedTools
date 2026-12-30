using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private RuneSlot[] _weaponSlots=Array.Empty<RuneSlot>();
    private ItemRow[] _weaponRunes=Array.Empty<ItemRow>();
    private int _weaponSlot=-1, _weaponRunePage, _weaponSlotPage;
    private int _weaponDestination=-1;
    private ItemRevision? _runeWeapon;

    private void ResetWeaponRunes()
    {
        _runeWeapon=null;
        _weaponSlot=_weaponDestination=-1;
        _weaponSlotPage=0;
        _weaponRunePage=0;
        _weaponSlots=Array.Empty<RuneSlot>();
        _weaponRunes=Array.Empty<ItemRow>();
    }

    private ItemRow? WeaponRune(long id) => id==0 ? null : _data.Catalog.FirstOrDefault(x=>x.Id==id);

    private string WeaponHint()
    {
        if ((uint)_weaponSlot>=(uint)_weaponSlots.Length) return "";
        var source=_weaponSlots[_weaponSlot];
        if (source.CanOpen(_weaponSlot)) return "";
        if (_weaponSlots.Any(source.CanTransferTo)) return L.WeaponReorderHint;
        return source.Editable ? L.WeaponRuneHint : "";
    }

    private void DrawWeaponRunes(ItemRevision item)
    {
        if (_data.Target is not { } owner || _data.Catalog.Length==0)
        {
            ResetWeaponRunes();
            _draft=null;
            Label(354,414,646,_data.Target==null ? L.EnterWorld : L.LoadingCatalog,Muted,16,70,true);
            return;
        }

        void Browse(int index)
        {
            _runeCosts.Clear();
            _runeWeapon=item;
            (_weaponSlots,_weaponSlot,_weaponRunes)=HeroRunes.Browse(owner,index,_data.Catalog,item);
            if (_weaponSlot!=index)
            {
                _weaponSlotPage=Math.Max(0,_weaponSlot/4);
                _weaponRunePage=0;
            }
        }
        if (_runeWeapon!=item) Browse(_weaponSlot);
        if (_draft?.Rune is { } pending && (!pending.Matches(owner,_weaponSlots) ||
            pending.Index!=_weaponSlot || pending.Id!=0 && !_weaponRunes.Any(x=>x.Id==pending.Id)))
        {
            _draft=null;
            Fail(L.ItemChanged);
        }
        if ((uint)_weaponSlot>=(uint)_weaponSlots.Length)
        {
            WarningLabel(354,414,646,L.ItemUnavailable,Muted,16,70);
            return;
        }

        int pages=(_weaponSlots.Length+3)/4;
        if (pages>1)
        {
            var slotsPager=new Pager(354,516,736,48,42);
            _weaponSlotPage=ReadPage(slotsPager,Math.Clamp(_weaponSlotPage,0,pages-1),pages);
            PaintPager(slotsPager,_weaponSlotPage,pages);
            Label(406,736,106,$"{_weaponSlotPage+1} / {pages}",Muted,15,42,true);
        }
        int first=_weaponSlotPage*4;
        int width=646/Math.Min(4,_weaponSlots.Length);
        int next=_weaponSlot;
        for (int i=first;i<Math.Min(first+4,_weaponSlots.Length);i++)
        {
            var slot=_weaponSlots[i];
            var equipped=WeaponRune(slot.Id);
            string name=equipped?.Name ?? (slot.Id!=0 ? slot.Id.ToString() : slot.Editable ? L.EmptyRune : L.LockedRune);
            int x=354+(i-first)*width;
            bool selected=i==_weaponSlot;
            bool hot=Hot(new Rect(x,311,width-5,77),$"№{i+1}  ·  {name}");
            if (hot) _detailHover=equipped;
            Box(x,311,width-5,77,selected ? Active : hot ? Hover : Surface,selected || hot ? Accent : Border);
            Label(x+5,315,width-15,$"{(slot.BuiltIn ? L.BuiltInRune : L.RuneSkill)} №{i+1}",
                selected ? Accent : Muted,14,23,true);
            Label(x+5,338,width-15,name,slot.Id!=0 || slot.Editable ? Ink : Muted,15,46,true);
            if (Activate(hot)) next=i;
        }
        if (next!=_weaponSlot)
        {
            if (_draft!=null) Blocked();
            else
            {
                _weaponSlot=next;
                _runeWeapon=null;
                _weaponRunePage=0;
                return;
            }
        }

        var current=_weaponSlots[_weaponSlot];
        void Stage(RuneOperation operation,long id=0,int to=-1)
        {
            var edit=new RuneEdit(owner,_weaponSlots.ToArray(),_weaponSlot,id,operation,to);
            if (!edit.Matches(owner,_weaponSlots)) return;
            _draft=new ItemEdit(item,ItemChange.WeaponRune,Rune:edit);
            string Name(long value)=>WeaponRune(value)?.Name ?? value.ToString();
            string source=$"№{_weaponSlot+1}  ·  {Name(current.Id)}";
            _summary=operation switch
            {
                RuneOperation.Unlock => $"{L.UnlockRuneSlot} №{_weaponSlot+1}",
                RuneOperation.Extract => $"{L.ExtractRune}  ·  {source}",
                RuneOperation.Transfer => _weaponSlots[to].Id==0 ? $"{source}  →  №{to+1}" :
                    $"{source}  ↔  №{to+1}  ·  {Name(_weaponSlots[to].Id)}",
                _ => $"{(current.Id==0 ? L.InstallRune : L.ReplaceRune)}  ·  №{_weaponSlot+1}  ·  {Name(id)}"
            };
            _dirty=true;
        }
        if (current.Id!=0)
        {
            for (int i=first;i<Math.Min(first+4,_weaponSlots.Length);i++)
            {
                int x=354+(i-first)*width;
                if (i==_weaponSlot)
                {
                    if (current.Editable && Button(x,396,width-5,38,L.ExtractRune,
                        _draft?.Rune?.Operation==RuneOperation.Extract,Writable)) Stage(RuneOperation.Extract);
                    continue;
                }
                var target=_weaponSlots[i];
                if (!current.CanTransferTo(target)) continue;
                string action=target.Id==0 ? $"{L.MoveRune} → {i+1}" : $"{L.SwapRunes} ↔ {i+1}";
                if (Button(x,396,width-5,38,action,_draft?.Rune?.Destination==i,Writable))
                    Stage(RuneOperation.Transfer,to:i);
            }
        }
        else if (current.CanOpen(_weaponSlot))
        {
            if (Button(504,466,346,44,$"{L.UnlockRuneSlot} №{_weaponSlot+1}",_draft?.Rune?.Unlock==true,Writable))
                Stage(RuneOperation.Unlock);
            Label(354,524,646,L.RuneUnlockHint,Ink,16,65,true);
            return;
        }
        else if (current.Editable) Label(354,396,646,$"{L.Catalog}   ·   {_weaponRunes.Length}",Muted,15,38);
        if (!current.Editable)
        {
            Label(354,485,646,L.LockedRune,Muted,16,65,true);
            return;
        }
        if (_weaponRunes.Length==0)
        {
            Label(354,485,646,L.NoWeaponRunes,Muted,16,65,true);
            return;
        }
        const int size=6;
        int total=(_weaponRunes.Length+size-1)/size;
        if (Over(new Rect(354,440,646,232))) _weaponRunePage-=Math.Sign(_wheel);
        var pager=new Pager(888,948,629,52,39);
        _weaponRunePage=ReadPage(pager,Math.Clamp(_weaponRunePage,0,total-1),total);
        for (int n=0;n<size && _weaponRunePage*size+n<_weaponRunes.Length;n++)
        {
            var rune=_weaponRunes[_weaponRunePage*size+n];
            int x=354+n%2*326, y=442+n/2*62;
            bool hot=Hot(new Rect(x,y,320,56),rune.Identifier,Role.Rune);
            if (hot) _detailHover=rune;
            bool selected=_draft?.Rune?.Id==rune.Id;
            Box(x,y,320,56,selected ? Active : hot ? Hover : Surface,selected || hot ? Accent : Border);
            Icon(rune,x+5,y+4,48);
            Label(x+60,y+2,252,rune.Name,selected ? Accent : Ink,15,52);
            if (Writable && Activate(hot)) Stage(RuneOperation.Install,rune.Id);
        }
        Label(354,629,480,$"{L.Page}   {_weaponRunePage+1} / {total}",Muted,15,39);
        PaintPager(pager,_weaponRunePage,total);
    }

    private void WeaponRuneDetails()
    {
        Label(1048,150,287,L.WeaponRunes,Paper,20,40,false,true);
        if (_runeWeapon==null || (uint)_weaponSlot>=(uint)_weaponSlots.Length) return;
        var slot=_weaponSlots[_weaponSlot];
        var current=WeaponRune(slot.Id);
        string name=current?.Name ?? (slot.Id!=0 ? slot.Id.ToString() : slot.Editable ? L.EmptyRune : L.LockedRune);
        Label(1048,195,287,$"№{_weaponSlot+1}   ·   {L.Current}   ·   {name}",Muted,15,48);
        var selected=WeaponRune(_draft?.Rune?.Id ?? 0) ?? current;
        if (selected!=null) RuneDetails(selected);
        if (StackQueue.Busy) Label(1048,554,287,L.Verifying,Accent,15,68);
        else if (!Writable) WarningLabel(1048,554,287,L.WriteUnavailable,Muted,15,68);
        else if (_draft?.Rune is { Operation:RuneOperation.Transfer } transfer)
        {
            var other=_weaponSlots[transfer.Destination];
            string nameTo=other.Id==0 ? L.EmptyRune : WeaponRune(other.Id)?.Name ?? other.Id.ToString();
            Label(1048,554,287,$"{(other.Id==0 ? L.MoveRune : L.SwapRunes)}  ·  №{transfer.Destination+1}\n{nameTo}",Accent,15,94);
        }
        else if (slot.BuiltIn)
        {
            Label(1048,554,287,L.BuiltInRuneHint,Accent,15,118);
        }
        else if (slot.Editable && (_draft!=null || slot.Id==0))
        {
            string hint=_draft?.Rune?.Operation==RuneOperation.Extract ? L.ExtractRuneHint :
                slot.Id!=0 ? L.RuneReplace : L.RuneGrant;
            Label(1048,554,287,hint,slot.Id!=0 ? Accent : Ink,15,94);
        }
    }
}
