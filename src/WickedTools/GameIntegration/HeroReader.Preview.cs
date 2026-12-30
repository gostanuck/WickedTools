using Il2CppPhoton.Deterministic;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.GameIntegration;

internal static partial class HeroReader
{
    private static bool _previewWarning, _gearWarning;

    // Only detached values cross the view boundary. Never publish a draft to the simulation.
    internal static unsafe HeroPreview? Preview(Snapshot snapshot,int[] delta)
    {
        try
        {
            if (snapshot.Hero is not { } h || GameView.Ready() is not { } view ||
                GameView.Verified(view) is not { } f || view.GetQtnGameView() is not { } game ||
                game.IsDisposed() || !view.Players.Item2.TryGetLocalPlayerRef(game,out var player) ||
                !game.IsLocalPlayer(player)) return null;
            var hero=f.GetPlayerHero(player);
            if (!hero.IsValid || !ComponentReader.Read<AttributeComponent>(f,hero,out var original) ||
                !Values(original).SequenceEqual(h.Attributes) || original.UnspentPoints!=h.Points ||
                ComponentReader.ReadBuffer<StatsComponent>(f,hero,StatsComponent.SIZE) is not { } buffer) return null;

            HeroValues current;
            fixed (byte* bytes=buffer)
            {
                var stats=(StatsComponent*)bytes;
                current=ReadValues(f,key=>stats->GetStat(f,hero,key,default),
                    HeroStatsAPI.GetEquipmentWeightClass(f,hero).Item1);
            }
            bool changed=delta.Any(x=>x!=0);
            var candidate=original;
            if (changed)
            {
                if (HeroEdits.IsRedistribution(delta))
                {
                    if (!PrepareAllocation(original,h,delta,out candidate)) return null;
                }
                else if (!h.CanSpend(delta) || !candidate.TrySpentPointsOnAttributes(Allocation(delta)) ||
                    !HeroEdits.Matches(h,delta,Values(candidate),candidate.UnspentPoints)) return null;
            }
            HeroValues? projected=current;
            if (changed)
            {
                try
                {
                    projected=ProjectedValues(f,hero,candidate);
                }
                catch (Exception error) { WarnPreview(error); projected=null; }
            }
            var gear=new List<GearScaling>();
            var main=InventoryReader.Identity(EquipmentAPI.GetEquippedMainhand(f,hero));
            foreach (var row in snapshot.Items.Where(x=>x.Equipped && x.Category=="Gear" && x.Instance!=null)
                         .OrderByDescending(x=>x.Instance==main).ThenByDescending(x=>x.Type.Contains("Weapon")))
            {
                try
                {
                    if (ReadScaling(f,hero,row,original,candidate,changed) is { } item) gear.Add(item);
                }
                catch (Exception error) { WarnScaling(error); }
            }
            return new(current,projected,gear.ToArray());
        }
        catch (Exception error) { WarnPreview(error); return null; }
    }

    private static void WarnPreview(Exception error)
    {
        if (!_previewWarning) MelonLogger.Warning($"module=hero preview={error.Message}");
        _previewWarning=true;
    }

    private static void WarnScaling(Exception error)
    {
        if (!_gearWarning) MelonLogger.Warning($"module=hero scaling={error.Message}");
        _gearWarning=true;
    }

    private static unsafe HeroValues ProjectedValues(Frame f,EntityRef hero,AttributeComponent attributes)
    {
        StatsSystem.API.ExtractStatsWithAttributes(f,hero,&attributes,out var list);
        return ReadValues(f,key=>list.GetValueOrDefault(key).Value.Combine(),null);
    }

