# Escape Dungeon

A 3D first-person procedural maze escape game built in Unity `6000.0.23f1` (URP) with C#. Players navigate escalating dungeon grids, trigger limited DFS hint trails, read a fog-of-war minimap, and dodge a corridor-patrolling enemy before the timer or HP hits zero.

![Unity](https://img.shields.io/badge/Unity-6000.0.23f1-000000?logo=unity)
![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp)
![Render%20Pipeline](https://img.shields.io/badge/URP-17.0.3-4B32C3)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20WebGL-0078D6)

<!-- [Cần bổ sung]: GIF gameplay chính 8-12 giây, đặt file tại docs/media/hero-gameplay.gif -->
![Escape Dungeon Gameplay](docs/media/hero-gameplay.gif)

---

## Play & Run Locally

- **WebGL Demo:** [https://atus2209.itch.io/escape-dungeon](https://atus2209.itch.io/escape-dungeon)
- **Open in Unity:**
  1. Install **Unity `6000.0.23f1`** (with URP `17.0.3`).
  2. Clone the repo:
     ```bash
     git clone https://github.com/Atus229/escape-dungeon.git
     ```
  3. Open the folder in Unity Hub using `6000.0.23f1`.
  4. Open `Assets/_Scenes/HubScene/MainMenu.unity` and press **Play**.
     - Build Settings currently enable `MainMenu.unity` and `GameplayScene.unity`.
     - `Assets/_Scenes/TempTopDown.unity` is a standalone algorithm demo scene (not included in build settings) that animates Recursive Backtracking and DFS pathfinding top-down.

---

## Round Progression (`Assets/LevelConfig/`)

| Round | Asset | Grid Size | Time Limit | Max Hints |
| :--- | :--- | :---: | :---: | :---: |
| 1 | `LevelConfig1.asset` | `5 x 5` | `60s` | `2` |
| 2 | `LevelConfig2.asset` | `7 x 7` | `120s` | `2` |
| 3 | `LevelConfig3.asset` | `9 x 9` | `150s` | `3` |

---

## Key Scripts and Responsibilities

All authored scripts live under `Assets/Scripts/`. Runtime gameplay flows through `GameManager.cs` inside `GameplayScene.unity`:

- **Maze Generation (`Maze/IMazeGenerator.cs`, `Maze/MazeGenerator.cs`, `Maze/MazeGrid.cs`, `Maze/MazeCell.cs`, `Maze/MazeVisualizer.cs`)**
  - `GameManager.StartRound()` creates a `MazeGrid` from `(0,0)` to `(Width-1, Height-1)` and calls `MazeGenerator.MazeGenerate()` (iterative Randomized DFS with an explicit `Stack<MazeCell>`, pure C#, no `MonoBehaviour` coupling).
  - `MazeVisualizer.InitializeMaze()` instantiates the 3D wall/floor/exit prefabs and provides `CellToWorld()` / `WorldToCell()` coordinate conversion.
- **Hint Pathfinding (`Algorithms/IPathfinder.cs`, `Algorithms/DFSSolver.cs`, `UI/PathVisualizer.cs`)**
  - Pressing `H` calls `GameManager.RequestHint()` → `DFSSolver.FindPath()` (iterative DFS using `visited[,]` and `parent[,]` arrays; guarantees a valid path, not shortest path).
  - `PathVisualizer.ShowPath(path, 5)` renders the cell path on a 3D `LineRenderer` for 5 seconds, then calls `GameManager.OnHintTrailFinished()`.
- **Fog-of-War Minimap (`UI/MinimapController.cs`)**
  - `MinimapController.initMiniMap()` allocates a point-filtered `Texture2D` covering a `5x5` local window (`radius = 2`).
  - `Update()` → `RevealAroundPlayer()` caches `lastPlayerCell` and only calls `RedrawMinimap()` when the player enters a new cell.
- **Player Movement & Pickups (`Gameplay/PlayerController.cs`, `Gameplay/ItemController.cs`)**
  - First-person `CharacterController` movement, mouse look (clamped `-80°` to `80°`), walking animation, torch idle pose, and timed footstep SFX.
  - Entering an `Exit` trigger invokes `GameManager.HandlePlayerReachExit()` after a 2-second delay; collecting `Potion` (+20 HP by default) or `SpeedBoost` (`1.5x` speed for `5s`) updates `GameManager` and HUD item icons.
- **Enemy Patrol & Combat (`Gameplay/EnemyController.cs`, `Gameplay/EnemyHitBox.cs`)**
  - `GameManager.SpawnEnemyForRound()` scans the middle maze row via `FindLaneInRow()` for at least 3 contiguous open cells and spawns two waypoints.
  - `EnemyController` alternates patrol, axis-aligned/FOV chase (`IsPlayerWithinPatrolSegment`), punch animation flags, and distance-attenuated footstep audio. `EnemyHitBox.OnTriggerEnter()` applies damage (`50` by default) only when `animator.GetBool("isPunching")` is true.
- **State, HUD & JSON Persistence (`Core/GameManager.cs`, `Core/LocalSaveSystem.cs`, `Core/PlayerData.cs`, `UI/HubController.cs`, `UI/MainMenuController.cs`, `Utils/BaseOverlayUI.cs`, `Utils/AudioManager.cs`)**
  - `GameManager` coordinates the `GameState` enum (`MainMenu`, `Playing`, `Paused`, `Victory`, `Lose`), updates `HubController`, shows `PauseUI` / `VictoryUI` / `LoseUI` (inheriting `BaseOverlayUI` fade coroutines), and saves/rebuilds mid-run maze walls via `LocalSaveSystem` (`JsonUtility` writing to `Application.persistentDataPath/save.json`).

---

## Controls

| Key | Action |
| :--- | :--- |
| `W / A / S / D` or Arrow Keys | Move (`Horizontal` / `Vertical` axes) |
| Mouse | Look around (Left Click locks cursor) |
| `H` | Trigger DFS hint path (`5s` trail) |
| `Esc` or `P` | Pause / Resume (also closes quit confirmation first) |

> **Input & WebGL Notes:** Although `com.unity.inputsystem` (`1.11.2`) is present in `Packages/manifest.json`, authored gameplay scripts currently read from the **Legacy Input Manager** (`Input.GetAxisRaw`, `Input.GetKeyDown`, `Input.GetMouseButtonDown`). On **WebGL**, `Cursor.lockState = CursorLockMode.Locked` requires a user click gesture to lock the pointer, and `LocalSaveSystem` uses `System.IO.File` over `Application.persistentDataPath` (browser IndexedDB-backed).

---

## Visual Preview

| Feature | Preview |
| :--- | :--- |
| Main Menu (`New Game`, `Load Game`, `How To Play`) | <!-- [Cần bổ sung] --> ![Main Menu](docs/media/main-menu.png) |
| `H` hint `LineRenderer` trail & `5x5` fog-of-war minimap | <!-- [Cần bổ sung] --> ![Hint and Minimap](docs/media/hint-and-minimap.gif) |
| Corridor enemy patrol, chase & punch | <!-- [Cần bổ sung] --> ![Enemy Chase](docs/media/enemy-chase.gif) |
| `TempTopDown.unity` maze carving & DFS solving demo | <!-- [Cần bổ sung] --> ![Top-Down Visualizer](docs/media/topdown-visualizer.gif) |

---

## My Contributions

**Role:** Solo Developer <!-- [Cần bổ sung/xác nhận nếu có làm nhóm vì bản local không có thư mục .git] -->

- **Authored:** All scripts under `Assets/Scripts/` (procedural maze generator, iterative DFS solver, `GameManager` round/save loop, first-person controller, enemy patrol/chase logic, minimap `Texture2D` renderer, HUD/overlay UI), `LevelConfig1–3.asset`, and the scenes `MainMenu.unity`, `GameplayScene.unity`, and `TempTopDown.unity`.
- **External Packages & Third-Party Assets:**
  - Unity packages (`Packages/manifest.json`): URP `17.0.3`, Input System `1.11.2`, uGUI / TextMeshPro `2.0.0`, Cinemachine `3.1.6`, AI Navigation `2.0.4`, Post Processing `3.4.0`, Unity Test Framework `1.4.5`.
  - Third-party assets in `Assets/`: `Adventure UI Kit`, `BTM_Assets`, `KayKit_Character_Animations_1.1`, `KayKit_Skeletons_1.1_FREE`, `N2Studio`.

---

## Technical Trade-offs and Next Steps

- **`GameManager` Coupling & `OverrideRound` Fall-Through:** `GameManager.cs` (~884 lines) currently owns round state, timers, spawning, hints, and JSON serialization. In `Start()`, the `SessionConfig.OverrideRound > 0` branch calls `StartRound(roundToPlay)` without returning, so it falls through into `LocalSaveSystem.Load()`. Next step: add the missing `return;` and split spawning and save/load logic into dedicated components.
- **`HubController` HP Slider Calculation:** `HubController.UpdateHP()` currently sets `hpSlider.value` to `(float)maxHP - currentHP` instead of a normalized ratio `(float)currentHP / maxHP`. Fix this ratio and add basic NUnit tests (`com.unity.test-framework`) covering `MazeGenerator` connectivity and `DFSSolver` path validity.
- **Enemy Movement:** `EnemyController` translates `transform.position` using boolean flags (`isPatrolling`, `isChasing`, `isPunching`) restricted to a single straight patrol segment (`IsPlayerWithinPatrolSegment`) instead of `NavMeshAgent` or grid pathfinding. Refactoring it to an explicit `enum` state machine backed by grid/NavMesh movement will remove segment constraints and avoid wall clipping.

*(Note: Debug hotkeys `E` and `L` in `GameManager.Update()` are already guarded by `#if UNITY_EDITOR`.)*

---

## Contact

- **GitHub:** [https://github.com/Atus229](https://github.com/Atus229)
- **Email:** tuanhvole989@gmail.com
