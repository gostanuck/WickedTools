namespace WickedTools.Core;

internal readonly record struct PixelRect(int X, int Y, int Width, int Height);

// A graphic stays at one origin for its lifetime. Width and height may change
// in place (progress bars, text wrapping). Overlapping graphics get separate slots.
internal sealed class LayoutPool<T> where T : class
{
    private sealed class Entry
    {
        internal readonly T View;
        internal readonly LinkedListNode<Entry> Node;
        internal readonly (int X, int Y, int Layer) Key;
        internal bool Used;
        internal bool Visible;
        internal Entry(T view, (int X, int Y, int Layer) key)
        {
            View = view;
            Key = key;
            Node = new(this);
        }
    }

    private readonly Dictionary<(int X, int Y, int Layer), Entry> _cache = new();
    private readonly LinkedList<Entry> _idle = new();
    private List<Entry> _previous = new(), _current = new();
    private readonly int _capacity;
    private readonly Func<T> _create;
    private readonly Action<T, bool> _enable;
    private readonly Action<T> _retire;

    // The factory returns an inactive view. Show it only once its bounds,
    // content and sibling order are all final.
    internal LayoutPool(int capacity, Func<T> create, Action<T, bool> enable, Action<T> retire) =>
        (_capacity, _create, _enable, _retire) = (capacity, create, enable, retire);

    internal T Take(PixelRect rect)
    {
        var key = (rect.X, rect.Y, Layer: 0);
        Entry? match;
        while (_cache.TryGetValue(key, out match) && match.Used) key.Layer++;
        if (match == null)
        {
            match = new Entry(_create(),key);
            _cache.Add(key, match);
        }
        if (match.Node.List != null) _idle.Remove(match.Node);
        match.Used = true;
        _current.Add(match);
        return match.View;
    }

    internal void HideUnused()
    {
        foreach (var entry in _previous)
        {
            if (entry.Used) continue;
            _enable(entry.View, false);
            entry.Visible = false;
            _idle.AddLast(entry.Node);
        }
        _previous.Clear();
    }

    internal void End()
    {
        // Trim only after all requests are known. A control used near the end
        // of a page must not be evicted by an earlier request on the same paint.
        while (_cache.Count > _capacity && _idle.First is { } oldest)
        {
            _idle.RemoveFirst();
            _cache.Remove(oldest.Value.Key);
            _retire(oldest.Value.View);
        }
        foreach (var entry in _current)
        {
            if (!entry.Visible) _enable(entry.View, true);
            entry.Visible = true;
            entry.Used = false;
        }
        (_previous, _current) = (_current, _previous);
    }
}
