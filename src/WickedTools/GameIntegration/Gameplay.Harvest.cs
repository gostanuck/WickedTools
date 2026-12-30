using System.Globalization;
using Il2CppQuantum;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.GameIntegration;

internal static partial class Gameplay
{
    internal static bool PendingHarvest => _active?.Harvest.Pending == true;

    private static void OnHarvest(Frame __0,EntityRef __1,EntityRef __2,EntityRef __4,int __5,NewInventoryItemSource __6)
    {
        if (__6!=NewInventoryItemSource.Farming || __5<=0 || StackEditor.Disabled) return;
        try
        {
            if (ForHero(__0,__2,Effect.Resources) is not { } b || InventoryReader.Identity(__1)==b.Owner.Hero ||
                !__4.IsValid || !__0.Exists(__4) ||
                ItemsAPI.GetOldData(__0,__4) is not { } data || !Material(data) ||
                InventoryReader.Identity(InventoryAPI.GetInventoryOwner(__0,__4))!=b.Owner.Hero) return;
            b.Harvest.Enqueue(new(__0.Number,InventoryReader.Identity(__4),data.Guid.Value,
                ItemsAPI.GetCount(__0,__4),__5));
        }
        catch (Exception error) { Disable(error); }
    }

    // The notification can run while the inventory is being enumerated by the game.
    // Only credit an unchanged personal stack on the very next verified frame.
    internal static void FlushHarvest(Frame frame,bool idle)
    {
        try
        {
            if (_active is not { } b) return;
            var entries=b.Harvest.Take(frame.Number);
            if (!idle || entries.Length==0 || StackEditor.Disabled || !StackQueue.TryHero(frame,b.Owner,out var hero)) return;
            var view=InventoryReader.ReadItems(frame,frame.Game.Session.LocalPlayers[0],hero);
            if (view.Skipped!=0) return;
            foreach (var item in entries)
            {
                if (!ReferenceEquals(_active,b) || StackEditor.Disabled) return;
                var stack=view.Items.SingleOrDefault(r=>r.Instance==item.Item)?.Stack;
                if (stack==null || stack.Id!=item.Id || stack.Count!=item.Count || stack.Equipped ||
                    stack.Category is not ("Resources" or "Food") || stack.Rarity!="White") continue;
                int bonus=b.Combat.Settings.Bonus(stack.Type,item.Added,stack.Count,stack.Limit);
                if (bonus==0) continue;
                StackEditor.Apply(frame,StackAction.Set,stack,(stack.Count+bonus).ToString(CultureInfo.InvariantCulture),
                    null,out bool ok);
                if (ok) b.Samples.Record(Effect.Resources,item.Added,(long)item.Added+bonus);
            }
        }
        catch (Exception error) { Disable(error); }
    }
}
