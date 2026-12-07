<div align="center">

<img src="logo.png" width="128" alt="NOTNOT CHEAT logo">

# Stardew Achievement Unlocker

**A portable Stardew Valley achievement unlocker for Steam — one `.exe`, clean dark UI, zero mods.**

No SMAPI, no save editing, no game files touched. It talks straight to your local Steam client through Steamworks, so unlocks land on your Steam profile exactly like normal achievements.

[![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-7c5cff?style=flat-square)](#requirements)
[![Steam](https://img.shields.io/badge/steam-app%20413150-171a21?style=flat-square&logo=steam)](#requirements)
[![.NET](https://img.shields.io/badge/.NET%20Framework-4.7.2%2B-512bd4?style=flat-square)](#requirements)
[![License](https://img.shields.io/badge/license-MIT-6fe39a?style=flat-square)](LICENSE)

[**⬇ Download**](../../releases/latest) · [Requirements](#requirements) · [Usage](#usage) · [Build from source](#build-from-source)

</div>

![Stardew Achievement Unlocker — main window](preview.png)

**Result — all 49 achievements credited to the Steam profile in one click:**

![Steam achievement page showing 49/49 (100%) unlocked](achievements-49-49.jpg)

---

## Features

- **Live achievement list** read from Steam — real API names, display names and descriptions.
- **UNLOCK** a single achievement, or **UNLOCK ALL** in one click.
- **LOCK ALL** to revert every achievement back to locked.
- **Search** filter for fast navigation on long lists.
- Dark violet UI, single portable `.exe`, nothing to install.
- Works whether Stardew Valley is **running or closed** — only Steam matters.

## Requirements

| | |
|---|---|
| **OS** | Windows 10 / 11 (64-bit) |
| **Store** | Steam |
| **Game** | Stardew Valley (app **413150**) owned on the same account |
| **Runtime** | .NET Framework 4.7.2 or newer (built into Windows 10/11) |
| **Steam** | Open and logged in |

> Stardew does **not** need to be running. The tool only needs the Steam client.

## Download

Grab the latest build from **[Releases](../../releases/latest)**, or straight from the repo:
[`NOTNOT-CHEAT-UNLOCKED-STARDEW.exe`](NOTNOT-CHEAT-UNLOCKED-STARDEW.exe).

The executable is not code-signed, so SmartScreen may show *"Windows protected your PC"* → **More info → Run anyway**.

## Usage

1. Open **Steam** and make sure you are logged in.
2. Run `NOTNOT-CHEAT-UNLOCKED-STARDEW.exe`.
3. Wait for the achievement list to load.
4. Click **UNLOCK** on any achievement, or hit **UNLOCK ALL**.
5. Launch Stardew Valley — the achievements are already on your profile.

**Notes**

- First launch extracts two small runtime files to `%LOCALAPPDATA%\NOTNOT\StardewUnlocker\` — that is the entire "install".
- Steam must be running **before** you click anything. If the list shows *"Could not init Steam"*, start Steam and press **REFRESH**.
- Achievements that depend on in-game progress (fair, museum, collections…) may pop a second time in-game. That is Steam's own behaviour, not a bug.
- Achievements are server-side Steam data. This tool never touches saves, configs, or the game folder.
- Stardew Valley has no VAC, so this is safe for normal play.

## How it works

1. Initialises the Steamworks API with `steam_appid.txt` set to `413150`.
2. Calls `SteamUserStats.RequestCurrentStats()` and reads the schema via
   `GetNumAchievements()` / `GetAchievementName()` / `GetAchievementDisplayAttribute()`.
3. On unlock it calls `SetAchievement(apiName)` (or `ClearAchievement` to lock) and commits with `StoreStats()`.

## Build from source

Needs Windows + .NET Framework 4.7.2 Developer Pack (or any Visual Studio with the C# compiler).

```bat
build.bat
```

The script compiles `src\Program.cs` and embeds `lib\steam_api64.dll` + `lib\Steamworks.NET.dll` into a single executable.

<details>
<summary>Manual build command</summary>

```bat
csc /target:winexe /platform:x64 /optimize+ /out:NOTNOT-CHEAT-UNLOCKED-STARDEW.exe ^
    /reference:System.Drawing.dll /reference:System.Windows.Forms.dll ^
    /reference:lib\Steamworks.NET.dll ^
    /resource:lib\steam_api64.dll,steam_api64.dll ^
    /resource:lib\Steamworks.NET.dll,Steamworks.NET.dll ^
    src\Program.cs
```

</details>

## Project layout

```
├─ src/Program.cs                      GUI + Steam logic
├─ lib/                                build-time references (Steamworks.NET, steam_api64)
├─ app.ico                             application icon
├─ logo.png / preview.png              branding + screenshot
├─ build.bat                           one-command build
└─ NOTNOT-CHEAT-UNLOCKED-STARDEW.exe   compiled portable build
```

## Disclaimer

Unofficial fan tool. Not affiliated with ConcernedApe, Chucklefish, or Valve.
Use at your own risk. Achievements unlocked this way are legitimate Steam data, but may occasionally re-sync when the game updates.

## License

[MIT](LICENSE) — do whatever you want, keep the credits.

---

<div align="center">

Made by **NOTNOT.STORE**

</div>
