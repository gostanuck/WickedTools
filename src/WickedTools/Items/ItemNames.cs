using Il2Cpp;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;
using GameCore = Il2CppMoon.Forsaken.Core;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace WickedTools.Items;

// Ask the game's own resolver to load missing display assets in small batches.
// Only managed names and IDs survive between Unity updates.
internal sealed class ItemNames
{
    private readonly Dictionary<long, ItemTitle> _known = new();
    private readonly Queue<long> _missing = new();
    private readonly Queue<long> _pending = new();
    private long _deadline;
    private bool _reported;

    internal int Remaining => _missing.Count + _pending.Count;

    internal void ResetQueue()
    {
        _missing.Clear();
        _pending.Clear();
        _deadline = 0;
    }

    internal void Clear()
    {
        ResetQueue();
        _known.Clear();
    }

    internal string? Discover(long id, HeroItemDataAsset? asset)
    {
        if (_known.TryGetValue(id, out var known)) return known.Name;
        if (asset != null && ReadTitle(asset) is { Name.Length: > 0 } title)
        {
            _known[id] = title;
            return title.Name;
        }
        _missing.Enqueue(id);
        return null;
    }

    private ItemTitle? ReadTitle(HeroItemDataAsset asset)
    {
        string? display = null;
        try
        {
            display = asset.GetName();
            var message = asset.ItemNameMsg;
            if (message == null && asset.ItemNameMsgRef is { IsSet: true } reference)
                message = reference.Load();
            if (message != null)
            {
                var english = message.English;
                if (string.IsNullOrWhiteSpace(display)) display = english;
                return ItemTitle.Create(display ?? "", english, message.Russian,
                    message.French, message.Italian, message.German, message.Spanish,
                    message.BrazilianPortuguese, message.Polish, message.Japanese,
                    message.Korean, message.SimplifiedChinese, message.TraditionalChinese);
            }
        }
        catch (Exception error) { Report(error); }
        return string.IsNullOrWhiteSpace(display) ? null : new ItemTitle(display.Trim(), "");
    }

    internal Snapshot Apply(Snapshot snapshot)
    {
        var items = snapshot.Items.Select(row => _known.TryGetValue(row.Id, out var title)
            ? title.Apply(row) : row).ToArray();
        if (items.Length != 0 && items[0].Count == null)
            items = items.OrderBy(row => row.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(row => row.Id).ToArray();
        return snapshot with { Items = items };
    }

    internal void Advance(bool scanComplete)
    {
        if (Remaining == 0 || GameView.Ready() == null) return;
        var context = GameCore.AssetCtx?.TryCast<RuntimeAssetResolutionContext>();
        if (context == null) return;
        long deadline = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 1000;
        int requests = Math.Min(64, _missing.Count);
        int retries = Math.Min(32, _pending.Count);
        // Interleave requests and retries. Never retry a new request in the same update.
        for (int i = 0; i < Math.Max(requests, retries); i++)
        {
            if (i < requests) Resolve(context, _missing.Dequeue(), true);
            if (i < retries) Resolve(context, _pending.Dequeue(), false);
            if (Stopwatch.GetTimestamp() >= deadline) break;
        }
        if (!scanComplete || _missing.Count > 0) return;
        if (_deadline == 0) _deadline = Environment.TickCount64 + 3000;
        if (_pending.Count != 0 && Environment.TickCount64 < _deadline) return;
        MelonLogger.Msg($"module=names cached={_known.Count} unresolved={_pending.Count}");
        _pending.Clear();
    }

    private void Resolve(RuntimeAssetResolutionContext context, long value, bool request)
    {
        try
        {
            var id = new AssetGuid { Value = value };
            if (!context.TryFindWrapperImpl(id, out var wrapper, request) || wrapper == null)
            {
                _pending.Enqueue(value);
                return;
            }
            var title = wrapper.TryCast<HeroItemDataAsset>() is { } asset ? ReadTitle(asset) : null;
            if (title != null && title.Name.Length > 0) _known[value] = title;
            else if (!string.IsNullOrWhiteSpace(wrapper.name)) _known[value] = new ItemTitle(wrapper.name.Trim(), "");
        }
        catch (Exception error) { Report(error); }
    }

    private void Report(Exception error)
    {
        if (!_reported) MelonLogger.Warning($"module=names error={error}");
        _reported = true;
    }
}
