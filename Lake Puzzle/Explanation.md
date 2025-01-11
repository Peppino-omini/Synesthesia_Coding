# C# scripts managing the lake puzzle in Synesthesia from interaction to controlling the boat. Scripts use ULTIMATE HORROR FPS KIT libraries and attributes which helped create the puzzle system as a whole. 


The main goal of the minigame is to get the greenlens across the lake avoiding obstacles and enemies (the fish) and then get back to the pier to win.


LAKE PUZZLE:
It manages the init,restart and completion of the puzzle. It derives from PuzzleBase which is part of the UHFPS kit that lets you interact with an object or collider in order to start a puzzle and switch to puzzle camera disabling the character controls. LakePuzzle also starts a tutorial when the player first interacts and when it's completed it saves a PlayerPrefs so that it won't repeat with next interactions.

- Developed following system with raycast: boat will follow the point hit by the flashlight;
- Boat reacts to obstacles and sinks when lives are over
- Boat sinks if rotation angle is too wide and it is performed fast

BOAT COLLISION:
It manages the collision with obstacles and depending on which obstacle was hit the boat will lose less or more lives. if it's bouncing because an obstacle was hit, then LakePuzzle won't let the boat move until the bounce is stopped with a timer. It also resets the velocity to 0 to avoid movement changes. 

- Developed different collisions and interaction (lilies will fall down if hit and will reset after a certain amount of time)
- Communicates with the manager (LakePuzzle) in order to stop or control the movement of the boat

GREEN LENS:
if the boat enters the green lens object collider, it will allow to get the object on the boat. It communicates with LakePuzzle so that if the boat reaches the pier with the lens, the player will win the minigame. Once got the lens, all the waterlilies will rise to water surface to make the puzzle harder.

LILY TIMER:
Simple script managing the position and gravity of single groups of waterlilies. When hit by the boat, they will fall down and will come back to their start position after timer ends.

FISH AI:
This script uses Unity AI in order to set the navigation logic of the enemy. The fish will just follow a path if the player is not trying to complete the puzzle, otherwhise it will follow the boat in order to hit it.

- Used NavMesh logic
- Developed Navigation and enemy AI logic

