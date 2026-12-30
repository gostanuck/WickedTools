using UnityEngine;
using WickedTools.Core;
using WickedTools.Items;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private sealed record Bonus(long Id,string Title,string Text,string Help,Color Tint);
    private Bonus? _bonus;

    private void BonusIcon(long id,int x,int y,int size,Color tint)
    {
        if (_data.Icons.Get(id) is { } sprite)
            _ui.Fill(new Rect(x,y,size,size),Color.white,sprite);
        else Label(x,y,size,"◇",tint,22,size,true);
    }

    private void EffectHover(long id,string title,EffectText info,Color tint)
    {
        if (info.IsTrait)
        {
            _bonus=new(id,title,info.Explanation,info.Explanation==info.Keywords ? "" : info.Keywords,tint);
            return;
        }
        string text=info.Loading ? L.LoadingDescription : info.Text;
        if (!info.Loading && text==info.Name && info.Keywords=="") text+=$"   ·   {L.NoDescription}";
        _bonus=new(id,title,text,info.Keywords,tint);
    }

    private void InstalledBonuses(ItemRow row,ItemSheet sheet)
    {
        int count=sheet.Gems.Count(g=>g!=0)+sheet.Affixes.Length+(sheet.Trait!=null ? 1 : 0);
        if (count==0) return;
        int step=Math.Min(43,510/count),size=Math.Min(34,step-2), x=487;
        Label(357,636,125,L.Bonuses,Muted,14,37);
        bool IconSlot(long id,Color color)
        {
            int left=x;
            x+=step;
            bool hot=Hot(new Rect(left,636,step,38),id.ToString(),Role.Info);
            Box(left,637,size+2,36,hot ? Hover : Surface,hot ? Accent : Border);
            BonusIcon(id,left+1,638+(34-size)/2,size,color);
            return hot;
        }
        for (int i=0;i<sheet.Gems.Length;i++)
        {
            long id=sheet.Gems[i];
            if (id==0 || !IconSlot(id,Safe)) continue;
            var gem=_data.Catalog.FirstOrDefault(g=>g.Id==id);
            _bonus=new(id,gem?.Name ?? $"{L.Socket} {i+1}",_descriptions.GemBonus(sheet.Revision,id,i),"",Safe);
        }
        for (int i=0;i<sheet.Affixes.Length;i++)
        {
            var effect=sheet.Affixes[i];
            Color tint=effect.Kind=="PurpleTradeoff" ? Rgb(0xe28b78) : Rarity(effect.Kind);
            if (IconSlot(effect.Id,tint))
            {
                var info=_descriptions.Effect(effect.Id,effect);
                info=InstalledEffect(info,EffectDetails(row).Effects,i,effect.Id);
                string title=effect.Golden ? L.UniqueEnchantment : L.Enchantment;
                if (effect.Percent>=0) title+=$"   ·   {effect.Percent}%";
                EffectHover(effect.Id,title,info,tint);
            }
        }
        if (sheet.Trait is { } trait && IconSlot(trait.Id,Accent))
        {
            var info=_descriptions.Effect(trait.Id,trait);
            EffectHover(trait.Id,info.Name,info,Accent);
        }
    }

    private void BonusTooltip(Bonus bonus)
    {
        int columns = L.EastAsian ? 23 : 35;
        int lines=Math.Min(310,53+bonus.Text.Length/columns*22);
        int help=bonus.Help.Length==0 ? 0 : Math.Min(290,51+bonus.Help.Length/columns*21);
        int height=104+lines+help;
        var (x,y)=TipPosition(height);
        _ui.BeginTooltip(x,y);
        Box(x,y,410,height,Panel,bonus.Tint);
        Fill(x+1,y+1,408,3,bonus.Tint);
        BonusIcon(bonus.Id,x+17,y+15,56,bonus.Tint);
        Label(x+90,y+12,302,bonus.Title,Paper,18,59);
        Fill(x+16,y+79,378,1,Border);
        Label(x+17,y+85,376,BrowseLabels.Plain(bonus.Text,360),Ink,16,lines);
        if (help>0)
        {
            Fill(x+16,y+90+lines,378,1,Border);
            Label(x+17,y+95+lines,376,BrowseLabels.Plain(bonus.Help,355),Safe,15,help);
        }
        _ui.EndTooltip();
    }
}
