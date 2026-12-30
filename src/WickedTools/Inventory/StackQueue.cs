using HarmonyLib;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Items;
using WickedTools.GameIntegration;

namespace WickedTools.Inventory;

// Only immutable managed values cross the boundary between Unity and Quantum.
internal static class StackQueue
{
    private abstract record Request(nint Session)
    {
        internal long Deadline { get; } = Environment.TickCount64 + 2000;
    }
    private sealed record Edit(StackAction Action, StackState Selected, string Amount, StackState? Donor)
        : Request(Selected.Key.Session);
    private sealed record Grant(LocalTarget Target, long Id, string Amount, int Grade, StoryGrant? Approval) : Request(Target.Session);
    private sealed record Supply(LocalTarget Owner, BuildingProject[] Projects, MaterialCost[] Requested,
        ProjectStack[]? Stacks=null, int Index=0, long Added=0) : Request(Owner.Session);
    private sealed record CreditRequest(LocalTarget Target, Coin Coin, int Count) : Request(Target.Session);
    private sealed record Modify(ItemEdit Change) : Request(Change.Original.Key.Session);
    private sealed record Discard(LocalTarget Target, DiscardEntry[] Entries) : Request(Target.Session);
    private sealed record Batch(LocalTarget Target, Quantity[] Edits) : Request(Target.Session);
    private sealed record Fix(LocalTarget Target, Gear Gear) : Request(Target.Session);
    private sealed record HeroRequest(HeroEdit Edit) : Request(Edit.Owner.Session);
    private sealed record RuneRequest(RuneEdit Edit) : Request(Edit.Owner.Session);
    private sealed record UpgradeRequest(LocalTarget Owner,UpgradeState Before,bool Remove) : Request(Owner.Session);
    private sealed record LearnRequest(LocalTarget Owner,long[] Ids,int Start,int Learned,int Skipped) : Request(Owner.Session);
    #if WICKED_HERO_LAB
    private sealed record HeroLabRequest(LocalTarget Owner,RuneEdit? Test) : Request(Owner.Session);
    internal static void HeroLab(LocalTarget owner,RuneEdit? test) => Enqueue(new HeroLabRequest(owner,test));
    #endif
    private sealed record Spend(LocalTarget Target, HeroStats Before, int[] Delta) : Request(Target.Session);
    private sealed record Result(string Message, bool Success, nint Session, int Confirmed, int Frame);

    private static Request? _pending;
    private static Result? _result;
    private static bool _seen;
    internal static bool Installed { get; private set; }
    internal static bool Busy { get; private set; }

    internal static void Install(HarmonyLib.Harmony harmony)
    {
        try
        {
            var method = AccessTools.DeclaredMethod(typeof(StartOfFrameSystem), nameof(StartOfFrameSystem.Update),
                new[] { typeof(Frame) });
            harmony.Patch(method, postfix: new HarmonyMethod(typeof(StackQueue), nameof(OnSimulation)));
            Installed = true;
        }
        catch (Exception error)
        {
            MelonLogger.Error($"module=stacks access=read error={error}");
        }
    }

    internal static void Submit(StackAction action, StackState selected, string input, StackState? donor)
    {
        if (!Installed || Busy || StackEditor.Disabled) return;
        Busy = true;
        Volatile.Write(ref _pending, new Edit(action, selected, input, donor));
    }

    internal static void Spawn(LocalTarget target, long id, string input, int grade = 0, StoryGrant? approval = null)
    {
        if (!Installed || Busy || ItemSpawner.Disabled || StackEditor.Disabled) return;
        Busy = true;
        Volatile.Write(ref _pending, new Grant(target, id, input, grade, approval));
    }

    private static void Enqueue(Request request)
    {
        if (!Installed || Busy || StackEditor.Disabled) return;
        Busy = true;
        Volatile.Write(ref _pending, request);
    }

