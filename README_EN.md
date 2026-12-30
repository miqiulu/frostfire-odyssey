# Frostfire Odyssey

> A school competition project · Unity 2D platform game · Windows x86-64 playable release

[中文说明](README.md) · [Download the Windows build](https://github.com/miqiulu/frostfire-odyssey/releases/latest) · [Browse all Releases](https://github.com/miqiulu/frostfire-odyssey/releases)

## Project background

Frostfire Odyssey is a student game project created for a school game competition. This repository presents the competition entry as a playable Windows build and includes the Unity project folders for exploring scenes, scripts, and project structure.


## Project overview

| Item | Information |
| --- | --- |
| Genre | 2D platformer / temperature control |
| Current version | `v0.1.1` |
| Levels | 15 numbered levels from `Start` to `Finish` |
| Playable platform | 64-bit Windows (x86-64) |
| Engine | Unity `2022.3.53f1c1` |
| Recommended entry | [v0.1.1 Release](https://github.com/miqiulu/frostfire-odyssey/releases/tag/v0.1.1) |

If you only want to play, download the Windows ZIP from the Release page. The Unity project folders are included for inspecting and continuing the project.

## Gameplay preview

The GIF below shows the ice zones, fire zones, temperature bar, platforms, coins, and hazards.

![Frostfire Odyssey title screen](docs/images/title-screen.jpg)

![Frostfire Odyssey gameplay clip](docs/media/gameplay.gif)

## What is in the game

- 15 numbered levels on the main route, `Start` → `1` through `15` → `Finish`
- Blue ice zones and red fire zones that continuously change the character's temperature
- Temperature control tied to jump height, so each platform route asks for a different setup
- Coin targets that affect whether some levels can be completed
- Spikes and other hazards that restart the current level
- Later levels combining more complex platforms, temperature zones, coins, and hazards

## Objective

Enter a level from the title screen, cross the platforms, and reach the green exit. Some levels also require a target number of coins.

1. Click `Start` on the title screen to begin at level 1. Click `Select` to open level selection
2. Use `A` or `D` to move between platforms and watch the landing position ahead
3. Move through ice or fire zones to prepare the temperature for the route
4. In levels with a coin target, collect the required number before reaching the exit
5. Avoid spikes and other hazards, then reach the green exit to continue

## Temperature and jumping

The character starts at temperature 50. Jumps are lower near 50 and higher farther from 50.

- Blue ice zones lower the temperature
- Red fire zones raise the temperature
- The temperature bar in the upper-right corner shows the current state
- Reaching temperature 0 or 100 kills the character and restarts the current level
- Before crossing a platform gap, decide how much jump height is needed and choose an ice or fire zone accordingly

![Blue ice and red fire zones](docs/images/temperature-zones.jpg)

## Controls

| Action | Input | Description |
| --- | --- | --- |
| Move left | `A` | Walk left |
| Move right | `D` | Walk right |
| Select a menu option | Left mouse button | Click `Start` for the main route or `Select` for level selection |
| Jump | Automatic | In levels with jumping enabled, the character jumps while standing on the ground |

## Coins, exits, and hazards

### Coins

Touch a coin to collect it. Some levels check the coin count and require the target amount before the exit can be used.

### Exits

Reach the green exit to check the current level's requirements and continue to the next scene. The main route starts at `Start`, goes through levels 1 to 15, and ends at `Finish`.

### Hazards

Spikes and other dangerous objects restart the current level. Recheck the platforms and temperature zones, then try another route.

![Platforms and movement route](docs/images/platforming.jpg)

![Spikes and other hazards](docs/images/hazards.jpg)

![Platforms, coins, and hazards in a later level](docs/images/advanced-level.jpg)

## Download and launch on Windows

1. Open the [v0.1.1 Release](https://github.com/miqiulu/frostfire-odyssey/releases/tag/v0.1.1)
2. Download `Frostfire-Odyssey-Windows-v0.1.1.zip`
3. Extract the complete ZIP archive to a new folder
4. Open the extracted `Frostfire_Odyssey` folder
5. Run `Frostfire_Odyssey.exe`

Keep the extracted directory structure intact. The executable must stay beside `Frostfire_Odyssey_Data` and the Unity runtime files.

```text
Frostfire_Odyssey/
├── Frostfire_Odyssey.exe
├── Frostfire_Odyssey_Data/
├── MonoBleedingEdge/
├── UnityPlayer.dll
└── UnityCrashHandler64.exe
```

The playable package is for Windows x86-64. The current main route is `Start` → `1` → `2` → … → `15` → `Finish`, and the `Select` button on the title screen opens level selection.

### File integrity

You can calculate the ZIP's SHA-256 in Windows PowerShell to check that the download is intact.

```powershell
Get-FileHash .\Frostfire-Odyssey-Windows-v0.1.1.zip -Algorithm SHA256
```

Expected SHA-256:

```text
189e145eba9aa2ad6f174ddefe3026b507fb374474c8f94d3821e95f82b4d141
```

## Unity source project

The repository root is the Unity project directory. Add the repository root in Unity Hub and start by opening the following scene.

```text
Assets/Scenes/Start.unity
```

The project records Unity editor version `2022.3.53f1c1`. Clone it with:

```bash
git clone https://github.com/miqiulu/frostfire-odyssey.git
cd frostfire-odyssey
```

| Folder | Contents |
| --- | --- |
| `Assets/Scenes` | Title screen, 15 levels, and the finish scene |
| `Assets/Scripts` | Player movement, temperature, coins, buttons, and return logic |
| `Assets/Background`, `Assets/Charactor` | Background and character assets |
| `Packages` | Unity package manifest and lock file |
| `ProjectSettings` | Project settings and build-scene order |
| `docs/images` | Screenshots used in this README |
| `docs/media` | Gameplay GIF used in this README |

Local Unity caches such as `Library`, `Logs`, `UserSettings`, and IDE project files are not included. Unity generates them on the first local project opening.

## Current version

### v0.1.1

- Windows x86-64 playable release
- 15 numbered levels
- Main route from `Start` through levels 1 to 15, then `Finish`
- Title screen and level-selection entry point

## Feedback

To report a problem, share play feedback, or suggest an improvement, leave a message in [GitHub Issues](https://github.com/miqiulu/frostfire-odyssey/issues).
