// Optional integration checks for the throwaway WtTest character in WtLab.
// Compiled only into the separate lab build. F7 starts one run while the menu is open.
#if WICKED_LAB
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;
using WickedTools.GameIntegration;
using Il2CppQuantum;
using Il2CppPhoton.Deterministic;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private int _phase;
    private long _nextCheck;
    private LocalTarget _labTarget;
    private StackState _soup = null!, _clay = null!;
    private StackState? _extra;
    private const long SoupId = 1105444068888595260, ClayId = 4336777639435210686;

    private static void VerifyLab(bool value,string name)
    {
        if (!value) throw new InvalidOperationException(name);
        MelonLogger.Msg("wtlab=pass " + name);
    }

    private void RunLabChecks()
    {
        if (_phase < 0 || StackQueue.Busy || Environment.TickCount64 < _nextCheck) return;
        if (_phase == 0 && (!UnityEngine.Application.isFocused ||
            !UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.F7))) return;
        if (!Writable || _data.Target is not { } target || GameView.Ready() is not { } view ||
            GameView.Verified(view) is not { } frame || !StackQueue.TryHero(frame,target,out var hero) ||
            RuntimeCharacterDataAPI.TryGetContents(frame,hero)?.CharacterName != "WtTest" ||
            GameSaveData.Get(frame)?.RealmContents?.RealmName != "WtLab" ||
            (_phase != 0 && target != _labTarget))
        {
            MelonLogger.Warning("wtlab=refused context");
            if (_phase != 0) _phase = -1;
            return;
        }
        try
        {
            var snap = InventoryReader.Read();
            if (snap.Skipped != 0) throw new InvalidOperationException("Partial snapshot");
            StackState Single(long id) => snap.Items.Single(x=>x.Id==id).Stack!;
            StackState LiveStack(StackState s) => snap.Items.Single(x=>x.Stack?.Key==s.Key).Stack!;
            Quantity Set(StackState s, int n) => new(s, n.ToString());
            void Send(params Quantity[] edits)
            {
                if (!Editing.CanApply(edits,snap)) throw new InvalidOperationException("Invalid batch");
                _submitted = edits;
                StackQueue.SubmitBatch(target,edits);
            }
            switch (_phase)
            {
                case 0:
                    _labTarget = target;
                    VerifyLab(_spawn.All.Length>0 && _data.Remaining==0,"WtTest WtLab catalog=" + _spawn.All.Length);
                    _soup = Single(SoupId);
                    _clay = Single(ClayId);
                    VerifyLab(_soup.Count is > 1 and < 99 && _soup.Limit==99 && _clay.Count>1 &&
                        _edits.Count==0 && _marked.Count==0 && _repair==null && _donor==null && _baseline==null,
                        $"initial soup={_soup.Count} clay={_clay.Count} records={snap.Items.Length}");
                    VerifyLab(snap.Hero != null && snap.Hero.Resources.Length==3 && snap.Hero.Attributes.Length==8,
                        $"hero level={snap.Hero?.Level} points={snap.Hero?.Points} caps={snap.Capacities?.Length}");
                    foreach (var r in snap.Items.Where(r=>r.Repair!=null))
                        MelonLogger.Msg($"wtlab=gear slot={r.Slot} durability={r.Repair!.Amount}/{r.Repair.Max} sockets={r.Sockets?.Length} effects={r.Effects?.Length}");
                    var equipped = snap.Items.First(x=>x.Equipped && x.Repair!=null).Repair!.Key.Item;
                    var item = new EntityRef { Index=equipped.Index, Version=equipped.Version };
                    var amount = new FP { RawValue=1L<<FP.Precision };
                    var start = amount.RawValue;
                    int wear=4;
                    try
                    {
                        Gameplay.Apply(target,new Rules(true,true,2,true,50));
                        Gameplay.OnXp(frame,hero,ref amount,ExpSource.EnemyKill,false);
                        Gameplay.OnXp(frame,hero,ref amount,ExpSource.LevelUpLeftover,false);
                        Gameplay.OnXp(frame,hero,ref amount,ExpSource.EnemyKill,true);
                        Gameplay.OnWear(frame,item,ref wear,DurabilityLossReason.DamageTaken);
                        Gameplay.OnWear(frame,item,ref wear,DurabilityLossReason.Death);
                    }
                    finally { Gameplay.Clear(); }
                    VerifyLab(amount.RawValue==2*start && wear==2,"rule handlers + exclusions");
                    Gameplay.OnXp(frame,hero,ref amount,ExpSource.ActivityReward,false);
                    Gameplay.OnWear(frame,item,ref wear,DurabilityLossReason.DamageDealt);
                    VerifyLab(amount.RawValue==2*start && wear==2,"neutral handlers");
                    Switch(Tab.Inventory);
                    _inventory.Reset(snap.Items.Single(x=>x.Id==SoupId));
                    Stage(_inventory.Selected!,(_soup.Count-1).ToString());
                    Switch(Tab.Editor);
                    VerifyLab(Pending(Tab.Editor) && Single(SoupId)==_soup,"draft isolated across tabs");
                    ClearItems();
                    VerifyLab(!Pending(Tab.Editor),"discard");
                    Send(Set(_soup,_soup.Count-1), Set(_clay,_clay.Count-1));
                    break;
                case 1:
                    VerifyLab(Single(SoupId).Count==_soup.Count-1 && Single(ClayId).Count==_clay.Count-1 &&
                        _editor.All.Single(x=>x.Id==ClayId).Count==_clay.Count-1 &&
                        _inventory.All.Single(x=>x.Id==SoupId).Count==_soup.Count-1,"batch synchronized");
                    VerifyLab(_undo?.Length==2 && Editing.CanApply(_undo,snap),"verified undo");
                    StackQueue.SubmitBatch(target,_undo!);
                    _undo=null;
                    break;
                case 2:
                    VerifyLab(Single(SoupId)==_soup && Single(ClayId)==_clay,"batch restored");
                    Send(Set(_soup,_soup.Limit));
                    break;
                case 3:
                    VerifyLab(Single(SoupId).Count==_soup.Limit,"fill stack");
                    StackQueue.Spawn(target,SoupId,"1");
                    break;
                case 4:
                    _extra = snap.Items.SingleOrDefault(x=>x.Id==SoupId && x.Stack?.Key!=_soup.Key)?.Stack;
                    var full=LiveStack(_soup);
                    if (_extra == null)
                    {
                        Send(Set(full,_soup.Count));
                        _phase=5;
                        MelonLogger.Warning("wtlab=skip no additional stack, restoring");
                        break;
                    }
                    VerifyLab(full.Compatible(_extra) && _extra.Count==1 && full.Count==_soup.Limit,"spawn distinct compatible stack");
                    Send(Set(full,_soup.Count-1));
                    break;
                case 5:
                    var receiver=LiveStack(_soup);
                    VerifyLab(receiver.Count==_soup.Count-1 && LiveStack(_extra!)==_extra,"merge preflight");
                    StackQueue.Submit(StackAction.Merge,receiver,"",_extra);
                    break;
                case 6:
                    VerifyLab(Single(SoupId)==_soup && Single(ClayId)==_clay &&
                        _inventory.All.Count(x=>x.Id==SoupId)==1 && _editor.All.Count(x=>x.Id==SoupId)==1,
                        $"final soup={_soup.Count} clay={_clay.Count} records={snap.Items.Length}");
                    _undo=null;
                    _phase=-1;
                    Notify("WtLab  ·  Проверка завершена");
                    return;
            }
            _phase++;
            _nextCheck=Environment.TickCount64+550;
        }
        catch(Exception ex)
        {
            MelonLogger.Error($"wtlab=failed stage={_phase} error={ex}");
            _phase=-1;
        }
    }
}
#endif
