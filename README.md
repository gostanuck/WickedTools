<p align="center">
  <img src="docs/images/wicked-tools.svg" width="100%" alt="WickedTools">
</p>

<h1 align="center">WickedTools — No Rest for the Wicked Mod &amp; In-Game Toolkit</h1>

**WickedTools** is an open-source MelonLoader mod by [gostanuck](https://github.com/gostanuck) for the Steam version of **No Rest for the Wicked (NRFTW)** on Windows. Spawn items, manage your inventory and preview character builds in a local single-player world.

<p align="center">
  <strong><a href="https://github.com/gostanuck/WickedTools/releases/download/v0.0.1-beta/WickedTools-0.0.1-beta-win-x64.zip">Download beta v0.0.1 for Windows x64</a></strong>
  &nbsp; · &nbsp; <a href="#install-or-update">Installation</a>
  &nbsp; · &nbsp; <a href="https://github.com/gostanuck/WickedTools/releases">Releases</a>
  &nbsp; · &nbsp; <a href="https://github.com/gostanuck/WickedTools/issues">Issues</a>
  &nbsp; · &nbsp; <a href="LICENSE">License</a>
</p>

## Inside the mod

Press <kbd>F10</kbd> at the main menu to browse the catalog. The interface follows the game's text language. Search works across all 12 supported languages, so you can find an item by its English name even when you play in another language.

**Item Editor** · Select a weapon or piece of armor to customize its rarity and enchantments. You can also swap weapon runes, redistribute exaltations and repair damaged gear.

[![Item Editor showing the level, rarity, durability and repair options for Watchman's Halberd](docs/images/item-editor-en.png)](docs/images/item-editor-en.png)

| Spawn Item | Inventory |
| :--- | :--- |
| [![Item spawner with category and rarity filters and a preview of the selected weapon](docs/images/spawn-item-en.png)](docs/images/spawn-item-en.png) | [![Inventory editor showing equipped gear, stack counts and item details](docs/images/inventory-en.png)](docs/images/inventory-en.png) |
| Find items by name or ID in the item spawner, filter by rarity and choose how many to add. | Find equipped gear, adjust quantities and merge compatible stacks in the inventory editor. |

**Character Editor** · Adjust your level and XP or redistribute attribute points. Preview how your choices affect maximum health, equip load and weapon damage before applying them.

[![Character Editor preview showing four points allocated, maximum health rising from 120 to 125 and weapon damage rising from 36 to 39](docs/images/character-editor-en.png)](docs/images/character-editor-en.png)

| Game Rules | Construction |
| :--- | :--- |
| [![Game Rules showing damage and healing controls alongside current and proposed values](docs/images/game-rules-en.png)](docs/images/game-rules-en.png) | [![Construction showing materials delivered, stored and still needed for the Smithy and Workshop](docs/images/construction-en.png)](docs/images/construction-en.png) |
| Review gameplay modifiers for XP, gathering, damage taken and healing before applying them to the current session. | Check deliveries, your bag and personal chests against project requirements. Get only the materials still missing. |

*These screenshots show the English interface of beta v0.0.1 in the standalone preview. It uses sample items and placeholder icons. Select an image to view it at full size.*

[Using the editors](docs/GAME_CAPABILITIES.md#using-the-editors) · [How inventory changes work](docs/ARCHITECTURE.md#inventory-changes)

## Install or update

> [!WARNING]
> **Back up your saves first.** The game keeps running while the menu is open and can autosave your changes. Adding quest items early can disrupt progression. For your first session, use a separate character and a local world.

### Compatibility

| Component | Supported configuration |
| --- | --- |
| Game | Steam public branch, Build ID **22928553** (**29466** in the main menu) |
| Platform | Windows x64 |
| Loader | [MelonLoader 0.7.5 x64](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.5) |
| Runtime | [.NET 6 Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) |

The [beta v0.0.1 release](https://github.com/gostanuck/WickedTools/releases/tag/v0.0.1-beta) uses Steam's default public branch. WickedTools checks the game build and Unity IL2CPP metadata at startup. If either changes, the mod disables access to game data until a compatible build is available.

### Setup

1. Close the game. Copy `%USERPROFILE%\AppData\LocalLow\Moon Studios\NoRestForTheWicked\DataStore` to a safe location.
2. In Steam, right-click **No Rest for the Wicked** and select **Manage → Browse local files**.
3. Install the runtime and MelonLoader if needed. After installing MelonLoader for the first time, launch the game through Steam, wait for the main menu, then exit. This generates the libraries the mod needs.
4. Download [WickedTools-0.0.1-beta-win-x64.zip](https://github.com/gostanuck/WickedTools/releases/download/v0.0.1-beta/WickedTools-0.0.1-beta-win-x64.zip). Copy `Mods\WickedTools.dll` from the ZIP into the game's `Mods` folder beside `NoRestForTheWicked.exe`. When updating, replace the old DLL and keep only one copy.
5. Launch the game and press <kbd>F10</kbd>. Allow the catalog to load the first time.

### Controls

| Action | Keyboard | Controller |
| --- | --- | --- |
| Move between controls | <kbd>Tab</kbd> or <kbd>Shift</kbd> + <kbd>Tab</kbd> | D-pad or left stick |
| Select | <kbd>Enter</kbd> | A / × |
| Back | <kbd>Esc</kbd> | B / ○ |

Use the mouse or controller bumpers to switch tabs. Open **Settings** to change the menu shortcut, adjust the interface scale or disable background blur.

## Common questions

**Do I need a separate No Rest for the Wicked trainer?**

No. The WickedTools mod runs inside the game. Open **Game Rules** to adjust modifiers and reapply them after switching characters or restarting the game.

**Can I use the editors in co-op?**

No. Enter a local single-player world to change items, characters or game rules.

**Can I use WickedTools with other No Rest for the Wicked mods?**

Compatibility depends on the combination. If two mods change the same rule, try WickedTools on its own with a separate test character before reporting a conflict.

## Troubleshooting and removal

- **F10 does nothing.** Check the saved shortcut, confirm the DLL path and look for `WickedTools.dll` in `MelonLoader\Latest.log`.
- **Editing is unavailable.** Check the Steam build against the [compatibility table](#compatibility) and look for `compatible=False` in the startup log.
- **Uninstall.** Close the game and move `WickedTools.dll` out of `Mods`. To reset preferences, move `UserData\WickedTools.json` out of the game folder. Removing the mod leaves saved changes in place.

If a problem persists, [open an issue](https://github.com/gostanuck/WickedTools/issues) with the Steam Build ID, WickedTools version, MelonLoader version and steps to reproduce it. If you use other NRFTW mods, list them too. Remove personal paths and player identifiers from any log excerpts.

## Build from source

Get the source from the official [gostanuck/WickedTools repository](https://github.com/gostanuck/WickedTools). Install the [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) and complete the MelonLoader setup above. The build uses the libraries generated in `MelonLoader\Il2CppAssemblies` on your machine. From the repository root, run the following in PowerShell.

```powershell
.\Build-Mod.ps1 -TargetFramework net6.0 -ForDistribution
```

The script verifies the build and writes `src\WickedTools\bin\Release\net6.0\WickedTools.dll`. It leaves your installed copy unchanged.

## License and credits

WickedTools is licensed under the [GNU General Public License, version 3 only](LICENSE) (`GPL-3.0-only`). See the [distribution notice](NOTICE.txt) for the corresponding source code and warranty disclaimer.

The interface uses Phosphor Icons under the [MIT License](src/WickedTools/UI/Phosphor.LICENSE.txt). The game and MelonLoader are distributed separately under their own terms.
