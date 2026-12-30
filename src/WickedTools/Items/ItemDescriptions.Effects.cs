using Il2Cpp;
using Math=System.Math;
using Il2CppMoon.Forsaken;
using Il2CppQuantum;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;
using GameCore=Il2CppMoon.Forsaken.Core;
using Effects=Il2CppQuantum.EnchantmentsAPI;
using static WickedTools.Core.EffectDescription;

namespace WickedTools.Items;

internal sealed partial class ItemDescriptions
{
    private readonly Dictionary<(long,ulong,short,bool),EffectText> _effects=new();
    private static string Resolve(IDescriptionDataProvider provider,IAssetResolutionContext ctx,
        ScalingMeta scale,bool ranges) => BrowseLabels.Plain(DescriptionDataProviderExtensions.ResolveDescription(
            provider,ctx,scale,ranges,null,new Il2CppSystem.Nullable<Language>()),360);

    private static string Localized(DescriptionData? data) => data is { IsPlaceholder:false,IsDescriptionValid:true }
        ? BrowseLabels.Plain(data.Description?.Moon_Forsaken_ILocalizedMessage_GetLocalizedText(""),360) : "";

    internal EffectText Effect(long id,Affix? actual=null)
    {
        var key=(id,actual?.Quality??0,actual?.Exalt??0,actual!=null);
        if (_effects.TryGetValue(key,out var result)) return result;
        string name=$"{L.Effect} #{id}",text="",keywords="";
        bool visible=false,trait=false;
        string changes="";
        try
        {
            var ctx=GameCore.AssetCtx?.TryCast<RuntimeAssetResolutionContext>();
            var guid=new AssetGuid {Value=id};
            if (ctx==null || !guid.IsValid) return new(name,false,name,ctx==null);
            var fallback=BrowseLabels.Plain(ctx.FindName(guid),130);
            if (Usable(fallback)) name=fallback;
            if (!ctx.TryFindWrapperImpl(guid,out var asset,true) ||
                asset?.TryCast<EnchantmentDataAsset>() is not { } wrapper) return new(name,false,name,true);
            visible=!wrapper.Hidden;
            var resolver=ctx.Cast<IAssetResolutionContext>();
            var reference=new AssetRefEnchantmentData { Id=guid };
            var data=reference.Get(resolver);
            if (data!=null && data.Guid.Value==id)
            {
                ScalingMeta Scale() => actual==null ? ScalingDataUtility.GetScalingData(data,resolver) :
                    ScalingDataUtility.GetScalingData(new Enchantment
                        { Asset=reference,Quality=actual.Quality,ExaltStacks=actual.Exalt },resolver);
                trait=data.Type==EnchantmentType.Trait;
                if (trait)
                {
                    try { changes=name=="regular" ? L.NoTraitChanges : TraitChanges(data,resolver,Scale()); }
                    catch (Exception ex) { Warn(ex); }
                }
                void ResolveFrom(IDescriptionDataProvider? source)
                {
                    if (source==null || Usable(text,name)) return;
                    try
                    {
                        text=Resolve(source,resolver,Scale(),actual==null);
                    }
                    catch (Exception ex) { Warn(ex); }
                    if (Usable(text,name)) return;
                    try
                    {
                        text=BrowseLabels.Plain(DescriptionDataProviderExtensions.ResolveDescription(
                            source,resolver,true,null,new Il2CppSystem.Nullable<Language>()),360);
                    }
                    catch (Exception ex) { Warn(ex); }
                }
                ResolveFrom(wrapper.TryCast<IDescriptionDataProvider>());
                var mod=data.ModifierDataRef.Id;
                if (mod.IsValid && ctx.TryFindWrapperImpl(mod,out var assetMod,true) &&
                    assetMod?.TryCast<ModifierDataAsset>() is { } modifier)
                {
                    ResolveFrom(modifier.TryCast<IDescriptionDataProvider>());
                    if (!Usable(text,name)) text=Localized(modifier.DescriptionData);
                    var words=modifier.KeywordDataAssets;
                    var help=new List<string>();
                    for (int i=0;i<Math.Min(words?.Count??0,3);i++)
                    {
                        var word=words![i]?.Data;
                        if (word?.DescriptionText==null) continue;
                        string description=BrowseLabels.Plain(word.DescriptionText.Moon_Forsaken_ILocalizedMessage_GetLocalizedText(""),180);
                        if (!Usable(description)) continue;
                        string title=BrowseLabels.Plain(word.NameText?.Moon_Forsaken_ILocalizedMessage_GetLocalizedText(""),55);
                        help.Add(Usable(title) ? title+"  ·  "+description : description);
                    }
                    keywords=string.Join("   ",help.Distinct());
                }
                if (!Usable(text,name))
                    text=Localized(wrapper.Moon_Forsaken_IDescriptionDataProvider_GetData(resolver));
            }
        }
        catch (Exception error) { Warn(error); }
        if (_effects.Count>1024) _effects.Clear();
        if (!Usable(text,name)) text="";
        if (trait)
        {
            var info=EffectText.ForTrait(name,text,changes,visible,keywords);
            if (changes!="" && text!="") _effects[key]=info;
            return info;
        }
        if (text=="" && keywords!="") return new(keywords,visible,name,KeywordOnly:true);
        if (text=="") return new(name,visible,name);
        return _effects[key]=new(text,visible,name,Keywords:keywords);
    }

