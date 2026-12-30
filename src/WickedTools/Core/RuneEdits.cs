namespace WickedTools.Core;

internal readonly record struct RuneCost(long Focus,long Stamina,long Health);

internal readonly record struct RuneSlot(long Id, bool Unlocked, bool Fixed, bool Extractable,
    bool Weapon=false, bool Overwritten=false)
{
    internal bool BuiltIn => Weapon && Id!=0 && (Fixed || !Unlocked || !Extractable);
    internal bool Editable => BuiltIn || Unlocked && !Fixed && (Id==0 || Extractable);
    internal bool CanOpen(int index) => (Weapon ? index>=0 : index is 2 or 3) && !Unlocked && !Fixed && Id==0;
    internal bool Selectable(int index) => Editable || CanOpen(index) || Id!=0;

    internal bool CanTransferTo(RuneSlot other) =>
        Weapon==other.Weapon && Id!=0 && Id!=other.Id && Editable && other.Editable;
}

internal enum RuneOperation { Install, Unlock, Remove, Transfer, Extract }

internal sealed record RuneEdit(LocalTarget Owner, RuneSlot[] Before, int Index, long Id,
    RuneOperation Operation=RuneOperation.Install, int Destination=-1)
{
    internal bool Unlock => Operation==RuneOperation.Unlock;

    internal bool Matches(LocalTarget live, RuneSlot[] slots)
    {
        if (Owner.Session==0 || Owner!=live || (uint)Index>=(uint)slots.Length ||
            !Before.SequenceEqual(slots) || (Operation!=RuneOperation.Transfer && Destination!=-1)) return false;
        var source=slots[Index];
        return Operation switch
        {
            RuneOperation.Unlock => Id==0 && source.CanOpen(Index),
            RuneOperation.Install => Id!=0 && source.Editable && !slots.Any(x=>x.Id==Id),
            RuneOperation.Remove => !source.Weapon && Id==0 && source.Editable && source.Id!=0,
            RuneOperation.Extract => Id==0 && source.Editable && source.Id!=0,
            RuneOperation.Transfer => Id==0 &&
                (uint)Destination<(uint)slots.Length && Destination!=Index &&
                source.CanTransferTo(slots[Destination]),
            _ => false
        };
    }

    internal bool Confirmed(RuneSlot[] after)
    {
        if (Before.Length!=after.Length || !Matches(Owner,Before)) return false;
        if (Operation==RuneOperation.Transfer && Before[Index].Weapon &&
            after.Count(s=>s.Unlocked)!=Before.Count(s=>s.Unlocked)) return false;
        for (int i=0;i<after.Length;i++)
        {
            var expected=Before[i];
            if (expected.Weapon && Operation==RuneOperation.Transfer && (i==Index || i==Destination))
            {
                // SwapRunes owns the static/override flags. Check the actual occupants and
                // accept unlock flags attached either to the positions or to the two runes.
                int other=i==Index ? Destination : Index;
                if (!after[i].Weapon || after[i].Id!=Before[other].Id ||
                    (after[i].Id==0 && !after[i].Editable)) return false;
                continue;
            }
            if (i==Index)
            {
                if (Operation==RuneOperation.Install)
                {
                    if (after[i].Id!=Id || !after[i].Unlocked || after[i].Fixed || after[i].Weapon!=expected.Weapon) return false;
                    continue;
                }
                expected=Operation switch
                {
                    RuneOperation.Unlock => expected with { Unlocked=true },
                    RuneOperation.Extract when expected.BuiltIn => new RuneSlot(0,true,false,false,Weapon:true),
                    RuneOperation.Remove or RuneOperation.Extract => expected with { Id=0, Extractable=false },
                    _ => Before[Destination]
                };
                if (expected.Weapon) expected=expected with { Overwritten=after[i].Overwritten };
            }
            else if (i==Destination) expected=Before[Index];
            if (after[i]!=expected) return false;
        }
        return true;
    }

    internal bool ConfirmedExtraction(RuneSlot[] after,long countBefore,long countAfter) =>
        Operation==RuneOperation.Extract && countAfter>0 && countBefore==countAfter-1 && Confirmed(after);

    internal bool ConfirmedBuiltIn(RuneSlot[] after,long held,long count) =>
        Operation is RuneOperation.Install or RuneOperation.Extract && count>0 && held==count-1 &&
        Confirmed(after) && Before[Index].BuiltIn;

    internal bool TryInstall(LocalTarget owner,Func<RuneSlot[]> read,Func<RuneEdit,bool> extract,
        Func<bool> canInsert,Func<bool> setAndVerifySlot,Action clearNew)
    {
        if (Operation!=RuneOperation.Install || !Matches(owner,read())) return false;
        var install=this;
        if (Before[Index].Id!=0)
        {
            var removal=this with { Operation=RuneOperation.Extract, Id=0 };
            if (!extract(removal)) return false;
            // The old rune is now in the bag. Only the empty slot can be restored.
            var empty=read();
            if (!removal.Confirmed(empty)) throw new InvalidOperationException("Unexpected slots after rune extraction");
            install=this with { Before=empty.ToArray() };
        }
        return canInsert() && install.TryChange(owner,read,setAndVerifySlot,clearNew);
    }

    internal bool TryChange(LocalTarget owner,Func<RuneSlot[]> read,Func<bool> change,Action restore)
    {
        // Slot-only rollback cannot undo an inventory transfer.
        if (Unlock || Operation==RuneOperation.Extract || !Matches(owner,read()) ||
            (Operation==RuneOperation.Install && Before[Index].Id!=0)) return false;
        bool committed=false;
        try
        {
            committed=change() && Confirmed(read());
            return committed;
        }
        finally
        {
            if (!committed)
            {
                restore();
                if (!Before.SequenceEqual(read()))
                    throw new InvalidOperationException("Could not restore original rune slots");
            }
        }
    }
}
