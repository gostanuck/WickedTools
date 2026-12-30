using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private HeroUpgrade _bag=HeroUpgrade.Gear;
    private static readonly HeroUpgrade[] Bags={ HeroUpgrade.Gear,HeroUpgrade.Items,HeroUpgrade.Resources,HeroUpgrade.Food,HeroUpgrade.Misc };
    private static readonly HeroUpgrade[] OtherUpgrades={ HeroUpgrade.MainHand,HeroUpgrade.OffHand,HeroUpgrade.Rings,
        HeroUpgrade.Tools,HeroUpgrade.Hunger,HeroUpgrade.Utility };

    private void UpgradeButtons(int x,int y,UpgradeState state,bool edit)
    {
        bool enabled=edit && HeroUnlocks.CanUpgrade;
        bool remove=Button(x,y,50,46,"−",enabled:enabled && state.CanRemove);
        bool add=Button(x+60,y,50,46,"+",enabled:enabled && state.CanUpgrade);
        if ((remove || add) && _data.Target is { } target)
        {
            StackQueue.Upgrade(target,state,remove);
            _nextRunes=0;
        }
    }

    private void DrawUpgrades(bool edit)
    {
        var states=_data.Inventory.Upgrades ?? Array.Empty<UpgradeState>();
        Label(273,201,720,L.FreeUpgrade,Ink,15,44);
        Label(273,245,720,L.Inventory,Paper,20,34,false,true);
        int count=states.Any(s=>s.Kind==HeroUpgrade.Misc) ? Bags.Length : Bags.Length-1;
        if (_bag==HeroUpgrade.Misc && count<Bags.Length) _bag=HeroUpgrade.Gear;
        Rect Area(int i)=>new(272+i*732/count,284,732/count-9,43);
        for (int i=0;i<count;i++)
            if (PressedBeforePaint(Area(i),UpgradeState.Title(Bags[i]))) _bag=Bags[i];
        for (int i=0;i<count;i++)
            PaintPageButton(Area(i),UpgradeState.Title(Bags[i]),_bag==Bags[i]);

        Box(272,338,721,84,Surface,Border);
        if (states.FirstOrDefault(s=>s.Kind==_bag) is { } bag)
        {
            Label(290,345,275,bag.Name,Paper,18,34);
            Label(290,380,275,$"{bag.Value} / {bag.Limit}    ·    ±{bag.Step}",bag.CanUpgrade ? Accent : Safe,17,33);
            Label(567,345,285,$"{L.Free}   {Math.Max(0,bag.Value-bag.Used)}",Ink,16,34);
            if (bag.AboveMinimum && bag.Used>bag.Value-bag.Step)
                Label(567,379,285,$"{L.FreeSlotsNeeded}   {bag.Used-bag.Value+bag.Step}",Accent,15,34);
            UpgradeButtons(866,357,bag,edit);
        }
        else WarningLabel(290,349,676,L.CharacterUnavailable,Muted,16,62);

        Label(273,434,719,L.Character,Paper,20,38,false,true);
        for (int i=0;i<OtherUpgrades.Length;i++)
        {
            int x=272+i%2*369, y=478+i/2*82;
            var kind=OtherUpgrades[i];
            var state=states.FirstOrDefault(s=>s.Kind==kind);
            Box(x,y,352,72,Surface,Border);
            Label(x+13,y+4,214,UpgradeState.Title(kind),Ink,16,32);
            if (state==null) { Label(x+13,y+36,214,"—",Muted); continue; }
            string value=kind==HeroUpgrade.Hunger ? HeroReader.Display(state.Value) : $"{state.Value} / {state.Limit}";
            Label(x+13,y+36,214,value,state.CanUpgrade ? Accent : Safe,16,29);
            UpgradeButtons(x+229,y+13,state,edit);
        }
        if (states.Any(s=>s.Blocked && s.AboveMinimum && !s.IsBag && s.Kind!=HeroUpgrade.Hunger))
            Label(498,434,495,L.FreeLastSlot,Accent,14,38);
        if (StackQueue.Busy) Label(273,739,720,L.Verifying,Accent,15,43);
        else WarningLabel(273,739,720,!HeroUnlocks.CanUpgrade ? L.ChangesDisabled :
            !edit ? L.WriteUnavailable : L.Autosave,Accent,15,43);

        var ichor=_data.Catalog.FirstOrDefault(row=>row.IsIchor);
        Label(1048,151,286,L.Ichor,Paper,20,43,false,true);
        if (ichor!=null)
        {
            Icon(ichor,1141,205,96);
            Label(1048,309,286,ichor.Name,Ink,16,49,true);
            Label(1048,359,286,ichor.RealmItem ? L.RealmInventory : $"{L.Owned}   {_spawn.Owned(ichor.Id)}",
                Muted,15,32,true);
        }
        else if (_data.Catalog.Length==0) Label(1048,251,286,L.LoadingCatalog,Muted,15,58,true);
        else WarningLabel(1048,251,286,L.ItemUnavailable,Muted,15,58);
        if (Button(1048,404,286,43,L.Catalog,enabled:ichor!=null && !StackQueue.Busy) && ichor!=null)
        {
            _spawn.Reset();
            _spawn.Query=ichor.Identifier;
            _spawn.Filter(ichor);
            ResetGrant();
            Switch(Tab.Spawn);
            return;
        }
        Fill(1048,480,286,1,Border);
        Label(1048,497,286,L.Recipes,Paper,20,43,false,true);
        var book=_data.Recipes;
        if (book!=null) Label(1048,550,286,$"{L.Learned}   {book.Learned.Count} / {book.Total}",Ink,16,52);
        else if (_data.Catalog.Length==0) Label(1048,550,286,L.LoadingCatalog,Ink,16,52);
        else WarningLabel(1048,550,286,L.CharacterUnavailable,Ink,16,52);
        if (book is { Total:>0 })
        {
            Fill(1048,615,286,5,Border);
            if (book.Learned.Count>0) Fill(1048,615,286f*book.Learned.Count/book.Total,5,Safe);
        }
        WarningLabel(1048,647,286,HeroUnlocks.CanLearn ? L.Autosave : L.ChangesDisabled,Accent,14,56);
        if (Button(1048,723,286,50,L.LearnAll,enabled:edit && HeroUnlocks.CanLearn &&
            book is { Missing.Length:>0 },primary:true) && book!=null && _data.Target is { } owner)
            StackQueue.LearnAll(owner,book);
    }
}