    internal string AffixLabel(Affix a) => Effect(a.Id,a).Summary;
    private static Affix LiveEffect(Enchantment e) => new(e.Asset.Id.Value,-1,false,e.Quality,e.ExaltStacks);

    // The item description is lore. Fixed bonuses and tradeoffs are separate enchantments.
    private ItemEffect[] FixedEffects(HeroItemData item,RuntimeAssetResolutionContext context)
    {
        if (item.UniqueItemConfig?.UniqueEnchantments?.m_list is not { } list || list.Count==0)
            return Array.Empty<ItemEffect>();
        var ctx=context.Cast<IAssetResolutionContext>();
        var result=new List<ItemEffect>();
        for (int i=0;i<list.Count;i++)
        {
            try
            {
                if (list[i]?.Enchantment is not { } reference || !reference.Id.IsValid) continue;
                var id=reference.Id.Value;
                result.Add(DescribeEnchantment(id,() =>
                {
                    var data=reference.Get(ctx);
                    if (data==null || data.Guid.Value!=id) return null;
                    var scale=ScalingDataUtility.GetScalingData(data,ctx);
                    return EnchantmentDescriptionExtension.GetDescription(ctx,data,scale,true,false);
                }));
            }
            catch (Exception error)
            {
                Warn(error);
                _waitingForEffect=true;
                result.Add(new(0,L.NoBonus,Pending:true));
            }
        }
        return result.ToArray();
    }

    private ItemEffect DescribeEnchantment(long id,Func<EnchantmentDescriptionPiece?> describe,Affix? actual=null)
    {
        bool beneficial=true;
        try
        {
            if (describe() is { } piece)
            {
                beneficial=piece.IsBeneficial;
                var text=BrowseLabels.Plain(piece.Description,360);
                if (Usable(text)) return new(id,text,beneficial);
            }
        }
        catch (Exception error) { Warn(error); }
        var fallback=Effect(id,actual);
        if (!fallback.KeywordOnly && Usable(fallback.Text,fallback.Name))
            return new(id,fallback.Text,beneficial);
        if (actual==null && fallback.Loading) _waitingForEffect=true;
        return new(id,L.NoBonus,beneficial,Pending:fallback.Loading);
    }

    private string[] GemUses(EnchantGemItemData gem,IAssetResolutionContext ctx)
    {
        var uses=new List<string>();
        if (!gem.HasEnchantData()) return Array.Empty<string>();
        foreach (var (type,label) in new[] { (SecondaryItemType.OneHandedWeapon,L.Weapons),
            (SecondaryItemType.Shield,L.Shield),(SecondaryItemType.OffhandWeapon,L.Offhand),(SecondaryItemType.Orb,L.Orbs),
            (SecondaryItemType.BodyArmor,L.Chest),(SecondaryItemType.HeadGear,L.Head),
            (SecondaryItemType.Pants,L.Leggings),(SecondaryItemType.Gloves,L.Gloves) })
        {
            var reference=gem.GetEnchantForItemType(type);
            if (!reference.Id.IsValid || GemEffects.ModifierCount(ctx,reference) is not >0) continue;
            var info=Effect(reference.Id.Value);
            if (info.Loading) _waitingForEffect=true;
            var bonus=GemText("",info.Text,info.Name,info.KeywordOnly);
            if (bonus!="") uses.Add($"{label}  ·  {bonus}");
        }
        return uses.ToArray();
    }

