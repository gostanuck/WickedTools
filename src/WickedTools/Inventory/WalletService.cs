using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;

namespace WickedTools.Inventory;

internal static class WalletService
{
    private static bool _reported;
    internal static bool Disabled { get; private set; }

    internal static Wallet? Read(Frame frame, EntityRef hero)
    {
        try
        {
            int total = HeroUnlocks.InventoryOf(frame,hero).Gold;
            return total >= 0 ? new Wallet(total) : null;
        }
        catch (Exception e)
        {
            if (!_reported) MelonLogger.Warning($"module=wallet read={e}");
            _reported = true;
            return null;
        }
    }

    internal static string Credit(Frame frame, LocalTarget owner, Coin coin, int count, out bool success)
    {
        success = false;
        bool writing = false;
        try
        {
            if (Disabled) return L.Unconfirmed;
            if (!StackQueue.TryHero(frame,owner,out var hero)) return L.WorldChanged;
            if (Read(frame,hero) is not { } before) return L.CharacterUnavailable;
            if (!before.TryCredit(coin,count,out var expected)) return L.BalanceLimit;

            writing = true;
            InventoryAPI.AddGold(frame,hero,expected.Total - before.Total,NewInventoryItemSource.Cheat,false);
            var after = Read(frame,hero);
            if (after != expected)
                throw new InvalidOperationException($"Expected balance {expected.Total}, got {after?.Total}");
            MelonLogger.Msg($"module=wallet coin={coin} count={count} before={before.Total} after={expected.Total}");
            success = true;
            return $"{L.Balance}   {before.Display}  →  {expected.Display}";
        }
        catch (Exception e)
        {
            if (writing) Disabled = true;
            MelonLogger.Error($"module=wallet coin={coin} count={count} writing={writing} error={e}");
            return writing ? L.Unconfirmed : L.HeroCheckFailed;
        }
    }
}
