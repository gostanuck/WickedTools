using Il2Cpp;
using Il2CppQuantum;
using MelonLoader;
using UnityEngine;
using GameCore = Il2CppMoon.Forsaken.Core;

namespace WickedTools.Items;

internal sealed class ItemIcons
{
    private readonly Dictionary<long, Sprite> _cache = new();
    private readonly Queue<long> _insertionOrder = new();
    private bool _reported;

    internal Sprite? Get(long id)
    {
        if (_cache.TryGetValue(id, out var icon) && icon != null) return icon;
        try
        {
            var context = GameCore.AssetCtx?.TryCast<RuntimeAssetResolutionContext>();
            if (context != null && context.TryFindWrapperImpl(new AssetGuid { Value = id }, out var wrapper, false)
                && wrapper != null)
            {
                var item=wrapper.TryCast<HeroItemDataAsset>();
                var sprite=item!=null ? item.ItemIcon : wrapper.TryCast<EnchantmentDataAsset>()?.Icon;
                if (sprite == null && item!=null) sprite = item.ItemTexture;
                if (sprite == null) return null;
                // Evict one old icon instead of dropping the whole page at the limit.
                if (!_cache.ContainsKey(id))
                {
                    if (_cache.Count >= 128) _cache.Remove(_insertionOrder.Dequeue());
                    _insertionOrder.Enqueue(id);
                }
                return _cache[id] = sprite;
            }
        }
        catch (Exception error)
        {
            if (!_reported) MelonLogger.Warning($"module=icons error={error}");
            _reported = true;
        }
        return null;
    }

    internal void Clear()
    {
        _cache.Clear();
        _insertionOrder.Clear();
    }
}
