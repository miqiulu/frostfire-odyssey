# Frostfire Odyssey

Frostfire Odyssey is a 2D platform game built around temperature control. Move between ice and fire zones, adjust the character's temperature, and use different jump heights to cross platforms, collect coins, and avoid hazards.

**The current playable release contains 15 numbered levels for 64-bit Windows.**

[Download the Windows build](https://github.com/miqiulu/frostfire-odyssey/releases/download/v0.1.1/Frostfire-Odyssey-Windows-v0.1.1.zip) · [Browse Releases](https://github.com/miqiulu/frostfire-odyssey/releases/latest) · [中文说明](README.md)

![Frostfire Odyssey title screen](docs/images/title-screen.jpg)

## Gameplay preview

This short GIF shows the ice and fire zones, temperature bar, platforms, coins, and hazards.

![Frostfire Odyssey gameplay clip](docs/media/gameplay.gif)



## Objective

Guide the character across platforms and reach each exit. Some levels also require you to collect a target number of coins before the exit can be used.

- The main route has 15 numbered levels from `Start` through `1` to `15`, then `Finish`
- Blue ice zones lower the temperature and red fire zones raise it
- The current temperature changes jump height
- Coin targets affect the exit condition in some levels
- Touching a hazard or reaching a temperature boundary restarts the current level

## How to play

1. Click `Start` on the title screen to begin level 1. Click `Select` to open the level-selection menu
2. Press `A` or `D` to move and watch the platforms ahead
3. Move through ice or fire zones to prepare the temperature for the route
4. In levels with a coin target, collect enough coins before reaching the exit
5. Land on a platform, plan the next move, and avoid spikes and other hazards

## Temperature and jumping

The character starts at temperature 50. Jumps are lower near 50 and higher farther from 50. Blue ice zones lower the temperature, while red fire zones raise it.

At temperature 0 or 100, the character dies and the current level restarts. Before crossing a gap, decide how much jump height the route needs and choose a temperature zone accordingly.

![Blue ice and red fire zones](docs/images/temperature-zones.jpg)

## Controls

| Action | Input | Description |
| --- | --- | --- |
| Move left | `A` | Walk left |
| Move right | `D` | Walk right |
| Select a menu option | Left mouse button | Click `Start` to begin the main route or `Select` to open level selection |
| Jump | Automatic | In levels with jumping enabled, the character jumps while on the ground |

## Coins, exits, and hazards

### Coins

Touch a coin to collect it. Some levels check the coin count and require the target amount before the exit will work.

### Exits

Reach the exit to check the current level's requirements and continue to the next scene. The main route starts at `Start`, goes through levels 1 to 15, and ends at `Finish`.

### Hazards

Spikes and other dangerous objects restart the current level. Recheck the platforms and temperature zones, then try another route.

![Platforms and movement route](docs/images/platforming.jpg)

![Spikes and other hazards](docs/images/hazards.jpg)

![Platforms, coins, and hazards in a later level](docs/images/advanced-level.jpg)

## Download and launch on Windows

1. Open the [latest Release](https://github.com/miqiulu/frostfire-odyssey/releases/latest)
2. Download `Frostfire-Odyssey-Windows-v0.1.1.zip`
3. Extract the complete ZIP archive to a folder
4. Open the extracted `Frostfire_Odyssey` folder
5. Run `Frostfire_Odyssey.exe`

Keep the extracted directory structure intact. The executable needs to stay beside `Frostfire_Odyssey_Data` and the Unity runtime files. This playable package is for Windows x86-64.

You can calculate the ZIP's SHA-256 in Windows PowerShell to check that the file is intact.

```powershell
Get-FileHash .\Frostfire-Odyssey-Windows-v0.1.1.zip -Algorithm SHA256
```

Expected SHA-256

```text
189e145eba9aa2ad6f174ddefe3026b507fb374474c8f94d3821e95f82b4d141
```

## Unity project

The repository contains the Unity project folders. The editor version recorded by the project is `2022.3.53f1c1`.

| Folder | Contents |
| --- | --- |
| `Assets` | Scenes, scripts, animations, and game content |
| `Packages` | Unity package manifest |
| `ProjectSettings` | Project settings and scene configuration |
| `docs/images` | README screenshots |
| `docs/media` | README gameplay GIF |

## Feedback

To report a problem or share feedback, leave a comment in [GitHub Issues](https://github.com/miqiulu/frostfire-odyssey/issues).
