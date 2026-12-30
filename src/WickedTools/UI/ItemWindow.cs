using MelonLoader;
using UnityEngine;
using WickedTools.Core;
using WickedTools.Inventory;
using WickedTools.GameIntegration;

namespace WickedTools.UI;

internal sealed partial class ItemWindow : IDisposable
{
    private enum Tab { Spawn, Editor, Hero, Rules, Inventory, Projects, Settings }
    private enum Focus { None, Search, Quantity, HeroXp, HeroLevel, HeroStat, Enchant, GearStat }
    private static string TabTitle(Tab tab) => tab switch
    {
        Tab.Spawn => L.SpawnItem, Tab.Editor => L.ItemEditor, Tab.Hero => L.CharacterEditor,
        Tab.Rules => L.GameRules, Tab.Inventory => L.Inventory, Tab.Projects => L.Construction, Tab.Settings => L.Settings,
        _ => throw new ArgumentOutOfRangeException(nameof(tab))
    };
    private static Color Rgb(int rgb) => new((rgb >> 16)/255f, ((rgb >> 8)&255)/255f, (rgb&255)/255f);
    private static readonly Color Ink = Rgb(0xe6e1d0), Muted = Rgb(0x969b91), Accent = Rgb(0xc4a66d),
        Panel = Rgb(0x191d1c), Surface = Rgb(0x202522), Border = Rgb(0x393d36), Active = Rgb(0x372e20),
        Danger = Rgb(0xb55249), Safe = Rgb(0xa6c49a), Hover = Rgb(0x303830), Paper = Rgb(0xe4d2ab);
    private readonly SessionData _data = new();
    private readonly Browser _spawn = new(BrowserKind.Catalog);
    private readonly Browser _inventory = new(BrowserKind.Inventory);
    private readonly Browser _editor = new(BrowserKind.Editor);
    private Browser List => _tab == Tab.Spawn ? _spawn : _tab == Tab.Editor ? _editor : _inventory;
    private Preferences _prefs = Configuration.Read();
    internal bool BlurBackground => _prefs.BlurBackground;
    private Rules _rules;
    private Tab _tab;
    private Focus _focus;
    private bool _replace, _dirty = true;
    private float _wheel;
    private enum NoticeKind { Info, Success, Failure, Warning }
    private readonly record struct Notice(string Text, NoticeKind Kind, long Started)
    {
        private const int FadeInMs = 160, FadeOutMs = 240;
        internal long Until => Started + (Kind switch
        {
            NoticeKind.Success => 3000,
            NoticeKind.Failure => 5000,
            _ => 6500
        });

        internal float Opacity(long now, bool reduced)
        {
            if (now >= Until) return 0;
            if (reduced) return 1;
            float t = Math.Clamp(Math.Min((now - Started) / (float)FadeInMs,
                (Until - now) / (float)FadeOutMs), 0f, 1f);
            return t * t * (3 - 2 * t);
        }
    }
    private Notice? _notice, _error;
    private Notice? ActiveNotice => _error ?? _bindingError ?? (StackQueue.Busy ? null : _notice);
    private float _drawnOpacity;
    private const int ShakeDurationMs = 250;
    private long _shakeUntil;
    private long _nextPaint;
    private Rect? _repeat;
    private long _pressedAt, _nextRepeat;
    private Overlay _ui = null!;
    private bool Writable => _data.Target != null && StackQueue.Installed && !StackEditor.Disabled &&
        !StackQueue.Busy && _data.Inventory.Skipped == 0 && _error == null;

    internal ItemWindow()
    {
        _keys=_editedKeys=_prefs.ActiveKeys;
        _rules = _prefs.Applied;
        _spawn.Grid = _inventory.Grid = _prefs.Grid;
        _spawn.Sort = _inventory.Sort = _prefs.Sort;
        _inventory.Pending = _editor.Pending = _edits.ContainsKey;
    }

    private void Save(Preferences value)
    {
        _prefs = value;
        if (!Configuration.Save(_prefs)) Fail(L.SaveFailed);
    }

    private Notice StartNotice(string text, NoticeKind kind)
    {
        long now = Environment.TickCount64;
        _shakeUntil = kind == NoticeKind.Failure && !_prefs.ReducedMotion ? now + ShakeDurationMs : 0;
        _dirty = true;
        return new Notice(text, kind, now);
    }

