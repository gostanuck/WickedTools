using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private ItemRevision? _shown;
    private ItemEdit? _draft;
    private string _summary = "";
    private int _slot, _stone, _affixPage;
    private static string GradeName(int grade) => grade switch
    {
        0 => L.CommonItem, 1 => L.MagicalItem, 2 => L.CursedItem, _ => L.Unique
    };

    private void ResetGear()
    {
        CloseEffects();
        _exalting=false;
        ResetWeaponRunes();
        _gemItem = null;
        _compatible = Array.Empty<GemOption>();
        _gemRetryAt = 0;
        _shown = null;
        _previewSheet=null;
        _upgradePreview=null;
        _draft = null;
        _section = _slot = _stone = _affixPage = _statPage = 0;
        if (_focus==Focus.GearStat) _focus=Focus.None;
    }

    private void EditorSections(params (int X,int Width,string? Title)[] tabs)
    {
        if (_ui.Clicked || _command==PadKey.Accept)
            for (int id=0;id<tabs.Length;id++)
            {
                var (x,width,title)=tabs[id];
                if (title==null || !PressedBeforePaint(new UnityEngine.Rect(x,263,width,37),title)) continue;
                if (_draft!=null && id!=_section && !(_section is 1 or 3 && id is 1 or 3 &&
                    EnchantmentRules.List(_draft) is { Length:>0 } edits && edits[0].Kind!=ItemChange.Exalt))
                    Blocked();
                else { _section=id; CloseEffects(); }
                break;
            }
        for (int id=0;id<tabs.Length;id++)
        {
            var (x,width,title)=tabs[id];
            if (title!=null) PaintPageButton(new UnityEngine.Rect(x,263,width,37),title,_section==id);
        }
    }

    private void DrawGear(ItemRow row, ItemSheet sheet)
    {
        var r = sheet.Revision;
        bool gemConfirmed = _draft?.Kind != ItemChange.Socket;
        if (r != _shown)
        {
            if (_popup?.Kind==FilterKind.Gem) _popup=null;
            if (_shown?.Key != r.Key)
            {
                if (_draft!=null) Notify(L.ItemSwitched,NoticeKind.Warning);
                ResetGear();
            }
            CloseEffects();
            if (_draft!=null) Fail(L.ItemChanged);
            _shown = r;
            _draft = null;
            if (_focus==Focus.GearStat && _editingRevision!=r) _focus=Focus.None;
            _slot = Math.Clamp(_slot, 0, Math.Max(0, sheet.Gems.Length - 1));
        }
        void Pick(ItemChange kind, string description, int value, GemOption? gem = null)
        {
            _draft = new ItemEdit(r,kind,value,gem?.Gem.Id??0,EffectId:gem?.EffectId??0);
            _summary = description;
            _dirty = true;
        }
        bool hasTrait=sheet.Trait!=null || sheet.CanChooseTrait;
        if (_section==3 && !hasTrait || _section==4 && !r.Weapon) _section=0;
        string overview=row.ShowsEnchantments ? L.Overview : L.Attributes;
        string effects=$"{L.Enchantments}  {sheet.Affixes.Length}";
        string sockets=$"{L.Sockets}  {sheet.Gems.Count(x=>x!=0)} / {sheet.Gems.Length}";
        if (r.Weapon && hasTrait)
            EditorSections((354,133,overview),(493,150,effects),(649,128,sockets),(783,117,L.Trait),(906,94,L.Runes));
        else
            EditorSections((354,159,overview),(520,166,effects),(693,147,sockets),
                (847,153,hasTrait ? L.Trait : null),(847,153,r.Weapon ? L.Runes : null));

        if (_section == 0)
        {
            Label(357,318,255,r.CanUpgrade ? $"{L.Level}    {r.Level} / {r.MaximumLevel}" : $"{L.Level}    {r.Level}",Paper,18);
            if (r.CanUpgrade)
            {
                int current=PropertyRules.Value(_draft,ItemChange.Level,r.Level);
                int next=current;
                bool enabled=Writable && r.MinimumLevel<=r.MaximumLevel;
                if (Repeat(624,314,45,39,"−",enabled && current>r.MinimumLevel)) next--;
                GearField(r,ItemChange.Level,674,314,66,current,current!=r.Level,enabled);
                if (Repeat(745,314,45,39,"+",enabled && current<r.MaximumLevel)) next++;
                if (Button(800,314,95,39,L.Min,false,enabled && current>r.MinimumLevel)) next=r.MinimumLevel;
                if (Button(905,314,95,39,L.Max,false,enabled && current<r.MaximumLevel)) next=r.MaximumLevel;
                if (next!=current) StageProperty(sheet,ItemChange.Level,next);
            }
            else WarningLabel(618,314,382,L.UpgradeDenied,Muted,15,39);
            Fill(354,371,646,1,Border);
            if (r.Protected)
            {
                Label(357,377,490,r.Rarity==3 ? L.LegendaryGear : L.UniqueGear,Rarity("Gold"),16,29);
                WarningLabel(357,406,642,r.Weapon ? L.SignatureKept : L.ProtectedGear,Muted,14,30);
            }
            else
            {
                Label(357,383,300,L.Rarity,Paper,17);
                bool free = sheet.CanChangeRarity;
                int grade=PropertyRules.Value(_draft,ItemChange.Rarity,r.Rarity);
                for (int i=0;i<3;i++)
                    if (Button(354+i*218,422,210,39,GradeName(i),grade==i,free))
                        StageProperty(sheet,ItemChange.Rarity,i);
                WarningLabel(357,467,640,sheet.IsExalted ? L.ExaltLocked : free ? L.RarityHint : L.EmptyFirst,Muted,14);
            }
            DrawGearStats(sheet);
            InstalledBonuses(row,sheet);
        }
        else if (_section is 1 or 3)
            DrawEffects(row,sheet);
        else if (_section==4)
            DrawWeaponRunes(r);
        else if (sheet.Gems.Length == 0)
            WarningLabel(357,332,635,r.CanUseGems ? L.NoSockets : L.NoGems,Muted,16,60);
        else
        {
            for (int i=0;i<sheet.Gems.Length;i++)
            {
                int width = 646/sheet.Gems.Length;
                if (Button(354+i*width,325,width-6,44,$"{L.Socket} {i+1}",_slot==i))
                {
                    if (_draft!=null) { if (i!=_slot) Blocked(); }
                    else { _slot=i; _stone=0; }
                }
            }
            long id = sheet.Gems[_slot];
            if (!r.CanUseGems && id==0)
                WarningLabel(357,412,635,L.NoGems,Muted,16,60);
            else if (id != 0)
            {
                var existing = _data.Catalog.FirstOrDefault(x=>x.Id==id);
                string bonus = _descriptions.GemBonus(r,id,_slot);
                DrawSocketGem(existing,existing?.Name ?? row.Sockets?.ElementAtOrDefault(_slot) ?? id.ToString(),bonus);
                Label(354,568,646,BrowseLabels.Plain(bonus,212),Safe,15,100);
                if (r.CanUseGems && Button(354,521,310,43,_draft==null ? L.ClearSocket : L.WillClear,_draft!=null))
                    Pick(ItemChange.Clear,$"{L.ClearSocket} №{_slot+1}   ·   {L.GemLost}",_slot);
            }
            else
            {
                var choices = CompatibleGems(r);
                // A new language can change sort order. The staged gem is always identified by ID.
                if (_draft is { Kind:ItemChange.Socket } pending)
                {
                    _stone = Array.FindIndex(choices, g => g.Matches(pending));
                    gemConfirmed = _stone >= 0;
                    _summary = gemConfirmed ? $"{L.Socket} №{_slot+1}   ·   {choices[_stone].Gem.Name}"
                        : _data.Catalog.Length == 0 ? L.LoadingCatalog : L.NoCompatibleGems;
                }
                if (choices.Length == 0 || !gemConfirmed)
                {
                    if (_data.Catalog.Length==0 || _gemRetryAt!=0)
                        Label(357,412,635,_data.Catalog.Length==0 ? L.LoadingCatalog : L.LoadingDescription,Muted);
                    else WarningLabel(357,412,635,L.NoCompatibleGems,Muted,15,44);
                }
                else
                {
                    _stone = Math.Clamp(_stone,0,choices.Length-1);
                    if (Button(354,410,50,42,"‹")) { if (_draft!=null) Blocked(); else _stone=(_stone+choices.Length-1)%choices.Length; }
                    if (Button(950,410,50,42,"›")) { if (_draft!=null) Blocked(); else _stone=(_stone+1)%choices.Length; }
                    var choice=choices[_stone];
                    var gem=choice.Gem;
                    string bonus=choice.Bonus;
                    DrawSocketGem(gem,gem.Name,bonus,choices.Length);
                    if (Button(686,520,310,43,$"{L.PickGem}    ▾",false,_draft==null))
                    {
                        var gems=choices.Select(g=>new Choice(g.Gem.Identifier,g.Gem.Name,-1,g.Gem,g.Bonus,g.Order.Label)).ToArray();
                        _popup=new Popup(FilterKind.Gem,gems,692,
                            Math.Clamp(_stone-3,0,Math.Max(0,gems.Length-VisibleChoices)),_stone);
                    }
                    if (Button(354,520,310,43,_draft==null ? L.InsertGem : L.GemChosen,_draft!=null))
                        Pick(ItemChange.Socket,$"{L.Socket} №{_slot+1}   ·   {gem.Name}",_slot,choice);
                    Label(355,566,642,BrowseLabels.Plain(bonus,167),Safe,15,77);
                    Label(355,642,642,$"{L.GemEffect}   ·   {L.GemFree}",Muted,13,27);
                }
            }
        }

        if (_draft!=null) _editorTree=false;
        if (_picker!=null) return;
        Fill(354,677,646,1,Border);
        string? error = _draft?.Validate(sheet);
        if (error!=null || _draft?.Kind==ItemChange.Clear)
            WarningLabel(356,684,641,error ?? _summary,Accent,14,43);
        else if (_section==1 && _exalting)
            WarningLabel(356,684,641,sheet.Affixes.Any(a=>a.CanRemoveExalt) ? L.RedistributeExalt :
                sheet.ExaltTotal==sheet.ExaltLimit ? L.ExaltLimit :
                sheet.Affixes.Any(a=>a.ExaltRoom>0) ? L.ExaltHint : L.CannotExalt,Accent,14,43);
        else if (_section==1 && sheet.IsExalted && _draft==null)
            WarningLabel(356,684,641,L.ExaltLocked,Muted,14,43);
        else Label(356,684,641,_draft!=null ? _summary : _section==4 ? WeaponHint() : L.ChooseChange,
            _draft!=null ? Accent : Muted,14,43);
        bool typingLevel=_focus==Focus.GearStat && _editingStat==ItemChange.Level && !_replace;
        if (_section!=4 && Button(354,736,214,42,L.Undo,false,Writable && sheet.CanUndo && _draft==null && !typingLevel && !_gearInputRejected))
        {
            _draft=null;
            StackQueue.ModifyItem(new ItemEdit(r,ItemChange.Undo));
        }
        bool hasEdit=typingLevel ? PropertyRules.TryLevel(r,_statInput,out int typed) &&
            (typed!=r.Level || PropertyRules.List(_draft).Any(x=>x.Kind!=ItemChange.Level)) : _draft!=null;
        if (Button(579,736,164,42,L.Cancel,false,_draft!=null || typingLevel)) _draft=null;
        if (Button(754,736,246,42,L.Apply,false,Writable && hasEdit && !_gearInputRejected && error==null && gemConfirmed,true) && _draft!=null)
        {
            StackQueue.ModifyItem(_draft);
            if (_draft.Rune is { Operation:RuneOperation.Transfer } moved) _weaponDestination=moved.Destination;
            _draft=null;
        }
    }

    private void StageProperty(ItemSheet sheet,ItemChange kind,int value)
    {
        _draft=PropertyRules.Stage(sheet,_draft,kind,value);
        _summary=$"{L.Changes}   {PropertyRules.List(_draft).Length}    ·    {L.CheckValues}";
        _dirty=true;
    }

    private void PendingProperties(ItemSheet sheet,ItemEdit[] changes)
    {
        var r=sheet.Revision;
        Label(1044,477,295,$"{L.PendingChanges}    ·    {changes.Length}",Accent,14);
        int height=Math.Min(59,232/changes.Length);
        for (int i=0;i<changes.Length;i++)
        {
            int y=513+i*height;
            var change=changes[i];
            string title=change.Kind switch
            {
                ItemChange.Rarity => $"{GradeName(r.Rarity)} → {GradeName(change.Value)}",
                ItemChange.Level => $"{L.Level}   {r.Level} → {change.Value}",
                _ => $"{PropertyRules.StatTitle(change.Kind,r.Weapon)}  {change.Expected:0.###} → {change.Target??(change.Expected+change.Value):0.###}"
            };
            Label(1044,y,244,title,Paper,14,height-2);
            int size=Math.Min(38,height-3);
            if (Button(1299,y+(height-size)/2,40,size,"×"))
                StageProperty(sheet,change.Kind,change.Kind==ItemChange.Level ? r.Level :
                    change.Kind==ItemChange.Rarity ? r.Rarity : 0);
            Fill(1044,y+height-1,295,1,Border);
        }
        if (changes.Any(x=>x.AdjustStat))
            Label(1044,752,295,L.DependsOnBonuses,Muted,14,32);
    }

    private void DrawSocketGem(ItemRow? gem,string name,string bonus,int choiceCount=0)
    {
        bool choosing = choiceCount > 0;
        int left = choosing ? 412 : 354;
        int x = choosing ? 509 : 452;
        int width = 930-x; // Leave room for the tooltip at the right edge.
        if (gem!=null)
        {
            Icon(gem,choosing ? 416 : 354,396,78);
            if (Hot(new UnityEngine.Rect(left,380,choosing ? 534 : 646,126),name,Role.Info))
            {
                _detailHover=gem;
                _hoveredGemBonus=bonus;
            }
        }
        int top = choosing ? 380 : 393;
        Label(x,top,width,name,Paper,18,36);
        Label(x,top+36,width,BrowseLabels.Plain(bonus,L.EastAsian ? 50 : 98),bonus==L.NoBonus || bonus==L.GemNoEffect ? Muted : Safe,15,60);
        if (choosing)
            Label(x,478,width,$"{L.Gem} {_stone+1} {L.Of} {choiceCount}",Muted,14,26);
    }

    private ItemRevision? _gemItem;
    private GemOption[] _compatible = Array.Empty<GemOption>();
    private long _gemRetryAt;
    private int _gemRetries;
    private bool RetryGems => _gemRetryAt!=0 && Environment.TickCount64>=_gemRetryAt &&
        _popup==null && _tab==Tab.Editor && _section==2 && _shown==_gemItem &&
        _editor.Selected?.Sheet is { } sheet && (uint)_slot<sheet.Gems.Length && sheet.Gems[_slot]==0;

    private GemOption[] CompatibleGems(ItemRevision item)
    {
        if (_data.Catalog.Length==0) return Array.Empty<GemOption>();
        if (_gemItem==item && !RetryGems) return _compatible;
        if (_gemItem!=item) _gemRetries=0;
        var selected=_compatible.ElementAtOrDefault(_stone)?.Gem.Id;
        _gemItem=item;
        _compatible=Items.ItemEditor.CompatibleGems(item,_data.Catalog,_descriptions,out bool retry);
        _gemRetryAt=retry && _gemRetries++<3 ? Environment.TickCount64+300 : 0;
        if (selected!=null) _stone=Math.Max(0,Array.FindIndex(_compatible,g=>g.Gem.Id==selected));
        return _compatible;
    }
}
