using MelonLoader;
using UnityEngine;
using WickedTools.Core;
using WickedTools.Inventory;
using WickedTools.Items;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private StoryGrant? _story;

    private ItemRow? EditorGrantItem(ItemRow selected) =>
        ItemSpawner.Disabled || _data.Remaining != 0 ? null :
        _data.Catalog.FirstOrDefault(item => item.Id == selected.Id && item.SpawnRestriction == null &&
            !_spawn.Learned(item) && item.Limit > 0);

    private void RequestGrant(ItemRow row, int count, int variant = 0)
    {
        if (!Writable || _data.Target is not { } owner || count <= 0 || _story != null || _spawn.Learned(row)) return;
        if (SpawnRules.NeedsWarning(row.Category,row.Type,row.IsIchor))
        {
            _story = new StoryGrant(owner,row.Id,count);
            _focus = Focus.None;
            ForgetHover();
            _dirty = true;
            MelonLogger.Msg($"module=spawn event=prompt id={row.Id} type={row.Type} count={count}");
            return;
        }
        _undo=null;
        StackQueue.Spawn(owner,row.Id,count.ToString(),row.Variants ? variant : 0);
    }

    private void DrawStory(StoryGrant request)
    {
        var row = _tab switch
        {
            Tab.Spawn => _spawn.Selected,
            Tab.Editor when _editor.Selected is { } selected => EditorGrantItem(selected),
            _ => null
        };
        string amount = _tab == Tab.Editor ? "1" : _grant.Text;
        if (!Writable || row==null || row.SpawnRestriction!=null || _spawn.Learned(row) ||
            _data.Target is not { } owner || !request.Matches(owner,row.Id,SpawnRules.Plan(amount,row.Limit??0).Count))
        {
            DismissPopup();
            Fail(L.SpawnCancelled);
            return;
        }
        Fill(0,0,1360,850,new Color(0,0,0,.76f));
        Box(304,223,752,404,Panel,Accent);
        Label(338,246,684,L.QuestQuestion,Paper,23,57,false,true);
        Fill(337,319,686,90,Surface);
        Icon(row,348,326,76);
        Label(441,325,485,row.Name,Paper,19,48);
        Label(441,375,490,$"{BrowseLabels.Type(row.Type)}   ·   ID {row.Id}",Muted,14);
        Label(931,337,80,$"×{request.Count}",Accent,20,50,true);
        var location = row.RealmItem ? $"{L.SharedDestination} " : "";
        WarningLabel(338,418,680,location+L.QuestWarning,Ink,16,81);
        WarningLabel(338,503,680,L.NoUndo,Muted,14,40);
        bool Action(int x,int width,string text,bool primary)
        {
            var area = new Rect(x,555,width,46);
            bool hover = Hot(area,text);
            Box(x,555,width,46,primary ? (hover ? Paper : Accent) : (hover ? Hover : Surface),hover ? Ink : Border);
            Label(x,555,width,text,primary ? Panel : Ink,16,46,true);
            return Activate(hover);
        }
        if (Action(338,285,L.CancelAction,false))
        {
            DismissPopup();
            Notify(L.GrantCancelled);
        }
        else if (Action(650,372,L.Grant,true))
        {
            DismissPopup();
            _undo=null;
            StackQueue.Spawn(owner,row.Id,request.Count.ToString(),approval:request);
        }
    }
}