    private void Notify(string text, NoticeKind kind = NoticeKind.Info) => _notice = StartNotice(text, kind);
    private void Fail(string reason) => Notify(reason, NoticeKind.Failure);

    private void UpdateNotice(long now)
    {
        if (_notice is { } notice && now >= notice.Until) { _notice = null; _dirty = true; }
        if (_bindingError is { } binding && now >= binding.Until) { _bindingError = null; _dirty = true; }
        // A stationary cursor should repaint the panel only while opacity changes.
        if (ActiveNotice is { } active && active.Opacity(now, _prefs.ReducedMotion) != _drawnOpacity)
            _dirty = true;
    }

    private float ShakeOffset(long now)
    {
        if (_prefs.ReducedMotion || now >= _shakeUntil) return 0;
        float remaining = (_shakeUntil - now) / (float)ShakeDurationMs;
        return 8 * remaining * MathF.Sin((1 - remaining) * 6 * MathF.PI);
    }

    internal void VisibilityChanged(bool visible)
    {
        if (visible) _nextLanguageCheck = 0;
        else { PadInput.HideKeyboard(); _command=PadKey.None; _device=PadType.None; _navigating=false; }
        StopCapture();
        _repeat=null;
        _heroConfirm=false;
        CancelDiscard();
        DismissPopup();
        CloseEffects();
        _controllerSettings=false;
        ForgetHover();
        _descriptions.Clear();
        _ui?.SetVisible(visible);
        _focus = Focus.None;
        _notice = _error = null;
        _shakeUntil = 0;
        _dirty = true;
        _data.Refresh();
        if (!visible) { _data.Icons.Clear(); _data.PauseCatalog(); }
        ResetPageTiming();
    }

    private bool _projectsComplete;
    private bool TabVisible(Tab tab)=>tab!=Tab.Projects || !_projectsComplete;

    private void Switch(Tab tab)
    {
        if (!TabVisible(tab)) return;
        StopCapture();
        _repeat=null;
        _heroConfirm=false;
        CancelDiscard();
        DismissPopup();
        CloseEffects();
        _controllerSettings=false;
        ForgetHover();
        if (tab == Tab.Spawn && _tab != tab && _spawn.Query.Length == 0)
            _spawn.Select(0);
        _tab = tab;
        _focus = Focus.None;
        _dirty = true;
        MelonLogger.Msg($"module=ui tab={tab}");
    }

    private long _nextLanguageCheck;

    private void SyncLanguage()
    {
        long now = Environment.TickCount64;
        if (now < _nextLanguageCheck) return;
        _nextLanguageCheck = now + 250;
        if (!GameLanguage.TrySync()) return;

        _data.LanguageChanged();
        _spawn.LanguageChanged();
        _inventory.LanguageChanged();
        _editor.LanguageChanged();
        _spawn.Load(Array.Empty<ItemRow>());
        _popup = null;
        _story = null;
        _review = null;
        _heroConfirm = false;
        CloseEffects();
        ForgetHover();
        _descriptions.Clear();
        _detailHover = null;
        _gemItem = null;
        _compatible = Array.Empty<GemOption>();
        _gemRetryAt = 0;
        _notice = _bindingError = null;
        _error = null;
        _summary = _draft?.Kind switch
        {
            ItemChange.Clear => $"{L.ClearSocket} №{_draft.Value+1}   ·   {L.GemLost}",
            ItemChange.Socket => L.LoadingCatalog,
            ItemChange.Properties => $"{L.Changes}   {PropertyRules.List(_draft).Length}    ·    {L.CheckValues}",
            _ => L.CheckChanges
        };
        _dirty = true;
    }

