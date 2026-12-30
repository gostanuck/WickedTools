using Il2Cpp;
using Il2CppMoon.Forsaken;
using Il2CppMoon.GameSession;
using Il2CppMoon.TheLoop;
using Il2CppPhoton.Deterministic;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Items;
using GameCore = Il2CppMoon.Forsaken.Core;

namespace WickedTools.Inventory;

internal static class InventoryReader
{
    internal static Snapshot Read(bool inspectDiscard = false)
    {
        var view = GameView.Ready();
        if (view == null) return Waiting(L.LoadingGame);
        var context = GameCore.AssetCtx?.TryCast<RuntimeAssetResolutionContext>();
        if (context == null) return Waiting(L.WaitingItems);

        return view.ClientFlow.Item1.Stage switch
        {
            ClientFlowStage.MainMenu => ReadSelection(view, context),
            ClientFlowStage.InGame => ReadWorld(view, context, inspectDiscard),
            _ => Waiting(L.RefreshAfterEntry)
        };
    }

    private static Snapshot Waiting(string message, bool warning = false) =>
        new(Array.Empty<ItemRow>(), message) { SourceWarning = warning };

    private static SaveDataManager.Character? SelectedSave(ViewFrame view, out bool onlySave)
    {
        onlySave = false;
        var menu = view.ClientFlow.Item1.MainMenuStageState?.MainMenu;
        var panel = menu?.mainMenuSelectScreen?.MainMenuCharacterPanel;
        var portraits = panel?.m_portraits;
        if (portraits != null)
        {
            for (int i = 0; i < portraits.Count; i++)
            {
                var portrait = portraits[i];
                if (portrait == null || portrait.IsDefault || portrait.ChosenCharacter == null ||
                    !portrait.ChosenCharacter.activeSelf) continue;
                var index = portrait.CharacterIndex;
                if (index is not null && index.IsValid) return index.Real;
            }
        }

        var saves = view.SaveDataManager?.Characters;
        if (saves is null || saves.Count == 0) return null;
        if (Guid.TryParse(MainMenuCharacterPanel.SelectedCharacterId, out var selectedId))
        {
            for (int i = 0; i < saves.Count; i++)
            {
                var save = saves[i];
                if (Guid.TryParse(save.LocalSaveId.ToString(), out var id) && selectedId == id)
                    return save;
            }
        }
        if (saves.Count != 1) return null;
        onlySave = true;
        return saves[0];
    }

