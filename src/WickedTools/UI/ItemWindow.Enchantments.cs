using UnityEngine;
using WickedTools.Core;
using WickedTools.Items;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private sealed class EffectPicker
    {
        internal readonly ItemChange Kind;
        internal readonly int Slot;
        internal readonly Queue<long> Remaining=new();
        internal readonly Queue<long> Unchecked;
        internal readonly EffectList Choices;
        internal int Cursor { get => Choices.Cursor; set => Choices.Cursor=value; }
        internal int Page;
        internal readonly HashSet<long> Retry=new();
        internal long RetryAt;
        internal int Pass;
        internal string Query="";
        internal EffectPicker(ItemChange kind,int slot,long[] ids)
        {
            Kind=kind;
            Choices=new(kind);
            Slot=slot;
            Unchecked=new(ids);
        }
    }
    private EffectPicker? _picker;
    private bool _exalting;

    private int _draftPage, _draggingRoll=-1;
    private ItemEdit? SlotDraft(int slot) => EnchantmentRules.List(_draft)
        .FirstOrDefault(change=>EnchantmentRules.Position(change)==slot);

    private void StageEffect(ItemSheet sheet,ItemEdit change,string summary)
    {
        int pos=EnchantmentRules.Position(change);
        var staged=EnchantmentRules.List(_draft).Where(x=>pos==-2 || pos!=EnchantmentRules.Position(x)).ToList();
        staged.Add(change);
        var candidate=EnchantmentRules.Combine(staged)!;
        if (candidate.Validate(sheet)!=null)
        {
            Fail(L.CheckEffects);
            return;
        }
        _draft=candidate;
        _dirty=true;
        _draftPage=(staged.Count-1)/3;
        _summary=staged.Count==1 ? summary : $"{L.Changes}   {staged.Count}    ·    {L.LastChange}   {BrowseLabels.Plain(summary,73)}";
    }

    private string EffectSummary(ItemEdit change,ItemSheet sheet)
    {
        int i=change.Value;
        string Replacement() => _descriptions.Effect(change.EffectId).Text;
        string Original() => _descriptions.AffixLabel(sheet.Affixes[i]);
        return change.Kind switch
        {
            ItemChange.Trait => $"{L.Trait} → "+TraitPreview(sheet,change.EffectId).Summary,
            ItemChange.AddEffect => "+ "+Replacement(),
            ItemChange.ReplaceEffect => $"№{i+1}  →  "+Replacement(),
            ItemChange.Exalt => $"№{i+1}   {L.Exaltation} {change.ExaltSteps:+0;−0;0}   ·   "+
                _descriptions.AffixLabel(EnchantmentRules.Preview(sheet.Affixes[i],change)),
            ItemChange.Quality or ItemChange.Boost => QualitySummary(sheet.Affixes[i],change),
            ItemChange.RemoveEffect => $"{L.Remove} №{i+1}   ·   "+Original(),
            _ => Original()
        };
    }

    private string QualitySummary(Affix original,ItemEdit edit)
    {
        var sample=EnchantmentRules.Preview(original,edit);
        return $"№{edit.Value+1}   {original.Percent}% → {sample.Percent}%   ·   "+_descriptions.AffixLabel(sample);
    }

    private void PendingEffects(ItemSheet sheet,ItemEdit[] entries)
    {
        int pages=(entries.Length+2)/3;
        int remaining=sheet.ExaltLimit-sheet.ExaltTotal-entries.Sum(x=>x.ExaltSteps);
        _draftPage=Math.Clamp(_draftPage,0,pages-1);
        Label(1044,477,289,$"{L.PendingChanges}    ·    {entries.Length}",Accent,14);
        for (int j=0;j<3 && _draftPage*3+j<entries.Length;j++)
        {
            int index=_draftPage*3+j, y=515+j*74;
            var change=entries[index];
            Label(1044,y,246,BrowseLabels.Plain(EffectSummary(change,sheet),78),Ink,14,68);
            // A pending removal may already be funding another slot.
            if (Button(1298,y+12,39,37,"×",false,change.Kind!=ItemChange.Exalt || change.ExaltSteps>=-remaining))
            {
                _draft=EnchantmentRules.Combine(entries.Where((_,n)=>n!=index));
                _summary=_draft==null ? "" : $"{L.Changes}   {entries.Length-1}. {L.CheckList}";
            }
            Fill(1044,y+71,292,1,Border);
        }
        if (pages>1)
        {
            if (Button(1044,744,46,36,"‹",false,_draftPage>0)) _draftPage--;
            if (Button(1288,744,46,36,"›",false,_draftPage+1<pages)) _draftPage++;
            Label(1100,744,181,$"{_draftPage+1} / {pages}",Muted,14,36,true);
        }
    }

    private void CloseEffects()
    {
        _picker=null;
        _draggingRoll=-1;
        if (_focus==Focus.Enchant) _focus=Focus.None;
    }

    private void EffectKeys()
    {
        if (_picker is not { } p) { _focus=Focus.None; return; }
        foreach (char c in Input.inputString)
        {
            if (c is '\n' or '\r') { _focus=Focus.None; break; }
            if (c=='\b') p.Query=p.Query.Length==0 ? "" : p.Query[..^1];
            else if (!char.IsControl(c) && p.Query.Length<70) p.Query+=c;
            if (p.Kind==ItemChange.Trait) p.Page=p.Cursor=0;
            _dirty=true;
        }
    }

    private void OpenEffects(ItemSheet sheet,ItemChange kind,int slot)
    {
        _picker=new(kind,slot,_data.EffectIds.ToArray());
        _focus=_navigating?Focus.None:Focus.Enchant;
        ForgetHover();
    }

    private EffectText TraitPreview(ItemSheet sheet,long id) =>
        _descriptions.Effect(id,sheet.Revision.Protected && sheet.Trait is { } trait ? trait with { Id=id } : null);

    private void TraitCard(int y,int height,string label,long id,EffectText info,Color color)
    {
        Box(354,y,646,height,Surface,Border);
        BonusIcon(id,367,y+14,46,color);
        Label(425,y+5,555,$"{label}   ·   {BrowseLabels.Plain(info.Name,48)}",color,14,33);
        string help=info.Keywords.Length>0 && info.Explanation!=info.Keywords ? $"   ·   {info.Keywords}" : "";
        Label(425,y+39,555,BrowseLabels.Plain(info.Explanation+help,height>180 ? 290 : 148),Ink,15,height-47);
        if (Hot(new Rect(354,y,646,height),label,Role.Info)) EffectHover(id,info.Name,info,color);
    }

    private void DrawEffectPicker(EffectPicker p,ItemSheet sheet)
    {
        if (p.Unchecked.Count>0 && p.Remaining.Count<12)
        {
            var candidates=new List<long>(48);
            for (int n=0;n<48 && p.Unchecked.TryDequeue(out var candidate);n++) candidates.Add(candidate);
            foreach (long accepted in ItemEditor.Choices(sheet,p.Kind,p.Slot,candidates)) p.Remaining.Enqueue(accepted);
        }
        if (p.Unchecked.Count==0 && p.Remaining.Count==0 && p.Retry.Count>0 && Environment.TickCount64>=p.RetryAt)
        {
            foreach (long waiting in p.Retry) p.Remaining.Enqueue(waiting);
            p.Retry.Clear();
            p.Pass++;
        }
        // A click must target the row displayed before the next sorted batch.
        for (int i=0;!_ui.Clicked && _command!=PadKey.Accept && i<12 && p.Remaining.TryDequeue(out var id);i++)
        {
            var info=p.Kind==ItemChange.Trait ? TraitPreview(sheet,id) : _descriptions.Effect(id);
            if (p.Pass<3 && (info.Loading || info.Visible && p.Kind==ItemChange.Trait && (info.Text==info.Name || info.Name==L.Trait)))
            {
                p.Retry.Add(id);
                p.RetryAt=Environment.TickCount64+250;
            }
            else if (info.Visible) p.Choices.Add(id,info);
        }
        if (p.Remaining.Count>0 || p.Unchecked.Count>0) _dirty=true;
        int loading=p.Unchecked.Count+p.Remaining.Count+p.Retry.Count;
        var choices=p.Choices.Filter(p.Query.Trim());
        bool trait=p.Kind==ItemChange.Trait;
        int size=trait ? 3 : 5, step=trait ? 104 : 62;
        int pages=Math.Max(1,(choices.Length+size-1)/size);
        if (Over(new Rect(354,372,646,360))) p.Cursor-=Math.Sign(_wheel);
        p.Cursor=Math.Clamp(p.Cursor,0,Math.Max(0,choices.Length-1));
        var pager=new Pager(354,933,730,67,42);
        p.Page=ReadPage(pager,p.Cursor/size,pages);
        if (p.Page!=p.Cursor/size) p.Cursor=p.Page*size;
        string query=p.Query.Length>41 ? "…"+p.Query[^40..] : p.Query;
        if (Button(354,319,490,41,query.Length==0 && _focus!=Focus.Enchant ? L.SearchEffect :
            query+(_focus==Focus.Enchant ? "|" : ""),_focus==Focus.Enchant)) _focus=Focus.Enchant;
        if (Button(855,319,145,41,L.Back)) { CloseEffects(); return; }
        string type=p.Kind==ItemChange.Trait ? L.Traits : p.Kind==ItemChange.AddEffect ? L.Adding : $"{L.Replacing} №{p.Slot+1}";
        bool drawback=p.Kind==ItemChange.ReplaceEffect && (uint)p.Slot<(uint)sheet.Affixes.Length &&
            sheet.Affixes[p.Slot].Kind=="PurpleTradeoff";
        if (drawback) type+=$"    ·    {L.Drawback}";
        Label(357,368,638,$"{type}    ·    {L.Found}   {choices.Length}"+(loading>0 ? $"    ·    {L.LoadingCount}   {loading}" : ""),drawback ? Rgb(0xe28b78) : Muted,14);
        if (choices.Length==0 && loading==0)
            WarningLabel(357,451,638,L.NoEffects,Muted,16,70);
        for (int j=0;j<size && p.Page*size+j<choices.Length;j++)
        {
            var option=choices[p.Page*size+j];
            int y=405+j*step;
            int height=step-4;
            bool hot=Hot(new Rect(354,y,646,height),option.Id.ToString(),Role.Effect);
            bool active=p.Cursor==p.Page*size+j;
            Box(354,y,646,height,hot?Hover:active?Active:Surface,hot||active?Accent:Border);
            BonusIcon(option.Id,364,y+(height-42)/2,42,Accent);
            if (trait)
            {
                Label(416,y+3,537,BrowseLabels.Plain(option.Info.Name,62),Accent,15,30);
                Label(416,y+34,537,BrowseLabels.Plain(option.Info.Explanation,L.EastAsian ? 72 : 136),Ink,14,61);
            }
            else if (option.Order is { } order)
            {
                Label(414,y+2,540,order.Label,drawback ? Rgb(0xe28b78) : Safe,13,18);
                Label(414,y+20,540,BrowseLabels.Plain(option.Info.Text,L.EastAsian ? 68 : 119),Ink,14,36);
            }
            if (hot) EffectHover(option.Id,trait ? option.Info.Name : type,option.Info,Accent);
            Label(962,y,33,"›",Accent,23,height,true);
            if (!Activate(hot)) continue;
            StageEffect(sheet,new(sheet.Revision,p.Kind,p.Slot,EffectId:option.Id),
                $"{type}    ·    {BrowseLabels.Plain(option.Info.Summary,105)}");
            CloseEffects();
            return;
        }
        PaintPager(pager,p.Page,pages);
        Label(429,732,495,$"{p.Page+1} / {pages}    ·    {L.StageOnSelection}",Muted,14,40,true);
    }

    private void QualitySlider(ItemSheet sheet,int index,Affix a,int y)
    {
        int current=EnchantmentRules.Preview(a,SlotDraft(index)).Percent;
        var rect=new Rect(731,y,210,33);
        bool hot=Hot(rect,L.Quality,Role.Slider,Writable);
        Fill(736,y+14,200,4,Border);
        if (current>0) Fill(736,y+14,current*2,4,Accent);
        Fill(730+current*2,y+5,12,22,hot?Paper:Accent);
        int wanted=current;
        if(hot && _navigating && _command is PadKey.Left or PadKey.Right or PadKey.Increase or PadKey.Decrease)
            wanted=Math.Clamp(current+(_command switch
            {
                PadKey.Left=>-1, PadKey.Right=>1, PadKey.Decrease=>-10, PadKey.Increase=>10, _=>0
            }),0,100);
        if (Repeat(689,y,38,33,"−",Writable && current>0)) wanted--;
        if (Repeat(948,y,38,33,"+",Writable && current<100)) wanted++;
        if (hot && !_navigating && _ui.Clicked) _draggingRoll=index;
        if (!Application.isFocused || !Input.GetMouseButton(0) || !Writable || _picker!=null) _draggingRoll=-1;
        if (_draggingRoll==index && hot) wanted=Math.Clamp((int)Math.Round((_ui.Mouse.x-736)/2),0,100);
        if (wanted==current) return;
        _dirty=true;
        StageQuality(sheet,index,a,wanted);
    }

    private void StageQuality(ItemSheet sheet,int index,Affix a,int wanted,ItemEdit? beforeBoost=null)
    {
        if (wanted==a.Percent)
        {
            _draft=EnchantmentRules.Combine(EnchantmentRules.List(_draft).Where(x=>EnchantmentRules.Position(x)!=index));
            _summary=L.CheckChanges;
            return;
        }
        var edit=new ItemEdit(sheet.Revision,ItemChange.Quality,index,Percent:wanted,BeforeBoost:beforeBoost);
        StageEffect(sheet,edit,BrowseLabels.Plain(QualitySummary(a,edit),115));
    }

    private void StageBoost(ItemSheet sheet,int index,ItemEdit? change)
    {
        var a=sheet.Affixes[index];
        // A manual slider target already uses the percent scale. Continue from its thumb.
        bool manual=change?.Kind==ItemChange.Quality;
        var start=manual ? EnchantmentRules.Preview(a,change) with { Boosted=-1 } : a;
        var next=ItemEditor.NextBoost(start,change?.Boost);
        if (next==null) { Fail(L.CheckEffects); return; }
        if (manual) { StageQuality(sheet,index,a,next.Percent,change); return; }
        var edit=new ItemEdit(sheet.Revision,ItemChange.Boost,index,Boost:next,BeforeBoost:change);
        StageEffect(sheet,edit,BrowseLabels.Plain(QualitySummary(a,edit),115));
    }

    private void DrawExaltation(ItemSheet sheet,int index,int y,int planned,ItemEdit? change)
    {
        var a=sheet.Affixes[index];
        int steps=change?.ExaltSteps??0;
        string count=steps==0 ? $"{a.Exalt}" : $"{a.Exalt} → {a.Exalt+steps}";
        string quality=a.Percent<0 ? "—" : $"{a.Percent}%";
        Label(366,y+60,615,$"№{index+1}   ·   {L.Quality}   {quality}   ·   {L.Exaltation}   {count}",Accent,14,32);
        if ((!a.CanRemoveExalt && a.ExaltRoom==0) || sheet.ExaltLimit==0)
        {
            Label(366,y+96,615,a.Kind=="PurpleTradeoff" ? L.Drawback : L.CannotExalt,Muted,14,38);
            return;
        }
        int left=sheet.ExaltLimit-sheet.ExaltTotal-planned;
        Label(366,y+96,389,$"{L.ExaltsLeft}   {left}",left>0 ? Safe : Muted,15,38);
        bool minus=Button(764,y+96,55,38,"−",false,Writable && a.Exalt+steps>0);
        Label(821,y+96,109,$"{steps:+0;−0;0}",steps!=0 ? Accent : Muted,17,38,true);
        bool plus=Button(933,y+96,55,38,"+",false,Writable && left>0 && steps<a.ExaltRoom);
        if (!minus && !plus) return;
        int next=steps+(plus ? 1 : -1);
        if (next==0)
        {
            _draft=EnchantmentRules.Combine(EnchantmentRules.List(_draft).Where(x=>x.Value!=index));
            _dirty=true;
            return;
        }
        var edit=new ItemEdit(sheet.Revision,ItemChange.Exalt,index,EffectId:a.Id,ExaltSteps:next);
        StageEffect(sheet,edit,EffectSummary(edit,sheet));
    }

    private void DrawEffects(ItemRow row,ItemSheet sheet)
    {
        if (_picker is { } p) { DrawEffectPicker(p,sheet); return; }
        if (_section==3)
        {
            var pending=SlotDraft(-1);
            if (sheet.Trait is { } current)
                TraitCard(316,pending==null ? 254 : 136,L.ItemTrait,current.Id,_descriptions.Effect(current.Id,current),Accent);
            else if (pending==null) Label(354,330,646,$"{L.Trait}   ·   {L.Free}",Muted,16,54);
            if (pending!=null)
                TraitCard(sheet.Trait==null ? 316 : 462,sheet.Trait==null ? 254 : 136,L.ChosenTrait,pending.EffectId,
                    TraitPreview(sheet,pending.EffectId),Safe);
            if (Button(354,611,318,46,L.PickTrait,false,Writable && sheet.CanChooseTrait && _data.Catalog.Length>0))
                OpenEffects(sheet,ItemChange.Trait,0);
            return;
        }
        var affixes=sheet.Affixes;
        var itemEffects=row.ShowsEnchantments ? EffectDetails(row).Effects : Array.Empty<ItemEffect>();
        int pages=Math.Max(1,(affixes.Length+1)/2);
        _affixPage=Math.Clamp(_affixPage,0,pages-1);
        var pager=new Pager(354,448,315,40,36);
        _affixPage=ReadPage(pager,_affixPage,pages);
        var pendingEdits=EnchantmentRules.List(_draft);
        if (pendingEdits.Length>0) _exalting=pendingEdits[0].Kind==ItemChange.Exalt;
        if (affixes.Length==0) _exalting=false;
        int planned=pendingEdits.Sum(edit=>edit.ExaltSteps);
        PaintPager(pager,_affixPage,pages);
        Label(395,315,52,$"{_affixPage+1} / {pages}",Muted,14,36,true);
        if (_exalting)
        {
            string total=planned==0 ? $"{sheet.ExaltTotal}" : $"{sheet.ExaltTotal} → {sheet.ExaltTotal+planned}";
            Label(501,315,313,$"{L.SublimeEmber}   {total} / {sheet.ExaltLimit}",Accent,15,36,true);
            if (Button(829,315,171,36,L.Back,false,_draft==null)) { _exalting=false; _dirty=true; }
        }
        else
        {
            Label(494,315,116,$"{L.Effects}  {affixes.Length} / {sheet.MaxEffects}",Muted,14,36,true);
            if (Button(616,315,204,36,L.SublimeEmber,false,_draft==null && sheet.ExaltLimit>0))
            {
                _exalting=true;
                _draggingRoll=-1;
                _dirty=true;
            }
            if (Button(829,315,171,36,L.AddEffect,false,Writable && _data.Catalog.Length>0 &&
                EnchantmentRules.CanStageAddition(sheet,_draft)))
                OpenEffects(sheet,ItemChange.AddEffect,0);
        }
        if (affixes.Length==0)
        {
            string summary=string.Join("   ·   ",itemEffects.Where(e=>!e.FromTraitOrGem).Select(e=>e.Text));
            if (summary.Length>0)
                Label(354,368,646,BrowseLabels.Plain(summary,L.EastAsian ? 260 : 480),Paper,16,276);
            else if (!sheet.Revision.Protected && sheet.CanEditEffects && sheet.CanAdd)
                Label(354,397,646,L.CompatibleEffect,Muted,16,62);
            else WarningLabel(354,397,646,sheet.Revision.Protected ? L.NoSeparateEffects : L.CheckRarity,Muted,16,62);
        }
        for (int i=2*_affixPage;i<Math.Min(2*_affixPage+2,affixes.Length);i++)
        {
            int y=364+(i%2)*154;
            var a=affixes[i];
            var change=SlotDraft(i);
            long id=change is { Kind:ItemChange.ReplaceEffect } ? change.EffectId : a.Id;
            var sample=EnchantmentRules.Preview(a,change);
            var info=_descriptions.Effect(id,id==a.Id ? sample : null);
            // Drafts use the prospective quality or replacement, never the currently equipped value.
            if (change==null) info=InstalledEffect(info,itemEffects,i,id);
            var text=info.Text;
            bool drawback=a.Kind=="PurpleTradeoff";
            Box(354,y,646,145,Surface,Border);
            Color tint=a.Golden ? Rarity("Gold") : drawback ? Rgb(0xe28b78) : Rarity(a.Kind);
            Fill(354,y,3,145,change!=null ? Accent : tint);
            BonusIcon(id,366,y+10,48,tint);
            bool preview=change?.Kind is ItemChange.Quality or ItemChange.Boost or ItemChange.Exalt;
            string original=preview ? _descriptions.AffixLabel(a) : text;
            string comparison=original!=text && original.Length+text.Length+3<=119 ? $"{original} → {text}" : text;
            Label(426,y+4,557,BrowseLabels.Plain(comparison,119),tint,15,56);
            if (Hot(new Rect(354,y,646,60),text,Role.Info))
                EffectHover(id,a.Golden ? L.UniqueEnchantment : drawback ? L.Drawback : $"{L.Enchantment} №{i+1}",info,tint);
            if (_exalting)
            {
                DrawExaltation(sheet,i,y,planned,change);
                continue;
            }
            string next=preview ? $" → {sample.Percent}%" : "";
            if (sheet.CanAdjustQuality(a))
            {
                Label(365,y+64,313,$"№{i+1}   ·   {L.Quality}   {a.Percent}%{next}",Accent,14);
                QualitySlider(sheet,i,a,y+62);
            }
            else Label(365,y+64,619,$"№{i+1}   ·   {L.Quality}   "+(a.Percent<0 ? "—" : $"{a.Percent}%{next}")+
                (drawback ? $"   ·   {L.Drawback}" : a.Exalt>0 ? $"   ·   {L.Exaltation}   {a.Exalt}" : ""),Accent,14);
            if (a.Golden)
            {
                if (a.CanSetQuality) Label(366,y+98,615,L.GoldQualityHint,tint,14,38);
                else WarningLabel(366,y+98,615,L.FixedGoldEffect,tint,14,38);
                continue;
            }
            bool can=Writable && sheet.CanEditEffects && a.Editable;
            if (Button(365,y+97,125,37,L.Boost,change?.Kind==ItemChange.Boost,
                Writable && a.CanBoost && sample.Percent<100 && (change==null || preview)))
                StageBoost(sheet,i,change);
            if (Button(499,y+97,184,37,L.UndoBoost,false,change?.CanUndoBoost==true))
            {
                _draft=EnchantmentRules.UndoBoost(_draft,i);
                _summary=SlotDraft(i) is { } prior ? BrowseLabels.Plain(QualitySummary(a,prior),115) : L.CheckChanges;
                _dirty=true;
            }
            if (Button(692,y+97,153,37,L.Select,false,can)) OpenEffects(sheet,ItemChange.ReplaceEffect,i);
            if (Button(854,y+97,134,37,L.Remove,false,can && !drawback))
            {
                StageEffect(sheet,new(sheet.Revision,ItemChange.RemoveEffect,i),$"{L.Remove} №{i+1}   ·   {BrowseLabels.Plain(text,97)}");
            }
        }
    }
}