    internal void Update()
    {
        SyncLanguage();
        if (_error is { } paused)
        {
            if (Environment.TickCount64 < paused.Until) return;
            _error=null;
            _data.Refresh();
            _dirty=true;
        }
        try
        {
            var response = StackQueue.Poll(out int confirmed, out bool success);
            if (response != null)
            {
                Notify(response, success ? NoticeKind.Success : NoticeKind.Failure);
                _data.Refresh();
            }
            _data.Tick();
            if (_data.ChangedOwner || _data.ChangedCatalog || _data.ChangedInventory)
            {
                _projectsComplete=_data.Target!=null && _data.CatalogReady &&
                    BuildingProjects.AllComplete(_data.Projects,_data.ProjectStatus,_data.ProjectsIncomplete);
                if (!TabVisible(_tab)) Switch(Tab.Inventory);
            }
            if (_data.ChangedOwner)
            {
                Items.ItemEditor.Clear();
                CancelDiscard();
                DismissPopup();
                ForgetHover();
                _descriptions.Clear();
                ClearEdits();
                ResetRunes();
                _undo = _submitted = null;
                ResetGrant();
                _editor.Reset();
                _inventory.Reset();
            }
            // Resolve the hero's equipment before picking the first row of a newly loaded catalog.
            if (_data.ChangedInventory) _spawn.UpdateOwned(_data.Inventory.Items,_data.Inventory.Balance);
            if (_data.ChangedCatalog || _data.ChangedInventory) _spawn.UpdateRecipes(_data.Recipes);
            if (_data.ChangedCatalog)
            {
                ResetProjects();
                _gemItem=null;
                if (_popup?.Kind==FilterKind.Gem) _popup=null;
                _spawn.Sets=_inventory.Sets=_editor.Sets=ArmorSets.Index(_data.Catalog);
                _spawn.Load(Wallet.Catalog(_data.Catalog));
                _data.CatalogIndexed();
                if (_data.Catalog.Length>0)
                    MelonLogger.Msg($"module=catalog armorGroups={_spawn.Sets.Values.Distinct().Count()} pieces={_spawn.Sets.Count}");
            }
            if (_data.ChangedInventory)
            {
                _runeWeapon=null;
                CheckDiscard();
                _inventory.Load(_data.Inventory.Items);
                _editor.Load(_data.Inventory.Items, _inventory.Tree);
                if (response != null) Reconcile(confirmed,success);
            }
            #if WICKED_LAB
            RunLabChecks();
            #endif
            #if WICKED_HERO_LAB
            CheckHeroLab();
            #endif
            #if WICKED_EDITOR_LAB
            if (_probeStep <= 0) RunEquipmentChecks();
            if (_testPhase == 0) RunEditorChecks();
            #endif
            long now = Environment.TickCount64;
            if (_data.ChangedCatalog || _data.ChangedInventory ||
                (_tab is Tab.Spawn or Tab.Projects && _data.Catalog.Length == 0 && now >= _nextPaint))
            {
                _nextPaint = now + 200;
                _dirty = true;
            }
        }
        catch (Exception error)
        {
            CancelDiscard();
            _error = StartNotice(L.ReadPaused, NoticeKind.Failure);
            MelonLogger.Error($"module=read error={error}");
        }
    }

    // The desktop preview has no Unity render loop.
    partial void ResetPageTiming();
    partial void ReportPage(bool deferred,long drawStart);

