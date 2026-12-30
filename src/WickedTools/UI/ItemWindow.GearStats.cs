using UnityEngine;
using WickedTools.Core;
using WickedTools.Items;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private int _statPage;
    private ItemChange _editingStat;
    private string _statInput="";
    private ItemRevision? _editingRevision;
    private bool _gearInputRejected;
    private ItemSheet? _previewSheet;
    private int _previewLevel;
    private WeaponReadout? _upgradePreview;

    private void GearField(ItemRevision r,ItemChange kind,int x,int y,int width,float value,bool pending,bool enabled)
    {
        bool editing=_focus==Focus.GearStat && _editingStat==kind && _editingRevision==r;
        if (!Button(x,y,width,39,editing ? _statInput+"|" : $"{value:0.###}",editing || pending,enabled)) return;
        _editingRevision=r;
        _editingStat=kind;
        _statInput=value.ToString("0.###",System.Globalization.CultureInfo.InvariantCulture);
        _focus=Focus.GearStat;
        _replace=true;
    }

    private void GearKeys()
    {
        foreach (char ch in Input.inputString)
        {
            if (ch is '\n' or '\r') { FinishGearInput(); break; }
            if (ch is not (>= '0' and <= '9' or '\b' or '.' or ',')) continue;
            if (_replace) { _statInput=""; _replace=false; }
            if (ch=='\b') _statInput=_statInput.Length==0 ? "" : _statInput[..^1];
            else if (ch is '.' or ',')
            {
                if (!_statInput.Contains('.')) _statInput+=".";
            }
            else if (_statInput.Length<9) _statInput+=ch;
            _dirty=true;
        }
    }

    private void FinishGearInput()
    {
        if (_focus!=Focus.GearStat) return;
        _focus=Focus.None;
        _dirty=true;
        if (_replace) return;
        if (_statInput.Length==0) { _gearInputRejected=true; return; }
        if (!Writable || _tab!=Tab.Editor || List.Selected?.Sheet is not { } sheet ||
            sheet.Revision!=_editingRevision) { _gearInputRejected=true; Fail(L.ReopenItem); return; }
        if (_editingStat==ItemChange.Level)
        {
            var r=sheet.Revision;
            if (PropertyRules.TryLevel(r,_statInput,out int level)) StageProperty(sheet,ItemChange.Level,level);
            else
            {
                _gearInputRejected=true;
                Fail($"{L.Level}   ·   {r.MinimumLevel} – {r.MaximumLevel}");
            }
            return;
        }
        if (!PropertyRules.CanAdjust(sheet,_editingStat)) { _gearInputRejected=true; return; }
        if (!PropertyRules.TryTarget(_editingStat,_statInput,out var target))
        {
            _gearInputRejected=true;
            Fail($"{L.Stat}   ·   {PropertyRules.Minimum(_editingStat)} – {PropertyRules.Maximum(_editingStat)}");
            return;
        }
        StageStat(sheet,_editingStat,target);
    }

    private void StageStat(ItemSheet sheet,ItemChange kind,float target)
    {
        _draft=PropertyRules.StageTarget(sheet,_draft,kind,target);
        _summary=$"{L.Changes}   {PropertyRules.List(_draft).Length}    ·    {L.CheckValues}";
        _dirty=true;
    }

    private void DrawGearStats(ItemSheet sheet)
    {
        var r=sheet.Revision;
        int level=PropertyRules.Value(_draft,ItemChange.Level,r.Level);
        bool changing=r.Weapon && (level!=r.Level || PropertyRules.Value(_draft,ItemChange.Rarity,r.Rarity)!=r.Rarity);
        if (changing && PropertyRules.Value(_draft,ItemChange.Rarity,r.Rarity)==r.Rarity &&
            (!ReferenceEquals(_previewSheet,sheet) || _previewLevel!=level))
        {
            _previewSheet=sheet;
            _previewLevel=level;
            _upgradePreview=ItemEditor.PreviewUpgrade(sheet,level);
        }
        WeaponReadout? preview=changing && ReferenceEquals(_previewSheet,sheet) && _previewLevel==level &&
            PropertyRules.Value(_draft,ItemChange.Rarity,r.Rarity)==r.Rarity ? _upgradePreview : null;
        var stats=new List<ItemChange> { ItemChange.Power,ItemChange.Weight };
        if (r.Protected && r.Weapon)
            for (var kind=ItemChange.PoiseDamage;kind<=ItemChange.CritDamage;kind++)
                if (sheet.HasStat(kind)) stats.Add(kind);
        int pages=(stats.Count+3)/4;
        _statPage=Math.Clamp(_statPage,0,pages-1);
        if (pages>1)
        {
            var pager=new Pager(850,959,375,41,31);
            _statPage=ReadPage(pager,_statPage,pages);
            PaintPager(pager,_statPage,pages);
            Label(892,375,66,$"{_statPage+1} / {pages}",Muted,14,31,true);
        }
        int top=r.Protected ? 438 : 522;
        if (!r.Protected) Fill(354,509,646,1,Border);
        for (int i=0;i<4 && _statPage*4+i<stats.Count;i++)
        {
            var kind=stats[_statPage*4+i];
            float current=sheet.Stat(kind);
            int x=354+i%2*334, y=top+i/2*84;
            if (PropertyRules.GameCalculated(r,kind))
            {
                string title=PropertyRules.StatTitle(kind,true);
                float? value=kind switch
                {
                    ItemChange.Power => preview?.Damage,
                    ItemChange.Weight => preview?.Weight,
                    _ => null
                };
                Label(x+3,y,306,title,Muted,16,28);
                Fill(x,y+32,310,39,Surface);
                string reading=sheet.HasStat(kind) || current==0 ? $"{current:0.###}" : "—";
                if (value.HasValue) reading+=$"   →   {value:0.###}";
                Label(x+12,y+32,286,reading,value.HasValue ? Accent : Paper,18,39);
                continue;
            }
            var pending=PropertyRules.List(_draft).FirstOrDefault(s=>s.Kind==kind);
            float target=pending?.Target??current;
            bool enabled=Writable && PropertyRules.CanAdjust(sheet,kind);
            Label(x+3,y,306,$"{PropertyRules.StatTitle(kind,r.Weapon)}   {current:0.###}",Ink,16,28);
            float step=kind is ItemChange.CritChance or ItemChange.CritDamage || current<1 ? .01f : 1;
            float less=Math.Max(PropertyRules.Minimum(kind),MathF.Round(target-step,3));
            float more=Math.Min(PropertyRules.Maximum(kind),MathF.Round(target+step,3));
            if (Repeat(x,y+32,48,39,"−",enabled && less<target)) StageStat(sheet,kind,less);
            GearField(r,kind,x+56,y+32,198,target,pending!=null,enabled);
            if (Repeat(x+262,y+32,48,39,"+",enabled && more>target)) StageStat(sheet,kind,more);
        }
        if (!r.Weapon || _statPage!=0) WarningLabel(357,606,640,L.BonusDuration,Muted,14,33);
        else if (changing && preview==null) WarningLabel(357,606,640,L.WeaponAfter,Muted,14,33);
        else Label(357,606,640,!changing ? L.WeaponScaling : $"{L.Preview}    ·    {L.Level}  {r.Level} → {level}",Muted,14,33);
    }
}
