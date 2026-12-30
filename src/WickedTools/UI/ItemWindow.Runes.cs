using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private RuneEdit? _runeDraft;
    private int _runeIndex=-1, _runePage, _slotPage;
    private RuneSlot[] _slots=Array.Empty<RuneSlot>();
    private ItemRow[] _runes=Array.Empty<ItemRow>();
    private readonly Dictionary<long,string[]> _runeCosts=new();
    private long _nextRunes;

    // Keep the newly equipped rune selected if no empty slot remains.
    private void SelectFreeRuneSlot(RuneEdit installed)
    {
        for (int offset=1;offset<installed.Before.Length;offset++)
        {
            int index=(installed.Index+offset)%installed.Before.Length;
            if (installed.Before[index] is not { Editable:true, Id:0 }) continue;
            _runeIndex=index;
            _slotPage=index/4;
            _runePage=0;
            break;
        }
    }

    private string RuneAction()
    {
        if (_runeDraft is { Operation:RuneOperation.Extract }) return L.ExtractRune;
        if (_runeDraft is { Operation:RuneOperation.Remove }) return L.RemoveRune;
        if (_runeDraft is { Operation:RuneOperation.Transfer } change)
            return change.Before[change.Destination].Id==0 ? L.MoveRune : L.SwapRunes;
        if ((uint)_runeIndex>=(uint)_slots.Length) return L.InstallRune;
        var slot=_slots[_runeIndex];
        if (slot.CanOpen(_runeIndex)) return L.UnlockRuneSlot;
        return slot.Id==0 ? L.InstallRune : L.ReplaceRune;
    }

    private void ResetRunes()
    {
        _runeCosts.Clear();
        _runeDraft=null;
        _runeIndex=-1;
        _runePage=0;
        _slotPage=0;
        _nextRunes=0;
        _slots=Array.Empty<RuneSlot>();
        _runes=Array.Empty<ItemRow>();
    }

    private HeroMessage UtilityRunes(HeroStats live,bool edit)
    {
        if (_data.Target is not { } owner) return new(false,L.EnterWorld,Warning:true);
        if (_data.Catalog.Length==0 || _data.Remaining!=0) return new(false,L.LoadingCatalog);
        if (_nextRunes<=Environment.TickCount64 || _data.ChangedInventory || _data.ChangedCatalog)
        {
            _runeCosts.Clear();
            int prior=_runeIndex;
            (_slots,_runeIndex,_runes)=HeroRunes.Browse(owner,_runeIndex,_data.Catalog);
            if (_runeIndex!=prior) _slotPage=Math.Max(0,_runeIndex/4);
            _nextRunes=Environment.TickCount64+1000;
        }
        if (_slots.Length==0) return new(false,L.CharacterUnavailable,Warning:true);
        ItemRow? Equipped(long id)=>id==0 ? null : _data.Catalog.FirstOrDefault(x=>x.Id==id);
        Label(272,204,340,L.UtilityRunes,Paper,20,40,false,true);
        int columns=Math.Min(4,_slots.Length);
        int width=736/columns;
        int last=(_slots.Length-1)/4;
        _slotPage=Math.Clamp(_slotPage,0,last);
        if (last>0)
        {
            var slotsPager=new Pager(840,948,205,44,36);
            _slotPage=ReadPage(slotsPager,_slotPage,last+1);
            PaintPager(slotsPager,_slotPage,last+1);
            Label(889,205,55,$"{_slotPage+1}/{last+1}",Muted,14,36,true);
        }
        int first=_slotPage*4;
        for (int i=first;i<Math.Min(first+columns,_slots.Length);i++)
        {
            var slot=_slots[i];
            int x=272+(i-first)*width;
            var equipped=Equipped(slot.Id);
            bool unlock=slot.CanOpen(i);
            string title=equipped?.Name ?? (slot.Id!=0 ? slot.Id.ToString() :
                unlock ? L.UnlockRuneSlot : slot.Unlocked ? L.EmptyRune : L.LockedRune);
            bool selected=i==_runeIndex;
            bool enabled=edit && slot.Selectable(i);
            string skill=$"{L.RuneSkill} №{i+1}";
            bool hot=Hot(new Rect(x,253,width-12,82),$"{skill}   ·   {title}",Role.Action,enabled || equipped!=null);
            if (hot) _detailHover=equipped;
            Box(x,253,width-12,82,selected ? Active : hot ? Hover : Surface,selected || hot ? Accent : Border);
            Label(x+6,257,width-24,skill,selected ? Accent : Muted,14,24,true);
            Label(x+6,281,width-24,title,!enabled ? Muted : selected || unlock ? Accent : Ink,15,49,true);
            if (enabled && Activate(hot))
            {
                ResetHero();
                _runeIndex=i;
                _runePage=0;
                _nextRunes=0;
                if (unlock)
                {
                    _runeDraft=new(owner,_slots,i,0,RuneOperation.Unlock);
                    _baseline=live;
                }
                else return new(false,L.RuneHint);
            }
        }
        if (_runeIndex<0) return new(false,L.RuneHint);
        var current=_slots[_runeIndex];
        if (_runeIndex/4!=_slotPage && (current.Id==0 || !current.Editable)) return new(false,L.RuneHint);
        var installed=Equipped(current.Id);
        string name=installed?.Name ?? (current.Id!=0 ? current.Id.ToString() : current.Unlocked ? L.EmptyRune : L.LockedRune);
        Label(1048,195,287,$"№{_runeIndex+1}   ·   {L.Current}   ·   {name}",Muted,15,48);
        if (installed!=null && Hot(new Rect(1048,195,287,48),installed.Identifier,Role.Info))
            _detailHover=installed;
        if (_runeDraft is { } pending && (pending.Index!=_runeIndex || !pending.Matches(owner,_slots)))
            return new(false,L.CharacterChanged,Warning:true);
        if (current.CanOpen(_runeIndex))
        {
            string action=$"{L.UnlockRuneSlot} №{_runeIndex+1}";
            Label(272,448,724,action,Paper,24,56,true,true);
            Label(272,508,724,L.RuneUnlockHint,Ink,17,68,true);
            return new(_runeDraft is { Unlock:true },action);
        }
        if (!current.Editable)
        {
            if (installed!=null) RuneDetails(installed);
            return new(false,L.LockedRune,Warning:true);
        }
        if (current.Id!=0)
        {
            if (Button(620,205,208,36,$"№{_runeIndex+1}  ·  {L.ExtractRune}",
                _runeDraft?.Operation==RuneOperation.Extract,edit && _runeIndex/4==_slotPage))
            {
                _runeDraft=new(owner,_slots,_runeIndex,0,RuneOperation.Extract);
                _baseline=live;
                _heroConfirm=true;
            }
            // Slot-only actions sit directly under their respective slots.
            for (int i=first;i<Math.Min(first+columns,_slots.Length);i++)
            {
                if (!_slots[i].Editable) continue;
                bool remove=i==_runeIndex;
                bool empty=_slots[i].Id==0;
                string title=remove ? L.RemoveRune : empty ? $"{L.MoveRune} → {i+1}" : $"{L.SwapRunes} ↔ {i+1}";
                bool selected=remove ? _runeDraft?.Operation==RuneOperation.Remove : _runeDraft?.Destination==i;
                if (Button(272+(i-first)*width,341,width-12,37,title,selected,edit))
                {
                    _runeDraft=remove ? new(owner,_slots,_runeIndex,0,RuneOperation.Remove)
                        : new(owner,_slots,_runeIndex,0,RuneOperation.Transfer,i);
                    _baseline=live;
                    _heroConfirm=true;
                }
            }
        }
        else Label(272,344,700,$"{L.Found}   {_runes.Length}",Muted,15,34);
        const int size=8;
        int pages=Math.Max(1,(_runes.Length+size-1)/size);
        if (!_heroConfirm && Over(new Rect(270,385,730,390))) _runePage-=Math.Sign(_wheel);
        _runePage=Math.Clamp(_runePage,0,pages-1);
        var pager=new Pager(865,932,735,56,42);
        _runePage=ReadPage(pager,_runePage,pages);
        for (int n=0;n<size && _runePage*size+n<_runes.Length;n++)
        {
            var row=_runes[_runePage*size+n];
            int x=272+n%2*368, y=385+n/2*83;
            var rect=new Rect(x,y,355,76);
            bool hot=Hot(rect,row.Identifier,Role.Rune);
            if (hot) _detailHover=row;
            bool selected=_runeDraft?.Id==row.Id;
            Box(x,y,355,76,selected ? Active : hot ? Hover : Surface,selected || hot ? Accent : Border);
            Icon(row,x+7,y+6,64);
            Label(x+81,y+4,264,row.Name,selected ? Accent : Ink,16,68);
            if (edit && Activate(hot))
            {
                _runeDraft=new(owner,_slots,_runeIndex,row.Id);
                _baseline=live;
                _heroConfirm=false;
            }
        }
        Label(273,737,450,$"{L.Page}   {_runePage+1} / {pages}",Muted,15,40);
        PaintPager(pager,_runePage,pages);
        if (_runeDraft is { Operation:RuneOperation.Remove or RuneOperation.Transfer or RuneOperation.Extract } change)
        {
            if (installed!=null) RuneDetails(installed);
            if (!change.Matches(owner,_slots)) return new(false,L.CharacterChanged,Warning:true);
            if (change.Operation==RuneOperation.Extract)
                return new(true,$"{L.RuneSkill} №{change.Index+1}. {L.ExtractRuneHint}",Warning:true);
            if (change.Operation==RuneOperation.Remove)
                return new(true,$"{L.RemoveRune} №{change.Index+1}. {L.RemoveRuneHint}",Warning:true);
            int to=change.Destination;
            long target=_slots[to].Id;
            string destination=target==0 ? L.EmptyRune : Equipped(target)?.Name ?? target.ToString();
            return new(true,$"{RuneAction()}   №{change.Index+1} {(target==0 ? "→" : "↔")} №{to+1}\n{destination}");
        }
        var chosen=_runeDraft is { } draft ? _runes.FirstOrDefault(x=>x.Id==draft.Id) : installed;
        if (chosen!=null) RuneDetails(chosen);
        if (_runeDraft==null) return new(false,L.RuneHint);
        if (chosen==null) return new(false,L.CharacterChanged,Warning:true);
        return new(true,current.Id==0 ? L.RuneGrant : L.RuneReplace,Warning:current.Id!=0);
    }

    private string[] RuneCosts(long id)
    {
        if (_data.Target is not { } owner) return Array.Empty<string>();
        if (_runeCosts.TryGetValue(id,out var saved)) return saved;
        string Describe(RuneCost cost)
        {
            var parts=new List<string>();
            if (cost.Focus!=0) parts.Add($"{L.Focus} {HeroReader.Display(cost.Focus)}");
            if (cost.Stamina!=0) parts.Add($"{L.Stamina} {HeroReader.Display(cost.Stamina)}");
            if (cost.Health!=0) parts.Add($"{L.Health} {HeroReader.Display(cost.Health)}");
            return parts.Count==0 ? "0" : string.Join("  ·  ",parts);
        }
        return _runeCosts[id]=HeroRunes.Costs(owner,id).Select(Describe).ToArray();
    }

    private void RuneDetails(ItemRow row)
    {
        if (Hot(new Rect(1048,246,287,288),row.Identifier,Role.Info)) _detailHover=row;
        var info=_descriptions.Get(row.Id);
        Icon(row,1048,249,68);
        Label(1126,244,209,row.Name,Paper,18,54,false,true);
        Label(1126,298,209,BrowseLabels.Grade(row.Rarity),Rarity(row.Rarity),14,25);
        Fill(1048,331,287,1,Border);
        string text=info is { Description.Length:>0 } && info.Description!=row.Name ? info.Description :
            info is { Flavour.Length:>0 } && info.Flavour!=row.Name ? info.Flavour :
            info is { Loading:false } ? L.NoDescription : L.LoadingDescription;
        var costs=RuneCosts(row.Id);
        string summary=costs.Length==0 ? "—" : string.Join(" / ",costs);
        Label(1048,338,287,text,Ink,15,114);
        Label(1048,455,287,$"{L.RuneCost}   ·   {summary}",Accent,14,52);
        Label(1048,508,287,$"ID   {row.Identifier}",Muted,13,26);
    }
}