    internal bool Draw(string? incompatible)
    {
        long drawStart=System.Diagnostics.Stopwatch.GetTimestamp();
        _ui ??= new Overlay();
        long now = Environment.TickCount64;
        UpdateNotice(now);
        _ui.Begin(1360, 850, DisplayScale, _prefs.ReducedMotion, ShakeOffset(now));
        Navigate();
        var review = _review;
        var popup = _popup;
        float wheel = Application.isFocused ? Input.mouseScrollDelta.y : 0;
        var story = _story;
        _wheel = story == null && review == null && popup == null ? wheel : 0;
        _gearInputRejected=false;
        if (story == null && review == null && popup == null && Application.isFocused && incompatible == null && _tab is Tab.Spawn or Tab.Editor or Tab.Inventory)
            ProcessKeys();
        if (_tab==Tab.Hero && Application.isFocused && incompatible==null) HeroKeys();
        if (_focus==Focus.None) PadInput.HideKeyboard();
        bool popupInput = popup != null && Application.isFocused && (Input.anyKeyDown || wheel != 0 ||
            Pressed(Shortcut.Previous) || Pressed(Shortcut.Next));
        if (_hover!=null && Application.isFocused && (Pressed(Shortcut.PreviousTip) || Pressed(Shortcut.NextTip))) _dirty=true;
        if (_repeat is { } held && (_ui.Clicked || !Application.isFocused || !Input.GetMouseButton(0) || !Over(held)))
            _repeat=null;
        bool retryEffects=_picker is { Retry.Count:>0 } p && Environment.TickCount64>=p.RetryAt;
        if (!_dirty && !retryEffects && !RetryGems && (_repeat==null || Environment.TickCount64<_nextRepeat) && !_ui.Moved && !_ui.Clicked && !popupInput && !HoverReady && wheel == 0) return false;
        _dirty = _ui.Clicked || wheel != 0 || _command==PadKey.Accept;
        if (_ui.Clicked) { PadInput.HideKeyboard(); FinishHeroInput(); FinishGearInput(); _focus = Focus.None; }
        _ui.Dim();
        Box(0, 0, 1360, 850, Panel, Rgb(0x76694a));
        bool close = DrawHeader();
        var paintedTab = _tab;
        var pickerAtStart = _picker;
        _bonus=null;
        _equipmentHint=false;
        _detailHover=null;
        _hoveredGemBonus=null;
        ItemRow? hovered = null;
        if (_tab==Tab.Settings) DrawSettings();
        else if (incompatible != null) WarningLabel(30,180,1220,incompatible,Accent,18,56);
        else if (_tab == Tab.Hero) { DrawHero(); hovered=_detailHover; }
        else if (_tab == Tab.Rules) DrawRules();
        else if (_tab == Tab.Projects) { DrawProjects(); hovered=_detailHover; }
        else hovered = DrawItems();
        Fill(1, 804, 1358, 1, Border);
        _inDialog=true;
        if (story != null && _story == story) DrawStory(story);
        else if (_equipmentHint && review==null && _popup==null && Application.isFocused && !_ui.Clicked)
        { ForgetHover(); EquipmentTooltip(); }
        else if (_bonus!=null && review==null && _popup==null && Application.isFocused && !_ui.Clicked)
        { ForgetHover(); BonusTooltip(_bonus); }
        else if (review == null) Tooltip(hovered);
        else if (_review == review) DrawReview(review);
        if (popup != null && _popup == popup) DrawPopup(popup,wheel);
        _inDialog=false;
        EndTargets();
        Footer(incompatible != null);
        _command=PadKey.None;
        _ui.End();
        if (!close) ReportPage(paintedTab!=_tab || review!=_review || pickerAtStart!=_picker ||
            (popup!=null && _popup==null),drawStart);
        return close;
    }

    private const int BodyTop = 120, BodyHeight = 804 - BodyTop;
    private const int TabsTop = 67;

    private bool DrawHeader()
    {
        Fill(1,1,1358,TabsTop-2,Surface);
        _ui.Brand(new Rect(24,17,44,33),Rgb(0xb89b66));
        Label(80,1,236,"WICKED TOOLS",Paper,22,65,serif:true);

        const int buttonSize = 44, buttonGap = 12, closeX = RightEdge-buttonSize;
        const int iconSize = 18, inset = (buttonSize-iconSize)/2, labelGap = 9;
        string caption = L.Settings;
        int labelWidth = L.EastAsian ? 36 : caption.Length*8+6;
        int settingsWidth = buttonSize+labelGap+labelWidth;
        var settingsArea = new Rect(closeX-buttonGap-settingsWidth,(TabsTop-1-buttonSize)/2,settingsWidth,buttonSize);
        var closeArea = new Rect(closeX,settingsArea.y,buttonSize,buttonSize);
        const int height = BodyTop-TabsTop-1;
        static Rect TabArea(Tab tab) => new(18+(int)tab*159+(tab>Tab.Hero ? 29 : 0),
            TabsTop,tab==Tab.Hero ? 188 : 159,height);
        if (PressedBeforePaint(settingsArea,caption)) Switch(Tab.Settings);
        else if (_ui.Clicked || _command==PadKey.Accept)
            for (Tab tab=Tab.Spawn;tab<Tab.Settings;tab++)
                if (TabVisible(tab) && PressedBeforePaint(TabArea(tab),TabTitle(tab),Role.Tab)) { Switch(tab); break; }
        BeginTargets();
        bool HeaderButton(Rect area, bool settings)
        {
            bool selected = settings && _tab==Tab.Settings;
            bool over = Hot(area,settings ? caption : L.CloseMenu);
            Box(area.x,area.y,area.width,area.height,selected ? Active : over ? Hover : Surface,
                selected || over ? Accent : Border);
            var icon = new Rect(area.x+inset,area.y+inset,iconSize,iconSize);
            var tint = selected || over ? Accent : Ink;
            if (settings)
            {
                _ui.SettingsIcon(icon,tint);
                Label(icon.x+iconSize+labelGap,area.y+10,labelWidth,caption,tint,15,24,true);
                if (Pending(Tab.Settings)) Fill(area.x+area.width-11,area.y+5,6,6,Accent);
            }
            else _ui.CloseIcon(icon,tint);
            return !settings && Activate(over);
        }
        HeaderButton(settingsArea,settings:true);
        bool close = HeaderButton(closeArea,settings:false);

        Fill(1,TabsTop-1,1358,1,Border);
        Fill(1,BodyTop-1,1358,1,Border);
        for (Tab tab = Tab.Spawn; tab < Tab.Settings; tab++)
        {
            if (!TabVisible(tab)) continue;
            var rect = TabArea(tab);
            float x=rect.x, width=rect.width;
            bool active = _tab == tab;
            bool hot = Hot(rect,TabTitle(tab),Role.Tab);
            if (hot || active) Fill(x,TabsTop,width,height,active ? Rgb(0x292a22) : Surface);
            if (active) Fill(x,BodyTop-3,width,2,Accent);
            Label(x,TabsTop,width,TabTitle(tab),active ? Paper : Muted,16,height,true);
            if (Pending(tab)) Fill(x+width-13,TabsTop+16,6,6,Accent);
        }
        return close;
    }

