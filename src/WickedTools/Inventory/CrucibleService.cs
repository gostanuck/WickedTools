using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;

namespace WickedTools.Inventory;

internal static class CrucibleService
{
    private static bool _reported;
    private static bool _disabled;

    internal static CrucibleBalance? Current(LocalTarget owner)
    {
        try
        {
            return !_disabled && GameView.Ready() is { } view && GameView.Verified(view) is { } frame
                ? Read(frame,owner,out _) : null;
        }
        catch (Exception error)
        {
            if (!_reported) MelonLogger.Warning($"module=crucible read={error}");
            _reported=true;
            return null;
        }
    }

    private static CrucibleBalance? Read(Frame frame,LocalTarget owner,out RuntimeCharacterReference character)
    {
        character=default;
        if (!StackQueue.TryHero(frame,owner,out var hero)) return null;
        character=RuntimeCharacterDataAPI.GetCharacterRefOrDefault(frame,hero);
        if (!character.IsValid ||
            InventoryReader.Identity(RuntimeCharacterDataAPI.GetCharacterHero(frame,character))!=owner.Hero) return null;
        var balance=new CrucibleBalance(InfiniteDungeonAPI.GetCrucibleCurrencyForPlayer(frame,character),
            frame.SimulationConfig?.Economy?.MaxCrucibleCurrency ?? 0);
        return balance.Valid ? balance : null;
    }

    internal static string CreditMissing(Frame frame,LocalTarget owner,BuildingProject[] projects,
        MaterialCost[] requested,out bool success)
    {
        success=false;
        bool writing=false;
        try
        {
            if (_disabled) return L.Unconfirmed;
            if (projects.Length==0 || projects.Any(p=>p.Builder!=Builder.Seneschal) ||
                requested.Length!=1 || requested[0].Id!=CrucibleBalance.GloamseedId || requested[0].Count<=0)
                return L.ItemUnavailable;
            if (Read(frame,owner,out var character) is not { } before) return L.CharacterUnavailable;
            if (ProjectReader.ReadProgress(frame,projects) is not { } progress) return L.ProgressUnavailable;
            var costs=BuildingProjects.Requirements(progress);
            if (costs.Length!=1 || costs[0].Id!=CrucibleBalance.GloamseedId) return L.StackChanged;
            // Recheck the shortfall in the verified frame and never exceed the amount shown.
            int count=Math.Min(requested[0].Count,before.Grantable(costs[0]));
            if (count<=0) return before.Amount==before.Limit ? L.BalanceLimit : L.StackChanged;
            writing=true;
            InfiniteDungeonAPI.AwardPermanentCrucibleCurrency(frame,character,count);
            int after=InfiniteDungeonAPI.GetCrucibleCurrencyForPlayer(frame,character);
            if (after!=before.Amount+count)
                throw new InvalidOperationException($"Expected {before.Amount+count}, got {after}");
            MelonLogger.Msg($"module=crucible added={count} before={before.Amount} after={after}");
            success=true;
            return $"{L.Balance}   {before.Amount}  →  {after}";
        }
        catch (Exception error)
        {
            if (writing) _disabled=true;
            MelonLogger.Error($"module=crucible writing={writing} error={error}");
            return writing ? L.Unconfirmed : L.HeroCheckFailed;
        }
    }
}
