// Additional explicit checks for the local WtLab fixture. Not present in a release.
// F4 opens a quest warning. F5 reads the fixture. F6 exercises stats and gem slots.
// F7 adds one FallenEmber. The other Ember types have already been tested via the panel.
#if WICKED_EDITOR_LAB
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;
using WickedTools.Items;
using LabKey = UnityEngine.KeyCode;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private int _testPhase, _testIndex, _testFailures, _undoAttempts;
    private long _testAt, _gemId, _beforeTotal;
    private ItemSheet? _initial;
    private LocalTarget _testOwner;
    private ItemRow? _ember;
    private readonly HashSet<string> _issued = new();

    private static void Trace(string value) => MelonLogger.Msg("check=" + value);
    private void Expect(bool success,string check)
    {
        Trace((success ? "pass " : "fail ") + check);
        if (!success) _testFailures++;
    }

    private void RunEquipmentChecks()
    {
        if (StackQueue.Busy || Environment.TickCount64<_testAt) return;
        int command = 0;
        if (_testPhase == 0)
        {
            if (!UnityEngine.Application.isFocused) return;
            command = UnityEngine.Input.GetKeyDown(LabKey.F4) ? 4 :
                UnityEngine.Input.GetKeyDown(LabKey.F5) ? 5 :
                UnityEngine.Input.GetKeyDown(LabKey.F6) ? 6 :
                UnityEngine.Input.GetKeyDown(LabKey.F7) ? 7 : 0;
            if (command==0) return;
        }
        try
        {
            if (!Writable || _data.Target is not { } target || GameView.Ready() is not { } view ||
                GameView.Verified(view) is not { } f || !StackQueue.TryHero(f,target,out var hero) ||
                RuntimeCharacterDataAPI.TryGetContents(f,hero)?.CharacterName != "WtTest" ||
                GameSaveData.Get(f)?.RealmContents?.RealmName != "WtLab" ||
                (_testPhase!=0 && target!=_testOwner) || _data.Remaining!=0 || _data.Catalog.Length==0)
                throw new InvalidOperationException("Expected WtTest in local WtLab and completed catalog");
            var snap = InventoryReader.Read();
            if (snap.Skipped!=0) throw new InvalidOperationException("Partial snapshot");
            var items = _labItems.Select(id=>snap.Items.Single(x=>x.Id==id)).ToArray();
            var embers = _data.Catalog.Where(x=>SpawnRules.IsEmber(x.Type)).ToArray();
            if (_testPhase==0)
            {
                _testIndex=_testFailures=0;
                _testOwner=target;
                Trace($"begin cmd={command} WtTest WtLab rows={snap.Items.Length} soup={SpawnRules.Total(snap,1105444068888595260L)}");
                if (command==4)
                {
                    Switch(Tab.Spawn);
                    var q = _data.Catalog.First(x=>x.Category=="Misc" && x.Type=="QuestItem" && x.SpawnRestriction==null);
                    _spawn.Reset(q);
                    ResetGrant();
                    RequestGrant(q,1);
                    Expect(_story?.Id==q.Id && !StackQueue.Busy,"prompt only");
                    return;
                }
                if (command==5)
                {
                    var misc = _data.Catalog.Where(x=>x.Category=="Misc").ToArray();
                    Expect(misc.All(x=>x.SpawnRestriction==null && x.Limit>0),$"misc available={misc.Count(x=>x.SpawnRestriction==null && x.Limit>0)}/{misc.Length}");
                    var shared = misc.Where(x=>x.RealmItem).ToArray();
                    Expect(shared.All(x=>SpawnRules.NeedsWarning(x.Category,x.Type)),$"shared count={shared.Length} owned={shared.Sum(x=>ItemSpawner.RealmTotal(f,x.Id))}");
                    foreach (var g in misc.GroupBy(x=>x.Type))
                        Trace($"misc type={g.Key} count={g.Count()} enabled={g.Count(x=>x.SpawnRestriction==null)} warn={SpawnRules.NeedsWarning("Misc",g.Key)} reason={g.FirstOrDefault(x=>x.SpawnRestriction!=null)?.SpawnRestriction}");
                    foreach (var ember in embers)
                        Trace($"ember type={ember.Type} name={ember.Name} category={ember.Category} id={ember.Id} have={SpawnRules.Total(snap,ember.Id)} max={ember.Limit} reason={ember.SpawnRestriction}");
                    foreach (var x in items)
                    {
                        var v = x.Sheet ?? throw new InvalidOperationException($"No sheet {x.Id}");
                        var e = new EntityRef { Index=v.Revision.Key.Item.Index,Version=v.Revision.Key.Item.Version };
                        int typed=0, realm=0, good=0, allowed=0;
                        foreach (var candidate in _data.Catalog.Where(c=>c.IsGem))
                        {
                            var id = new AssetGuid {Value=candidate.Id};
                            var stone = f.FindAsset<HeroItemData>(id)?.TryCast<EnchantGemItemData>();
                            if (stone==null) continue;
                            typed++;
                            if (stone.IsRealmInventoryItem) realm++;
                            if (stone.GetEnchantForItemType(ItemsAPI.GetItemType(f,e)).Id.IsValid) good++;
                            if (EnchantmentsAPI.CanAddGem(f,e,new AssetRefHeroItemData{Id=id})) allowed++;
                        }
                        var options=ItemEditor.CompatibleGems(v.Revision,_data.Catalog,_descriptions,out bool retry);
                        Trace($"item name={x.Name} id={x.Id} equipped={x.Equipped} lv={x.Level} rarity={x.Rarity} power={v.Power} weight={v.Weight} gems={string.Join(",",v.Gems)} typed={typed} realm={realm} appropriate={good} allowed={allowed} choices={options.Length} retry={retry}");
                        foreach (var option in options)
                            Trace($"gem={option.Gem.Name} effect={option.EffectId} bonus={option.Bonus}");
                    }
                    return;
                }
                _testPhase = command == 7 ? 20 : 1;
                if (command==7) _testIndex=1;
                Switch(command==7 ? Tab.Spawn : Tab.Editor);
            }
            _testAt=Environment.TickCount64+550;
            if (_testPhase>=20)
            {
                var type = _testIndex==0 ? "Ember" : "FallenEmber";
                if (_testPhase==20)
                {
                    _ember = embers.Where(x=>x.Type==type && x.SpawnRestriction==null)
                        .OrderByDescending(x=>x.Name.Contains("Сияющая",StringComparison.OrdinalIgnoreCase))
                        .ThenByDescending(x=>x.Name.Any(c=>c>='А'&&c<='я')).FirstOrDefault();
                    if (_ember!=null && _issued.Add(type))
                    {
                        _beforeTotal=SpawnRules.Total(snap,_ember.Id);
                        _spawn.Reset(_ember);
                        Trace($"grant {type} {_ember.Name} id={_ember.Id} before={_beforeTotal}");
                        ResetGrant();
                        RequestGrant(_ember,1);
                        _testPhase=21;
                        return;
                    }
                    Expect(false,"no candidate or already issued "+type);
                }
                else
                {
                    long actual=SpawnRules.Total(snap,_ember!.Id);
                    Expect(actual==_beforeTotal+1 && SpawnRules.Total(_data.Inventory,_ember.Id)==actual,
                        $"{type} {_ember.Name} before={_beforeTotal} after={actual}");
                }
                if (++_testIndex==2) EndRun();
                else _testPhase=20;
                return;
            }
            var row=items[_testIndex];
            var sheet=row.Sheet ?? throw new InvalidOperationException("Item unavailable");
            var r=sheet.Revision;
            if (_initial!=null && (r.Key!=_initial.Revision.Key || r.Equipped!=_initial.Revision.Equipped))
                throw new InvalidOperationException("Expected same instance and equipment state");
            _editor.Reset(row);
            Trace($"live frame={f.Number} step={_testPhase} id={r.Id} power={sheet.Power} weight={sheet.Weight} slots={string.Join(",",sheet.Gems)} undo={sheet.CanUndo}");
            void Send(ItemChange kind,int amount=0,GemOption? gem=null)
            {
                var change = new ItemEdit(r,kind,amount,gem?.Gem.Id??0,kind==ItemChange.Power?sheet.Power:kind==ItemChange.Weight?sheet.Weight:null,EffectId:gem?.EffectId??0);
                if (change.Validate(sheet) is { } reason) throw new InvalidOperationException(reason);
                StackQueue.ModifyItem(change);
            }
            bool Original() => _initial!.Revision==r && _initial.Power==sheet.Power && _initial.Weight==sheet.Weight;
            switch (_testPhase)
            {
                case 1:
                    if (sheet.CanUndo || sheet.Gems.Length==0)
                        throw new InvalidOperationException("No slots or existing history");
                    _initial=sheet;
                    _undoAttempts=0;
                    if (r.Weapon)
                    {
                        Expect(new ItemEdit(r,ItemChange.Power,Expected:sheet.Power,Target:10000).Validate(sheet)!=null &&
                            new ItemEdit(r,ItemChange.Weight,Expected:sheet.Weight,Target:.01f).Validate(sheet)!=null,
                            "Weapon uses game damage and weight");
                        _testPhase=5;
                        goto case 5;
                    }
                    Send(ItemChange.Power,2);
                    break;
                case 2:
                    Expect(sheet.Power>_initial!.Power && sheet.Weight==_initial.Weight,"base power+2");
                    if (sheet.CanUndo) Send(ItemChange.Undo);
                    break;
                case 3:
                    if (!Original()) throw new InvalidOperationException("Power rollback failed");
                    Send(ItemChange.Weight,-2);
                    break;
                case 4:
                    Expect(sheet.Weight<_initial!.Weight && sheet.Power==_initial.Power,"base weight-2");
                    if (sheet.CanUndo) Send(ItemChange.Undo);
                    break;
                case 5:
                    if (!Original()) throw new InvalidOperationException("Weight rollback failed");
                    if (sheet.Gems[0]!=0)
                    {
                        Send(ItemChange.Clear);
                        _testPhase=15;
                        return;
                    }
                    goto case 15;
                case 15:
                    if (sheet.Gems[0]!=0) throw new InvalidOperationException("Original gem not cleared");
                    _testPhase=5;
                    var choices=ItemEditor.CompatibleGems(r,_data.Catalog,_descriptions,out _);
                    var gem=choices.OrderByDescending(x=>x.Gem.Name.Contains("Рубин",StringComparison.OrdinalIgnoreCase))
                        .ThenByDescending(x=>x.Gem.Name.Any(c=>c>='А'&&c<='я')).FirstOrDefault();
                    _section=2;
                    if (gem==null) { Expect(false,"no compatible gem"); _testPhase=7; break; }
                    _gemId=gem.Gem.Id;
                    Trace($"stone name={gem.Gem.Name} id={_gemId} candidates={choices.Length} bonus={gem.Bonus}");
                    Send(ItemChange.Socket,0,gem);
                    break;
                case 6:
                    Expect(sheet.Gems[0]==_gemId && sheet.Gems.Skip(1).SequenceEqual(_initial!.Gems.Skip(1)),"socket");
                    if (sheet.Gems[0]==_gemId) Send(ItemChange.Clear);
                    break;
                case 7:
                    Expect(sheet.Gems[0]==0 && sheet.Gems.Skip(1).SequenceEqual(_initial!.Gems.Skip(1)),"clear");
                    break;
                case 8:
                    if (sheet.CanUndo && _undoAttempts++<3)
                    {
                        Send(ItemChange.Undo);
                        return;
                    }
                    if (!Original()) throw new InvalidOperationException("Original item differs");
                    Trace("restored "+row.Name);
                    _initial=null;
                    if (++_testIndex==2) { EndRun(); return; }
                    _testPhase=0;
                    break;
            }
            _testPhase++;
        }
        catch (Exception error)
        {
            MelonLogger.Error($"check=aborted step={_testPhase} {error}");
            _initial=null;
            _testPhase=0;
        }
    }
    private void EndRun()
    {
        Trace($"finished failures={_testFailures}");
        _testPhase=0;
    }
}
#endif
