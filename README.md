# Synesthesia – Gameplay Scripts

End-of-year project developed during the game development course at **ISAS Napoli** (2023–2024).
Synesthesia is a first-person walking simulator built in **Unity** with **C#**, on top of the *Ultimate Horror FPS Kit* framework.

This repository contains the gameplay scripts I wrote for the project. Third-party assets and kit files are not included.

<img width="1280" height="719" alt="Screenshot 2026-12-03 152927" src="https://github.com/user-attachments/assets/9589693b-9a84-449b-b33c-f0582a499ad6" />

▶️ **Gameplay video:** https://www.youtube.com/playlist?list=PL25VpgJ_3IwP061pJJ-W9tfardmlZKdvD

## My role

Gameplay programmer: I programmed the game flow, minigames, interactions and dialogue system.
The scripts in this repository focus on two features: the **color-changing flashlight** and the **Lake Puzzle** minigame.

## Features

### Color-changing flashlight
- Cycles through flashlight colors with a key press, using Unity's **new Input System** (event-based callbacks)
- Only unlocked colors can be selected
- Input is disabled while the game is paused or menus are open

### Lake Puzzle minigame
The player guides a boat across a lake with the flashlight, collects the green lens and brings it back to the pier while avoiding obstacles and an enemy fish.

- **Light-driven boat steering:** the boat rotates towards the point hit by the flashlight's raycast
- **Physics-based failure:** the boat capsizes if it turns too sharply and too fast
- **Obstacle system:** branches, rocks, logs and water lilies deal different amounts of damage, with a bounce effect and a lives UI
- **Dynamic environment:** water lilies sink when hit and return to their position after a timer; dirty water slows the boat down
- **Enemy AI:** a fish uses **NavMesh** to patrol and chase the boat while the puzzle is active
- **Interactive tutorial** with animated UI panels and camera focus on key elements
- Integrated with the kit's puzzle system (custom class derived from `PuzzleBase`, inventory check, camera switching)

## Scripts

| Script | Description |
|---|---|
| `ColorChange.cs` | Flashlight color cycling with the Input System |
| `Lake Puzzle/LakePuzzle.cs` | Puzzle manager: start, restart, win/lose conditions, boat controller, tutorial |
| `Lake Puzzle/BoatCollision.cs` | Collision handling, damage, bounce and dirty water slowdown |
| `Lake Puzzle/FishAI.cs` | Enemy navigation with NavMeshAgent |
| `Lake Puzzle/GreenLens.cs` | Green lens pickup and difficulty increase |
| `Lake Puzzle/LilyTimer.cs` | Water lily reset timer |

A detailed explanation of each Lake Puzzle script is available in [`Lake Puzzle/Explanation.md`](Lake%20Puzzle/Explanation.md).

## Tech

- Unity [version] · C#
- New Input System (`InputActionReference`, callbacks)
- Unity physics (Rigidbody, torque, collisions, triggers, raycasts)
- NavMesh AI
- Coroutines for UI fades, tutorial sequencing and object resets
- Ultimate Horror FPS Kit (puzzle, inventory and input framework)

## Author

**Giuseppe Vicedomini** – Junior C# Developer | Unity
📧 g.vicedomini3@libero.it
