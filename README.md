# Echoes of Labyrinth 2.0

## Overview

**Echoes of Labyrinth 2.0** is a first-person horror survival game made in Unity.  
The player explores a dark labyrinth, collects useful items, avoids danger, and uses keys to progress through locked areas.

This project was created as a playable Unity game demo and portfolio piece.

## Gameplay

The player must search the environment, survive enemy encounters, and find the correct keys to unlock doors.  
Some areas require interaction with objects such as doors, pickups, and weapons. If the player dies, they are taken to a Death Scene where they can retry or quit the game.

## Main Features

- First-person player movement
- Mouse-look camera control
- Enemy AI / Warden enemy
- Key pickup and inventory system
- Locked door interaction system
- Pistol shooting and ammo system
- Lantern pickup
- Interaction prompts
- Death scene with Retry and Quit buttons
- Scene transitions using Unity Scene Manager

## Controls

| Action | Key / Button |
|---|---|
| Move | W, A, S, D |
| Press O to see the objective |
| Look Around | Mouse |
| Interact / Pick Up | E |
| Shoot | Left Mouse Button |
| Reload | R |
| Pause / Quit | Use menu buttons |

## How to Play

1. Launch the game.
2. Explore the labyrinth.
3. Pick up useful items and keys.
4. Use **E** to interact with doors and pickups.
5. Avoid or fight enemies.
6. Reach the next area without dying.
7. If you die, use the **Retry** button to restart.

## How to Run the Unity Project

1. Open the project in Unity.
2. Make sure the required scenes are added in:

   `File → Build Profiles → Scene List`

3. Add the main game scene and DeathScene.
4. Press **Play** in the Unity Editor.

## How to Build the Game

1. Go to:

   `File → Build Profiles`

2. Select your target platform, for example Windows.
3. Make sure all required scenes are included.
4. Click **Build** or **Build and Run**.
5. Choose a folder to save the finished game.

## Important Scenes

| Scene | Purpose |
|---|---|
| MainGame | Main playable level |
| DeathScene | Retry / Quit screen after death |

## Scripts Used

Some of the main scripts in this project include:

- `PlayerController.cs`
- `Pistol.cs`
- `EnemyController.cs`
- `EnemyHealth.cs`
- `PlayerKeyInventory.cs`
- `KeyPickUp.cs`
- `LockedDoor.cs`
- `Door.cs`
- `MenuStuff.cs`
- `LanternPickUp.cs`
- `InteractionPrompt.cs`

## Notes

This project is still being improved. Future improvements may include:

- More enemy behaviours
- Better UI polish
- More levels
- More sound effects
- Improved animations
- More environmental storytelling