    internal static void ModifyItem(ItemEdit change) => Enqueue(new Modify(change));
    internal static void SupplyProjects(LocalTarget owner,BuildingProject[] projects,MaterialCost[] requested)
    {
        if (projects.Length>0 && requested.Length>0 && requested.All(c=>c.Count>0) &&
            (!ItemSpawner.Disabled || projects.All(p=>p.Builder==Builder.Seneschal)))
            Enqueue(new Supply(owner,projects.ToArray(),requested.ToArray()));
    }
    internal static void Credit(LocalTarget target, Coin coin, int count) => Enqueue(new CreditRequest(target,coin,count));
    internal static void Upgrade(LocalTarget owner,UpgradeState before,bool remove) => Enqueue(new UpgradeRequest(owner,before,remove));
    internal static void LearnAll(LocalTarget owner,RecipeBook book)
    {
        if (book.Missing.Length>0) Enqueue(new LearnRequest(owner,book.Missing.ToArray(),0,0,0));
    }
    internal static void InstallRune(RuneEdit edit) =>
        Enqueue(new RuneRequest(edit with { Before=edit.Before.ToArray() }));

    internal static void Remove(LocalTarget target, DiscardEntry[] entries) => Enqueue(new Discard(target,entries.ToArray()));
    internal static void SubmitBatch(LocalTarget target, Quantity[] edits) => Enqueue(new Batch(target, edits));
    internal static void Repair(LocalTarget target, Gear gear) => Enqueue(new Fix(target, gear));
    internal static void ChangeHero(HeroEdit edit) =>
        Enqueue(new HeroRequest(edit with { Delta=edit.Delta?.ToArray() }));
    internal static void Allocate(LocalTarget target, HeroStats before, int[] delta) =>
        Enqueue(new Spend(target, before, delta.ToArray()));

    private static string Execute(Frame frame, Request request, LocalTarget target, out int done, out bool success)
    {
        done = 0;
        success = false;
        if (!TryHero(frame, target, out var hero)) return L.WorldChanged;
        var player = frame.Game.Session.LocalPlayers[0];
        if (request is Spend spend)
        {
            var live = HeroReader.Read(frame, hero,true);
            if (live == null || !live.SameBudget(spend.Before) || !live.CanSpend(spend.Delta))
                return L.CharacterChanged;
            var changes = HeroReader.Allocation(spend.Delta);
            if (!HeroReader.CanSpend(frame,hero,live,spend.Delta)) return L.PointsRejected;
            LevelSystem.SpendAttributes(frame, hero, changes);
            var result = HeroReader.Read(frame, hero,true);
            if (result != null && live.SameBudget(result)) return L.PointsKept;
            if (result == null || !live.ConfirmsSpend(result, spend.Delta))
                throw new InvalidOperationException("Attribute distribution could not be confirmed");
            success = true;
            return $"{L.Spent}  ·  {spend.Delta.Sum()}     {L.Remaining}  ·  {result.Points}";
        }

        var latest = InventoryReader.ReadItems(frame, player, hero);
        if (latest.Skipped != 0) return L.PartialSnapshot;
        if (request is Fix fix)
        {
            var gear = fix.Gear;
            var current = latest.Items.SingleOrDefault(x => x.Repair?.Key == gear.Key)?.Repair;
            if (!Editing.CanRepair(gear, current)) return L.DurabilityChanged;
            var item = new EntityRef { Index = gear.Key.Item.Index, Version = gear.Key.Item.Version };
            if (!DurabilityAPI.IsRepairable(frame, item) || DurabilityAPI.IsIndestructible(frame, item))
                return L.RepairDenied;
            DurabilityAPI.RepairFull(frame, item);
            var after = InventoryReader.ReadItems(frame, player, hero);
            var repaired = after.Items.SingleOrDefault(x => x.Repair?.Key == gear.Key)?.Repair;
            if (repaired == gear) return L.RepairFailed;
            if (!Editing.ConfirmsRepair(gear, repaired))
                throw new InvalidOperationException("Repair could not be confirmed");
            success = true;
            return $"{L.Repaired}  ·  {gear.Amount} → {gear.Max}";
        }

        var edits = ((Batch)request).Edits;
        if (!Editing.CanApply(edits, latest)) return L.StaleStacks;
        foreach (var edit in edits)
        {
            string report = StackEditor.Apply(frame, StackAction.Set, edit.Original, edit.Input, null, out var ok);
            if (!ok) return $"{L.Confirmed} {done} {L.Of} {edits.Length}. {report}";
            done++;
        }
        success = true;
        return $"{L.EditedStacks}  ·  {done} {L.Of} {edits.Length}";
    }

