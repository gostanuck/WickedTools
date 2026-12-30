<h1 align="center">
  <img src="docs/images/wicked-tools.svg" width="100%" alt="Wicked Tools for No Rest for the Wicked">
</h1>

<p align="center">
  Browse the item catalog, edit gear and plan your character build in a local single-player world.
</p>

<p align="center">
  <strong><a href="https://github.com/gostanuck/WickedTools/releases/download/v0.0.1-beta/WickedTools-0.0.1-beta-win-x64.zip">Download beta v0.0.1 for Windows x64</a></strong>
  &nbsp; · &nbsp; <a href="#install-or-update">Installation</a>
  &nbsp; · &nbsp; <a href="https://github.com/gostanuck/WickedTools/releases/tag/v0.0.1-beta">Release notes</a>
</p>

## Inside the mod

Press <kbd>F10</kbd> at the main menu to explore the catalog. Enter a local single-player world to change items or character stats. The interface follows the game's text language, and you can search across all 12 supported languages.

**Item Editor** · Inspect a weapon, change its enchantments, swap runes or repair it without leaving the editor.

[![Item Editor showing the level, rarity, durability and repair options for Watchman's Halberd](docs/images/item-editor-en.png)](docs/images/item-editor-en.png)

| Spawn Item | Inventory |
| :--- | :--- |
| [![Spawn Item with item categories, rarity filters and an inventory preview](docs/images/spawn-item-en.png)](docs/images/spawn-item-en.png) | [![Inventory list showing equipped gear, stack counts and item details](docs/images/inventory-en.png)](docs/images/inventory-en.png) |
| Find items by name or ID, filter by rarity and choose how many to add. | Locate equipped gear, change quantities and merge compatible stacks. |

**Character Editor** · Adjust your level and XP or redistribute attribute points. Preview how your choices affect maximum health, equip load and weapon damage before applying them.

[![Character Editor preview showing four points allocated, maximum health rising from 120 to 125 and weapon damage rising from 36 to 39](docs/images/character-editor-en.png)](docs/images/character-editor-en.png)

| Game Rules | Construction |
| :--- | :--- |
| [![Game Rules showing damage and healing controls alongside current and proposed values](docs/images/game-rules-en.png)](docs/images/game-rules-en.png) | [![Construction showing materials delivered, stored and still needed for the Smithy and Workshop](docs/images/construction-en.png)](docs/images/construction-en.png) |
| Adjust damage taken and healing, then review the changes before applying them to this session. | Check deliveries, your bag and personal chests against project requirements. Get only the materials still missing. |

*These screenshots show the English interface of beta v0.0.1 in the standalone preview. It uses sample items and placeholder icons. Select an image to view it at full size.*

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

The beta label refers to Wicked Tools. Leave Steam on the default public branch. The mod checks the game build and IL2CPP metadata at startup. If either changes, the mod disables access to game data until a compatible build is available.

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

## Troubleshooting and removal

- **F10 does nothing.** Check the saved shortcut, confirm the DLL path and look for Wicked Tools in `MelonLoader\Latest.log`.
- **Editing is unavailable.** Check the Steam build and make sure you are in a local single-player world.
- **Uninstall.** Close the game and move `WickedTools.dll` out of `Mods`. To reset preferences, move `UserData\WickedTools.json` out of the game folder. Removing the mod leaves saved changes in place.

## Build from source

Install the [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) and complete the MelonLoader setup above. The build uses the libraries generated in `MelonLoader\Il2CppAssemblies` on your machine. From the repository root, run the following in PowerShell.

```powershell
.\Build-Mod.ps1 -TargetFramework net6.0 -ForDistribution
```

The script verifies the build and writes `src\WickedTools\bin\Release\net6.0\WickedTools.dll`. It leaves your installed copy unchanged.

## License and credits

Wicked Tools is licensed under the [GNU General Public License, version 3 only](LICENSE) (`GPL-3.0-only`). See the [distribution notice](NOTICE.txt) for the corresponding source code and warranty disclaimer.

The interface uses Phosphor Icons under the [MIT License](src/WickedTools/UI/Phosphor.LICENSE.txt). The game and MelonLoader are distributed separately under their own terms.
