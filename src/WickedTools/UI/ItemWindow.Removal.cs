using UnityEngine;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private readonly Dictionary<StackKey, ItemRow> _removals = new();
    private ItemRow[]? _review;
    private int _reviewPage;

    private void CancelDiscard()
    {
        if (_data.InspectDiscard) _data.Refresh();
        _data.InspectDiscard = false;
        _review = null;
        _removals.Clear();
    }

    private void CheckDiscard()
    {
        if (!_data.InspectDiscard) return;
        if (!DiscardService.Available)
        {
            CancelDiscard();
            Fail(L.RemovalCheckFailed);
        }
        else if (_removals.Count > 0 && (_data.Target is not { } owner ||
            !DiscardRules.Validate(owner,_removals.Values.Select(r=>r.Discard!).ToArray(),_data.Inventory)))
        {
            _review = null;
            _removals.Clear();
            Fail(L.RemovalReset);
        }
    }

    private void ToggleDiscard(ItemRow row)
    {
        if (row.Discard is not { } d) return;
        if (!_removals.Remove(d.Key)) _removals.Add(d.Key,row);
    }

    private void DiscardToggle(ItemRow? catalogItem = null)
    {
        bool mode = _data.InspectDiscard;
        bool enabled = mode || Writable && DiscardService.Available &&
            (catalogItem == null || _spawn.Owned(catalogItem.Id) > 0);
        string title = mode ? L.Done : L.Removal;
        var area = new Rect(1044,744,295,40);
        bool hot = Hot(area,title,enabled:enabled);
        Color hoverColor = mode ? Accent : Rgb(0xff6666);
        _ui.Label(area,title,hot ? hoverColor : enabled ? Ink : Muted,15,center:true);
        if (!Activate(hot)) return;
        if (mode)
        {
            CancelDiscard();
            return;
        }
        if (Pending(Tab.Inventory) || Pending(Tab.Editor) || _marked.Count != 0)
        {
            Fail(L.FinishEdits);
            return;
        }
        if (catalogItem != null) ShowInventory(catalogItem);
        _focus = Focus.None;
        _data.InspectDiscard = true;
        _data.Refresh();
        ForgetHover();
    }

    private void DiscardTools(Browser b)
    {
        var page = b.Visible.Where(r=>r.Discard != null).ToArray();
        bool all = page.Length > 0 && page.All(r=>_removals.ContainsKey(r.Discard!.Key));
        Label(540,241,112,$"{L.ToRemove}  {_removals.Count}",Accent,13);
        if (Button(656,241,216,30,all ? L.UnselectPage : L.SelectPage,all,Writable && page.Length>0))
            foreach (var row in page)
            {
                if (all) _removals.Remove(row.Discard!.Key);
                else _removals.TryAdd(row.Discard!.Key,row);
            }
        if (Button(880,241,124,30,L.DeselectAll,false,_removals.Count>0)) _removals.Clear();
    }

    private void DiscardPane(ItemRow? row)
    {
        bool chosen = row?.Discard is { } d && _removals.ContainsKey(d.Key);
        Label(1044,421,295,L.RemoveFromBag,Paper,15);
        if (Button(1044,454,295,39,row?.Discard == null ? L.RemovalUnavailable :
            chosen ? L.Unmark : L.MarkForRemoval,chosen,Writable && row?.Discard != null))
            ToggleDiscard(row!);
        WarningLabel(1044,498,294,L.Excluded,Muted,14,70);
        Fill(1044,577,295,1,Border);
        Label(1044,586,295,$"{L.Entries}   {_removals.Count}     ·     {L.Units}   {_removals.Values.Sum(r=>(long)r.Count!)}",Ink,15);
        WarningLabel(1044,620,295,L.WholeStacks,Accent,15,64);
        if (Button(1044,692,295,46,L.Review,false,Writable && _removals.Count>0))
        {
            ForgetHover();
            _reviewPage = 0;
            _review = _data.Inventory.Items.Where(r => r.Discard is { } entry &&
                _removals.ContainsKey(entry.Key)).ToArray();
        }
        DiscardToggle();
    }

    private void DrawReview(ItemRow[] review)
    {
        const int size = 7;
        int pages = (review.Length+size-1)/size;
        if (_reviewPage>0 && PressedBeforePaint(new Rect(505,653,129,48),L.Back)) _reviewPage--;
        else if (_reviewPage+1<pages && PressedBeforePaint(new Rect(661,653,170,48),L.Next)) _reviewPage++;
        Fill(0,0,1360,850,new Color(0,0,0,.75f));
        Box(282,113,796,624,Panel,Accent);
        Label(316,136,727,L.RemoveQuestion,Paper,26,43,false,true);
        Label(316,188,727,$"{L.StacksAndItems}   {review.Length}     ·     {L.Units}   {review.Sum(r=>(long)r.Count!)}     ·     {L.Page}   {_reviewPage+1} / {pages}",Accent);
        for (int j=0;j<size && _reviewPage*size+j<review.Length;j++)
        {
            var row = review[_reviewPage*size+j];
            int y=231+j*49;
            Fill(316,y,727,45,Surface);
            Icon(row,323,y+3,39);
            Label(374,y,409,row.Name,Rarity(row.Rarity),15,45);
            Label(790,y,158,$"{BrowseLabels.Type(row.Type)}  ·  {L.LevelShort} {row.Level}",Muted,14,45);
            Label(955,y,82,$"×{row.Count}",Ink,15,45,true);
        }
        WarningLabel(316,579,727,L.RemovalWarning,Paper,16,58);
        bool Action(int x,int w,string title,bool danger=false)
        {
            bool hover = Hot(new Rect(x,653,w,48),title);
            Box(x,653,w,48,hover ? Hover : Surface,danger ? Danger : hover ? Ink : Border);
            if(danger)Fill(x+4,657,4,40,Danger);
            Label(x,653,w,title,Ink,16,48,true);
            return Activate(hover);
        }
        if (Action(316,172,$"{L.CancelAction}  /  Esc")) _review=null;
        if (_reviewPage>0) Action(505,129,L.Back);
        if (_reviewPage+1<pages) Action(661,170,L.Next);
        else if (_review!=null && Writable && DiscardService.Available && _data.Target is { } owner &&
            Action(853,190,L.DeleteForever,true))
        {
            StackQueue.Remove(owner,review.Select(r=>r.Discard!).ToArray());
            _undo=null;
            CancelDiscard();
        }
    }
}
