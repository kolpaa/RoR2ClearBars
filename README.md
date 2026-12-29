# RoR2 Clear Bars

[Русский](README.ru.md) · [Download the beta](https://github.com/kolpaa/RoR2ClearBars/releases/tag/v1.0.0-beta.1) · [Report a problem](https://github.com/kolpaa/RoR2ClearBars/issues)

[![Build and test](https://github.com/kolpaa/RoR2ClearBars/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/kolpaa/RoR2ClearBars/actions/workflows/build.yml)
[![MIT license](https://img.shields.io/badge/license-MIT-247659)](LICENSE)

A BepInEx 5 plugin for **Risk of Rain 2 on macOS through Wine**. If an enemy takes damage and the frame above its head stays black, Clear Bars restores the colored fill as soon as the game creates it. The game still controls the amount of health, the tint, damage animation and shields.

## Installation

1. Close the game. In Steam, right-click **Risk of Rain 2 → Manage → Browse local files**.
2. Check that [BepInExPack for Risk of Rain 2](https://thunderstore.io/c/riskofrain2/p/bbepis/BepInExPack/) is working. It should write a new `BepInEx/LogOutput.log` when you start the game. Wine may need a [winhttp override](https://docs.bepinex.dev/articles/advanced/proton_wine.html) in the game's own prefix.
3. **Use one health bar fix at a time.** If you have MetalSafeBars or another workaround for the same problem, move it outside `BepInEx/plugins` first. Keep a copy to roll back.
4. Download [RoR2ClearBars-1.0.0-beta.1.zip](https://github.com/kolpaa/RoR2ClearBars/releases/download/v1.0.0-beta.1/RoR2ClearBars-1.0.0-beta.1.zip). Extract the `RoR2ClearBars` folder into `BepInEx/plugins/`.

```text
Risk of Rain 2/
└── BepInEx/
    └── plugins/
        └── RoR2ClearBars/
            └── RoR2ClearBars.dll
```

To verify the download on macOS, save `SHA256SUMS.txt` next to the ZIP and run `shasum -a 256 -c SHA256SUMS.txt` in that directory.

## Check the fix

Start a run and hit an enemy that can survive the first shot. The overhead bar should show color immediately and shrink with damage. In `BepInEx/LogOutput.log`, look for `Watching overhead combat bars under Wine` at startup and `First combat fill restored` after the first matching segment appears.

To uninstall, close the game and remove only `BepInEx/plugins/RoR2ClearBars/`. If you kept another fix, you can now put it back.

## What changes

The plugin runs only inside the Windows game under Wine. A HarmonyX prefix on `RoR2.UI.HealthBar.Start` attaches a small Unity component to each `CombatHealthbar(Clone)` fill container. When Unity enables that component or changes its children, the component checks the direct child images. Only images using the stock `matHealthSubBar` material and `UI/Healthbar` shader switch to Unity's default UI material.

No timer, scene-wide search or changes to shared game assets are involved. The player's HUD, the separate boss panel, damage calculations and save files are outside the scope of this plugin. Custom HUDs or game updates that rename these objects may prevent a match. Shader-specific visual effects can look different.

## Tested configuration

**Beta, tested on one Apple M5 Mac** with macOS 26.6.1, Steam build 27247517 of Risk of Rain 2 (1.5.1.1), Proton-ish 1.0.87, Highball Wine 11 r29, DXMT and BepInExPack 5.4.2122.

An in-game rendering check used two copies of the stock overhead bar connected to the same test health component. The control was excluded by renaming it. The fix ran in the activation frame. These results come from off-screen rendering in the game, with simulated health values.

| Test | Control | Clear Bars |
| --- | --- | --- |
| 70 / 100 HP, first captured frame | Black | Colored fill at 70% |
| Damage to 35 / 100 HP | Black | Fill at 35% with a red damage trail |
| After the damage trail faded | Black | Fill remained at 35% |
| Shield added | Black | Blue shield segment visible |

Other game versions, custom HUDs and other Wine builds have not been verified. If you report a problem, include your game version, Wine build, renderer and the Clear Bars log lines. Remove user names, account IDs and local paths.

## Build and test

Use the .NET SDK in [global.json](global.json), Bash and Python 3.9 or later. No local game install is required. NuGet restores locked compile-time dependencies. The release includes only the plugin DLL, both guides and the MIT license.

```sh
./tests/run.sh
./build.sh
python3 scripts/package.py
```

The tests use stand-ins for Unity, BepInEx and HarmonyX. They check which objects get updated and when. A real graphics test still requires the game. The ZIP and checksum are written to `dist/`.

[MIT license](LICENSE) · Independent community project.