    private static Snapshot ReadSelection(ViewFrame view, RuntimeAssetResolutionContext context)
    {
        var character = SelectedSave(view, out var onlySave);
        // Value-type wrappers overload == and cannot compare against a null argument.
        if (character is null) return Waiting(L.SelectCharacter,warning:true);
        string source = onlySave ? L.OnlyCharacter : L.SelectedCharacter;
        CharacterContents? contents;
        var status = character.Status;
        if (status == SaveEntryStatus.ContentsAvailable)
        {
            contents = character.GetContentsCopy()?.Contents;
            source += $" · {L.SavedData}";
        }
        else if (status == SaveEntryStatus.Metadata)
        {
            // The main menu may contain just the portrait. Only read the matching local save.
            var offline = view.OfflineSaveData;
            var id = character.LocalSaveId;
            if (offline == null || !offline.m_isInitialized || offline.IO == null ||
                !offline.IO.TryReadCharacter(id, out var metadata, out var bytes))
                return Waiting(L.NoLocalSave,warning:true);
            contents = SaveDataManager.DeserializeCharacter(offline.AccountID,
                new Il2CppSystem.Nullable<Il2CppSystem.Guid>(), id, metadata, bytes)?.Contents;
            source += $" · {L.DiskCopy}";
        }
        else return Waiting($"{L.SaveStatus} {status}. {L.RefreshLater}",warning:true);

        #if WICKED_EDITOR_LAB || WICKED_HERO_LAB
        MelonLogger.Msg($"lab=selection test={contents?.CharacterName == "WtTest"} level={contents?.Level}");
        #endif
        var entries = contents?.Inventory;
        if (entries == null) return Waiting(L.NoSnapshot,warning:true);
        var rows = new List<ItemRow>();
        int skipped = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            try
            {
                var entry = entries[i];
                var item = entry?.Item;
                if (item is null || !item.ItemData.Id.IsValid) continue;
                var id = item.ItemData.Id;
                if (!context.m_assetByGuid.TryGetValue(id, out var asset) ||
                    asset?.TryCast<HeroItemData>() is not { } data)
                {
                    skipped++;
                    continue;
                }
                var row = ItemCatalog.Describe(context, data, null);
                rows.Add(row with
                {
                    Count = data.CanBeStacked ? item.Stack.Count : 1,
                    Rarity = item.Rarity.ToString(),
                    Level = item.Level,
                    Equipped = entry!.Slot != EquipmentSlot.None, Slot = entry.Slot == EquipmentSlot.None ? $"#{i + 1}" : entry.Slot.ToString()
                });
            }
            catch (Exception error)
            {
                if (skipped++ == 0) MelonLogger.Warning($"module=inventory source=menu index={i} error={error}");
            }
        }
        var learned=new HashSet<long>();
        if (contents?.LearnedRecipes is { } saved)
            for (int i=0;i<saved.Length;i++)
                if (saved[i].Id.IsValid) learned.Add(saved[i].Id.Value);
        return new Snapshot(rows.ToArray(),source,skipped,SavedRecipes:learned)
        { Balance = contents?.Gold is int gold && gold >= 0 ? new Wallet(gold) : null };
    }

    internal static EntityId Identity(EntityRef entity) => new(entity.Index, entity.Version);

    internal static LocalTarget? CurrentTarget()
    {
        if (GameView.Ready() is not { } view || GameView.Verified(view) is not { } frame) return null;
        var game = view.GetQtnGameView();
        if (game == null || game.IsDisposed() || !view.Players.Item2.TryGetLocalPlayerRef(game, out var player) ||
            !game.IsLocalPlayer(player)) return null;
        var session = LocalSession(frame, player);
        if (session == 0) return null;
        var hero = frame.GetPlayerHero(player);
        return hero.IsValid && frame.Exists(hero) ? new LocalTarget(session, player._index, Identity(hero)) : null;
    }

    internal static nint LocalSession(Frame frame, PlayerRef player)
    {
        var game = frame.Game;
        var session = game?.Session;
        if (session == null || session.IsDestroyed || game!.m_isSessionTerminationQueued) return 0;
        bool local = StackRules.LocalOnly(session.GameMode == DeterministicGameMode.Local,
            session.IsLocal, session.IsOnline, session.IsReplay, session.IsRunning, session.LocalPlayers.Count);
        if (!local || !game.IsOffline || session.LocalPlayers[0]._index != player._index)
        {
            return 0;
        }
        // Used solely as a session identity. Never reconstruct an object from this value.
        return session.Pointer;
    }

    private static bool _seenWorld;
    private static Snapshot ReadWorld(ViewFrame view, RuntimeAssetResolutionContext context, bool inspectDiscard)
    {
        var frame = GameView.Verified(view);
        var game = view.GetQtnGameView();
        if (frame == null || game == null || game.IsDisposed() ||
            !view.Players.Item2.TryGetLocalPlayerRef(game, out var player) || !game.IsLocalPlayer(player))
            return Waiting(L.WaitingPlayer);
        var hero = frame.GetPlayerHero(player);
        if (!hero.IsValid || !frame.Exists(hero)) return Waiting(L.WaitingCharacter);
        if (!_seenWorld) MelonLogger.Msg("module=world read=personal");
        var snapshot = ReadItems(frame, player, hero, context, inspectDiscard);
        if (!_seenWorld) MelonLogger.Msg($"module=world read=hero gear={snapshot.Items.Count(i => i.Repair != null)}");
        var stats = HeroReader.Read(frame, hero);
        if (!_seenWorld) MelonLogger.Msg($"module=world read=capacity level={stats?.Level} resources={stats?.Resources.Length}");
        var caps = EquipmentReader.ReadCapacity(frame, hero);
        _seenWorld = true;
        return snapshot with { Hero = stats, Capacities = caps, Upgrades = HeroUnlocks.ReadUpgrades(frame,hero,caps),
            Balance = WalletService.Read(frame,hero) };
    }

    // A simulation tick must not touch Unity's view, asset wrappers or the save manager.
    internal static Snapshot ReadItems(Frame frame, PlayerRef player, EntityRef hero,
        RuntimeAssetResolutionContext? context = null, bool inspectDiscard = false)
    {
        nint session = 0;
        try { session = LocalSession(frame, player); }
        catch (Exception error) { MelonLogger.Warning($"module=stacks access=read error={error}"); }
        // Both shared realm items and storage are outside the hero's personal inventory.
        var enumerator = InventoryAPI.GetInventoryItems(frame, hero, false, false).GetEnumerator();
        var rows = new List<ItemRow>();
        var seen = new HashSet<(int Index, int Version)>();
        int skipped = 0;
        var currency=context!=null ? ItemCatalog.IchorId(frame) : default;
        while (enumerator.MoveNext())
        {
            var entity = enumerator.Current.Entity;
            if (!seen.Add((entity.Index, entity.Version)))
                throw new InvalidOperationException("Repeated inventory entity");
            if (!entity.IsValid || !frame.Exists(entity)) { skipped++; continue; }

            try
            {
                var data = ItemsAPI.GetOldData(frame, entity);
                if (data == null) { skipped++; continue; }
                var row = context != null ? ItemCatalog.Describe(context, data, frame,currency)
                    : new ItemRow(data.Guid.Value, "", "", ItemsAPI.ItemToInventoryCategory(frame, data).ToString(),
                        "", "", null) { Family = ItemCatalog.Family(data.ItemType) };
                int limit = ItemsAPI.GetMaxItemsInStack(frame, entity, hero);
                bool equipped = EquipmentAPI.IsItemEquipped(frame, hero, entity);
                row = row with
                {
                    Count = ItemsAPI.GetCount(frame, entity),
                    Limit = limit > 0 ? limit : row.Limit,
                    Type = ItemsAPI.GetItemType(frame, entity).ToString(),
                    Rarity = ItemsAPI.GetRarity(frame, entity).ToString(),
                    Level = ItemsAPI.GetLevel(frame, entity),
                    Equipped = equipped, Instance = Identity(entity), Slot = $"#{entity.Index}"
                };
                var key = new StackKey(session, player._index, Identity(hero), Identity(entity));
                if (row.Category == "Gear" && !data.IsRealmInventoryItem &&
                    Identity(InventoryAPI.GetInventoryOwner(frame, entity)) == Identity(hero))
                {
                    row = EquipmentReader.Describe(frame, entity, row, key, context);
                    if (context != null && session != 0 && row.Count == 1)
                        row = ItemEditor.Describe(frame, entity, row, key, data);
                }
                if (session != 0 && (!equipped || row.Category == "Food") && data.CanBeStacked && !data.IsRealmInventoryItem &&
                    data.UniqueItemConfig?.IsUnique != true &&
                    SpawnRules.EditableStack(row.Category,data.FilterType.ToString(),data.CanBeDropped || data.CanBeDestroyed) &&
                    row.Count is int count && row.Level is int level && StackRules.Valid(count, limit) && ItemsAPI.CanBeStacked(frame, entity) &&
                    Identity(InventoryAPI.GetInventoryOwner(frame, entity)) == Identity(hero))
                {
                    row = row with { Stack = new StackState(key, row.Id, row.Category, row.Type, row.Rarity,
                        level, count, limit, equipped) };
                }
                if (inspectDiscard && session != 0 && !equipped)
                    row = row with { Discard = DiscardService.Inspect(frame,hero,entity,data,key,row) };
                rows.Add(row);
            }
            catch (Exception error)
            {
                if (skipped++ == 0) MelonLogger.Warning($"module=inventory source=world error={error}");
            }
        }
        string access = session != 0 && skipped == 0 ? $"{L.Local} · {L.AvailableStacks} {rows.Count(x => x.Stack != null)}"
            : L.ReadOnlyLower;
        return new Snapshot(rows.ToArray(), $"{L.PersonalInventory} · {L.Frame} {frame.Number} · {access}", skipped);
    }
}
