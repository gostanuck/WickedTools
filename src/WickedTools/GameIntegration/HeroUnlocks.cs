using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.GameIntegration;

internal static class HeroUnlocks
{
    private static bool _reported;
    private static volatile bool _upgradeFailed, _learnFailed;
    internal static bool CanUpgrade => !_upgradeFailed;
    internal static bool CanLearn => !_learnFailed;

    internal static HeroInventoryComponent InventoryOf(Frame f,EntityRef hero) =>
        ComponentReader.Copy(f,hero,HeroInventoryComponent.SIZE,p=>new HeroInventoryComponent(p))
            ?? throw new InvalidOperationException("Missing hero inventory");

    private static AssetRefRecipeItemData Recipe(long id) => new() { Id=new AssetGuid {Value=id} };
    internal static bool Known(Frame f,EntityRef hero,long id) => InventoryOf(f,hero).HasLearnedRecipe(f,Recipe(id));
    private static bool Alive(Frame f,EntityRef hero) =>
        ComponentReader.Copy(f,hero,HealthComponent.SIZE,p=>new HealthComponent(p)) is { } health && !health.IsDead;

    internal static RecipeBook? ReadRecipes(LocalTarget? owner,long[] ids)
    {
        if (owner==null || ids.Length==0) return null;
        try
        {
            if (GameView.Ready() is not { } view || GameView.Verified(view) is not { } f ||
                !StackQueue.TryHero(f,owner.Value,out var hero)) return null;
            var inventory=InventoryOf(f,hero);
            return RecipeBook.Read(ids,id=>inventory.HasLearnedRecipe(f,Recipe(id)));
        }
        catch (Exception e) { Report(e); return null; }
    }

    private static void Report(Exception e)
    {
        if (!_reported) MelonLogger.Warning($"module=unlocks read={e}");
        _reported=true;
    }

    // The component's KnownItems is a Quantum list handle. The game's LearnRecipe
    // updates that list. Re-read the component from the frame to verify each change.
    internal static string Learn(Frame f,LocalTarget owner,long[] ids,int start,int end,
        ref int learned,ref int skipped,out bool success)
    {
        success=false;
        bool writing=false;
        try
        {
            if (_learnFailed || !StackQueue.TryHero(f,owner,out var hero) || !Alive(f,hero)) return L.CharacterUnavailable;
            var inventory=InventoryOf(f,hero);
            for (int i=start;i<end;i++)
            {
                var recipe=Recipe(ids[i]);
                if (!recipe.Id.IsValid || f.FindAsset<HeroItemData>(recipe.Id)?.TryCast<RecipeItemData>() is not { } data ||
                    data.Guid.Value!=ids[i])
                {
                    skipped++;
                    MelonLogger.Warning($"module=recipes unavailable={ids[i]}");
                    continue;
                }
                if (inventory.HasLearnedRecipe(f,recipe)) continue;
                // A definition without a crafting result cannot add anything to KnownItems.
                if (InventoryAPI.GetCraftableItemsFromRecipe(f,data) is not {Length:>0})
                {
                    skipped++;
                    MelonLogger.Warning($"module=recipes noCraftable={ids[i]}");
                    continue;
                }
                writing=true;
                inventory.LearnRecipe(f,recipe);
                inventory=InventoryOf(f,hero);
                if (!inventory.HasLearnedRecipe(f,recipe))
                    throw new InvalidOperationException($"Recipe not learned: {ids[i]}");
                writing=false;
                learned++;
            }
            success=true;
            return $"{L.Learned}   {learned}";
        }
        catch (Exception e)
        {
            if (writing) _learnFailed=true;
            MelonLogger.Error($"module=recipes learned={learned} error={e}");
            return writing ? L.Unconfirmed : L.HeroCheckFailed;
        }
    }

    private static readonly (HeroUpgrade Kind,InventoryCategory Bag,EquipmentSlot Slot)[] Rewards =
    {
        (HeroUpgrade.Gear,InventoryCategory.Gear,EquipmentSlot.None),
        (HeroUpgrade.Items,InventoryCategory.Items,EquipmentSlot.None),
        (HeroUpgrade.Resources,InventoryCategory.Resources,EquipmentSlot.None),
        (HeroUpgrade.Food,InventoryCategory.Food,EquipmentSlot.None),
        (HeroUpgrade.Misc,InventoryCategory.Misc,EquipmentSlot.None),
        (HeroUpgrade.MainHand,InventoryCategory.None,EquipmentSlot.RightHand1),
        (HeroUpgrade.OffHand,InventoryCategory.None,EquipmentSlot.LeftHand1),
        (HeroUpgrade.Rings,InventoryCategory.None,EquipmentSlot.Ring1),
        (HeroUpgrade.Tools,InventoryCategory.None,EquipmentSlot.ToolItem1),
        (HeroUpgrade.Utility,InventoryCategory.None,EquipmentSlot.None),
        (HeroUpgrade.Hunger,InventoryCategory.None,EquipmentSlot.None)
    };

