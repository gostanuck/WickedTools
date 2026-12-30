using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private static void CheckWeaponRunes(Action<bool,string> check)
    {
        var saved=HeroRunes.WeaponSlots.ToArray();
        var utility=HeroRunes.Slots.ToArray();
        int returned=StackQueue.ReturnedRunes.Count;
        using var window=new ItemWindow();
        void Click(int x,int y)
        {
            Input.Point=new(x,y);
            Input.Down.Add(KeyCode.LButton);
            window.Tick();
            window.Tick();
        }
        void Apply()
        {
            check(window._draft?.Kind==ItemChange.WeaponRune && !StackQueue.Busy,"Weapon rune requires Apply");
            Click(850,753);
            check(StackQueue.Busy,"Weapon edit queued");
            System.Threading.Thread.Sleep(370);
            window.Tick();
        }
        try
        {
            window.Scene("Editor",100);
            var tab=window._targets.Single(t=>t.Name==L.Runes && t.Area.y==263);
            Click((int)tab.X,(int)tab.Y);
            check(window._weaponRunes.Single().Id==3003 && window._weaponSlot==0,"Show only available weapon runes");
            Click(390,464);
            Click(621,753);
            check(window._draft==null && !StackQueue.Busy && HeroRunes.WeaponSlots.SequenceEqual(saved),"Cancel before writing");
            Click(390,464);
            Apply();
            check(window._weaponSlots[0].Id==3003 && window._weaponRunes.Length==0,"Install and filter duplicate");
            Click(410,415);
            Apply();
            check(window._weaponSlots[0].Id==0 && window._weaponRunes.Single().Id==3003,"Extract even if catalog was empty");
            Click(561,350);
            Click(390,464);
            Apply();
            check(window._weaponSlots[1].Id==3003 && StackQueue.ReturnedRunes.Skip(returned).SequenceEqual(new long[]{3003,3001}) &&
                utility.SequenceEqual(HeroRunes.Slots),"Replacement returns previous rune without touching utility slots");
            Click(900,350);
            check(window._weaponRunes.Single().Id==3001 && window._targets.Any(t=>t.Name==L.ExtractRune) &&
                window._targets.Any(t=>t.Name.Contains(L.SwapRunes)) && window.Canvas.Labels.Contains(L.BuiltInRuneHint),
                "Built-in weapon rune offers replacement, extraction and reordering");
            Click(900,415);
            check(window._draft?.Rune is { Operation:RuneOperation.Extract,Index:3 } && !StackQueue.Busy,
                "Built-in extraction requires Apply");
            Click(621,753);
            check(HeroRunes.WeaponSlots[3]==saved[3] && StackQueue.ReturnedRunes.Count==returned+2,
                "Cancel leaves the built-in rune in place");
            Click(561,415);
            check(window._draft?.Rune is { Operation:RuneOperation.Transfer,Index:3,Destination:1 } &&
                HeroRunes.WeaponSlots[1].Id==3003,"Preview swap without writing");
            Click(621,753);
            check(window._draft==null && HeroRunes.WeaponSlots[3].Id==3002,"Cancel weapon swap");
            Click(561,415);
            Apply();
            check(window._weaponSlot==1 && window._weaponSlots[1].Id==3002 && window._weaponSlots[3].Id==3003,
                "Swap and follow selected weapon rune");
            Click(410,415);
            Apply();
            check(window._weaponSlot==0 && window._weaponSlots[0].Id==3002 && window._weaponSlots[1].Id==0,
                "Move weapon rune to a free slot");
            Click(720,350);
            Click(620,490);
            Apply();
            check(window._weaponSlots[2].Editable && window._weaponSlot==2 &&
                StackQueue.ReturnedRunes.Count==returned+2 && utility.SequenceEqual(HeroRunes.Slots),
                "Open weapon slot without touching inventory or utility slots");
            Click(400,350);
            Click(390,464);
            Apply();
            check(window._weaponSlots[0] is {Id:3001,Fixed:false,Unlocked:true} &&
                StackQueue.ReturnedRunes.Skip(returned+2).SequenceEqual(new long[]{3002}),
                "Replacing a built-in weapon rune returns exactly one item");
            Click(390,464);
            Apply();
            check(window._weaponSlots[0] is {Id:3002,BuiltIn:true},"Reinstall compatible non-extractable weapon rune");
            Click(410,415);
            Apply();
            check(window._weaponSlots[0] is {Id:0,Fixed:false,Unlocked:true} &&
                StackQueue.ReturnedRunes.Skip(returned+2).SequenceEqual(new long[]{3002,3001,3002}) &&
                utility.SequenceEqual(HeroRunes.Slots),"Extract into bag and keep the weapon slot open");
        }
        finally
        {
            saved.CopyTo(HeroRunes.WeaponSlots,0);
            StackQueue.ReturnedRunes.RemoveRange(returned,StackQueue.ReturnedRunes.Count-returned);
            Input.Point=new(-99,-99);
        }
    }

    private static void CheckRuneInstallation(Action<bool,string> check)
    {
        var saved=HeroRunes.Slots.ToArray();
        int returned=StackQueue.ReturnedRunes.Count;
        using var window=new ItemWindow();
        void Click(int x,int y)
        {
            Input.Point=new(x,y);
            Input.Down.Add(KeyCode.LButton);
            window.Tick();
            window.Tick();
        }
        void Confirm(string action)
        {
            check(window._targets.Any(t=>t.Name==action),"rune action "+action);
            Click(1150,700);
            Commit();
        }
        void Commit()
        {
            check(window._heroConfirm && !StackQueue.Busy,"rune requires separate confirmation");
            Click(1150,700);
            check(StackQueue.Busy,"queued rune request");
            System.Threading.Thread.Sleep(370);
            window.Tick();
        }
        try
        {
            HeroRunes.Slots[0]=HeroRunes.Slots[2]=new(0,true,false,false);
            HeroRunes.Slots[1]=new(1014,true,false,true);
            HeroRunes.Slots[3]=new(0,false,false,false);
            window.Scene("Hero",100);
            var tab=window._targets.Single(t=>t.Name==L.Runes && t.Area.y==151);
            Click((int)tab.X,(int)tab.Y);
            check(window._heroPage==3 && window._runeIndex==0 && window._runes.Length>=3 &&
                window.Canvas.Labels.Contains($"{L.RuneSkill} №1") && window.Canvas.Labels.Contains(L.RuneHint),
                "open utility rune catalog from hero editor");
            long first=window._runes[0].Id;
            Click(310,407);
            check(window._runeDraft?.Id==first && window.Canvas.Labels.Contains(L.RuneGrant),"preview rune");
            check(window.Canvas.Labels.Any(t=>t.Contains($"{L.Focus} 50")),"focus cost before installation");
            Click(1150,700);
            Click(1150,753);
            check(window._runeDraft==null && !StackQueue.Busy && HeroRunes.Slots[0].Id==0,"cancel installation");
            Click(310,407);
            Confirm(L.InstallRune);
            check(window._slots[0].Id==first && window._runeIndex==2 && window._runeDraft==null &&
                window._runes.All(row=>row.Id!=first),"skip occupied slot and exclude equipped rune");
            long second=window._runes[0].Id;
            Click(310,407);
            check(window.Canvas.Labels.Any(t=>t.Contains($"{L.Stamina} 12") && t.Contains($"{L.Health} 3")),
                "multiple resource costs before installation");
            Confirm(L.InstallRune);
            check(window._slots[0].Id==first && window._slots[2].Id==second && window._runeIndex==2,
                "fill last open slot without replacing the first rune");
            long replacement=window._runes[0].Id;
            Click(310,407);
            check(window.Canvas.Labels.Contains(L.RuneReplace) && StackQueue.ReturnedRunes.Count==returned,
                "empty slots and preview do not return a rune");
            Click(1150,700);
            Click(1150,753);
            check(HeroRunes.Slots[2].Id==second && StackQueue.ReturnedRunes.Count==returned &&
                !StackQueue.Busy,"cancel replacement before extraction");
            Click(310,407);
            Confirm(L.ReplaceRune);
            check(window._slots[2].Id==replacement && window._slots[0].Id==first &&
                window._slots[1].Id==1014 && !window._slots[3].Unlocked &&
                StackQueue.ReturnedRunes.Skip(returned).SequenceEqual(new[]{second}),
                "replace only the selected rune and return its previous occupant once");
            check(window._targets.All(t=>t.Area.y!=341 || t.Area.x!=824),"no transfer to locked slot");
            Click(315,360);
            check(window._runeDraft is { Operation:RuneOperation.Transfer, Index:2, Destination:0 } &&
                window._heroConfirm && !StackQueue.Busy,"swap preview");
            Click(1150,753);
            check(window._runeDraft==null && HeroRunes.Slots[2].Id==replacement && HeroRunes.Slots[0].Id==first,
                "cancel swap");
            Click(315,360);
            Commit();
            check(window._runeIndex==0 && window._slots[0].Id==replacement && window._slots[2].Id==first,
                "swap and follow moved rune");
            Click(315,360);
            check(window._runeDraft is { Operation:RuneOperation.Remove, Index:0 },"unequip preview");
            Commit();
            check(window._runeIndex==0 && window._slots[0].Id==0 && window._runes.Any(row=>row.Id==replacement),
                "removed rune can be installed again");
            Click(690,290);
            Click(315,360);
            Commit();
            check(window._runeIndex==0 && window._slots[0].Id==first && window._slots[2].Id==0 &&
                window._slots[1].Id==1014 && !window._slots[3].Unlocked,"move to empty slot");
            Click(710,222);
            check(window._runeDraft is { Operation:RuneOperation.Extract, Index:0 } &&
                window.Canvas.Labels.Any(s=>s.Contains(L.ExtractRuneHint)) && window._heroConfirm &&
                !StackQueue.Busy,"preview extraction into the bag");
            Click(1150,753);
            check(window._runeDraft==null && HeroRunes.Slots[0].Id==first && !StackQueue.Busy,
                "cancel extraction without clearing the slot");
            Click(710,222);
            Commit();
            check(window._slots[0] is { Id:0, Unlocked:true } && window._slots[1].Id==1014 &&
                window._targets.All(t=>!t.Name.Contains(L.ExtractRune)) &&
                StackQueue.ReturnedRunes.Skip(returned).SequenceEqual(new[]{second,first}),
                "only replacement and explicit extraction add runes to the bag");
        }
        finally
        {
            saved.CopyTo(HeroRunes.Slots,0);
            StackQueue.ReturnedRunes.RemoveRange(returned,StackQueue.ReturnedRunes.Count-returned);
            Input.Point=new(-99,-99);
        }
    }
}
