# 🕷️ Spider-Man Swinging Simulator

<p align="center">
  <strong>🌆 High-Speed Web Swinging & Traversal Experience Built in Unity</strong><br/>
  <em>Fast traversal • Physics-based swinging • Wall movement • Rescue missions</em>
</p>

---

<p align="center">
  <img src="https://img.shields.io/badge/Unity-2021.3+-black?style=for-the-badge&logo=unity" />
  <img src="https://img.shields.io/badge/C%23-Gameplay%20Systems-239120?style=for-the-badge&logo=c-sharp" />
  <img src="https://img.shields.io/badge/Physics-Web%20Swinging-red?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Open%20World-Traversal-blue?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Missions-Rescue%20Gameplay-orange?style=for-the-badge" />
</p>

---

<p align="center">
  🕸️ Physics-Based Swinging &nbsp; • &nbsp;
  🧱 Wall Running & Climbing &nbsp; • &nbsp;
  🎯 Mission Gameplay &nbsp; • &nbsp;
  ⚡ Fast Traversal Systems
</p>

---

# 🎮 About The Project

Spider-Man Swinging Simulator is a Unity-based action traversal project focused on creating satisfying and fast-paced superhero movement mechanics.

The game combines:
- 🕸️ Dynamic web swinging physics
- 🧱 Wall climbing & wall running
- ⚡ Fast traversal systems
- 🎯 Rescue mission gameplay
- 🌆 Open movement exploration

Built for experimenting with:
- Physics-driven movement
- Momentum systems
- Traversal mechanics
- Mission systems
- Third-person gameplay systems

---

# 🚀 Current Project Status

The project now includes runtime bootstrap systems that automatically initialize core gameplay systems if scene references are missing.

---

## 🖥️ UI Bootstrap Systems

### Includes:
- Main Menu
- HUD
- Pause Menu
- Options Panel
- Mission End Panels

### Runtime Bootstrap:
```text
GameUISetup
```

---

## 🎯 Mission Systems

### Includes:
- Rescue mission flow
- Mission timers
- Objective handling
- Mission tracking

### Core Systems:
```text
MissionManager
MissionUI
```

---

## 🤝 Interaction Systems

### Includes:
- Civilian pickup system
- Carry mechanics
- Rescue deposit flow
- Interaction handling

### Core Systems:
```text
PlayerCarryController
PlayerRescueInteractor
```

---

# 🏗️ Gameplay Features

---

## 🕸️ Web Swinging Physics
- Momentum-based swinging
- Physics-driven traversal
- High-speed movement
- Dynamic aerial control

---

## 🧱 Wall Traversal
- Wall climbing
- Wall running
- Vertical movement systems
- Smooth traversal transitions

---

## 🎯 Mission Gameplay
- Civilian rescue objectives
- Timer-based missions
- Pickup & delivery mechanics
- Mission completion flow

---

## ⚡ Fast Traversal
- Sprint movement
- Air control systems
- Traversal chaining
- Open movement freedom

---

# 📦 Requirements

Before running the project, install:

- Unity Editor **2021.3+**
- Windows OS *(for executable builds)*

---

# ▶️ Run In Unity Editor

---

## 📂 Open Project

1. Open the project using Unity Hub
2. Verify the following scenes exist:

```text
Assets/Scenes/Menu.unity
Assets/Scenes/Main Game.unity
```

---

## ▶️ Start Game

- Open:
```text
Menu.unity
```

- Press:
```text
Play
```

---

# 🏗️ Build Windows Executable

The project includes a custom build command.

---

## 🪟 Build Steps

1. Open Unity
2. Top Menu:
```text
Build → Build Windows Executable
```

3. Wait for build completion

---

## 📁 Output Path

```text
Builds/Windows/SpiderManSwingingSimulator.exe
```

---

## ⚙️ Build Script Location

```text
Assets/Editor/BuildWindowsPlayer.cs
```

---

# 🎮 Controls

| Input | Action |
|---|---|
| `WASD` | Move |
| `Mouse` | Look Around |
| `Space` | Jump |
| `Left Shift` | Sprint / Wall Run |
| `W` Near Wall | Climb |
| `Left Mouse` | Web Swing |
| `E` | Pick Up Civilian |
| `Esc` | Pause / Resume |

---

# 📁 Project Structure

```text
Spider-Man-Swinging-Simulator/
│
├── Assets/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Editor/
│   └── Audio/
│
├── Builds/
│   └── Windows/
│
└── README.md
```

---

# 🧠 Core Gameplay Systems

---

## 🕸️ Traversal Engine
Handles:
- Swing momentum
- Velocity transfer
- Air movement
- Traversal physics

---

## 🧱 Movement System
Handles:
- Walking
- Sprinting
- Climbing
- Wall running
- Jumping

---

## 🎯 Mission Engine
Handles:
- Objectives
- Timers
- Rescue states
- Completion tracking

---

## 🖥️ UI Systems
Handles:
- HUD updates
- Mission panels
- Pause menu
- Runtime UI creation

---

# 🎨 Gameplay Experience

The project aims to recreate:
- Fast superhero traversal
- Fluid momentum movement
- High vertical mobility
- Dynamic city navigation
- Responsive traversal physics

Inspired by:
- Open-world superhero movement systems
- Physics-driven traversal games
- Momentum-based gameplay

---

# 📝 Notes

- All gameplay scripts are located inside:
```text
Assets/Scripts
```

- Some art/audio assets are third-party assets and are not authored by the repository owner.

---

# ⚖️ License

This project is intended for educational, learning, and game development experimentation purposes.

Users are responsible for respecting third-party asset licenses where applicable.

---

<p align="center">
  <strong>🕷️ Swing Faster. Move Freely. Save The City.</strong>
  <br/><br/>
  <strong>Spider-Man Swinging Simulator • Unity Project</strong>
</p>
