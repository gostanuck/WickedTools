# Wicked Tools · beta v0.0.1

Wicked Tools adds an in-game item catalog, inventory manager and character editor to **No Rest for the Wicked**. Press **F10** to browse the catalog from the main menu. Enter a local single-player world to make changes.

[Download for Windows x64](https://github.com/gostanuck/WickedTools/releases/download/v0.0.1-beta/WickedTools-0.0.1-beta-win-x64.zip) · [Release notes](https://github.com/gostanuck/WickedTools/releases/tag/v0.0.1-beta) · [Detailed guide in Russian](docs/GUIDE.ru.md)

> [!WARNING]
> **Back up your saves before editing.** The game keeps running while the menu is open and can autosave your changes. Adding quest items early can disrupt progression. For your first session, use a separate character and a local world.

## Compatibility

| Component | Supported configuration |
| --- | --- |
| Game | Steam public branch, Build ID **22928553** (main menu **29466**) |
| Platform | Windows x64 |
| Loader | [MelonLoader 0.7.5 x64](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.5) |
| Runtime | [.NET 6 Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) |

The beta label refers to Wicked Tools. Leave Steam on the default public branch. The mod checks the game build and IL2CPP metadata at startup. If a game update changes either, access to game data stays disabled until a compatible mod build is available.

## Install or update

1. Close the game. Copy `%USERPROFILE%\AppData\LocalLow\Moon Studios\NoRestForTheWicked\DataStore` to a safe location.
2. In Steam, right-click **No Rest for the Wicked** and select **Manage → Browse local files**.
3. Install the runtime and MelonLoader if needed. After installing MelonLoader for the first time, launch the game through Steam, wait for the main menu, then exit. This generates the libraries the mod needs.
4. Download [WickedTools-0.0.1-beta-win-x64.zip](https://github.com/gostanuck/WickedTools/releases/download/v0.0.1-beta/WickedTools-0.0.1-beta-win-x64.zip). Copy `Mods\WickedTools.dll` from the ZIP into the game's `Mods` folder beside `NoRestForTheWicked.exe`. When updating, replace the old DLL and keep only one copy.
5. Launch the game and press **F10**. Allow the catalog to load the first time.

## What you can do

| Tool | Actions |
| --- | --- |
| Item catalog | Search by name or ID, filter by category or rarity, and add items to your inventory. |
| Inventory | Find equipped gear, adjust stack sizes and merge compatible stacks. |
| Equipment editor | Repair gear, swap weapon runes, change enchantments and redistribute exaltations. |
| Character editor | Adjust level and experience, preview attribute changes and redistribute points. |
| Building projects | Check project progress and see which materials are missing. |
| Game rules | Review and apply gameplay modifiers for the current session. |

The menu follows the game's text language. Search works across all 12 supported languages. Use a mouse, keyboard or compatible controller. Open **Settings** to change the menu shortcut, adjust the interface scale or disable background blur.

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
