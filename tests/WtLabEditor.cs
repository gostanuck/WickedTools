// Only compiled into the dedicated integration build. Never included in the release.
#if WICKED_EDITOR_LAB
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;
using WickedTools.GameIntegration;
using Il2CppQuantum;
using LabKey = UnityEngine.KeyCode;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private readonly long[] _labItems = { 231897934933291761L, 1618744545224921312L };
    private int _probeStep, _probeItem;
    private long _probeTime;
    private LocalTarget _probeTarget;
    private ItemSheet? _start;

    private void RunEditorChecks()
    {
        if (_probeStep < 0 || StackQueue.Busy || Environment.TickCount64 < _probeTime) return;
        bool pressed = UnityEngine.Application.isFocused && UnityEngine.Input.GetKeyDown(LabKey.F8);
        if (_probeStep == 0 && !pressed) return;
        try
        {
            if (!Writable || _data.Target is not { } target || GameView.Ready() is not { } view ||
                GameView.Verified(view) is not { } f || !StackQueue.TryHero(f,target,out var hero) ||
                RuntimeCharacterDataAPI.TryGetContents(f,hero)?.CharacterName != "WtTest" ||
                GameSaveData.Get(f)?.RealmContents?.RealmName != "WtLab" ||
                (_probeStep != 0 && target != _probeTarget) || _data.Remaining != 0 || _data.Catalog.Length == 0)
                throw new InvalidOperationException("Not ready for WtTest WtLab");
            var snap = InventoryReader.Read();
            if (snap.Skipped != 0) throw new InvalidOperationException("Partial snapshot");
            var items = _labItems.Select(id => snap.Items.Single(x => x.Id == id)).ToArray();
            var row = items[_probeItem];
            var sheet = row.Sheet ?? throw new InvalidOperationException("No sheet " + row.Id);
            var r = sheet.Revision;
            if (r.Equipped || (_start != null && _start.Revision.Key != r.Key))
                throw new InvalidOperationException("Changed instance");
            _editor.Reset(row);
            void Send(ItemChange change, int value = 0, GemOption? gem = null)
            {
                var request = new ItemEdit(r,change,value,gem?.Gem.Id??0,change==ItemChange.Power ? sheet.Power : change==ItemChange.Weight ? sheet.Weight : null,EffectId:gem?.EffectId??0);
                string? reason = request.Validate(sheet);
                if (reason == null) StackQueue.ModifyItem(request);
                else MelonLogger.Warning($"labedit=skip kind={change} reason={reason}");
            }
            void UndoStep() { if (sheet.CanUndo) Send(ItemChange.Undo); }
            MelonLogger.Msg($"labedit=read step={_probeStep} id={row.Id} lv={r.Level}/{r.MaxLevel} creation={r.CreationLevel} seed={r.Seed} rarity={r.Rarity} power={sheet.Power} weight={sheet.Weight} affix={string.Join(",",sheet.Affixes.Select(a=>$"{a.Id}/{a.Percent}/{a.CanBoost}"))} slots={string.Join(",",sheet.Gems)} undo={sheet.CanUndo}");
            switch (_probeStep)
            {
                case 0:
                    if (items.Any(x=>x.Sheet == null || x.Equipped)) throw new InvalidOperationException("Missing target");
                    Switch(Tab.Editor);
                    _probeTarget=target;
                    MelonLogger.Msg($"labedit=begin WtTest WtLab gems={_data.Catalog.Count(x=>x.IsGem)} soup={snap.Items.Single(x=>x.Id==1105444068888595260L).Count}");
                    goto case 1;
                case 1:
                    if (sheet.CanUndo || r.Rarity != 0 || sheet.Gems.Any(x=>x!=0)) throw new InvalidOperationException("Unexpected original");
                    _start=sheet;
                    Send(ItemChange.Level,r.Level+1);
                    _probeStep=1;
                    break;
                case 2: UndoStep(); break;
                case 3: Send(ItemChange.Power,2); break;
                case 4: UndoStep(); break;
                case 5: Send(ItemChange.Weight,-2); break;
                case 6: UndoStep(); break;
                case 7:
                    var candidates = _data.Catalog.Where(x=>x.IsGem).ToArray();
                    var eligible = Items.ItemEditor.CompatibleGems(r,_data.Catalog,_descriptions,out _);
                    MelonLogger.Msg($"labedit=gems count={candidates.Length} allowed={eligible.Length} sample={string.Join(",",candidates.Take(3).Select(x=>x.Name))}");
                    var gem = eligible.FirstOrDefault();
                    if (gem != null) { MelonLogger.Msg($"labedit=gem {gem.Gem.Name} bonus={gem.Bonus}"); Send(ItemChange.Socket,0,gem); }
                    break;
                case 8: if (sheet.Gems.FirstOrDefault()!=0) Send(ItemChange.Clear); break;
                case 9:
                    if (sheet.CanUndo) { UndoStep(); _probeStep--; break; }
                    if (_start!.Revision != r) throw new InvalidOperationException("Socket restoration mismatch");
                    Send(ItemChange.Rarity,1);
                    break;
                case 10:
                    int boost=Array.FindIndex(sheet.Affixes,a=>a.CanBoost);
                    if (boost>=0) Send(ItemChange.Boost,boost);
                    break;
                case 11: UndoStep(); break;
                case 12:
                    if (sheet.CanUndo) { UndoStep(); _probeStep--; break; }
                    if (_start!.Revision!=r) throw new InvalidOperationException("Enchant restoration mismatch");
                    Send(ItemChange.Rarity,2);
                    break;
                case 13:
                    if (sheet.CanUndo) { UndoStep(); _probeStep--; break; }
                    if (_start!.Revision!=r || _start.Power!=sheet.Power || _start.Weight!=sheet.Weight)
                        throw new InvalidOperationException("Final snapshot mismatch");
                    MelonLogger.Msg("labedit=restored id="+row.Id);
                    _start=null;
                    if (++_probeItem==_labItems.Length)
                    {
                        MelonLogger.Msg("labedit=done");
                        _probeStep=-1;
                        return;
                    }
                    _probeStep=0;
                    break;
            }
            _probeStep++;
            _probeTime=Environment.TickCount64+420;
        }
        catch(Exception error)
        {
            MelonLogger.Error($"labedit=stop step={_probeStep} error={error}");
            if (_probeStep!=0) _probeStep=-1;
        }
    }
}
#endif