    private static HeroValues ReadValues(Frame f,Func<StatType,FP> read,WeightClass? current)
    {
        var weight=read(StatType.EquippedWeight);
        var capacity=read(StatType.EquipmentLoad);
        var health=read(StatType.MaxHealth);
        var stamina=read(StatType.MaxStamina);
        var focus=read(StatType.MaxFocus);
        if (capacity.RawValue<=0 || weight.RawValue<0 || health.RawValue<=0 || stamina.RawValue<=0 || focus.RawValue<0)
            throw new InvalidOperationException("Incomplete hero stats");
        var kind=current ?? StatsSystem.Balance.ResolveEquipmentWeightClass(f,weight/capacity).Item1;
        var load=new LoadReading(weight.AsDouble,capacity.AsDouble,kind switch
        {
            WeightClass.Fast=>LoadClass.Light, WeightClass.Normal=>LoadClass.Medium,
            WeightClass.Heavy=>LoadClass.Heavy, WeightClass.Encumbered=>LoadClass.Encumbered,
            _=>throw new InvalidOperationException("Unknown equipment class")
        });
        return new(health.AsDouble,stamina.AsDouble,focus.AsDouble,load);
    }

    private static unsafe GearScaling? ReadScaling(Frame f,EntityRef hero,ItemRow row,
        AttributeComponent original,AttributeComponent candidate,bool changed)
    {
        if (row.Instance is not { } id) return null;
        var entity=new EntityRef { Index=id.Index,Version=id.Version };
        if (!ComponentReader.Read<ItemComponent>(f,entity,out var item) || item.Data.Id.Value!=row.Id ||
            !EquipmentAPI.IsItemEquipped(f,hero,entity) ||
            ItemsAPI.GetOldData(f,entity)?.TryCast<EquippableItemData>() is not { } data) return null;
        int mask=(int)data.BaseAttributes;
        if (mask==0 && !row.Type.Contains("Weapon")) return null;
        var buffer=ComponentReader.ReadBuffer<ItemStatsComponent>(f,entity,ItemStatsComponent.SIZE);
        if (buffer==null) return new(row.Name,mask,"",null,null);
        ItemStatType key=ItemStatType.Damage;
        string name=L.Damage;
        FP live;
        fixed (byte* bytes=buffer)
        {
            var stats=(ItemStatsComponent*)bytes;
            if (stats->GetStat(key,default).RawValue==0)
            {
                if (stats->GetStat(ItemStatType.ShieldArmor,default).RawValue>0)
                    (key,name)=(ItemStatType.ShieldArmor,L.Block);
                else (key,name)=(ItemStatType.Armor,L.Armor);
            }
            live=stats->GetStat(key,default);
        }
        if (live.RawValue<=0) return new(row.Name,mask,"",null,null);
        double? next=live.AsDouble;
        if (changed)
        {
            try { next=ProjectedPower(f,hero,entity,item,buffer,key,live,original,candidate); }
            catch (Exception error) { WarnScaling(error); next=null; }
        }
        return new(row.Name,mask,name,live.AsDouble,next);
    }

    private static unsafe double? ProjectedPower(Frame f,EntityRef hero,EntityRef entity,ItemComponent item,
        byte[] buffer,ItemStatType key,FP live,AttributeComponent original,AttributeComponent candidate)
    {
        // Preserve the item's seed, upgrades, durability and rolls. Check the unmodified
        // result against the equipped instance before trusting the projected power.
        var effects=ComponentReader.ReadBuffer<ItemEnchantmentComponent>(f,entity,ItemEnchantmentComponent.SIZE);
        var durability=ComponentReader.ReadBuffer<DurabilityComponent>(f,entity,DurabilityComponent.SIZE);
        FP Power(ItemComponent copy,AttributeComponent owner)
        {
            fixed (byte* bytes=(byte[])buffer.Clone())
            fixed (byte* enchants=(byte[]?)effects?.Clone())
            fixed (byte* wear=(byte[]?)durability?.Clone())
            {
                var result=(ItemStatsComponent*)bytes;
                result->Clean();
                ItemStatsAPI.Initialize(f,hero,&copy,result,(ItemEnchantmentComponent*)enchants,
                    (DurabilityComponent*)wear,ItemStatsLayerFlags.All,&owner);
                return result->GetStat(key,default);
            }
        }
        return Power(item,original).RawValue==live.RawValue ? Power(item,candidate).AsDouble : null;
    }
}
