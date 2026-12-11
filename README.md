# Escape Dungeon

A 3D first-person procedural maze escape game built in Unity 6 (URP) with C#.

![Unity](https://img.shields.io/badge/Unity-6000.0.23f1-000000?logo=unity)
![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20WebGL-0078D6)


## Overview

Escape Dungeon challenges players to navigate procedurally generated 3D dungeon mazes and reach the exit before the countdown timer or player HP reaches zero. The game spans three escalating rounds (5x5, 7x7, and 9x9 grids) configured via `ScriptableObject` assets. Players can trigger limited DFS hint trails, track explored corridors on a fog-of-war minimap, and collect potions or speed boosts while avoiding patrolling dungeon enemies.

## Features

- Procedural 3D maze generation with guaranteed solvability from start `(0,0)` to exit `(Width-1, Height-1)`.
- On-demand DFS hint system rendering a temporary 3D `LineRenderer` path from the player's current cell to the exit.
- Fog-of-war minimap displaying a 5x5 explored cell window around the player in real time.
- Three escalating rounds (`5x5`, `7x7`, `9x9`) with configurable time limits and hint counts.
- Patrolling and corridor-chasing enemy AI with melee hitbox damage and proximity-based footstep audio.
- Collectible pickups for HP restoration (`Potion`) and temporary movement speed boosts (`SpeedBoost`).
- Mid-run JSON save/load system that preserves the exact maze wall layout, player position, HP, hints, and timers.
- Standalone top-down visualizer scene (`TempTopDown.unity`) animating Recursive Backtracking and DFS pathfinding step by step.

## Technical Highlights

- **Procedural Maze Generation (`IMazeGenerator` / `MazeGenerator.cs`)**: Uses iterative Randomized DFS (Recursive Backtracking) with an explicit `Stack<MazeCell>` on a pure C# `MazeGrid` to carve a spanning-tree maze in O(W * H) time without `MonoBehaviour` coupling.
- **Hint Pathfinding (`IPathfinder` / `DFSSolver.cs`, `PathVisualizer.cs`)**: Implements iterative Depth-First Search with `visited[,]` and `parent[,]` backtracking behind the `IPathfinder` interface, rendering the reconstructed cell path onto a 3D `LineRenderer` for 5 seconds.
- **Fog-of-War Minimap (`MinimapController.cs`)**: Writes explored cell walls, floor, exit marker, and player icon onto a point-filtered `Texture2D` (`5x5` local window), caching `lastPlayerCell` to skip redraws until the player crosses into a new cell.
- **Mid-Run JSON Persistence (`LocalSaveSystem.cs`, `GameManager.cs`, `GameProgressData.cs`)**: Serializes `PlayerData` (including flattened `List<MazeCell>` wall states and player transform) to `Application.persistentDataPath/save.json` via `JsonUtility`, allowing `RebuildMazeFromSave` to restore an in-progress maze without regenerating a new layout.
- **Data-Driven Progression & UI Architecture (`LevelConfig.cs`, `GameManager.cs`, `BaseOverlayUI.cs`)**: Uses `ScriptableObject` round configs, a `GameState` enum state machine (`MainMenu`, `Playing`, `Paused`, `Victory`, `Lose`), and a shared `BaseOverlayUI` base class with `CanvasGroup` fade coroutines for `VictoryUI`, `LoseUI`, and `PauseUI`.
- **Corridor Enemy Placement & AI (`GameManager.cs`, `EnemyController.cs`, `EnemyHitBox.cs`)**: Scans the middle maze row (`FindLaneInRow`) for a contiguous open corridor of at least 3 cells to spawn waypoints, then drives patrol, FOV/axis-aligned chase, `Animator` punch triggers, and distance-attenuated `AudioSource` footsteps.

## Project Structure

```text
Assets/
├── _Scenes/
│   ├── HubScene/MainMenu.unity       # Entry scene with New Game, Load Game, and How To Play UI
│   ├── GameplayScene.unity           # Main 3D first-person maze gameplay scene
│   └── TempTopDown.unity             # Standalone algorithm visualization demo scene
├── LevelConfig/                      # ScriptableObject round configs (5x5, 7x7, 9x9)
└── Scripts/
    ├── Algorithms/
    │   ├── IPathfinder.cs            # Pure C# pathfinding interface
    │   └── DFSSolver.cs              # Iterative DFS pathfinder with parent backtracking
    ├── Core/
    │   ├── GameManager.cs            # Scene singleton coordinating rounds, state, spawning, and saves
    │   ├── LevelConfig.cs            # ScriptableObject definition for round parameters
    │   ├── LocalSaveSystem.cs        # JsonUtility read/write helper for save.json
    │   └── PlayerData.cs             # Root serializable save DTO (with GameProgressData, Profile, Setting)
    ├── Gameplay/
    │   ├── PlayerController.cs       # First-person CharacterController movement, mouse look, and footsteps
    │   ├── EnemyController.cs        # Waypoint patrol, corridor chase, punch state, and proximity audio
    │   ├── EnemyHitBox.cs            # Trigger collider applying damage during enemy punch animations
    │   └── ItemController.cs         # Pickup triggers for Potion and SpeedBoost items
    ├── Maze/
    │   ├── IMazeGenerator.cs         # Pure C# maze generation interface
    │   ├── MazeGenerator.cs          # Iterative Recursive Backtracker implementation
    │   ├── MazeGrid.cs               # 2D MazeCell grid model and bounds helpers
    │   ├── MazeCell.cs               # Cell coordinates, visited flag, and 4-wall state
    │   └── MazeVisualizer.cs         # 3D mesh instantiation and grid/world coordinate conversion
    ├── UI/
    │   ├── HubController.cs          # HUD updates for HP, timer, round, hints, and item icons
    │   ├── MinimapController.cs      # Dynamic Texture2D fog-of-war minimap renderer
    │   ├── PathVisualizer.cs         # 3D LineRenderer hint path display
    │   ├── MainMenuController.cs     # Main menu navigation and confirmation dialogs
    │   ├── PauseUI.cs / VictoryUI.cs / LoseUI.cs  # Modal overlays inheriting BaseOverlayUI
    │   └── SessionConfig.cs          # Static cross-scene session state
    ├── Utils/
    │   ├── AudioManager.cs           # DontDestroyOnLoad SFX manager
    │   └── BaseOverlayUI.cs          # Shared CanvasGroup fade-in/out base class
    └── MazeTopDownDemo.cs            # Coroutine-based top-down maze & DFS visualizer
```

## Controls

- **W / A / S / D** or **Arrow Keys**: Move (`Horizontal` / `Vertical` axes)
- **Mouse**: Look around (`Mouse X` / `Mouse Y`; Left Click to lock cursor)
- **H**: Display DFS hint path to the exit
- **Esc** or **P**: Pause / Resume game

## How to Run

### Play Online
https://atus2209.itch.io/escape-dungeon

### Open in Unity
1. Install **Unity `6000.0.23f1`**.
2. Clone the repository:
   ```bash
   git clone https://github.com/Atus229/escape-dungeon.git
   ```
3. Open the cloned folder in Unity Hub using Unity `6000.0.23f1`.
4. Open `Assets/_Scenes/HubScene/MainMenu.unity` and press **Play** (or open `Assets/_Scenes/TempTopDown.unity` and press **Space** to watch the step-by-step maze generation and DFS visualization).

## My Role & Contributions

Solo Developer

## What I Learned / Future Improvements

- **Decoupling Algorithms from Unity**: Separating `IMazeGenerator` and `IPathfinder` from `MonoBehaviour` scripts made the grid logic easier to reason about and allows swapping `DFSSolver` for BFS or A* without touching `GameManager`.
- **Enemy AI Refactoring**: `EnemyController` currently moves via `transform.position` translation and boolean flags; migrating it to an explicit enum-based FSM (`Patrol`, `Chase`, `Attack`) backed by `NavMeshAgent` or grid-based pathfinding would prevent wall clipping.
- **Decoupling `GameManager`**: Splitting spawning, timer management, and save serialization out of `GameManager.cs` (~880 lines) into focused components would improve maintainability.
- **Automated Testing & Polish**: Adding NUnit tests (`com.unity.test-framework`) for `MazeGenerator` connectivity and `DFSSolver` path validity, fixing the `HubController` HP slider ratio and `OverrideRound` early return, and removing debug hotkeys (`E`/`L`) before release.

## Credits

- **Unity Packages**: Universal Render Pipeline (`17.0.3`), TextMeshPro / uGUI (`2.0.0`), Cinemachine (`3.1.6`), AI Navigation (`2.0.4`), Input System (`1.11.2`), Unity Test Framework (`1.4.5`)
- **Third-Party Assets (in `Assets/`)**:
  - `Adventure UI Kit` (UI sprites and `LuckiestGuy` font)
  - `BTM_Assets/BTM_Items_Gems` (item pickup 3D models)
  - `KayKit_Character_Animations_1.1` & `KayKit_Skeletons_1.1_FREE` (character/enemy models and animations)
  - `N2Studio` (dungeon environment assets)

## Contact

- **GitHub**: [https://github.com/Atus229](https://github.com/Atus229)
- **Email**: tuanhvole989@gmail.com