    internal string DescribeGem(Frame f,EntityRef e,AssetRefEnchantmentData effect,out string effectName,Enchantment? installed=null)
    {
        string contextual="";
        try
        {
            // Use the game's item-aware scaling, including the actual roll for a filled socket.
            if (installed is { } live)
                contextual=BrowseLabels.Plain(EnchantmentDescriptionExtension.GetDescription(live,f,e,false).Description,360);
            else if (effect.Get(f.Cast<IAssetResolutionContext>()) is { } data && data.Guid.Value==effect.Id.Value)
                contextual=BrowseLabels.Plain(EnchantmentDescriptionExtension.GetDescription(data,f,e,true).Description,360);
        }
        catch (Exception error) { Warn(error); }
        var info=Effect(effect.Id.Value,installed is { } actual ? LiveEffect(actual) : null);
        effectName=info.Name;
        return GemText(contextual,info.Text,info.Name,info.KeywordOnly);
    }

    private string InstalledGem(Frame f,EntityRef e,Enchantment enchantment)
    {
        if (GemEffects.ModifierCount(f.Cast<IAssetResolutionContext>(),enchantment.Asset)==0)
            return L.GemNoEffect;
        var bonus=DescribeGem(f,e,enchantment.Asset,out _,enchantment);
        return bonus!="" ? bonus : L.NoBonus;
    }

    internal string GemBonus(ItemRevision target,long id,int slot)
    {
        string unknown=L.NoBonus;
        try
        {
            var k=target.Key;
            var e=new EntityRef { Index=k.Item.Index,Version=k.Item.Version };
            if (GameView.Ready() is not { } view || GameView.Verified(view) is not { } f ||
                !StackQueue.TryHero(f,new(k.Session,k.Player,k.Hero),out _) ||
                !ComponentReader.Read<ItemComponent>(f,e,out var item) || item.Data.Id.Value!=target.Id ||
                InventoryReader.Identity(InventoryAPI.GetInventoryOwner(f,e))!=k.Hero) return unknown;
            if (slot>=0 && slot<Effects.GetGemSlotCount(f,e) && Effects.TryGetGemAtIndex(f,e,slot,out var gem) && gem.GemRef.Id.Value==id &&
                    gem.Enchantment.Asset.Id.IsValid)
                    return InstalledGem(f,e,gem.Enchantment);
            return unknown;
        }
        catch (Exception error) { Warn(error); return unknown; }
    }

    private static (ItemStatType Stat,string Name)[] Stats => new (ItemStatType Stat,string Name)[]
    {
        (ItemStatType.Damage,L.Damage),(ItemStatType.Armor,L.Armor),(ItemStatType.ShieldArmor,L.Block),
        (ItemStatType.Weight,L.Weight),(ItemStatType.PoiseDefense,L.Poise),
        (ItemStatType.PoiseDamage,L.PoiseDamage),(ItemStatType.StaggerDamage,L.Stagger),
        (ItemStatType.AttackStaminaCost,L.StaminaCost),(ItemStatType.FocusGainOnHit,L.FocusOnHit),
        (ItemStatType.CriticalChance,L.CritChance),(ItemStatType.CriticalDamage,L.CritDamage)
    };

    private static (string Requirements,string BaseStats) DefinitionStats(RuntimeAssetResolutionContext ctx,
        EquippableItemData gear)
    {
        var resolver=ctx.Cast<IAssetResolutionContext>();
        var requirements=StatsSystem.Items.GetRequirementsAtDropLevel(resolver,gear);
        var values=RequirementText(requirements);
        var stats=new List<string>();
        var mask=gear.BaseAttributes;
        for (int i=0;i<L.AttributeCount;i++)
            if (((int)mask & (1<<i))!=0) stats.Add(L.AttributeName(i));
        return (values,string.Join("   ·   ",stats));
    }

    private static string RequirementText(AttributeMap<int>? requirements)
    {
        var values=new List<string>();
        if (requirements!=null)
            for (int i=0;i<L.AttributeCount;i++)
            {
                int cost=requirements[(AttributeType)i];
                if (cost>0) values.Add($"{L.AttributeName(i)} {cost}");
            }
        return string.Join("   ·   ",values);
    }

