using UnityEngine;
using WickedTools.Core;
using WickedTools.Items;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private (long Id, EntityId? Instance, string Slot, int Section) _effectView;
    private int _detailEffectPage;

    private static ItemEffect[] SelectItemEffects(ItemEffect[] fixedEffects,ItemEffect[] rolls)
    {
        // Gems and traits are independent of the enchantments list. They must not hide
        // the definition when no roll was returned, or bring back replaced enchantments.
        var effects=rolls.Length==0 ? fixedEffects : rolls;
        if (rolls.Any(e=>e.FromTraitOrGem))
            effects=rolls.All(e=>e.FromTraitOrGem) ? fixedEffects.Concat(rolls).ToArray() :
                rolls.OrderBy(e=>e.FromTraitOrGem).ToArray();
        // A failed lookup for one roll should not replace other rolls with catalog ranges.
        if (effects.Any(e=>e.Pending || e.Text==L.NoBonus))
            effects=effects.Select(effect=>
            {
                if (effect.FromTraitOrGem || (!effect.Pending && effect.Text!=L.NoBonus)) return effect;
                var fallback=fixedEffects.FirstOrDefault(f=>f.Icon==effect.Icon && !f.Pending && f.Text!=L.NoBonus);
                if (fallback!=null) return fallback with { Quality=effect.Quality };
                return effect.Pending ? effect with { Text=L.LoadingDescription } : effect;
            }).ToArray();
        return effects;
    }

    private static EffectText InstalledEffect(EffectText info,ItemEffect[] effects,int slot,long id)
    {
        // Use the slot first so identical enchantments can have different strengths.
        var match=effects.ElementAtOrDefault(slot);
        if (match==null || match.FromTraitOrGem || match.Icon!=id)
            match=effects.FirstOrDefault(e=>!e.FromTraitOrGem && e.Icon==id);
        return match is { Pending:false } && match.Text!=L.NoBonus
            ? info with { Text=match.Text,Loading=false,KeywordOnly=false } : info;
    }

    private (string Description,ItemEffect[] Effects,string Stats,string Requirements) EffectDetails(ItemRow row)
    {
        var info=_descriptions.Get(row.Id);
        var actual=_descriptions.Instance(row,_data.Catalog);
        var defaults=row.UsesFixedEffects && info!=null ? info.FixedEffects : Array.Empty<ItemEffect>();
        var rolls=actual.Effects;
        if (row.Sheet?.Affixes is { Length:>0 } affixes && !rolls.Any(e=>!e.FromTraitOrGem))
        {
            // A live read can fail while the inventory snapshot still has the exact rolls.
            ItemEffect Resolve(Affix affix)
            {
                var detail=_descriptions.Effect(affix.Id,affix);
                return new(affix.Id,detail.Text==detail.Name ? L.NoBonus : detail.Text,
                    affix.Kind!="PurpleTradeoff",affix.Percent>=0 ? affix.Percent : null,detail.Loading);
            }
            rolls=affixes.Select(Resolve).Concat(rolls).ToArray();
        }
        var effects=SelectItemEffects(defaults,rolls);
        if (effects.All(e=>e.FromTraitOrGem) && row.Effects is { Length:>0 } names)
            effects=names.Select(name=>new ItemEffect(0,name)).Concat(effects).ToArray();
        string description=info?.Description ?? "";
        if (!EffectDescription.Usable(description,row.Name) || effects.Any(e=>e.Text==description))
            description="";
        if (effects.Length==0)
            effects=new[]{new ItemEffect(0,info is { Loading:false } ? L.NoFixedEffects : L.LoadingDescription)};
        return (description,effects,actual.Stats,actual.Requirements);
    }

    private void SelectEffectView(ItemRow row)
    {
        var view=(row.Id,row.Instance,row.Slot,_section);
        if (_effectView!=view) { _effectView=view; _detailEffectPage=0; }
    }

    private static List<string> EffectTextPages(IEnumerable<string> parts,int limit)
    {
        if (limit<2) throw new ArgumentOutOfRangeException(nameof(limit));
        var pages=new List<string>();
        foreach (var part in parts.Where(p=>!string.IsNullOrWhiteSpace(p)))
        {
            string text=part.Trim();
            if (pages.Count>0 && pages[^1].Length+text.Length+5<=limit)
            {
                pages[^1]+="  ·  "+text;
                continue;
            }
            while (text.Length>limit)
            {
                int cut=text.LastIndexOf(' ',limit);
                if (cut<limit/2) cut=limit;
                if (char.IsHighSurrogate(text[cut-1])) cut--;
                pages.Add(text[..cut]);
                text=text[cut..].TrimStart();
            }
            if (text!="") pages.Add(text);
        }
        if (pages.Count==0) pages.Add(L.NoBonus);
        return pages;
    }

    private void EffectSidebar(ItemRow row,int y)
    {
        SelectEffectView(row);
        var (description,effects,stats,requirements)=EffectDetails(row);
        var parts=effects.Select(e=>e.Text).ToList();
        if (_section==0) parts.Add(description);
        else
        {
            parts.Insert(0,description);
            parts.Add(stats);
            if (requirements!="") parts.Add($"{L.Requirements}   ·   {requirements}");
        }
        int lines=(742-y)/21;
        var pages=EffectTextPages(parts,lines*(L.EastAsian ? 16 : 30));
        _detailEffectPage=Math.Clamp(_detailEffectPage,0,pages.Count-1);
        Fill(1044,y,295,1,Border);
        Label(1044,y+6,144,L.Effects,Accent,15,34);
        if (pages.Count>1)
        {
            var pager=new Pager(1192,1301,y+5,38,34);
            _detailEffectPage=ReadPage(pager,_detailEffectPage,pages.Count);
            PaintPager(pager,_detailEffectPage,pages.Count);
            Label(1230,y+5,71,$"{_detailEffectPage+1} / {pages.Count}",Muted,14,34,true);
        }
        Label(1044,y+43,295,pages[_detailEffectPage],Ink,15,742-y);
    }

    private void DrawReadOnlyEffects(ItemRow row)
    {
        SelectEffectView(row);
        var (description,effects,stats,requirements)=EffectDetails(row);
        if (_section==0)
        {
            Box(354,318,646,170,Surface,Border);
            Label(371,327,610,L.Effects,Accent,15,29);
            string summary=string.Join("   ·   ",effects.Select(e=>e.Text));
            Label(371,356,610,BrowseLabels.Plain(summary,L.EastAsian ? 90 : 174),Paper,18,description=="" ? 118 : 65);
            if (description!="")
                Label(371,423,610,BrowseLabels.Plain(description,L.EastAsian ? 85 : 165),Ink,16,56);
            string instance=row.Instance is { } id
                ? $"{L.Instance}   #{id.Index}    ·    {L.Version}   {unchecked((uint)id.Version):X8}"
                : $"{L.Entry}   {row.SlotTitle}";
            int y=502;
            void Detail(string text)
            {
                Label(362,y,627,text,Ink,15,42);
                Fill(354,y+43,646,1,Border);
                y+=46;
            }
            Detail($"{L.Rarity}   {BrowseLabels.Grade(row.Rarity)}      ·      {L.Level}   {row.Level}      ·      {L.Quantity}   {row.Count} / {row.Limit}");
            if (row.Repair is { } gear) Detail($"{L.Durability}   {gear.Amount} / {gear.Max}");
            Detail($"{L.Definition}   {row.Identifier}");
            Detail(instance);
            Detail(row.Path);
        }
        else
        {
            var lines=new List<(string Text,Color Color,long Icon,int? Quality,int Height)>();
            void Add(string text,Color color,long icon=0,int? quality=null)
            {
                if (text=="") return;
                int columns=L.EastAsian ? 30 : 55;
                int height=40+text.Length/columns*23+(quality.HasValue ? 27 : 0);
                lines.Add((text,color,icon,quality,Math.Max(icon==0 ? 54 : 80,height)));
            }
            foreach (var effect in effects)
            {
                Add(effect.Text,effect.Icon==0 || effect.Pending || effect.Text==L.NoBonus ? Muted :
                    effect.Beneficial ? Safe : Rgb(0xe28b78),effect.Icon,effect.Quality);
            }
            Add(description,Ink);
            Add(stats,Paper);
            if (requirements!="") Add($"{L.Requirements}   ·   {requirements}",Accent);
            var pages=TipPages.Split(lines.Select(line=>line.Height),369);
            _detailEffectPage=Math.Clamp(_detailEffectPage,0,pages.Count-1);
            Label(362,312,400,L.Effects,Accent,16,38);
            if (pages.Count>1)
            {
                var pager=new Pager(804,956,313,44,36);
                _detailEffectPage=ReadPage(pager,_detailEffectPage,pages.Count);
                PaintPager(pager,_detailEffectPage,pages.Count);
                Label(850,313,104,$"{_detailEffectPage+1} / {pages.Count}",Muted,14,36,true);
            }
            var page=pages[_detailEffectPage];
            int y=358;
            foreach (var line in lines.GetRange(page.Start,page.Count))
            {
                int pad=line.Icon==0 ? 0 : 61;
                if (line.Icon!=0)
                {
                    Box(354,y,646,line.Height-6,Surface,Border);
                    BonusIcon(line.Icon,368,y+(line.Height-50)/2,44,line.Color);
                }
                int body=line.Height-6-(line.Quality.HasValue ? 27 : 0);
                Label(370+pad,y,614-pad,line.Text,line.Color,16,body);
                if (line.Quality is int q)
                    Label(370+pad,y+body-4,614-pad,$"{L.Quality}   {q}%",Muted,14,25);
                y+=line.Height;
            }
        }
        EditorPropertyNotice(row);
    }
}
