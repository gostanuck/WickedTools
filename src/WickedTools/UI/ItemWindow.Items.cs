using UnityEngine;
using WickedTools.Core;
using WickedTools.Inventory;
using WickedTools.Items;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private int _section;
    private GrantQuantity _grant;
    private int _variant;
    private long _variantId;
    private void ResetGrant()
    {
        _variant = 0;
        _variantId = 0;
        _grant = default;
    }
    private readonly Dictionary<StackKey, StackState> _marked = new();
    private readonly Dictionary<StackKey, Quantity> _edits = new();
    private Quantity[]? _submitted, _undo;
    private Gear? _repair;
    private StackState? _receiver, _donor;
    private static Color Rarity(string rarity) => rarity switch
    {
        "Gold" => Rgb(0xe3bf68), "Purple" => Rgb(0xb68bc9), "Blue" => Rgb(0x79a7da), _ => Ink
    };

    private void ProcessKeys()
    {
        var b = List;
        if (_focus == Focus.GearStat) { GearKeys(); return; }
        if (_focus == Focus.Enchant) { EffectKeys(); return; }
        if (_focus == Focus.None)
        {
            if(_command!=PadKey.None || _picker!=null)return;
            int move = Pressed(Shortcut.Next) ? 1 : Pressed(Shortcut.Previous) ? -1 : 0;
            if (move != 0 && b.Selected != null && !(_tab==Tab.Editor && _editorTree)) Choose(b.NextIndex(move));
            return;
        }
        string previousQuery = b.Query;
        foreach (char c in Input.inputString)
        {
            if (c is '\n' or '\r') { _focus = Focus.None; _dirty = true; break; }
            if (char.IsControl(c) && c != '\b') continue;
            if (_focus == Focus.Search)
            {
                if (c == '\b') b.Query = b.Query.Length > 0 ? b.Query[..^1] : "";
                else if (b.Query.Length < 96) b.Query += c;
            }
            else if (b.Selected is { } item && Writable)
            {
                if (c != '\b' && c is < '0' or > '9') continue;
                var value = _replace ? "" : Amount(item);
                _replace = false;
                if (c == '\b') value = value.Length == 0 ? "" : value[..^1];
                else if (value.Length < 10) value += c;
                Stage(item, value);
            }
            _dirty = true;
        }
        if (b.Query != previousQuery)
        {
            b.Filter();
            ResetGrant();
        }
    }

    private void Choose(int index)
    {
        if (LockedList) { Blocked(); return; }
        if (List.Rows.ElementAtOrDefault(index)==List.Selected) return;
        List.Select(index);
        if (_tab==Tab.Editor) _section = 0;
        ResetGrant();
        _focus = Focus.None;
        _dirty = true;
    }

    private void Icon(ItemRow row, float x, float y, float size)
    {
        if (row.Denomination is { } coin)
            _ui.CoinIcon(new Rect(x,y,size,size),CoinColor(coin));
        else if (_data.Icons.Get(row.Id) is { } icon)
            _ui.Fill(new Rect(x, y, size, size), Color.white, icon);
        else Label(x,y,size,"◇",Accent,26,size,true);
    }

    private void EquippedIcon(int x, int y, int size = 26)
    {
        var rect = new Rect(x,y,size,size);
        _ui.EquipmentIcon(rect,Safe);
        if (Over(rect)) _equipmentHint = true;
    }

    private void EditorRow(ItemRow row, int x, int y, int width, Color nameColor,bool hover)
    {
        int textWidth = width - 54 - (row.Equipped ? 37 : 8);
        string detail = BrowseLabels.Detail(row);
        if (row.Repair is { } gear) detail += $"   ·   {gear.Amount}/{gear.Max}";
        Label(x+54,y+1,textWidth,row.Name,nameColor,15,23);
        Label(x+54,y+24,textWidth,detail,hover?Ink:Muted,12,21);
        if (row.Equipped) EquippedIcon(x+width-31,y+11);
    }

    private void DrawItemDivider(ItemRow row, int x, int y, int width, bool equipped)
    {
        string title=BrowseLabels.Section(row);
        int textWidth=Math.Min(width-28,title.Length*(L.EastAsian ? 14 : 8)+24);
        int line=(width-textWidth)/2;
        var tint=equipped ? Safe : Accent;
        int middle=y+Browser.HeaderHeight/2;
        Fill(x,middle,line,1,tint);
        Fill(x+width-line,middle,line,1,tint);
        Label(x+line,y,width-2*line,title,tint,14,Browser.HeaderHeight,true);
    }

    private ItemRow? DrawItems()
    {
        var b = List;
        bool editor = _tab == Tab.Editor;
        int left = editor ? 15 : 228, width = editor ? 299 : 776;
        Fill(editor ? 330 : 208,BodyTop,1,BodyHeight,Border);
        Fill(1024,BodyTop,1,BodyHeight,Border);
        Fill(1025,BodyTop,334,BodyHeight,Rgb(0x1c211e));
        if (LockedList && _popup==null && (_ui.Clicked || _wheel!=0) && new Rect(0,BodyTop,330,BodyHeight).Contains(_ui.Mouse))
            Blocked();
        if (!editor) DrawTree(b);
        var search = new Rect(left,148,width-93,42);
        Box(left,148,width-93,42,Panel,_focus == Focus.Search ? Accent : Border);
        string term = b.Query.Length > 40 ? "…" + b.Query[^39..] : b.Query;
        if (_focus == Focus.Search) term += "|";
        Label(left+13,154,width-116,term == "" ? L.SearchName : term,term == "" ? Muted : Ink);
        if (Activate(Hot(search,L.SearchName))) _focus = Focus.Search;
        if (Button(left+width-85,148,85,42,L.Reset)) { b.Reset(); ResetGrant(); }
        Filters(b,left,editor);
        ItemRow? hovered = null;
        if (editor && _editorTree)
        {
            DrawTree(b,true);
            DrawEditor(b.Selected);
            if (b.Selected!=null) Details(b.Selected);
            return _detailHover;
        }
        var equippedArea=new Rect(editor ? left : left+288,editor ? 742 : 746,editor ? 139 : 200,editor ? 40 : 36);
        var damagedArea=new Rect(left+146,742,width-146,40);
        string EquippedTitle()=>b.EquippedOnly ? L.ShowAll : $"{L.Equipped} · {b.EquippedCount}";
        string DamagedTitle()=>b.DamagedOnly ? L.ShowAll : $"{L.NeedsRepair} · {b.DamagedCount}";
        if (_ui.Clicked || _command==PadKey.Accept)
        {
            if (!b.Catalog && (b.EquippedOnly || b.EquippedCount>0) && PressedBeforePaint(equippedArea,EquippedTitle()))
            {
                b.Reset(b.Selected, equippedOnly: !b.EquippedOnly);
                if (editor) _section=0;
            }
            if (editor && (b.DamagedOnly || b.DamagedCount>0) && PressedBeforePaint(damagedArea,DamagedTitle()))
            {
                if (b.DamagedOnly) b.Reset(b.Selected);
                else { b.Reset(); b.DamagedOnly=true; b.Filter(); }
                _section=0;
            }
        }
        Label(left,244,_tab == Tab.Inventory ? 304 : width,$"{L.Found}  {b.Rows.Length}  /  {b.All.Length}",Muted,13);
        if (_wheel!=0 && Over(new Rect(left,275,width,editor ? 416 : 462))) Choose(b.NextIndex(-Math.Sign(_wheel)));
        var pager=new Pager(left+width-99,left+width-46,editor ? 698 : 746,46,40);
        int pages = b.PageCount;
        int next = ReadPage(pager,b.Page,pages);
        if (next != b.Page) Choose(b.PageStart(next));
        if (_tab == Tab.Inventory)
        {
            if (_data.InspectDiscard) DiscardTools(b);
            else SelectionTools(b);
        }
        int start = b.Start, end = b.End;
        for (int i = start; i < end; i++)
        {
            var row = b.Rows[i];
            var cell = b.Cell(i);
            int j = i-start;
            int x = left + (b.Grid ? j%3*262 : 0), y = 276 + cell.Top;
            int w = b.Grid ? 252 : width, h = cell.Height;
            bool equipped = b.IsEquipped(row);
            if (cell.HeaderColumns>0)
                DrawItemDivider(row,x,y-Browser.HeaderHeight,w+(cell.HeaderColumns-1)*262,equipped);
            bool active = row == b.Selected;
            bool hover = Hot(new Rect(x,y,w,h),row.Identifier,Role.Item);
            if (hover) hovered = row;
            Box(x,y,w,h,active ? Active : hover ? Hover : Surface,active || hover ? Accent : Border);
            string grade = b.Catalog && row.Variants ? (b.Rarity ?? "White") : row.Rarity;
            bool learned=b.Learned(row);
            string tally = row.Denomination is { } coin ? _data.Inventory.Balance?.Count(coin).ToString() ?? "—" :
                learned ? L.Learned : _tab == Tab.Spawn ? $"{L.Have}  {b.Owned(row.Id)}" : $"×{row.Count} / {row.Limit}";
            bool mark = _tab == Tab.Inventory && (_data.InspectDiscard ? row.Discard != null : row.Stack != null);
            int offset = !b.Grid && mark ? 42 : 0;
            if (equipped) Fill(x+1,y+1,3,h-2,Safe);
            if (b.Grid)
            {
                int iconSize=h-68;
                Icon(row,x+(w-iconSize)/2,y+3,iconSize);
                Label(x+12,y+h-65,w-24,row.Name,Rarity(grade),16,33);
                Label(x+12,y+h-32,147,BrowseLabels.Detail(row),hover?Ink:Muted,13,27);
                Label(x+163,y+h-32,84,tally,learned ? Safe : Accent,13,27,true);
                if (equipped) EquippedIcon(x+10,y+8);
            }
            else
            {
                Icon(row,x+5+offset,y+3,40);
                if (editor) EditorRow(row,x,y,w,Rarity(grade),hover);
                else
                {
                    Label(x+54+offset,y+1,(equipped ? 310 : 342)-offset,row.Name,Rarity(grade),15,44);
                    if (equipped) EquippedIcon(x+369,y+11);
                    Label(x+403,y+9,164,BrowseLabels.Detail(row),hover?Ink:Muted,13,28);
                    Label(x+568,y+9,104,row.Denomination != null ? L.Balance :
                        b.Catalog && row.Variants ? L.Variants : BrowseLabels.Grade(row.Rarity),hover?Ink:Muted,13,28,true);
                    Label(x+681,y+9,88,tally,learned ? Safe : Accent,14,28,true);
                }
            }
            if (mark && _data.InspectDiscard && row.Discard is { } d &&
                Marker(b.Grid ? x+w-46 : x+4,y+4,39,39,_removals.ContainsKey(d.Key) ? "×" : "",
                    _removals.ContainsKey(d.Key),Writable))
                ToggleDiscard(row);
            else if (mark && !_data.InspectDiscard && row.Stack is { } s && Marker(b.Grid ? x+w-46 : x+4,y+4,39,39,
                _marked.ContainsKey(s.Key) ? "✓" : "",_marked.ContainsKey(s.Key),Writable))
            {
                if (!_marked.Remove(s.Key)) _marked.Add(s.Key,s);
            }
            else if (Activate(hover)) Choose(i);
            if (row.Stack is { } stack && _edits.TryGetValue(stack.Key,out var change))
            {
                if (equipped) Fill(x+w-4,y+1,3,h-2,Accent);
                else Fill(x,y,3,h,Accent);
                if (!editor)
                {
                    int px = b.Grid ? x+163 : x+681, py = b.Grid ? y+h-32 : y+9;
                    int pw = b.Grid ? 84 : 88, ph = b.Grid ? 27 : 28;
                    Fill(px,py,pw,ph,Active);
                    Label(px,py,pw,$"{stack.Count} → {change.Input}",Accent,13,ph,true);
                }
            }
        }
        if (b.Rows.Length == 0)
        {
            if (b.All.Length == 0 && _data.StatusWarning) WarningLabel(left,315,width,_data.Status,Muted,15,80);
            else Label(left,315,width,b.All.Length == 0 ? _data.Status :
                b.DamagedOnly ? L.NothingToRepair : L.NoMatches,Muted,15,60,true);
        }
        if (!b.Catalog) PaintPageButton(equippedArea,EquippedTitle(),b.EquippedOnly,b.EquippedOnly || b.EquippedCount>0);
        if (editor) PaintPageButton(damagedArea,DamagedTitle(),b.DamagedOnly,b.DamagedOnly || b.DamagedCount>0);
        Label(left,editor ? 702 : 750,_tab == Tab.Inventory ? 275 : width-111,$"{L.Page}  {b.Page+1} / {pages}",Muted,14);
        PaintPager(pager,b.Page,pages);
        if (editor) DrawEditor(b.Selected);
        if (b.Selected != null) Details(b.Selected);
        else if (_data.InspectDiscard) DiscardPane(null);
        else if (_edits.Count > 0 || _repair != null || _receiver != null)
        {
            WarningLabel(1044,200,293,L.CheckFilters,Accent,15,76);
            if (Button(1044,300,293,40,L.Cancel)) ClearItems();
        }
        else if (b == _inventory) DiscardToggle();
        if (b == _spawn && b.Selected is { Denomination:null }) DiscardToggle(b.Selected);
        return _detailHover ?? hovered;
    }

    private bool Marker(int x,int y,int w,int h,string title,bool selected,bool enabled)
    {
        bool hot=Hot(new Rect(x,y,w,h),selected?L.Unmark:_data.InspectDiscard?L.MarkForRemoval:L.Select,Role.Mark,enabled);
        Box(x,y,w,h,selected?Active:hot?Hover:Panel,selected||hot?Accent:Muted);
        Label(x,y,w,title,Accent,21,h,true);
        return Activate(hot);
    }

    private void SelectionTools(Browser b)
    {
        var visible = b.Visible.Select(r=>r.Stack).OfType<StackState>().ToArray();
        bool all = visible.Length>0 && visible.All(s=>_marked.ContainsKey(s.Key));
        Label(540,241,112,$"{L.Selected}   {_marked.Count}",Accent,13);
        if (Button(656,241,216,30,all ? L.UnselectPage : L.SelectPage,all,Writable && visible.Length>0))
        {
            foreach (var stack in visible)
                if (all) _marked.Remove(stack.Key); else _marked.TryAdd(stack.Key,stack);
        }
        if (Button(880,241,124,30,L.DeselectAll,false,_marked.Count>0)) _marked.Clear();
    }

    private void DrawEditor(ItemRow? row)
    {
        if (row?.Sheet == null && _shown != null) ResetGear();
        if (row == null) return;
        Icon(row,362,149,94);
        if (Hot(new Rect(362,149,635,96),row.Identifier,Role.Info)) _detailHover=row;
        Label(473,150,524,row.Name,Paper,25,54,false,true);
        string location = row.Equipped ? "" : $"    ·    {L.InBag}";
        Label(473,207,482,$"{BrowseLabels.Group(row)}    ·    {BrowseLabels.Type(row.Type)}{location}",Muted);
        if (row.Equipped) EquippedIcon(966,207,28);
        if (row.Sheet is { } sheet)
        {
            DrawGear(row, sheet);
            return;
        }
        bool hasEffects = row.ShowsEnchantments || (row.Instance!=null && row.Effects==null &&
            _descriptions.Instance(row,_data.Catalog).Effects.Any(effect=>!effect.FromTraitOrGem));
        if (_section == 1 && !hasEffects || _section == 2 && row.Sockets?.Length is not > 0)
            _section = 0;
        EditorSections((354,140,L.Overview),(505,164,hasEffects ? L.Enchantments : null),
            (680,153,row.Sockets?.Length > 0 ? L.Sockets : null));
        if (hasEffects && _section is 0 or 1)
        {
            DrawReadOnlyEffects(row);
            return;
        }
        string[] lines = _section switch
        {
            2 => row.Sockets!.Select(s => s.Length == 0 ? L.Free : s).ToArray(),
            _ => new[] { $"{L.Rarity}     {BrowseLabels.Grade(row.Rarity)}", $"{L.Level}     {row.Level}",
                $"{L.Quantity}     {row.Count} / {row.Limit}", $"{L.Definition}     {row.Identifier}",
                row.Instance is { } id ? $"{L.Instance}     #{id.Index}   ·   {L.Version} {unchecked((uint)id.Version):X8}" : $"{L.Entry}     {row.SlotTitle}",
                row.Repair is { } gear ? $"{L.Durability}     {gear.Amount} / {gear.Max}" : "", row.Path }
        };
        int y = 320;
        foreach (string value in lines.Where(x => x.Length != 0).Take(8))
        {
            Label(362,y,627,value,Ink,16,47);
            Fill(354,y+48,645,1,Border);
            y += 51;
        }
        EditorPropertyNotice(row);
    }

    private void EditorPropertyNotice(ItemRow row)
    {
        WarningLabel(363,738,631,row.Rarity=="Gold" ? L.ViewOnlyGear :
            $"{L.GameProperties}  ·  {L.AvailableProperties}",Muted,14,52);
    }
}