    private ItemRow? _lastRow;
    private (string Stats,ItemEffect[] Effects,string Requirements) _lastRead;
    internal (string Stats,ItemEffect[] Effects,string Requirements) Instance(ItemRow row,ItemRow[] catalog)
    {
        if (ReferenceEquals(_lastRow,row)) return _lastRead;
        _lastRead=ReadInstance(row,catalog);
        // A wrapper can still be loading on the first hover.
        _lastRow=_lastRead.Effects.Any(effect=>effect.Pending) ? null : row;
        return _lastRead;
    }

    private unsafe (string Stats,ItemEffect[] Effects,string Requirements) ReadInstance(ItemRow row,ItemRow[] catalog)
    {
        string requirements="";
        var lines=new List<ItemEffect>();
        var stats=new List<string>();
        try
        {
            if (row.Instance is not { } key || GameView.Ready() is not { } view ||
                GameView.Verified(view) is not { } f) return ("",Array.Empty<ItemEffect>(),"");
            var e=new EntityRef { Index=key.Index,Version=key.Version };
            if (!f.Exists(e) || ItemsAPI.GetOldData(f,e)?.Guid.Value!=row.Id) return ("",Array.Empty<ItemEffect>(),"");
            bool enchanted=ComponentReader.Has<ItemEnchantmentComponent>(f,e);
            if (!enchanted && row.Category!="Gear" && !row.ShowsEnchantments)
                return ("",Array.Empty<ItemEffect>(),"");
            if (ItemsAPI.GetOldData(f,e)?.TryCast<EquippableItemData>()!=null &&
                ComponentReader.Read<ItemComponent>(f,e,out var item))
            {
                var req=StatsSystem.Items.GetRequirements(f.Cast<IAssetResolutionContext>(),&item);
                requirements=RequirementText(req);
            }
            var bytes=ComponentReader.ReadBuffer<ItemStatsComponent>(f,e,ItemStatsComponent.SIZE);
            if (bytes!=null)
            {
                fixed (byte* buffer=bytes)
                    foreach (var (stat,title) in Stats)
                    {
                        var v=((ItemStatsComponent*)buffer)->GetStat(stat,default);
                        if (v.RawValue!=0) stats.Add($"{title} {v.AsDouble:0.##}");
                    }
            }
            if (enchanted)
            {
                if (Effects.TryGetTrait(f,e,out var trait) && trait.Asset.Id.IsValid)
                    lines.Add(new(trait.Asset.Id.Value,$"{L.Trait}  ·  "+AffixLabel(LiveEffect(trait)),FromTraitOrGem:true));
                int count=Math.Clamp(Effects.GetEnchantmentCount(f,e),0,16);
                for (int i=0;i<count;i++)
                    if (Effects.TryGetEnchantmentAtIndex(f,e,i,out var a) && a.Asset.Id.IsValid)
                    {
                        var effect=DescribeEnchantment(a.Asset.Id.Value,()=>EnchantmentDescriptionExtension.GetDescription(a,f,e,false),LiveEffect(a));
                        try
                        {
                            int quality=Effects.GetEnchantmentQualityPercent(f,e,i);
                            if (quality>=0) effect=effect with { Quality=quality };
                        }
                        catch (Exception error) { Warn(error); }
                        lines.Add(effect);
                    }
                int slots=Math.Clamp(Effects.GetGemSlotCount(f,e),0,16);
                for (int i=0;i<slots;i++)
                    if (Effects.TryGetGemAtIndex(f,e,i,out var g) && g.GemRef.Id.IsValid && g.Enchantment.Asset.Id.IsValid)
                    {
                        var name=catalog.FirstOrDefault(v=>v.Id==g.GemRef.Id.Value)?.Name ?? $"{L.Socket} {i+1}";
                        lines.Add(new(g.GemRef.Id.Value,$"{name}  ·  {InstalledGem(f,e,g.Enchantment)}",FromTraitOrGem:true));
                    }
            }
        }
        catch (Exception error) { Warn(error); }
        return (string.Join("   ·   ",stats),lines.ToArray(),requirements);
    }
}