    internal static bool TryHero(Frame frame, LocalTarget target, out EntityRef hero)
    {
        hero = default;
        if (!frame.IsVerified || target.Session == 0 || frame.Game?.Session is not { } session ||
            session.IsDestroyed || session.Pointer != target.Session || session.LocalPlayers.Count != 1) return false;
        var player = session.LocalPlayers[0];
        if (player._index != target.Player || InventoryReader.LocalSession(frame, player) != target.Session) return false;
        hero = frame.GetPlayerHero(player);
        return hero.IsValid && frame.Exists(hero) && InventoryReader.Identity(hero) == target.Hero;
    }

    // One verified pickup per tick. Never replay a successful stack after an interruption.
    private static void SupplyNext(Frame frame,Supply request)
    {
        // Currency must never reach the inventory grant path, even if the balance read fails.
        if (request.Projects.Any(p=>p.Builder==Builder.Seneschal))
        {
            string report=CrucibleService.CreditMissing(frame,request.Owner,request.Projects,
                request.Requested,out bool credited);
            Volatile.Write(ref _result,new Result(report,credited,request.Session,0,frame.Number));
            return;
        }
        var stacks=request.Stacks;
        long added=request.Added;
        int index=request.Index;
        string? error=ItemSpawner.Disabled ? L.SpawnDisabled :
            !TryHero(frame,request.Owner,out _) ? L.WorldChanged : null;
        var progress=error==null ? ProjectReader.ReadProgress(frame,request.Projects) : null;
        if (progress==null) error??=L.ProgressUnavailable;
        var requirements=progress==null ? Array.Empty<MaterialNeed>() : BuildingProjects.Requirements(progress);
        var storage=error==null ? ProjectReader.ReadStorage(frame,request.Owner,requirements) : null;
        if (storage==null) error??=L.StorageUnavailable;
        if (error==null && stacks==null)
            error=ProjectGrant.Prepare(frame,request.Owner,requirements,storage!,request.Requested,out stacks);
        if (error==null && stacks!=null && index<stacks.Length)
        {
            var stack=stacks[index];
            // Chest deposits and contributions can reduce the deficit between verified pickups.
            if (!requirements.Any(m=>m.Id==stack.Id && m.Missing(stack.Expected,storage![m.Id])>=stack.Count))
                error=L.StackChanged;
            else
            {
                string report=ItemSpawner.Apply(frame,request.Owner,stack.Id,stack.Count.ToString(),0,null,
                    out bool ok,stack.Expected);
                if (!ok) error=report;
            }
            if (error==null)
            {
                added+=stack.Count;
                if (++index<stacks.Length)
                {
                    Volatile.Write(ref _pending,new Supply(request.Owner,request.Projects,request.Requested,stacks,index,added));
                    return;
                }
            }
        }
        string message=$"{L.Added}  ×{added}" + (error==null ? "" : $"  ·  {error}");
        MelonLogger.Msg($"module=projects stacks={index} result={message}");
        Volatile.Write(ref _result,new Result(message,error==null,request.Session,0,frame.Number));
    }