    private void Blocked() => Fail(L.ApplyOrCancel);

    private bool Repeat(int x,int y,int w,int h,string symbol,bool enabled)
    {
        var rect=new Rect(x,y,w,h);
        long now=Environment.TickCount64;
        if (Button(x,y,w,h,symbol,false,enabled))
        {
            if(_navigating)return true;
            _repeat=rect;
            _pressedAt=now;
            _nextRepeat=now+465;
            return true;
        }
        if (_repeat!=rect) return false;
        if (!enabled) { _repeat=null; return false; }
        if (now<_nextRepeat) return false;
        _nextRepeat=now+Math.Max(98,220-(now-_pressedAt)/23);
        _dirty=true;
        return true;
    }

    private bool LockedList => _tab==Tab.Editor && _draft!=null;
    private bool Over(Rect rect) => !_navigating && Allowed(rect) && rect.Contains(_ui.Mouse);
    private void Fill(float x, float y, float w, float h, Color color) => _ui.Fill(new Rect(x,y,w,h), color);
    private void Box(float x, float y, float w, float h, Color color, Color edge)
    {
        Fill(x,y,w,h,edge);
        _ui.Inset(new Rect(x,y,w,h),color);
    }
    private void Label(float x, float y, float w, string title, Color color, int size = 15,
        float h = 28, bool center = false, bool serif = false) =>
        _ui.Label(new Rect(x,y,w,h), title, color, size, center, serif);

    private void WarningLabel(int x, int y, int width, string text, Color color, int fontSize = 15, int height = 28)
    {
        const int size = 26, gap = 8;
        _ui.WarningIcon(new Rect(x,y+(height-size)/2,size,size),Accent);
        Label(x+size+gap,y,width-size-gap,text,color,fontSize,height);
    }
    private bool Button(float x, float y, float w, float h, string title, bool selected = false,
        bool enabled = true, bool primary = false)
    {
        string name=title switch
        {
            "×" when _tab==Tab.Settings=>L.Unbind,
            "×"=>L.Remove,
            "‹"=>L.Back,
            "›"=>L.Next,
            _=>title
        };
        bool hover = Hot(new Rect(x,y,w,h),name,enabled:enabled);
        PaintButton(x,y,w,h,title,hover,selected,enabled,primary);
        return Activate(hover);
    }

    private void PaintButton(float x,float y,float w,float h,string title,bool hover,
        bool selected=false,bool enabled=true,bool primary=false)
    {
        bool gold = primary && enabled;
        Box(x,y,w,h, gold ? (hover ? Paper : Accent) : selected ? Active : hover ? Hover : Surface,
            gold || selected || hover ? Accent : Border);
        bool symbol=title is "+" or "−" or "‹" or "›" or "×" or "✓";
        _ui.Label(new Rect(x,y,w,h),title,!enabled ? Muted : gold ? Panel : selected ? Accent : Ink,
            symbol ? 24 : 15,center:true,padding:4);
    }
    public void Dispose()
    {
        ResetPageTiming();
        _ui?.Dispose();
    }
}
