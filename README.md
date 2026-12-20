# pleb-tools

Small tools for Windows, games, and everyday fixes.

## Set up Windows 11

Double-click **setup.cmd** in the repository root, or run these commands in PowerShell.

```powershell
git clone https://github.com/IngPleb/pleb-tools.git
cd pleb-tools
.\setup.cmd
```

1. Choose both apps or just one. For Mac Controls, pick Left Win or Left Alt as Command. Enter keeps your current layout and defaults to Left Win on a fresh install.
2. Review the preview. Mac Controls also swaps Y/Z and remaps the OEM layout key. Setup backs up the active PowerToys profile before transferring recognized overlapping mappings.
3. If the .NET 10 SDK is missing, setup offers to install it with WinGet. You can also [install the SDK manually](https://dotnet.microsoft.com/download/dotnet/10.0). The first build needs internet access.
4. Type **y** to install. Each app starts immediately and at sign-in for your account. Look in the tray overflow for the Command or tiled-window icon.

Run setup again to update. The apps install separately, so a failure in the second leaves the first installed.

| Command | What it does |
| --- | --- |
| `.\setup.cmd -Preview` | Check both apps without installing anything |
| `.\setup.cmd -Tool MacControls -Layout Swapped` | Choose Left Alt as Command and Left Win as Option |
| `.\setup.cmd -Tool AppExpose` | Install just the window switcher |
| `.\setup.cmd -Uninstall` | Choose what to remove and confirm |

If typing turns into shortcuts, release the keys and **tap Escape twice** or choose **Reset modifiers** from the Mac Controls tray menu.

## Windows applications

### [Mac Controls for Windows](apps/windows/mac-controls)

Use physical **Left Win** as a macOS-style Command key and **Left Alt** as an
Option key for editing controls and a direct Unicode symbol layer. The
setup also preserves the existing personal Y/Z, layout-key, and Alt+J mappings.

### [App Exposé](apps/windows/app-expose)

Press **Right Windows + -** to see live previews of every window belonging to the
currently focused application, then switch with the keyboard or mouse.

## Games

### [Steam Logi Ring Guard](scripts/games/steam-logi-ring-guard)

Finds the real executables behind installed Steam games and disables the Logi
Options+ Actions Ring while those games are active. It also supports explicit
executables for games outside Steam.

## Ground rules

- Preview before changing anything.
- Back up user settings before writing.
- Keep dependencies to a minimum.
- Make rollback obvious.