    internal static UpgradeState[] ReadUpgrades(Frame f,EntityRef hero,Capacity[]? capacities=null)
    {
        var result=new List<UpgradeState>();
        try
        {
            capacities??=EquipmentReader.ReadCapacity(f,hero);
            foreach (var (kind,bag,_) in Rewards)
            {
                if (bag==InventoryCategory.None) continue;
                int start=bag switch
                {
                    InventoryCategory.Gear=>Constants.StartingGearCategorySlotsCount,
                    InventoryCategory.Items=>Constants.StartingItemsCategorySlotsCount,
                    InventoryCategory.Resources=>Constants.StartingResourcesCategorySlotsCount,
                    InventoryCategory.Food=>Constants.StartingFoodCategorySlotsCount,
                    InventoryCategory.Misc=>Constants.StartingMiscCategorySlotsCount,
                    _=>throw new ArgumentOutOfRangeException()
                };
                if (capacities.FirstOrDefault(c=>c.Category==bag.ToString()) is {Max:>0} capacity && capacity.Max>=start)
                    result.Add(new(kind,capacity.Max,Constants.MaxInventorySlots,true,start,UpgradeState.BagStep,
                        capacity.Used,Blocked:!capacity.CanShrink));
            }
        }
        catch (Exception e) { Report(e); }
        try
        {
            if (ComponentReader.Read<EquipmentComponent>(f,hero,out var e))
            {
                void Add(HeroUpgrade kind,int count,int start,int max,int active=-1)
                {
                    bool blocked=false;
                    if (count>start && count<=max)
                    {
                        var first=Rewards.Single(x=>x.Kind==kind).Slot;
                        var last=first+(count-1);
                        try { blocked=active==count-1 || e.GetItemEntityInSlot(f,last,true).IsValid; }
                        catch (Exception error) { Report(error); blocked=true; }
                    }
                    result.Add(new(kind,count,max,true,start,1,Blocked:blocked));
                }
                Add(HeroUpgrade.MainHand,e.UnlockedMainhandSlots,Constants.StartingMainHandSlots,Constants.MaxRightHandItems,e.CurrentRightHandItemIndex);
                Add(HeroUpgrade.OffHand,e.UnlockedOffhandSlots,Constants.StartingOffHandSlots,Constants.MaxLeftHandItems,e.CurrentLeftHandItemIndex);
                Add(HeroUpgrade.Rings,e.UnlockedRingSlots,Constants.StartingRingSlots,Constants.MaxRingItems);
                Add(HeroUpgrade.Tools,e.UnlockedToolSlots,Constants.StartingToolSlots,Constants.MaxToolItems);
            }
        }
        catch (Exception e) { Report(e); }
        try
        {
            if (ComponentReader.Read<HungerComponent>(f,hero,out var hunger))
            {
                long step=0;
                try
                {
                    var balance=BalanceConfigAccess.BalanceConfigData.Get(f.Cast<IAssetResolutionContext>());
                    step=balance?.Hunger.HungerCapacityPerUpgrade.RawValue ?? 0;
                }
                catch (Exception e) { Report(e); }
                result.Add(new(HeroUpgrade.Hunger,hunger.UnlockedHungerCapacity.RawValue,null,
                    HungerAPI.CanIncreaseHungerCapacity(f,hero),Step:step,
                    Blocked:hunger.Hunger.RawValue>hunger.MaxHunger.RawValue-step));
            }
        }
        catch (Exception e) { Report(e); }
        try
        {
            var slots=HeroRunes.Read(f,hero);
            int last=Array.FindLastIndex(slots,s=>s.Unlocked);
            int start=Constants.StartingUtilitySlotsCount;
            result.Add(new(HeroUpgrade.Utility,slots.Count(s=>s.Unlocked),slots.Length,
                !RunesAPI.Utility.AllSlotsUnlocked(f,hero),start,1,
                Blocked:last<start || slots[last].Fixed || slots[last].Id!=0,RuneIndex:last));
        }
        catch (Exception e) { Report(e); }
        return result.ToArray();
    }

