# Lake Puzzle – Script Explanation

C# scripts that manage the Lake Puzzle minigame in *Synesthesia*, from the first interaction to boat control.
The puzzle is built on top of the **Ultimate Horror FPS Kit (UHFPS)**, whose classes and attributes provide the base puzzle system.

## Goal of the minigame

The player steers a boat across the lake with the flashlight, avoiding obstacles and the enemy fish, picks up the **green lens** and brings it back to the pier to win.

---

## LakePuzzle.cs

Manages the initialization, restart and completion of the puzzle.
It derives from `PuzzleBase`, a UHFPS class that lets the player start a puzzle by interacting with an object or collider. This switches to the puzzle camera and disables the character controls.

On the first interaction it starts an interactive tutorial. When the tutorial is completed, a `PlayerPrefs` key is saved so that it is not shown again on later interactions.

- **Raycast-based steering:** the boat rotates towards the point hit by the flashlight beam
- **Obstacle handling:** the boat reacts to obstacles and sinks when it runs out of lives
- **Capsize mechanic:** the boat sinks if it turns too sharply and too fast, detected through its angular velocity
- **Restart logic:** resets the boat, the lives UI, the green lens and the water lilies after a game over

## BoatCollision.cs

Handles collisions with obstacles. Each obstacle type (branches, rocks, logs, water lilies) removes a different number of lives, configurable from the Inspector.

When an obstacle is hit, the boat bounces back. While it is bouncing, `LakePuzzle` blocks the boat's movement until a timer stops the bounce, and the velocity is reset to zero to avoid unwanted movement.

- **Multiple collision types:** water lilies sink when hit and return to their position after a set time
- **Dirty water:** entering dirty water halves the boat's speed, which is restored on exit
- **Manager communication:** sends information to `LakePuzzle` to stop or control the boat's movement and to trigger the win condition at the pier

## GreenLens.cs

When the boat enters the green lens trigger, the lens is placed on the boat.
The script communicates with `LakePuzzle` so that the player wins by reaching the pier with the lens.

Once the lens is collected, all sunken water lilies rise back to the surface, making the way back harder.

## LilyTimer.cs

Manages the position and gravity of each group of water lilies.
When hit by the boat, a lily sinks and returns to its starting position once its timer runs out.

## FishAI.cs

Uses Unity's **NavMesh** system to drive the enemy.
While the puzzle is not active, the fish moves between random stop positions near its spawn point. Once the player starts the puzzle, it chases the boat and damages it on contact.

- **NavMeshAgent:** pathfinding and movement
- **Enemy behavior:** separate patrol and chase states
- **Visual feedback:** an outline highlights the fish only while it is chasing
