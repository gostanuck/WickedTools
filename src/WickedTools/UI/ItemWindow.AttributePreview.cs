using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private Snapshot? _previewSnapshot;
    private readonly int[] _previewDelta=new int[L.AttributeCount];
    private HeroPreview? _attributePreview;
    private int _scalingPage;

    private void DrawAttributePreview(HeroStats h,bool current)
    {
        var snapshot=_data.Inventory;
        if (!ReferenceEquals(snapshot,_previewSnapshot) || !_delta.SequenceEqual(_previewDelta))
        {
            _attributePreview=current ? HeroReader.Preview(snapshot,_delta) : null;
            _previewSnapshot=snapshot;
            _delta.CopyTo(_previewDelta,0);
        }
        bool changed=_delta.Any(x=>x!=0);
        if (_attributePreview?.Projected==null) WarningLabel(1048,148,287,L.PreviewUnavailable,Muted,14,38);
        else Label(1048,148,287,changed ? $"{L.Now}   →   {L.AfterApply}" : L.CurrentValues,Muted,14,38);
        if (_attributePreview is not { } preview || !current)
        {
            int y=191;
            if (!changed)
            {
                foreach (var pool in h.Details!.Pools)
                {
                    Label(1048,y,287,$"{pool.Name}    {HeroReader.Display(pool.Max)}",Ink,15);
                    y+=34;
                }
            }
            for (int i=0;i<_delta.Length;i++)
                if (_delta[i]!=0)
                {
                    PreviewValue(y,L.AttributeName(i),h.Attributes[i],h.Attributes[i]+_delta[i]);
                    y+=34;
                }
            return;
        }
        var before=preview.Current;
        var after=preview.Projected;
        PreviewValue(188,$"{L.Health} · {L.Max}",before.Health,after?.Health);
        PreviewValue(216,$"{L.Stamina} · {L.Max}",before.Stamina,after?.Stamina);
        PreviewValue(244,$"{L.Focus} · {L.Max}",before.Focus,after?.Focus);
        Fill(1048,281,287,1,Border);
        DrawLoad(before.Load,after?.Load);
        Fill(1048,377,287,1,Border);
        DrawScaling(preview.Gear,h);
    }

    private static string Comparison(double before,double? after)
    {
        string value=before.ToString("0.##");
        string next=after?.ToString("0.##")??"—";
        return value==next ? value : $"{value} → {next}";
    }

    private void PreviewValue(int y,string title,double before,double? after)
    {
        Label(1048,y,138,title,Ink,15,28);
        _ui.Label(new Rect(1188,y,147,28),Comparison(before,after),
            after>before ? Safe : after==before ? Paper : Accent,16,right:true);
    }

    private void DrawLoad(LoadReading live,LoadReading? draft)
    {
        var load=draft??live;
        string WeightFor(LoadReading v)=> $"{v.Weight:0.##} / {v.Capacity:0.##}";
        string value=WeightFor(live);
        if (draft!=null && value!=WeightFor(load)) value+=" → "+WeightFor(load);
        Label(1048,289,82,L.Weight,Ink,15);
        _ui.Label(new Rect(1130,289,205,28),value,Paper,16,right:true);
        Color tint=load.Class switch
        {
            LoadClass.Light=>Safe, LoadClass.Medium=>Paper, LoadClass.Heavy=>Accent, _=>Danger
        };
        Fill(1048,324,287,9,Border);
        if (load.Fill>0) Fill(1048,324,287*load.Fill,9,tint);
        if (Math.Abs(live.Fill-load.Fill)>.005f)
        {
            float x=1048+285*live.Fill;
            Fill(x-1,321,4,15,Panel);
            Fill(x,321,2,15,Ink);
        }
        string LabelFor(LoadReading v)=> $"{L.LoadName(v.Class)} {v.Ratio*100:0.#}%";
        string status=LabelFor(live);
        if (draft!=null && status!=LabelFor(load)) status+="  →  "+LabelFor(load);
        if (load.Class==LoadClass.Encumbered) WarningLabel(1048,338,287,status,Ink,15,38);
        else Label(1048,338,287,status,tint,15,32,true);
    }

    private void DrawScaling(GearScaling[] items,HeroStats h)
    {
        if (items.Length==0)
        {
            Label(1048,390,287,L.Scaling,Muted,14);
            Label(1048,427,287,L.NoScalingGear,Ink,15,60);
            return;
        }
        if (Over(new Rect(1048,380,287,159))) _scalingPage-=Math.Sign(_wheel);
        _scalingPage=Math.Clamp(_scalingPage,0,items.Length-1);
        if (items.Length>1)
        {
            Label(1048,385,144,L.Equipped,Muted,14,44);
            var pager=new Pager(1195,1291,385,44,44);
            if (!_heroConfirm) _scalingPage=ReadPage(pager,_scalingPage,items.Length);
            PaintPager(pager,_scalingPage,items.Length,!_heroConfirm);
            Label(1239,385,52,$"{_scalingPage+1}/{items.Length}",Muted,14,44,true);
        }
        else Label(1048,385,287,L.Scaling,Muted,14,44);
        var item=items[_scalingPage];
        Label(1048,430,287,item.Name,Paper,17,37);
        var attributes=Enumerable.Range(0,L.AttributeCount).Where(i=>(item.Mask & (1<<i))!=0)
            .Select(i=>$"{L.AttributeName(i)} {Comparison(h.Attributes[i],h.Attributes[i]+_delta[i])}");
        Label(1048,467,287,item.Mask==0 ? $"{L.Scaling}  —" : string.Join("   ·   ",attributes),Ink,14,39);
        if (item.Current is { } power) PreviewValue(506,item.Stat,power,item.Projected);
    }
}