    internal static string Upgrade(Frame f,LocalTarget owner,UpgradeState before,bool remove,out bool success)
    {
        success=false;
        bool writing=false;
        try
        {
            if (_upgradeFailed || !StackQueue.TryHero(f,owner,out var hero) || !Alive(f,hero)) return L.CharacterUnavailable;
            if (!(remove ? before.CanRemove : before.CanUpgrade) || !ReadUpgrades(f,hero).Contains(before))
                return L.CharacterChanged;
            var (_,bag,slot)=Rewards.Single(x=>x.Kind==before.Kind);
            if (remove)
            {
                writing=true;
                if (!RemoveUpgrade(f,hero,before,bag)) return L.CharacterChanged;
                success=true;
                return ChangeLabel(before,before.Value-before.Step);
            }
            var command=new GrantPlagueIchorRewardPlayerCommand
            {
                Data=new GrantPlagueIchorRewardData
                {
                    RewardType=before.Kind switch
                    {
                        HeroUpgrade.Utility=>PlagueIchorRewardType.UtilitySlot,
                        HeroUpgrade.Hunger=>PlagueIchorRewardType.HungerCapacity,
                        _ when slot!=EquipmentSlot.None=>PlagueIchorRewardType.EquipmentSlot,
                        _=>PlagueIchorRewardType.Inventory
                    },
                    InventoryCategory=bag,EquipmentSlot=slot,RequireItem=default
                }
            };
            CommandProcessingSystem? processor=null;
            foreach (var system in f.SystemsAll)
            {
                processor=system?.TryCast<CommandProcessingSystem>();
                if (processor!=null) break;
            }
            if (processor==null) return L.CharacterUnavailable;
            // Use the game's zero-based conversion, not the raw PlayerRef storage index.
            int player=f.Game.Session.LocalPlayers[0];
            writing=true;
            processor.ExecuteGrantPlagueIchorRewardPlayerCommand(f,player,command);
            var after=ReadUpgrades(f,hero).SingleOrDefault(x=>x.Kind==before.Kind);
            if (before==after) return L.UpgradeDenied;
            if (!before.Confirms(after)) throw new InvalidOperationException($"Unconfirmed upgrade: {before} -> {after}");
            success=true;
            return ChangeLabel(before,after!.Value);
        }
        catch (Exception e)
        {
            if (writing) _upgradeFailed=true;
            MelonLogger.Error($"module=ichor reward={before.Kind} remove={remove} error={e}");
            return writing ? L.Unconfirmed : L.HeroCheckFailed;
        }
    }

    private static string ChangeLabel(UpgradeState before,long after)
    {
        string Value(long n)=>before.Kind==HeroUpgrade.Hunger ? HeroReader.Display(n) : n.ToString();
        return $"{before.Name}   {Value(before.Value)} → {Value(after)}";
    }

    // Only called on the verified local tick after matching the full snapshot,
    // including bag occupancy, active hand and the last unlocked rune.
    private static bool RemoveUpgrade(Frame f,EntityRef hero,UpgradeState before,InventoryCategory bag)
    {
        long next=before.Value-before.Step;
        Action apply,restore;
        if (before.IsBag)
        {
            if (!EquipmentReader.ReadBags(f,hero,out var entity,out var original)) return false;
            var candidate=original;
            var limits=EquipmentReader.BagLimits(ref candidate);
            if (limits[(int)bag]!=before.Value) return false;
            limits[(int)bag]=checked((int)next);
            apply=()=>ComponentReader.Set(f,entity,candidate);
            restore=()=>ComponentReader.Set(f,entity,original);
        }
        else if (before.Kind==HeroUpgrade.Utility)
        {
            apply=()=>RunesAPI.Utility.LockSlot(f,hero,before.RuneIndex);
            restore=()=>RunesAPI.Utility.UnlockSlot(f,hero,before.RuneIndex);
        }
        else if (before.Kind==HeroUpgrade.Hunger)
        {
            if (!ComponentReader.Read<HungerComponent>(f,hero,out var original)) return false;
            var candidate=original;
            candidate.UnlockedHungerCapacity.RawValue=next;
            apply=()=>
            {
                ComponentReader.Set(f,hero,candidate);
                HungerSystem.UpdateHungerCapacity(f,hero);
            };
            restore=()=>ComponentReader.Set(f,hero,original);
        }
        else
        {
            if (!ComponentReader.Read<EquipmentComponent>(f,hero,out var original)) return false;
            var candidate=original;
            int count=checked((int)next);
            switch (before.Kind)
            {
                case HeroUpgrade.MainHand: candidate.UnlockedMainhandSlots=count; break;
                case HeroUpgrade.OffHand: candidate.UnlockedOffhandSlots=count; break;
                case HeroUpgrade.Rings: candidate.UnlockedRingSlots=count; break;
                case HeroUpgrade.Tools: candidate.UnlockedToolSlots=count; break;
                default: return false;
            }
            apply=()=>ComponentReader.Set(f,hero,candidate);
            restore=()=>ComponentReader.Set(f,hero,original);
        }

        bool confirmed=false;
        try
        {
            apply();
            var after=ReadUpgrades(f,hero).SingleOrDefault(x=>x.Kind==before.Kind);
            if (!before.ConfirmsRemoval(after))
                throw new InvalidOperationException($"Unconfirmed removal: {before} -> {after}");
            if (before.IsBag) f.Events.OnInventoryUpdate(hero);
            confirmed=true;
            return true;
        }
        finally
        {
            if (!confirmed)
            {
                restore();
                if (!ReadUpgrades(f,hero).Contains(before))
                    throw new InvalidOperationException($"Could not restore {before.Kind}");
            }
        }
    }
}