    private static void OnSimulation(Frame __0)
    {
        var request = Volatile.Read(ref _pending);
        if (_seen && request == null && !Gameplay.PendingHarvest) return;
        try
        {
            if (__0 == null || !__0.IsVerified) return;
            if (!_seen)
            {
                _seen = true;
                MelonLogger.Msg($"module=stacks event=simulation frame={__0.Number}");
            }
            if (Gameplay.PendingHarvest) Gameplay.FlushHarvest(__0,request == null);
            if (request == null || Interlocked.CompareExchange(ref _pending, null, request) != request) return;
            int confirmed = 0;
            bool success = false;
            // Bound the number of game notifications per tick. Revalidate the hero on every batch.
            if (request is Supply supply && Environment.TickCount64<=request.Deadline)
            {
                SupplyNext(__0,supply);
                return;
            }
            if (request is LearnRequest learn && Environment.TickCount64<=request.Deadline)
            {
                int end=Math.Min(learn.Start+16,learn.Ids.Length);
                int learned=learn.Learned, skipped=learn.Skipped;
                string report=HeroUnlocks.Learn(__0,learn.Owner,learn.Ids,learn.Start,end,ref learned,ref skipped,out success);
                if (success && end<learn.Ids.Length)
                {
                    Volatile.Write(ref _pending,new LearnRequest(learn.Owner,learn.Ids,end,learned,skipped));
                    return;
                }
                if (!success) report=$"{L.Learned} {learned}  ·  {report}";
                if (skipped>0) { report+=$"  ·  {L.SkippedRecipes} {skipped}"; success=false; }
                MelonLogger.Msg($"module=recipes learned={learned} skipped={skipped} requested={learn.Ids.Length} success={success}");
                Volatile.Write(ref _result,new Result(report,success,request.Session,0,__0.Number));
                return;
            }
            string message = Environment.TickCount64 > request.Deadline ? TimeoutMessage(request,L.Timeout)
                : request switch
                {
                    Discard discard => DiscardService.Execute(__0,discard.Target,discard.Entries,out success),
                    Batch batch => Execute(__0, batch, batch.Target, out confirmed, out success),
                    Fix fix => Execute(__0, fix, fix.Target, out confirmed, out success),
                    HeroRequest hero => HeroReader.Apply(__0,hero.Edit,out success),
                    RuneRequest rune => HeroRunes.Apply(__0,rune.Edit,out success),
                    UpgradeRequest upgrade => HeroUnlocks.Upgrade(__0,upgrade.Owner,upgrade.Before,upgrade.Remove,out success),
                    #if WICKED_HERO_LAB
                    HeroLabRequest lab => HeroReader.TestHeroLab(__0,lab.Owner,lab.Test,out success),
                    #endif
                    Spend spend => Execute(__0, spend, spend.Target, out confirmed, out success),
                    Edit edit => StackEditor.Apply(__0, edit.Action, edit.Selected, edit.Amount, edit.Donor, out success),
                    Grant grant => ItemSpawner.Apply(__0, grant.Target, grant.Id, grant.Amount, grant.Grade, grant.Approval, out success),
                    CreditRequest credit => WalletService.Credit(__0,credit.Target,credit.Coin,credit.Count,out success),
                    Modify modify => ItemEditor.Apply(__0, modify.Change, out success),
                    _ => L.UnknownRequest
                };
            MelonLogger.Msg($"module=queue request={request.GetType().Name} result={message}");
            Volatile.Write(ref _result, new Result(message, success, request.Session, confirmed, __0.Number));
        }
        catch (Exception error)
        {
            Installed = false;
            _seen = true;
            Interlocked.Exchange(ref _pending, null);
            MelonLogger.Error($"module=stacks access=read error={error}");
        }
    }

    private static string TimeoutMessage(Request request,string reason) =>
        request is Supply { Added:>0 } supply ? $"{L.Added} ×{supply.Added}  ·  {reason}" :
        request is LearnRequest { Start:>0 } learn ? $"{L.Learned} {learn.Learned}  ·  {reason}" : reason;

    internal static string? Poll(out int confirmed, out bool success)
    {
        confirmed = 0;
        success = false;
        if (!Busy) return null;
        var request = Volatile.Read(ref _pending);
        if (request != null && Environment.TickCount64 > request.Deadline &&
            Interlocked.CompareExchange(ref _pending, null, request) == request)
        {
            Busy = false;
            return TimeoutMessage(request,L.NoFrame);
        }
        var result = Volatile.Read(ref _result);
        if (result == null && Installed) return null;
        if (result != null && GameIntegration.GameView.Ready() is { } view &&
            GameIntegration.GameView.Verified(view) is { } frame && frame.Game.Session?.Pointer == result.Session &&
            frame.Number < result.Frame) return null;
        Interlocked.Exchange(ref _result, null);
        Busy = false;
        confirmed = result?.Confirmed ?? 0;
        success = result?.Success == true;
        return result?.Message ?? L.EditorDisabled;
    }
}
