namespace WickedTools.Core;

internal readonly record struct HarvestItem(int Frame, EntityId Item, long Id, int Count, int Added);

internal sealed class HarvestQueue
{
    private readonly Dictionary<EntityId,HarvestItem> _entries = new();
    private int _lastFrame = -1;
    private volatile bool _pending;
    internal bool Pending => _pending;

    internal void Enqueue(HarvestItem item)
    {
        if (item.Added <= 0 || item.Count < item.Added || item.Id == 0) return;
        lock (_entries)
        {
            if (item.Frame < _lastFrame) return;
            if (item.Frame > _lastFrame)
            {
                _entries.Clear();
                _lastFrame=item.Frame;
            }
            if (_entries.Count < 32 && _entries.TryAdd(item.Item,item)) _pending=true;
        }
    }

    internal HarvestItem[] Take(int frame)
    {
        lock (_entries)
        {
            if (!_pending || frame<=_lastFrame) return Array.Empty<HarvestItem>();
            _pending=false;
            var result=frame-_lastFrame==1 ? _entries.Values.ToArray() : Array.Empty<HarvestItem>();
            _entries.Clear();
            _lastFrame=frame;
            return result;
        }
    }
}
