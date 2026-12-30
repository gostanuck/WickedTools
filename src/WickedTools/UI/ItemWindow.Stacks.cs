using WickedTools.Core;
using WickedTools.Items;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private bool _merging, _repairing;
    private string _bulk = "1";
    private bool Bulk => _tab == Tab.Inventory && _marked.Count > 0;
    private string Amount(ItemRow row) => _tab == Tab.Spawn ? _grant.Text : Bulk ? _bulk :
        row.Stack != null && _edits.TryGetValue(row.Stack.Key,out var edit) ? edit.Input : row.Count.ToString() ?? "";

    private void Stage(ItemRow row, string value)
    {
        _notice = null;
        if (_tab == Tab.Spawn) { _grant = new(value); return; }
        if (Bulk) { _bulk = value; return; }
        if (row.Stack is not { } stack) return;
        if (_edits.TryGetValue(stack.Key,out var edit)) stack = edit.Original;
        if (value == stack.Count.ToString()) _edits.Remove(stack.Key);
        else _edits[stack.Key] = new(stack,value);
    }

    private void ClearItems()
    {
        _marked.Clear();
        _edits.Clear();
        _receiver = _donor = null;
        _repair = null;
    }

    private void ClearEdits()
    {
        ClearItems();
        ResetGear();
        ResetHero();
        _rules = _prefs.Applied;
    }

    private bool Pending(Tab tab) => tab switch
    {
        Tab.Settings => _editedKeys!=_keys,
        Tab.Hero => _baseline != null,
        Tab.Rules => _rules != _prefs.Applied,
        Tab.Editor => _repair != null || _edits.Count > 0 || _draft != null,
        Tab.Inventory => _edits.Count > 0 || _receiver != null,
        _ => false
    };

    private StackState? Live(StackKey key) => _data.Inventory.Items.SingleOrDefault(x => x.Stack?.Key == key)?.Stack;

    private void Reconcile(int confirmed,bool success)
    {
        if (_weaponDestination>=0)
        {
            if (success && _editor.Selected?.Sheet?.Revision==_shown)
            {
                _weaponSlot=_weaponDestination;
                _weaponSlotPage=_weaponSlot/4;
                _weaponRunePage=0;
            }
            _weaponDestination=-1;
        }
        if (_submitted is { } edits)
        {
            var undo = new List<Quantity>();
            foreach (var edit in edits.Take(confirmed))
            {
                if (edit.Reverse(Live(edit.Original.Key)) is not { } reverse) continue;
                undo.Add(reverse);
                _edits.Remove(edit.Original.Key);
            }
            _undo = undo.Count == edits.Length ? undo.ToArray() : null;
            _submitted = null;
            _marked.Clear();
        }
        if (_merging) { _receiver = _donor = null; _merging = false; }
        if (_repairing) { _repair = null; _repairing = false; }
        if (_spending)
        {
            if (success && _runeDraft is { Operation:RuneOperation.Install } installed)
                SelectFreeRuneSlot(installed);
            if (success && _runeDraft is { Operation:RuneOperation.Transfer } moved)
            {
                _runeIndex=moved.Destination;
                _slotPage=_runeIndex/4;
                _runePage=0;
            }
            ResetHero(keepUnlockedSlot:success);
        }
    }

    private void ShowInventory(ItemRow row)
    {
        _inventory.Reset();
        _inventory.Query = row.Identifier;
        _inventory.Filter();
        Switch(Tab.Inventory);
    }

    private void Details(ItemRow row)
    {
        if (_tab==Tab.Editor && _section==4 && row.Sheet?.Revision.Weapon==true)
        {
            WeaponRuneDetails();
            return;
        }
        const int x = 1044, w = 295;
        bool spawn = _tab == Tab.Spawn;
        Box(x,148,w,112,Surface,Border);
        Icon(row,1141,154,100);
        if (Hot(new UnityEngine.Rect(x,148,w,172),row.Identifier,Role.Info)) _detailHover=row;
        if (spawn && _variantId != row.Id) { ResetGrant(); _variantId = row.Id; }
        if (spawn && row.Denomination is { } coin) { WalletDetails(row,coin); return; }
        string grade = spawn && row.Variants ? _variant switch { 1=>"Blue",2=>"Purple",_=>"White" } : row.Rarity;
        if (_tab==Tab.Editor && row.Sheet!=null && _draft?.Original==row.Sheet.Revision)
                grade=PropertyRules.Value(_draft,ItemChange.Rarity,row.Sheet.Revision.Rarity) switch
                    { 1=>"Blue",2=>"Purple",3=>"Gold",_=>"White" };
        Label(x,268,w,row.Name,Rarity(grade),22,52,false,true);
        Label(x,321,w,$"{BrowseLabels.Type(row.Type)}   ·   {BrowseLabels.Grade(grade)}",Muted,15,28);
        Label(x,349,w,$"ID    {row.Identifier}",Muted,14,28);
        bool equipped = List.IsEquipped(row);
        if (equipped) EquippedIcon(x+w-26,381);
        string slot = row.SlotDetail is { Length: > 0 } detail ? $"{detail}    ·    " : "";
        Label(x,379,equipped ? w-32 : w,spawn && row.RealmItem ? $"{L.RealmInventory}   ·   {L.Stack}   {row.Limit}" :
            spawn ? $"{L.Owned}   {SpawnRules.Total(_data.Inventory,row.Id)}     ·     {L.Stack}   {row.Limit}" :
            $"{slot}{L.LevelShort} {row.Level}    ·    ×{row.Count} / {row.Limit}",
            equipped ? Safe : Ink,14,28);
        Fill(x,414,w,1,Border);
        if (_data.InspectDiscard) { DiscardPane(row); return; }
        if (!spawn)
        {
            if (Button(x,425,141,34,L.Catalog))
            {
                _spawn.Reset();
                if (row.Type == "Money") _spawn.SelectCategory("Money");
                else
                {
                    _spawn.Query = row.Identifier;
                    _spawn.Filter();
                }
                ResetGrant();
                Switch(Tab.Spawn);
                return;
            }
            if (_tab == Tab.Editor)
            {
                var item = EditorGrantItem(row);
                if (Button(1194,425,145,34,L.Give,enabled:Writable && item != null) && item != null)
                {
                    int variant = row.Rarity switch { "Blue" => 1, "Purple" => 2, _ => 0 };
                    RequestGrant(item,1,variant);
                    return;
                }
            }
            else if (Button(1194,425,145,34,L.ItemEditor))
            {
                if (_draft!=null) { Blocked(); return; }
                Switch(Tab.Editor);
                _editor.Reset(row);
                _section=0;
                _editorTree=false;
                return;
            }
        }
        if (spawn && _spawn.Owned(row.Id)>0 && Button(x,419,w,36,L.ShowInventory))
        {
            ShowInventory(row);
            return;
        }
        if (spawn && _spawn.Learned(row)) { Label(x,487,w,"✓  "+L.Learned,Safe,19,52,true); return; }
        bool showEffects = _tab==Tab.Editor && row.ShowsEnchantments && row.Sheet!=null && _section is 0 or 1;
        if (StackQueue.Busy) { Label(x,492,w,L.Verifying,Muted); return; }
        if (!Writable)
        {
            WarningLabel(x,488,w,_data.Target == null ? L.EditSolo : L.WriteUnavailable,Muted,16,70);
            if (showEffects) EffectSidebar(row,570);
            return;
        }
        if (spawn)
        {
            if (row.SpawnRestriction != null || ItemSpawner.Disabled)
            {
                WarningLabel(x,469,w,row.SpawnRestriction ?? L.SpawnUnavailable,Muted,16,87);
                return;
            }
            if (row.Variants)
            {
                Label(x,459,w,L.SpawnRarity,Muted,13);
                string[] grades = { L.Common,L.Magical,L.Cursed };
                for (int i=0;i<3;i++)
                    if (Button(x+i*100,493,96,39,grades[i],_variant==i)) _variant=i;
                Label(x,543,w,L.GameDecides,Muted,14);
            }
            else
            {
                QuantityField(row,454);
                if (row.Limit > 1) Presets(row,535);
            }
            var plan = SpawnRules.Plan(_grant.Text,row.Limit ?? 0);
            if (plan.Error!=null)
            {
                Fill(x-8,576,4,47,Danger);
                WarningLabel(x,571,w,plan.Error,Ink,16,57);
            }
            else Label(x,571,w,_data.Remaining > 0 ? L.WaitingNames :
                row.Variants ? $"{L.Add}   ×1     ·     {BrowseLabels.Grade(grade)}" :
                row.RealmItem ? $"{L.ToRealm}   ×{plan.Count}" :
                $"{L.Add}   ×{plan.Count}    ·    {L.NewCount} {_spawn.Owned(row.Id)+plan.Count}",Safe,16,57);
            bool story = SpawnRules.NeedsWarning(row.Category,row.Type,row.IsIchor);
            if (story) WarningLabel(x,634,w,L.QuestConfirmation,Accent,14,49);
            else Label(x,634,w,L.CapacityCheck,Muted,14,49);
            if (Button(x,692,w,46,L.AddToInventory,false,plan.Error == null && _data.Remaining == 0,true))
            {
                RequestGrant(row,plan.Count,_variant);
            }
            return;
        }

        if (_tab==Tab.Editor && row.Sheet is { } source && _draft?.Original==source.Revision &&
            PropertyRules.List(_draft) is { Length:>0 } properties)
        {
            PendingProperties(source,properties);
            return;
        }
        if (_tab==Tab.Editor && row.Sheet is { } details && _draft?.Original==details.Revision &&
            EnchantmentRules.List(_draft) is { Length:>0 } effects)
        {
            PendingEffects(details,effects);
            return;
        }

        if (_tab == Tab.Editor && row.Repair is { } gear)
        {
            Label(x,474,w,$"{L.Durability}    {gear.Amount} / {gear.Max}",Ink);
            if (Button(x,518,w,40,L.FullRepair,_repair == gear,Editing.CanRepair(gear,gear)))
                _repair = gear;
            if (_repair is { } draft)
            {
                bool valid = Editing.CanRepair(draft,gear);
                if (valid) Label(x,578,w,$"{draft.Amount}  →  {draft.Max}     (+{draft.Max-draft.Amount})",Accent,15,60);
                else WarningLabel(x,578,w,L.GearChanged,Accent,15,60);
                if (Button(x,684,w,45,L.ApplyRepair,false,valid,true))
                {
                    _repairing = true;
                    StackQueue.Repair(_data.Target!.Value,draft);
                }
                if (Button(x,741,w,37,L.Cancel)) _repair = null;
                return;
            }
            else if (gear.Amount == gear.Max) Label(x,581,w,L.NoRepair,Muted);
            else if (!gear.Repairable) WarningLabel(x,581,w,L.CannotRepair,Muted,15,54);
            else Label(x,581,w,$"{L.Recoverable}   +{gear.Max-gear.Amount}",Safe);
            if (showEffects) EffectSidebar(row,643);
            return;
        }

        if (showEffects) { EffectSidebar(row,475); return; }
        if (Bulk || row.Stack != null)
        {
            QuantityField(row,471);
            var stack = row.Stack;
            if (stack != null && _marked.Count == 0 && _edits.Count == 0 && _tab == Tab.Inventory)
            {
                var donors = _data.Inventory.Items.Select(i=>i.Stack).OfType<StackState>()
                    .Where(s=>stack.Compatible(s) && s.Count <= stack.Limit-stack.Count).ToArray();
                if (donors.Length > 0 && Button(x,575,w,32,_donor == null ? L.MergeStacks :
                    $"{L.Add} #{_donor.Key.Item.Index}  ×{_donor.Count}",_donor != null))
                {
                    _receiver = stack;
                    _donor = donors[(Array.IndexOf(donors,_donor)+1)%donors.Length];
                }
            }
            else if (_marked.Count > 0 && _tab == Tab.Inventory)
            {
                if (Button(x,575,92,32,L.Set)) StageMarked(row,0);
                if (Button(x+99,575,94,32,L.Add)) StageMarked(row,1);
                if (Button(x+200,575,95,32,L.Fill)) StageMarked(row,2);
            }
        }
        else if (_tab == Tab.Inventory && row.Repair != null)
            Label(x,474,w,$"{L.Durability}   {row.Repair.Amount} / {row.Repair.Max}",Muted,15,55);
        else WarningLabel(x,474,w,L.ViewProperties,Muted,15,55);
        if (Bulk && _marked.Count == 2 && _edits.Count == 0 && _receiver == null)
        {
            var a = _marked.Values.First();
            var b = _marked.Values.Last();
            var pair = StackRules.Pair(a,b,row.Stack,Live(a.Key),Live(b.Key));
            if (pair is { } selected)
            {
                if (Button(x,610,w,31,L.PrepareMerge))
                {
                    _receiver=selected.Receiver;
                    _donor=selected.Donor;
                    _marked.Clear();
                    _inventory.Reset(_inventory.All.Single(item=>item.Stack==_receiver));
                    return;
                }
            }
            else Presets(row,610);
        }
        else if (_receiver == null && (Bulk || row.Stack is { Limit: > 1 })) Presets(row,610);
        if (_receiver is { } receiver && _donor is { } donor)
        {
            var plan = StackRules.Plan(StackAction.Merge,receiver,Live(receiver.Key),"",donor,Live(donor.Key));
            bool valid = row.Stack == receiver && plan.Error == null && _edits.Count == 0 && _marked.Count == 0;
            WarningLabel(x,644,w,valid ? $"#{receiver.Key.Item.Index}   {receiver.Count} → {plan.Count}   ·   #{donor.Key.Item.Index} {L.WillDisappear}"
                : L.ResetMerge,Accent,14,39);
            if (Button(x,690,w,42,L.Merge,false,valid,true))
            {
                _undo = null;
                _merging = true;
                StackQueue.Submit(StackAction.Merge,receiver,"",donor);
            }
        }
        else if (_edits.Count > 0)
        {
            var edits = _edits.Values.ToArray();
            bool valid = Editing.CanApply(edits,_data.Inventory);
            string preview = $"{L.Changes}  ·  {edits.Length}";
            if (row.Stack != null && _edits.TryGetValue(row.Stack.Key,out var q))
                preview += $"     {q.Original.Count} → {q.Input}";
            if (valid) Label(x,644,w,preview,Safe,14,40);
            else WarningLabel(x,644,w,L.CheckQuantity,Accent,14,40);
            if (Button(x,690,w,42,$"{L.Apply}  ·  {edits.Length}",false,valid,true))
            {
                _submitted = edits;
                _undo = null;
                StackQueue.SubmitBatch(_data.Target!.Value,edits);
            }
        }
        else if (_undo is { } undo && Editing.CanApply(undo,_data.Inventory))
        {
            if (Button(x,690,w,42,$"{L.UndoQuantity}  ·  {undo.Length}"))
            {
                _undo = null;
                StackQueue.SubmitBatch(_data.Target!.Value,undo);
            }
        }
        if (Pending(Tab.Inventory) || _repair != null)
        {
            if (Button(x,741,w,37,L.Cancel)) ClearItems();
        }
        else if (_tab == Tab.Inventory) DiscardToggle();
    }

    private void StageMarked(ItemRow row, int mode)
    {
        if (mode != 2 && SpawnRules.Plan(Amount(row),int.MaxValue).Error != null)
        { Fail(L.PositiveAmount); return; }
        var edits = new List<Quantity>();
        foreach (var stack in _marked.Values)
        {
            long count = mode == 2 ? stack.Limit : long.Parse(Amount(row)) + (mode == 1 ? stack.Count : 0);
            if (Live(stack.Key) != stack || count > stack.Limit ||
                _edits.TryGetValue(stack.Key, out var pending) && pending.Original != stack)
            { Fail($"{L.Stack} #{stack.Key.Item.Index} {L.ChangedOrFull}"); return; }
            edits.Add(new(stack,count.ToString()));
        }
        foreach (var edit in edits)
        {
            if (edit.Original.Count.ToString() == edit.Input) _edits.Remove(edit.Original.Key);
            else _edits[edit.Original.Key] = edit;
        }
    }

    private void Presets(ItemRow row,int y)
    {
        int max = Bulk ? _marked.Values.Min(s => s.Limit) : row.Limit ?? 0;
        bool spawn = _tab == Tab.Spawn;
        var quantity = spawn ? _grant : default;
        int[] amounts = { 1,5,10 };
        for (int i=0;i<amounts.Length;i++)
        {
            var (label, value) = quantity.Preset(amounts[i], max);
            if (Button(1044+100*i,y,95,31,label,!spawn && Amount(row)==label,value!=null) && value!=null)
            {
                Stage(row,value);
                _focus=Focus.None;
            }
        }
    }

    private void QuantityField(ItemRow row,int y)
    {
        string value = Amount(row);
        int limit = Bulk ? _marked.Values.Min(s => s.Limit) : row.Limit ?? 0;
        bool parsed = int.TryParse(value,out int n);
        Label(1044,y,295,Bulk ? $"{L.ForSelection}  ·  {_marked.Count}" : L.QuantityTitle,Muted,13);
        y += 31;
        if (Repeat(1044,y,42,39,"−",parsed && n>1)) Stage(row,(n-1).ToString());
        if (Button(1092,y,110,39,value+(_focus == Focus.Quantity ? "|" : ""),_focus == Focus.Quantity))
        { _focus = Focus.Quantity; _replace = true; }
        if (Repeat(1208,y,42,39,"+",parsed && n<limit)) Stage(row,(n+1).ToString());
        if (row.Denomination != null)
        {
            var preset = _grant.Preset(100,limit);
            if (Button(1256,y,83,39,preset.Label,false,preset.Value!=null) && preset.Value!=null)
                Stage(row,preset.Value);
        }
        else if (Button(1256,y,83,39,L.Max,false,limit>0)) Stage(row,limit.ToString());
        if (_tab != Tab.Spawn && !Bulk) Label(1044,y+40,295,$"{L.Current}   {row.Count}     ·     {L.Limit}   {limit}",Muted,13);
    }
}
