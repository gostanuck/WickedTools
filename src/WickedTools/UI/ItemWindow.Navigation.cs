using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private enum Role { Action, Item, Category, Slider, Effect, Rune, Info, Tab, Mark }
    private readonly record struct Target(Rect Area,Role Role,string Name)
    {
        public float X=>Area.x+Area.width/2;
        public float Y=>Area.y+Area.height/2;
    }
    private readonly List<Target> _targets=new(80);
    private readonly Dictionary<int,Target> _memory=new();
    private Target? _current;
    private int _scope=-1;
    private bool _showDetails=true;
    private bool _navigating, _activated, _controllerSettings;
    private int DisplayScale=>Math.Max(_ui.MinimumScale,_prefs.Scale);
    private bool _inDialog;
    private PadType _device;
    private PadKey _command;
    private readonly Controller _controller=new();
    internal bool UsePad=>_prefs.Controller;
    internal bool PadHeld=>_controller.Held;
    private int Scope=>(int)_tab*10+(_popup!=null?1:_story!=null?2:_review!=null?3:_heroConfirm?4:
        _picker!=null?5:_tab==Tab.Editor && _editorTree?6:_tab==Tab.Settings && _controllerSettings?7:0);

    internal bool ReadPad(PadFrame frame,bool visible)
    {
        if(!UsePad || !Application.isFocused)frame=default;
        _command=_controller.Read(frame,Environment.TickCount64,_prefs.Deadzone,_prefs.RepeatMs);
        if(frame.Type==PadType.None && _device!=PadType.None)
        {
            _device=PadType.None;
            _dirty=true;
        }
        if(_command==PadKey.None)return false;
        if(!visible && _command!=PadKey.Open){_command=PadKey.None;return false;}
        _navigating=true;
        _device=frame.Type;
        _dirty=true;
        if(!visible)return _command==PadKey.Open;
        if(_command==PadKey.Open)_command=PadKey.None;
        if(_command!=PadKey.Back)return false;
        _command=PadKey.None;
        return Back();
    }

    private bool Back()
    {
        if(_listening!=null){StopCapture();return false;}
        if(_focus!=Focus.None)
        {
            _focus=Focus.None;
            _dirty=true;
            PadInput.HideKeyboard();
            return false;
        }
        if(DismissPopup())return false;
        if(_tab==Tab.Settings && _controllerSettings){_controllerSettings=false;_dirty=true;return false;}
        if(_data.InspectDiscard){CancelDiscard();_dirty=true;return false;}
        return true;
    }

    private PadKey KeyboardNavigation()
    {
        if(_listening!=null || !Application.isFocused || _focus!=Focus.None)return PadKey.None;
        bool Free(KeyCode k)
        {
            if(!Input.GetKeyDown(k))return false;
            var action=_keys.Conflict((Shortcut)(-1),CurrentChord(k.ToString()));
            return action==null || _navigating && action is Shortcut.Next or Shortcut.Previous;
        }
        if(Free(KeyCode.Tab))return Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift)?PadKey.Previous:PadKey.Next;
        if(!_navigating)return PadKey.None;
        if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter))return PadKey.Accept;
        if(Free(KeyCode.RightArrow))return PadKey.Right;
        if(Free(KeyCode.LeftArrow))return PadKey.Left;
        if(Free(KeyCode.DownArrow))return PadKey.Down;
        if(Free(KeyCode.UpArrow))return PadKey.Up;
        return PadKey.None;
    }

    private void Navigate()
    {
        _activated=false;
        // Steam Input can move the pointer in the same frame as a stick command.
        if((_ui.PointerMoved && !PadHeld) || _ui.Clicked || Input.mouseScrollDelta.y!=0 || Input.GetMouseButtonDown(1))
        {
            _navigating=false; _device=PadType.None; _command=PadKey.None;
        }
        if(_command==PadKey.None)
        {
            _command=KeyboardNavigation();
            if(_command!=PadKey.None || Input.inputString.Length>0 || Input.anyKeyDown && !PadHeld)
            {
                if(_device!=PadType.None)_dirty=true;
                _device=PadType.None;
            }
        }
        if(_command==PadKey.None)return;
        _dirty=true;
        _navigating=true;
        if(_listening is {} action)
        {
            NavigateBinding(action);
            _command=PadKey.None;
            return;
        }
        if(_focus!=Focus.None)
        {
            FinishHeroInput(); FinishGearInput(); _focus=Focus.None;
            PadInput.HideKeyboard();
            if(_command==PadKey.Accept){_command=PadKey.None;return;}
        }
        if(_popup!=null)return; // the popup owns its own cursor and scroll offset
        if(_command is PadKey.NextTab or PadKey.PreviousTab)
        {
            if(_story==null && _review==null && !_heroConfirm && _picker==null)
            {
                const int count=(int)Tab.Settings+1;
                int step=_command==PadKey.NextTab ? 1 : count-1;
                var next=_tab;
                do { next=(Tab)(((int)next+step)%count); } while (!TabVisible(next));
                Switch(next);
            }
            return;
        }
        if(_scope!=Scope || _targets.Count==0){_command=PadKey.None;return;}
        if(_command is PadKey.Next or PadKey.Previous)
        {
            _showDetails=true;
            int index=_current is {} t?_targets.IndexOf(t):-1;
            _current=_targets[(index+(_command==PadKey.Next?1:_targets.Count-1))%_targets.Count];
            return;
        }
        if(_current is not {} from)return;
        if(_command==PadKey.Accept && from.Role==Role.Info)
        {
            _showDetails=!_showDetails;
            ForgetHover();
            return;
        }
        if(_command!=PadKey.Accept)_showDetails=true;
        if(_command is PadKey.ScrollUp or PadKey.ScrollDown)
        {
            int sign=_command==PadKey.ScrollUp?-1:1;
            if(_review!=null)_reviewPage=Math.Clamp(_reviewPage+sign,0,Math.Max(0,(_review.Length-1)/7));
            else if(_story==null && !_heroConfirm)
            {
                if(_picker!=null)_picker.Cursor=Math.Max(0,_picker.Cursor+sign*(_picker.Kind==ItemChange.Trait?3:5));
                else if(from.Role==Role.Category) List.CategoryOffset+=sign;
                else if(_tab==Tab.Hero && _heroPage==3)_runePage+=sign;
                else if(_tab==Tab.Projects) ScrollProjects(from.X,sign);
                else if(_tab==Tab.Editor && _section==4 && from.Area.x>=354)_weaponRunePage+=sign;
                else if(_tab==Tab.Hero && _heroPage==0)_scalingPage+=sign;
                else if((_tab is Tab.Inventory or Tab.Editor or Tab.Spawn) && !LockedList && List.Rows.Length>0)
                {
                    int page=Math.Clamp(List.Page+sign,0,List.PageCount-1);
                    if(page!=List.Page)Choose(List.PageStart(page));
                }
            }
            return;
        }
        if(from.Role==Role.Slider && _command is PadKey.Left or PadKey.Right)return;
        bool horizontal=_command is PadKey.Left or PadKey.Right;
        if(!horizontal && _command is not (PadKey.Up or PadKey.Down))return;
        int direction=_command is PadKey.Up or PadKey.Left?-1:1;
        Target? best=null;
        float score=float.MaxValue;
        foreach(var to in _targets)
        {
            float along=direction*(horizontal?to.X-from.X:to.Y-from.Y);
            if(along<1)continue;
            float cross=Math.Abs(horizontal?to.Y-from.Y:to.X-from.X);
            float edge=along-(horizontal?from.Area.width+to.Area.width:from.Area.height+to.Area.height)/2;
            float gap=Math.Max(0,cross-(horizontal?from.Area.height+to.Area.height:from.Area.width+to.Area.width)/2);
            // Nested inventory markers are reached by X/Y or sequential navigation.
            if(to.Role==Role.Mark && from.Role!=Role.Mark)continue;
            if(edge < -8 && cross>along)continue;
            float cost=Math.Max(0,edge)+cross*.65f+gap*4;
            if(cost<score){best=to;score=cost;}
        }
        if(best!=null)_current=best;
    }

    private bool Allowed(Rect area)
    {
        if(_popup!=null)return false;
        if(_story!=null || _review!=null)return _inDialog;
        if(_heroConfirm)return area.x>=1048 && area.y>=681;
        if(_picker!=null && _navigating)return area.x>=354 && area.x<1024 && area.y>=319;
        return !(LockedList && area.x<330 && area.y>=BodyTop && area.y<804);
    }
    private bool Hot(Rect area,string name,Role role=Role.Action,bool enabled=true)
    {
        if(!enabled || !Allowed(area))return false;
        var target=new Target(area,role,name);
        _targets.Add(target);
        bool mouse=!_navigating && area.Contains(_ui.Mouse);
        if(mouse && _ui.Clicked)_current=target;
        return mouse || _navigating && _current==target && (role!=Role.Info || _showDetails);
    }
    private bool Activate(bool hot)
    {
        if(!hot || _activated || !Application.isFocused || !(_ui.Clicked || _command==PadKey.Accept))return false;
        _activated=true; _dirty=true;
        return true;
    }

    // Resolve navigation before painting dependent controls. Hot still registers
    // the final enabled targets in visual order, including the new page bounds.
    private bool PressedBeforePaint(Rect area, string name, Role role=Role.Action)
    {
        if (_activated || !(_ui.Clicked || _command==PadKey.Accept) || !Allowed(area)) return false;
        return Activate(_navigating ? _current==new Target(area,role,name) : area.Contains(_ui.Mouse));
    }

    private readonly record struct Pager(Rect Back, Rect Next)
    {
        internal Pager(int left, int right, int y, int width, int height)
            : this(new Rect(left,y,width,height),new Rect(right,y,width,height)) { }
    }

    private int ReadPage(Pager pager,int page,int pages)
    {
        if (page>0 && PressedBeforePaint(pager.Back,L.Back)) return page-1;
        if (page+1<pages && PressedBeforePaint(pager.Next,L.Next)) return page+1;
        return page;
    }

    private void PaintPageButton(Rect area,string label,bool selected=false,bool enabled=true)
    {
        string name = label switch { "‹"=>L.Back, "›"=>L.Next, _=>label };
        bool hover=Hot(area,name,enabled:enabled);
        PaintButton(area.x,area.y,area.width,area.height,label,hover,selected,enabled);
    }

    private void PaintPager(Pager pager,int page,int pages,bool enabled=true)
    {
        PaintPageButton(pager.Back,"‹",enabled:enabled && page>0);
        PaintPageButton(pager.Next,"›",enabled:enabled && page+1<pages);
    }

    private void BeginTargets()
    {
        if(_scope!=Scope)
        {
            _showDetails=true;
            if(_current is {} prior)_memory[_scope]=prior;
            _scope=Scope;
            _current=_memory.TryGetValue(_scope,out var saved)?saved:null;
            if(_story!=null || _review!=null || _heroConfirm)_current=null;
        }
        _targets.Clear();
    }

    private void EndTargets()
    {
        if(_scope!=Scope){ _dirty=true;return; }
        if(_targets.Count==0){_current=null;return;}
        if(_current is not {} old || !_targets.Contains(old))
        {
            int index=_current is {} stale?_targets.FindIndex(t=>t.Area==stale.Area && t.Role==stale.Role):-1;
            if(index<0 && _heroConfirm)index=_targets.FindIndex(t=>t.Name==L.Cancel);
            if(index<0 && _current is {} previous && previous.Role is Role.Item or Role.Rune or Role.Effect)
                index=_targets.FindIndex(t=>t.Role==previous.Role && t.Name==previous.Name);
            if(index<0)index=_targets.FindIndex(t=>t.Role==Role.Item);
            if(index<0)index=_targets.FindIndex(t=>t.Area.y>=BodyTop);
            _current=_targets[Math.Max(0,index)];
        }
        if(!_navigating)return;
        var r=_current.Value.Area;
        // A dark keyline keeps focus visible even over the primary gold surface.
        float thickness=_activated?4:3;
        float inner=thickness+2;
        Fill(r.x,r.y+thickness,r.width,2,Panel);
        Fill(r.x,r.y+r.height-inner,r.width,2,Panel);
        Fill(r.x+thickness,r.y,2,r.height,Panel);
        Fill(r.x+r.width-inner,r.y,2,r.height,Panel);
        Fill(r.x,r.y,r.width,thickness,Paper);
        Fill(r.x,r.y+r.height-thickness,r.width,thickness,Paper);
        Fill(r.x,r.y,thickness,r.height,Paper);
        Fill(r.x+r.width-thickness,r.y,thickness,r.height,Paper);
        if(_activated && _focus!=Focus.None && _device!=PadType.None)
            PadInput.ShowKeyboard(_focus is not (Focus.Search or Focus.Enchant),r,DisplayScale);
    }

    private const int RightEdge = 1360 - 24;

    private void DrawNotice(string text, NoticeKind kind, float opacity)
    {
        Color Fade(Color color) => new(color.r, color.g, color.b, color.a * opacity);
        var (background, stripe, foreground) = kind switch
        {
            NoticeKind.Failure => (Rgb(0x342321), Danger, Rgb(0xffc1b6)),
            NoticeKind.Success => (Rgb(0x1d3025), Rgb(0x71b486), Rgb(0xb4e6bb)),
            _ => (Surface, Accent, Paper)
        };
        Fill(1,805,1358,44,Fade(background));
        Fill(1,805,4,44,Fade(stripe));
        if (kind is NoticeKind.Failure or NoticeKind.Warning)
            _ui.WarningIcon(new Rect(22,814,26,26),Fade(kind == NoticeKind.Failure ? Rgb(0xff998b) : Accent));
        else if (kind == NoticeKind.Success)
            Label(22,814,26,"✓",Fade(foreground),21,26,true);
        int left = kind == NoticeKind.Info ? 24 : 58;
        Label(left,807,980-left,text,Fade(foreground),16,40);
    }

    private void Footer(bool safeMode)
    {
        var notice = ActiveNotice;
        bool hasMessage = notice != null || StackQueue.Busy;
        if (notice is { } active)
        {
            _drawnOpacity = active.Opacity(Environment.TickCount64, _prefs.ReducedMotion);
            DrawNotice(active.Text, active.Kind, _drawnOpacity);
        }
        else if (StackQueue.Busy) DrawNotice(L.Awaiting, NoticeKind.Info, 1);
        else
        {
            int pending = _edits.Count + (_receiver != null ? 1 : 0) + (_repair != null ? 1 : 0)
                + (_draft != null ? 1 : 0) + (_baseline != null ? 1 : 0) + (_rules != _prefs.Applied ? 1 : 0)
                + (_editedKeys!=_keys ? 1 : 0);
            if (safeMode || _data.Target == null)
                WarningLabel(24,811,210,safeMode ? L.SafeMode : L.ReadOnly,Muted,14,32);
            else if (pending > 0)
                Label(24,807,210,$"{L.Unsaved}   ·   {pending}",Accent,14,40);
            else
                Label(24,811,210,L.ReleaseName,Muted,14,32);
        }

        if(_device!=PadType.None && !_prefs.Hints)return;
        if((_story!=null || _review!=null) && _device==PadType.None && !_navigating)return;
        if(_device==PadType.None)
        {
            if(!hasMessage && _navigating)Label(245,811,740,$"Tab / Shift + Tab   {L.Navigation}      Enter   {L.Select}",Muted,14,32,true);
            string close = _listening!=null ? $"Esc   {L.CancelBinding}" : $"{Key} / Esc   {L.CloseMenu}";
            _ui.Label(new Rect(RightEdge-338,811,338,32),close,Ink,14,right:true);
            return;
        }
        bool ps=_device==PadType.PlayStation, generic=_device==PadType.Generic;
        string accept=ps?"×":generic?"◇↓":"A",back=ps?"○":generic?"◇→":"B";
        bool dialog=_story!=null || _review!=null || _heroConfirm || _popup!=null || _picker!=null;
        string action=_focus!=Focus.None?L.FinishInput:
            _popup!=null?L.Select:_current?.Role==Role.Info?L.PadDetails:
            _current is {Role:Role.Mark} marker?marker.Name:
            _current is {Role:Role.Action} button && (button.Name==L.Settings || button.Name==L.CloseMenu || button.Name==L.Unbind ||
                button.Name==L.Back || button.Name==L.Next || button.Name==L.Remove)?button.Name:L.Select;
        string hint=_listening!=null?$"← / →   {L.PressKey}     ↑ / ↓   Ctrl / Alt / Shift      {accept}   {L.Select}":_current?.Role==Role.Slider?
            $"← / →   ±1      {(ps?"L2 / R2":"LT / RT")}   ±10":$"{accept}   {action}";
        if(!dialog && _focus==Focus.None && _listening==null)
            hint+=$"       {(ps?"L1 / R1":"LB / RB")}   {L.PadTabs}       {(ps?"□ / △":generic?"◇← / ◇↑":"X / Y")}   {L.PadFocus}";
        if(!hasMessage) Label(245,811,840,hint,Paper,15,32,true);
        string caption=dialog || _focus!=Focus.None || _listening!=null || _controllerSettings || _data.InspectDiscard ? L.Back : L.CloseMenu;
        _ui.Label(new Rect(RightEdge-230,811,230,32),$"{back}   {caption}",Paper,15,right:true);
    }
}
