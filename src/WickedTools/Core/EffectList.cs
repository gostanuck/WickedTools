namespace WickedTools.Core;

internal sealed record EffectChoice(long Id, EffectText Info, EffectOrder? Order)
{
    internal bool Matches(string term) => term.Length==0 || Info.Matches(term) || Id.ToString().Contains(term) ||
        Order is { } order && (order.Label.Contains(term,StringComparison.OrdinalIgnoreCase) ||
            order.Group==EffectGroup.Focus && L.Focus.Contains(term,StringComparison.OrdinalIgnoreCase));
}

internal sealed class EffectList
{
    private readonly bool _grouped;
    private readonly List<EffectChoice> _all=new();
    private EffectChoice[] _rows=Array.Empty<EffectChoice>();
    private string? _term;
    internal int Cursor;

    internal EffectList(ItemChange kind) => _grouped=kind is ItemChange.AddEffect or ItemChange.ReplaceEffect;

    internal void Add(long id,EffectText info)
    {
        _all.Add(new(id,info,_grouped ? EffectOrder.From(info.Name,info.Text) : null));
        _term=null;
    }

    internal EffectChoice[] Filter(string term)
    {
        if (term==_term) return _rows;
        // Keep the first page at the top until the user navigates. Later batches
        // may insert earlier groups ahead of a result the user is reading.
        var selected=Cursor>0 ? _rows.ElementAtOrDefault(Cursor) : null;
        var matches=_all.Where(x=>x.Matches(term));
        if (_grouped) matches=matches.OrderBy(x=>x.Order)
            .ThenBy(x=>x.Info.Text,StringComparer.OrdinalIgnoreCase).ThenBy(x=>x.Id);
        _rows=matches.ToArray();
        Cursor=selected==null ? 0 : Math.Max(0,Array.FindIndex(_rows,x=>x.Id==selected.Id));
        _term=term;
        return _rows;
    }
}
