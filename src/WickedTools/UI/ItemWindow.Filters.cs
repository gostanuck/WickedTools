using UnityEngine;
using WickedTools.Core;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private sealed record Popup(FilterKind Kind, Choice[] Choices, int X, int First, int Cursor);
    private Popup? _popup;
    private bool _editorTree;
    private const int VisibleChoices = 9;

    internal bool DismissPopup()
    {
        if (_heroConfirm) { _heroConfirm=false; _dirty=true; return true; }
        if (_story != null) { _story = null; _dirty = true; return true; }
        if (_review != null) { _review = null; _dirty = true; return true; }
        if (_popup == null && _picker!=null) { CloseEffects(); _dirty=true; return true; }
        if (_popup==null && _tab==Tab.Editor && _editorTree) { _editorTree=false; _dirty=true; return true; }
        if (_popup == null) return false;
        _popup = null;
        _dirty = true;
        return true;
    }

    private void Filters(Browser b, int left, bool editor)
    {
        void Field(FilterKind kind, int offset, int width, string title, string? key,int top=200)
        {
            int x = left + offset;
            bool active = _popup?.Kind == kind || key != null && (kind is not (FilterKind.Sort or FilterKind.Scope) || key != "0");
            bool hot = Hot(new Rect(x,top,width,36),title);
            Box(x,top,width,36,active ? Active : hot ? Hover : Surface,active || hot ? Accent : Border);
            Label(x+9,top+4,width-33,title,kind == FilterKind.Rarity && key != null ? Rarity(key) : active ? Accent : Ink,14,28,true);
            Label(x+width-25,top,22,_popup?.Kind == kind ? "▴" : "▾",Accent,19,36,true);
            if (!Activate(hot)) return;
            var choices = b.Choices(kind);
            int i = Math.Max(0, Array.FindIndex(choices, c=>c.Key==key));
            _popup = new(kind,choices,Math.Min(1004-300,x),Math.Clamp(i-3,0,Math.Max(0,choices.Length-VisibleChoices)),i);
            _focus = Focus.None;
            _dirty = true;
        }

        if (editor)
        {
            string title=b.Type!=null ? BrowseLabels.Type(b.Type) : b.Category==null ? L.Categories : BrowseLabels.GroupTitle(b.Category);
            if (Button(left,200,146,36,_editorTree ? L.BackToItems : title+"  ▾",_editorTree || b.Category!=null))
                _editorTree=!_editorTree;
            Field(FilterKind.Scope,153,146,b.Scopes[b.Location],b.Location.ToString());
            return;
        }

        if (b.SupportsSetFilter) Field(FilterKind.Set,10-left,188,b.Set??L.ArmorSets,b.Set,139);
        Field(FilterKind.Type,0,177,b.Type == null ? L.AllTypes : BrowseLabels.Type(b.Type),b.Type);
        Field(FilterKind.Rarity,185,139,b.Rarity == null ? L.Rarity : BrowseLabels.Grade(b.Rarity),b.Rarity);
        Field(FilterKind.Sort,332,152,b.Sorts[b.Sort],b.Sort.ToString());
        Field(FilterKind.Scope,492,161,b.Scopes[b.Location],b.Location.ToString());
        if (Button(left+661,200,115,36,b.Grid ? L.List : L.Grid))
        {
            b.Grid = !b.Grid;
            Save(_prefs with { Grid = b.Grid });
        }
    }

    private void DrawPopup(Popup p, float wheel)
    {
        const int width = 300, step = 45;
        int y=p.Kind==FilterKind.Set ? 179 : 240;
        var options = p.Choices;
        int count = Math.Min(VisibleChoices,options.Length), end = options.Length-count;
        int x = p.X, h = count*step+12+(end>0 ? 40 : 0);
        int first = Math.Clamp(p.First-Math.Sign(wheel),0,end);
        int cursor = p.Cursor;
        bool keys = Application.isFocused;
        int direction = !keys ? 0 : _command is PadKey.Down or PadKey.Next or PadKey.ScrollDown ? 1 :
            _command is PadKey.Up or PadKey.Previous or PadKey.ScrollUp ? -1 :
            _command==PadKey.Left ? -count : _command==PadKey.Right ? count : Pressed(Shortcut.Previous) ? -1 : Pressed(Shortcut.Next) ? 1 : 0;
        if (direction != 0)
        {
            cursor = Math.Clamp(cursor+direction,0,options.Length-1);
            first = Math.Clamp(first, Math.Max(0,cursor-count+1), Math.Min(end,cursor));
        }
        cursor = Math.Clamp(cursor,first,first+count-1);
        bool hit = _ui.Clicked;
        if ((hit && !new Rect(x,y,width,h).Contains(_ui.Mouse)) || (keys && Input.GetMouseButtonDown(1)))
        { DismissPopup(); return; }

        void Accept(Choice option)
        {
            if (p.Kind == FilterKind.Gem)
            {
                int found=Array.FindIndex(_compatible,x=>x.Gem.Id==option.Sample?.Id);
                if (found>=0) { _stone=found; _draft=null; }
                DismissPopup();
                return;
            }
            var b = List;
            b.Pick(p.Kind,option.Key);
            if (p.Kind == FilterKind.Sort) Save(_prefs with { Sort = b.Sort });
            ResetGrant();
            if (_tab==Tab.Editor) { _section=0; _editorTree=false; }
            DismissPopup();
        }
        if (keys && (_command==PadKey.Accept || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
        { Accept(options[cursor]); return; }

        Fill(x+4,y+6,width,h,new Color(0,0,0,.39f));
        Box(x,y,width,h,Panel,Rgb(0x85734e));
        for (int i = 0; i < count; i++)
        {
            int index=first+i, top=y+6+i*step;
            var option = options[index];
            bool hover = !_navigating && new Rect(x+5,top,width-10,step-1).Contains(_ui.Mouse);
            if (hover && (_ui.Moved || wheel != 0) && direction == 0) cursor=index;
            bool focus = cursor==index;
            if (focus) Fill(x+5,top,width-10,step-1,Active);
            if (focus) Fill(x+5,top,3,step-1,Accent);
            var color = p.Kind==FilterKind.Rarity && option.Key!=null ? Rarity(option.Key) : focus ? Accent : Ink;
            if (option.Sample != null) Icon(option.Sample,x+13,top+4,36);
            int pad = option.Sample != null ? 56 : 16;
            if (option.GroupLabel is { } group)
            {
                if (i>0 && options[index-1].GroupLabel!=group)
                    Fill(x+6,top-1,width-12,1,Border);
                Label(x+pad,top+1,width-pad-15,option.Title,color,15,23);
                Label(x+pad,top+23,width-pad-15,group,Safe,12,19);
            }
            else if (option.Sample != null && p.Kind != FilterKind.Gem)
            {
                Label(x+pad,top+1,width-pad-61,option.Title,color,15,23);
                Label(x+pad,top+23,width-pad-61,BrowseLabels.Plain(option.Sample.Name,30),Muted,12,19);
            }
            else Label(x+pad,top+1,width-pad-(p.Kind == FilterKind.Gem ? 15 : 63),option.Title,color,15,step-2);
            if (option.Count>=0) Label(x+width-60,top+1,48,option.Count.ToString(),Muted,14,step-2,true);
            if (hit && hover) { Accept(option); return; }
        }
        if (p.Kind==FilterKind.Gem && options[cursor] is { Sample: { } gem, Bonus: { } bonus })
        {
            int panel=x-372;
            Box(panel,y,359,260,Panel,Accent);
            Icon(gem,panel+13,y+15,59);
            Label(panel+87,y+14,258,gem.Name,Paper,17,61);
            Label(panel+17,y+88,324,L.SelectedEffect,Accent,13);
            Label(panel+17,y+122,324,BrowseLabels.Plain(bonus,190),Ink,15,126);
        }
        if (end > 0)
        {
            int bottom = y+6+count*step;
            Fill(x+6,bottom,width-12,1,Border);
            Label(x+48,bottom+5,width-96,$"{first+1} – {first+count}   /   {options.Length}",Muted,14,30,true);
            for (int side=0;side<2;side++)
            {
                int bx = side==0 ? x+6 : x+width-48;
                bool hot = !_navigating && new Rect(bx,bottom+3,42,35).Contains(_ui.Mouse);
                Label(bx,bottom+3,42,side==0 ? "‹" : "›",hot ? Paper : Accent,24,35,true);
                if (hit && hot) first=Math.Clamp(first+(side==0 ? -count : count),0,end);
            }
        }
        _popup = p with { First=first, Cursor=cursor };
    }

    private readonly List<(Choice Option,string? Parent)> _treeEntries = new();

    private void DrawTree(Browser b,bool editor=false)
    {
        const int step=34;
        int width=editor ? 304 : 188, top=editor ? 291 : b.SupportsSetFilter ? 227 : 185;
        int n=(746-top)/step;
        if (Button(10,top-46,width,38,$"{L.AllItems}    {b.All.Length}",b.Category==null))
        { b.SelectCategory(null); ResetGrant(); if (editor) _editorTree=false; }

        var entries = _treeEntries;
        entries.Clear();
        foreach (var g in b.Tree)
        {
            entries.Add((g.Header,null));
            if (b.Expanded == g.Header.Key)
                foreach (var child in g.Children) entries.Add((child,g.Header.Key));
        }
        int end=Math.Max(0,entries.Count-n);
        int offset = b.CategoryOffset;
        if (Over(new Rect(5,top-3,width+10,step*n))) offset-=Math.Sign(_wheel);
        offset=Math.Clamp(offset,0,end);
        b.CategoryOffset = offset;
        for (int i=offset;i<Math.Min(offset+n,entries.Count);i++)
        {
            var (opt,parent)=entries[i];
            int y=top+step*(i-offset);
            bool child=parent!=null;
            bool active=child ? b.Type==opt.Key && b.Category==parent : b.Category==opt.Key;
            bool hot=Hot(new Rect(10,y,width,step-1),opt.Title,Role.Category);
            bool open=!child && b.Expanded==opt.Key;
            if (active || hot) Fill(10,y,width,step-1,active ? Active : Hover);
            if (active) Fill(10,y,2,step-1,Accent);
            if (child) Fill(22,y,1,step,Border);
            else Label(11,y,19,open ? "▾" : "›",Accent,20,step,true);
            int icon = child ? 33 : 29;
            if (opt.Sample!=null) Icon(opt.Sample,icon,y+3,28);
            Label(icon+31,y,width-icon-55,opt.Title,active ? Accent : child && !hot ? Muted : Ink,child ? 13 : 14,step-1);
            Label(width-27,y,36,opt.Count.ToString(),active ? Accent : hot ? Ink : Muted,12,step-1,true);
            if (!Activate(hot)) continue;
            if (child)
            {
                b.SelectCategory(parent,active ? null : opt.Key);
                if (editor) _editorTree=false;
            }
            else
            {
                b.SelectCategory(opt.Key,null,true);
                if (editor && open) _editorTree=false;
                if (!open) b.CategoryOffset=Array.FindIndex(b.Tree, g=>g.Header.Key==opt.Key);
            }
            ResetGrant();
        }
        if (end == 0) return;
        if (Button(11,746,34,36,"‹",false,offset>0)) b.CategoryOffset=Math.Max(0,offset-n);
        if (Button(width-24,746,34,36,"›",false,offset<end)) b.CategoryOffset=Math.Min(end,offset+n);
        Label(46,746,width-71,$"{offset+1} – {offset+n} / {entries.Count}",Muted,13,36,true);
    }
}
