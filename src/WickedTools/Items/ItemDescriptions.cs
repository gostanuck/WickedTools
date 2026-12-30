using Il2Cpp;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using GameCore = Il2CppMoon.Forsaken.Core;

namespace WickedTools.Items;

internal sealed partial class ItemDescriptions
{
    private readonly Dictionary<long,ItemText> _cache = new();
    private bool _reported, _waitingForEffect;
    internal void Clear() { _cache.Clear(); _effects.Clear(); _lastRow=null; _lastRead=default; }

    // Shared by tooltips and the selected item in the editor. No game object survives this call.
    internal ItemText? Get(long id)
    {
        if (_cache.TryGetValue(id,out var cached)) return cached;
        _waitingForEffect=false;
        var key = new AssetGuid { Value=id };
        string description="", flavour="";
        int value=0, drop=0;
        string requirements="",stats="";
        string[] uses=Array.Empty<string>();
        ItemEffect[] fixedEffects=Array.Empty<ItemEffect>();
        try
        {
            var ctx = GameCore.AssetCtx?.TryCast<RuntimeAssetResolutionContext>();
            if (ctx == null) return null;
            if (ctx.m_assetByGuid.TryGetValue(key,out var asset) && asset?.TryCast<HeroItemData>() is { } data)
            {
                value = data.BaseItemValue;
                drop = data.DropLevel;
                // Cache by definition ID only. The UI decides whether the selected row
                // uses these enchantments, including gold instances of another rarity.
                try { fixedEffects=FixedEffects(data,ctx); }
                catch (Exception ex)
                {
                    Warn(ex);
                    _waitingForEffect=true;
                    fixedEffects=new[]{new ItemEffect(0,L.NoBonus,Pending:true)};
                }
                try
                {
                    if (data.TryCast<EnchantGemItemData>() is { } gem) uses=GemUses(gem,ctx.Cast<IAssetResolutionContext>());
                    if (data.TryCast<EquippableItemData>() is { } gear)
                        (requirements,stats)=DefinitionStats(ctx,gear);
                }
                catch (Exception ex) { Warn(ex); }
            }
            else _waitingForEffect=true;
            if (!ctx.TryFindWrapperImpl(key,out var wrapper,true) || wrapper == null ||
                wrapper.TryCast<HeroItemDataAsset>() is not { } item)
                return new("", "", value,drop,requirements,stats,uses,fixedEffects,Loading:true);
            try { description=BrowseLabels.Plain(item.GetDescription()); }
            catch (Exception ex) { Warn(ex); }
            try
            {
                if (item.TryCast<Il2CppMoon.Forsaken.IDescriptionDataProvider>() is { } provider &&
                    ctx.m_assetByGuid.TryGetValue(key,out var definition) &&
                    definition?.TryCast<HeroItemData>() is { } source)
                {
                    var resolver=ctx.Cast<IAssetResolutionContext>();
                    var text=Resolve(provider,resolver,ScalingDataUtility.GetScalingData(source,resolver),true);
                    if (EffectDescription.Usable(text) && (!EffectDescription.Usable(description) ||
                        text.Length>description.Length)) description=text;
                }
            }
            catch (Exception ex) { Warn(ex); }
            try
            {
                if (!EffectDescription.Usable(description) && item.TryCast<HeroRuneDataAsset>()!=null)
                    description=Localized(item.DescriptionData);
            }
            catch (Exception ex) { Warn(ex); }
            try { flavour=BrowseLabels.Plain(item.GetFlavourText(),150); }
            catch (Exception ex) { Warn(ex); }
        }
        catch (Exception ex) { Warn(ex); }
        if (_cache.Count >= 192) _cache.Clear();
        if (!EffectDescription.Usable(description)) description="";
        if (!EffectDescription.Usable(flavour,description)) flavour="";
        var result=new ItemText(description,flavour,value,drop,requirements,stats,uses,fixedEffects,_waitingForEffect);
        if (!result.Loading) _cache[id]=result;
        return result;
    }

    private void Warn(Exception error)
    {
        if (!_reported) MelonLogger.Warning($"module=tooltip error={error.Message}");
        _reported=true;
    }
}
