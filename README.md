# Spider-Man-Swinging-Simulator

This is a Unity project focused on fast traversal, web swinging physics, wall movement, and mission-based rescue gameplay.

## Project Status

The project now includes runtime bootstrap logic so core systems are auto-created if scene references are missing:

- UI bootstrap (`GameUISetup`) for menu, HUD, pause menu, options, and mission end panels.
- Mission systems (`MissionManager`, `MissionUI`) for timer + rescue objective flow.
- Interaction systems (`PlayerCarryController`, `PlayerRescueInteractor`) for rescue pickup/deposit loop.

## Requirements

- Unity Editor (2021.3+ recommended)
- Windows for `.exe` build output

## Run In Editor

1. Open the project in Unity.
2. Verify build scenes:
	- `Assets/Scenes/Menu.unity`
	- `Assets/Scenes/Main Game.unity`
3. Press Play from the Menu scene.

## Build Windows Executable

Use the included editor build command:

1. In Unity top menu, click `Build > Build Windows Executable`.
2. Wait for build completion.
3. Output executable will be generated at:
	- `Builds/Windows/SpiderManSwingingSimulator.exe`

The build script is located at `Assets/Editor/BuildWindowsPlayer.cs`.

## Controls

- `WASD`: Move
- `Mouse`: Look around
- `Space`: Jump
- `Left Shift`: Sprint / Wall-run
- `W` near wall: Climb
- `Left Mouse`: Web swing
- `E`: Pick up civilian
- `Esc`: Pause / Resume

## Notes

- Scripts are under `Assets/Scripts`.
- Some art/audio assets are third-party and not authored by this repository owner.
