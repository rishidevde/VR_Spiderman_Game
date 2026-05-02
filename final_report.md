# Spider-Man Swinging Simulator — Final Project Report

## Table of Contents
1. Introduction
2. Project Structure & Organization
3. Core Gameplay Systems
4. Scene & Game Flow
5. VR/XR Integration
6. Art, Audio, and Asset Pipeline
7. UI/UX Design
8. Mission & Rescue Loop
9. Player Movement & Traversal
10. Code Architecture & Script Documentation
11. Build, Deployment, and Testing
12. Recommendations & Future Work
13. Credits & Acknowledgements

---

## 1. Introduction

**Spider-Man Swinging Simulator** is a Unity-based VR game that delivers an immersive Spider-Man experience, focusing on web swinging, wall traversal, and rescue missions. The project is designed for modularity, VR-first controls, and robust mission-based gameplay, with a strong emphasis on code maintainability and runtime system bootstrap.

---

## 2. Project Structure & Organization

- **Root Directory**: Contains solution files (`.sln`, `.csproj`), Unity project folders, and documentation.
- **Assets/**: Main content folder, including:
  - **Scripts/**: All gameplay, UI, and system scripts (see Section 10).
  - **Scenes/**: `Menu.unity` (main menu), `Main Game.unity` (gameplay), and supporting folders.
  - **Materials/**: Custom materials for buildings, ground, skybox, and textures.
  - **Music/**: Themed background music (e.g., Spider-Man Main Menu Theme, Swinging Music).
  - **Plugins/**: Third-party libraries (e.g., DOTween for tweening/animation).
  - **XR/**: XR loader, settings, and simulation assets for VR support.
  - **Prefabs**: Rescue targets, civilians, and interactable objects.
  - **TextMesh Pro/**: Fonts and UI text assets.
- **ProjectSettings/**, **Packages/**, **Library/**, **obj/**, **Temp/**, **UserSettings/**: Unity and build system folders.
- **README.md**: Project summary, requirements, controls, and build instructions.

---

## 3. Core Gameplay Systems

### a. Player Movement & Abilities
- **FirstPerson.cs**: Camera look, FOV, and tilt effects.
- **PlayerMovement.cs**: Walking, sprinting, jumping, and XR input.
- **WallClimbing.cs**: Wall detection and climbing state.
- **WallRunning.cs**: Wall running detection and physics.
- **WebShooters.cs**: Web shooting, swinging, and line rendering.

### b. Mission & Rescue Loop
- **MissionManager.cs**: Mission timer, win/lose conditions, civilians saved.
- **PlayerCarryController.cs**: Carrying rescued civilians.
- **PlayerRescueInteractor.cs**: Detects/interacts with rescue targets.
- **RescueTarget.cs**: Civilian logic for pickup/carry/deposit.
- **SafeZoneTrigger.cs**: Detects player in safe zone, deposits civilians.

### c. UI & User Experience
- **GameUISetup.cs**: Builds all runtime UI (main menu, HUD, pause/options, mission end).
- **PauseMenu.cs**: Pause, options, and resume logic (including VR input).
- **HudLiveFeed.cs**: HUD text for timer and civilians.
- **UiTheme.cs**: Static methods for UI styling.
- **Volume.cs**: Connects UI volume slider to audio mixer.

### d. Bootstrap & Scene Management
- **RuntimeGameBootstrap.cs**: Ensures all core systems are present after scene load.

---

## 4. Scene & Game Flow

- **Menu Scene**: Entry point, main menu UI, start game.
- **Main Game Scene**: Core gameplay, including movement, web swinging, wall running/climbing, rescue missions, and HUD.
- **Scene Transitions**: Managed by UI and bootstrap scripts, ensuring seamless flow and system presence.

---

## 5. VR/XR Integration

- Uses Unity XR Management and XR Interaction Toolkit.
- XR input for movement, web swinging, climbing, pausing, and interaction.
- VR-specific UI adjustments (InputSystemUIInputModule, VR control hints).
- All controls and UI are VR/XR compatible, with fallback for desktop.

---

## 6. Art, Audio, and Asset Pipeline

- **Materials/**: Custom materials for buildings, ground, and skybox.
- **Music/**: Themed MP3 tracks for menu and swinging.
- **Prefabs**: Civilians, rescue targets, and interactables.
- **Third-party**: Some assets (art/audio) are third-party and not authored by the repository owner.
- **Asset Management**: Organized by type and function for easy iteration and scalability.

---

## 7. UI/UX Design

- **GameUISetup.cs**: Dynamically builds all UI at runtime for flexibility and VR compatibility.
- **PauseMenu.cs**: Manages pause, options, and resume logic.
- **HudLiveFeed.cs**: Updates HUD text for timer and civilians remaining.
- **UiTheme.cs**: Ensures consistent look and feel across all UI elements.
- **TextMesh Pro**: Used for crisp, scalable text rendering.

---

## 8. Mission & Rescue Loop

- **MissionManager.cs**: Controls mission timer, win/lose, and civilians saved.
- **PlayerCarryController.cs**: Handles logic for carrying rescued civilians.
- **PlayerRescueInteractor.cs**: Detects and interacts with rescue targets.
- **RescueTarget.cs**: Represents civilians, manages pickup/carry/deposit.
- **SafeZoneTrigger.cs**: Detects when player enters safe zone and deposits civilians.
- **GameUISetup.cs**: Updates mission status, objectives, and feedback in real time.

---

## 9. Player Movement & Traversal

- **FirstPerson.cs**: Handles camera look, FOV, and tilt effects.
- **PlayerMovement.cs**: Manages walking, sprinting, jumping, and XR input.
- **WallClimbing.cs**: Detects climbable walls, manages climbing state.
- **WallRunning.cs**: Detects walls for running, applies wall run physics.
- **WebShooters.cs**: Handles web shooting, swinging, and line rendering.
- **XR Input**: All movement and traversal mechanics are mapped to VR controllers and desktop controls.

---

## 10. Code Architecture & Script Documentation

- **Modular Design**: Each script is responsible for a single system or feature, promoting maintainability.
- **Auto-bootstrap**: Core systems are auto-created if missing, reducing scene setup errors.
- **Runtime UI**: All UI is built at runtime for flexibility and VR compatibility.
- **Mission Loop**: Timer-based rescue missions with win/lose conditions.
- **Immersive Movement**: Web swinging, wall running, and climbing for Spider-Man-like traversal.
- **VR-First Design**: All controls and UI are VR/XR compatible.
- **Script Reference**: See `Assets/Scripts/scripts.md` for detailed documentation and code snippets for every script.

---

## 11. Build, Deployment, and Testing

- **Requirements**: Unity Editor 2021.3+ (Windows recommended for build output).
- **Run in Editor**:
  1. Open project in Unity.
  2. Verify build scenes: `Assets/Scenes/Menu.unity`, `Assets/Scenes/Main Game.unity`.
  3. Press Play from the Menu scene.
- **Build**:
  1. Use `Build > Build Windows Executable` in Unity.
  2. Output: `Builds/Windows/SpiderManSwingingSimulator.exe`.
  3. Build script: `Assets/Editor/BuildWindowsPlayer.cs`.
- **Testing**:
  - Test both menu and gameplay scenes in VR and desktop modes.
  - Check all mission, movement, and UI flows.
  - Validate VR input and fallback desktop controls.

---

## 12. Recommendations & Future Work

- **Enhancements**: Add more mission types, enemy AI, and advanced traversal mechanics.
- **Polish**: Refine UI/UX for VR comfort, add more feedback and polish to swinging and wall movement.
- **Optimization**: Profile and optimize for VR performance.
- **Asset Expansion**: Add more custom art, music, and sound effects.
- **Documentation**: Continue expanding code comments and user-facing documentation.

---

## 13. Credits & Acknowledgements

- **Development**: [Your Name/Team]
- **Third-party Assets**: Some art/audio assets are third-party and not authored by this repository owner.
- **Special Thanks**: Unity, DOTween, XR Interaction Toolkit, and the open-source community.

---

This final report provides a deep, structured, and comprehensive overview of the Spider-Man Swinging Simulator VR project, referencing all major files, folders, and systems. For further technical details, see the scripts.md and README.md files in the project.
