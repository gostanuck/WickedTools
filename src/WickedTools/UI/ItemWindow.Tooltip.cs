using UnityEngine;
using WickedTools.Core;
using WickedTools.Items;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private readonly ItemDescriptions _descriptions = new();
    private (long, EntityId?,string)? _hover;
    private long _hoverAt;
    private int _attempt, _tipPage;
    private ItemRow? _detailHover;
    private string? _hoveredGemBonus;
    private bool _equipmentHint;
    private (int X,int Y) TipPosition(int height,bool gem=false)
    {
        if(!_navigating || _current is not {} item)
        {
            var pos=HoverLayout.Position(_ui.Mouse.x,_ui.Mouse.y,height,gem);
            // Keep the selected rune visible in the right panel while comparing candidates.
            if (_tab==Tab.Hero && pos.X+410>1024)
                return (Math.Min(614,(int)_ui.Mouse.x-430),pos.Y);
            return pos;
        }
        var r=item.Area;
        int x=(int)r.x, y=(int)r.y, right=(int)(r.x+r.width), bottom=(int)(r.y+r.height);
        int top=Math.Clamp(y,12,Math.Max(12,798-height));
        if(right+12<=940)return (right+12,top);
        if(x>=432)return (x-422,top);
        int left=Math.Clamp(x,10,940);
        if(bottom+12+height<804)return (left,bottom+12);
        if(y>height+24)return (left,y-height-12);
        return (940,top);
    }
    private bool HoverReady => _hoverAt > 0 && Environment.TickCount64 >= _hoverAt;

    private void EquipmentTooltip()
    {
        int x = Math.Clamp((int)_ui.Mouse.x+15,8,1192);
        int y = Math.Clamp((int)_ui.Mouse.y-43,8,806);
        _ui.BeginTooltip(x,y);
        Box(x,y,160,36,Rgb(0x19261e),Rgb(0x496344));
        Label(x+5,y,150,L.Equipped,Safe,14,36,true);
        _ui.EndTooltip();
    }

    private void ForgetHover()
    {
        _hover = null;
        _hoverAt = 0;
        _attempt = 0;
    }

    private void Tooltip(ItemRow? row)
    {
        if (row == null || _popup != null || !Application.isFocused || _ui.Clicked || _wheel != 0)
        {
            ForgetHover();
            return;
        }
        var id = (row.Id,row.Instance,row.Slot);
        if (_hover != id)
        {
            _hover=id;
            _tipPage=0;
            _attempt=0;
            _hoverAt=Environment.TickCount64+215;
            return;
        }
        if (_hoverAt!=0 && !HoverReady) return;
        var info = row.Denomination == null ? _descriptions.Get(row.Id) : null;
        var lines = new List<(string Text, Color Tint, int Height)>();
        var icons=new Dictionary<int,long>();
        void Paragraph(string text,Color tint,long icon=0)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            string clean=BrowseLabels.Plain(text,370);
            if (icon!=0) icons[lines.Count]=icon;
            lines.Add((clean,tint,Math.Clamp(27+clean.Length/(L.EastAsian ? 23 : icon!=0 ? 33 : 36)*21,icon!=0 ? 40 : 31,271)));
        }
        bool spawn = _tab is Tab.Spawn or Tab.Hero or Tab.Projects || _tab==Tab.Editor && _section==4 && row.Type=="Rune";
        var effects=row.UsesFixedEffects && info!=null ? info.FixedEffects : Array.Empty<ItemEffect>();
        bool loading=row.Denomination == null && info is not { Loading:false };
        if (_hoveredGemBonus is { } bonus)
            Paragraph($"{L.SelectedItem}   ·   {bonus}",Paper);
        if (List.Sets.TryGetValue(row.Id,out var set)) Paragraph($"{L.SetName}   ·   "+set,Accent);
        if (row.Denomination != null)
        {
            Paragraph($"{L.Balance}   {_data.Inventory.Balance?.Display ?? "—"}",Ink);
            Paragraph($"1 × {L.GoldCoin}  =  100 × {L.SilverCoin}",Muted);
            Paragraph($"1 × {L.SilverCoin}  =  100 × {L.BronzeCoin}",Muted);
        }
        else if (spawn)
        {
            if (_spawn.Learned(row)) lines.Add(("✓  "+L.Learned,Safe,30));
            if (row.Variants) lines.Add(($"{L.Variants}   ·   {L.VariantGrades}",Accent,30));
            var location = row.RealmItem ? L.RealmInventory : $"{L.Owned}   {_spawn.Owned(row.Id)}";
            lines.Add(($"{location}     ·     {L.StackLimit}   {row.Limit?.ToString() ?? "—"}",Ink,27));
        }
        else
        {
            lines.Add(($"{L.Level}   {row.Level}    ·    {L.Quantity}   {row.Count} / {row.Limit}    ·    {row.SlotTitle}",Ink,29));
            var actual=_descriptions.Instance(row,_data.Catalog);
            if (actual.Requirements.Length>0) Paragraph($"{L.Requirements}   ·   "+actual.Requirements,Accent);
            if (actual.Stats.Length>0) Paragraph(actual.Stats,Paper);
            else if (row.Type!="Ring" && row.Sheet is { } details)
                Paragraph($"{(details.Revision.Weapon ? L.Damage : L.Armor)}   {details.Power:0.##}       {L.Weight}   {details.Weight:0.##}",Paper);
            if (row.Repair is { } gear)
                lines.Add(($"{L.Durability}   {gear.Amount} / {gear.Max}",gear.Amount<gear.Max ? Accent : Ink,27));
            loading|=actual.Effects.Any(e=>e.Pending);
            effects=row.UsesFixedEffects ? SelectItemEffects(effects,actual.Effects) : actual.Effects;
            if (effects.Length==0)
                foreach (var text in row.Effects??Array.Empty<string>()) Paragraph(text,Safe);
        }
        _hoverAt = loading && ++_attempt < 4 ? Environment.TickCount64+300 : 0;
        if (row.UsesFixedEffects && !loading && effects.Length==0 && (spawn || row.Effects is not { Length:>0 }))
            Paragraph(L.NoFixedEffects,Muted);
        foreach (var entry in effects)
            Paragraph(entry.Pending ? (_hoverAt!=0 ? L.LoadingDescription : L.NoBonus) : entry.Text,
                entry.Pending ? Muted : entry.Beneficial ? Safe : Rgb(0xe28b78),entry.Icon);
        if (!spawn && row.Sockets?.Length > 0)
            lines.Add(($"{L.Sockets}   {row.Sockets.Length}    ·    {L.Free}   {row.Sockets.Count(s => string.IsNullOrEmpty(s))}",Ink,26));
        if (spawn && info?.Requirements is { Length:>0 } req) Paragraph($"{L.DropRequirements}   ·   "+req,Accent);
        if (info?.BaseStats is { Length:>0 } stats) Paragraph($"{L.Scaling}   ·   "+stats,Ink);
        if (_tab==Tab.Hero && _heroPage==3 && row.Type=="UtilityRune" ||
            _tab==Tab.Editor && _section==4 && row.Type=="Rune")
        {
            int slot=Array.FindIndex(_tab==Tab.Editor ? _weaponSlots : _slots,s=>s.Id==row.Id);
            if (slot>=0) Paragraph($"{L.Equipped}   ·   {L.RuneSkill} №{slot+1}",Safe);
            var costs=RuneCosts(row.Id);
            if (costs.Length==0) Paragraph($"{L.RuneCost}   ·   —",Muted);
            foreach (var cost in costs) Paragraph($"{L.RuneCost}   ·   {cost}",Accent);
        }
        if (info?.Description is { Length:>0 } desc && desc!=row.Name && !effects.Any(e=>e.Text==desc))
            Paragraph(desc,Ink);
        else if (_tab==Tab.Hero && (string.IsNullOrWhiteSpace(info?.Flavour) || info.Flavour==row.Name))
            Paragraph(loading && _hoverAt!=0 ? L.LoadingDescription : L.NoDescription,Muted);
        if (info?.GemUses is { Length:>0 } uses)
            foreach (var use in uses) Paragraph(use,Safe);
        if (info is { Value: > 0 } || info is { DropLevel: > 0 })
        {
            var meta = new List<string>();
            if (info.Value > 0) meta.Add($"{L.BaseValue}   {info.Value}");
            if (info.DropLevel > 0) meta.Add($"{L.DropLevel}   {info.DropLevel}");
            lines.Add((string.Join("    ·    ",meta),Muted,26));
        }
        if (info?.Flavour is { Length:>0 } flavour && flavour!=row.Name) Paragraph(flavour,Muted);
        int warningIndex=-1;
        if (_tab==Tab.Spawn && row.SpawnRestriction is { Length:>0 } restriction)
        {
            warningIndex=lines.Count;
            // Reserve space for the same warning icon used in the detail panel.
            int columns=L.EastAsian ? 19 : 31;
            lines.Add((restriction,Accent,Math.Max(54,12+21*((restriction.Length+columns-1)/columns))));
        }

        var pages=TipPages.Split(lines.Select(l=>l.Height),642);
        if (_command==PadKey.TipNext || Pressed(Shortcut.NextTip)) _tipPage++;
        if (_command==PadKey.TipBack || Pressed(Shortcut.PreviousTip)) _tipPage--;
        _tipPage=Math.Clamp(_tipPage,0,pages.Count-1);
        var current=pages[_tipPage];
        lines=lines.GetRange(current.Start,current.Count);
        int height=146+lines.Sum(line=>line.Height);
        var (x,y)=TipPosition(height,_hoveredGemBonus!=null);
        _ui.BeginTooltip(x,y);
        const int width=410;
        Fill(x+5,y+6,width,height,new Color(0,0,0,.43f));
        Box(x,y,width,height,Rgb(0x151a19),Rgb(0x897650));
        Fill(x+1,y+1,width-2,3,Rarity(row.Rarity));
        Icon(row,x+14,y+14,73);
        Label(x+99,y+10,width-113,row.Name,Rarity(row.Rarity),20,49,false,true);
        Label(x+99,y+58,width-113,row.Denomination != null ? L.Currency :
            $"{BrowseLabels.Type(row.Type)}   ·   {(spawn && row.Variants ? L.YourChoice : BrowseLabels.Grade(row.Rarity))}",Muted,14,28);
        Fill(x+16,y+94,width-32,1,Border);
        int top=y+101;
        int index=current.Start;
        foreach (var line in lines)
        {
            int lineIndex=index++;
            if (lineIndex==warningIndex)
            {
                WarningLabel(x+17,top,width-34,line.Text,line.Tint,15,line.Height);
                top+=line.Height;
                continue;
            }
            int pad=0;
            if (icons.TryGetValue(lineIndex,out long icon))
            {
                BonusIcon(icon,x+17,top+(line.Height-32)/2,32,line.Tint);
                pad=41;
            }
            Label(x+17+pad,top,width-34-pad,line.Text,line.Tint,15,line.Height);
            top+=line.Height;
        }
        Fill(x+16,top+5,width-32,1,Border);
        Label(x+17,top+10,173,$"ID    {row.Identifier}",Muted,13,26);
        if (pages.Count>1) Label(x+193,top+10,207,$"{TipKeys()}   {_tipPage+1} / {pages.Count}",Accent,13,26,true);
        _ui.EndTooltip();
    }
}
