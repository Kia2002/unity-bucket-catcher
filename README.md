# Bucket Catcher

A small 3D arcade game made in Unity and C# as a university project. You play as a bucket with legs, catching falling fruit and dodging bombs before the timer runs out.

![Gameplay](media/gameplay.webp)

[Watch the clip as video](media/gameplay.mp4)

## How it plays

| Falling item | Trail | Effect |
|---|---|---|
| Fruit | red | +1 point |
| Banana | yellow | +3 points |
| Rotten fruit | green | -1 point |
| Bomb | purple | lose a life |
| Shield | blue | blocks the next bomb |

- Four levels of 60 seconds, with score goals of 10, 30, 50 and 80. The score carries over between levels.
- You have three lives.
- Items fall slightly faster one after another as the game goes on.

**Controls:** WASD or arrow keys to move, Space to jump.

## Code

| Script | What it does |
|---|---|
| `PlayerMovement.cs` | Rigidbody movement with smooth acceleration, jump, ground check and extra gravity when falling |
| `Bucket.cs` | Catching items, score, lives, shield, sounds and coloured particle feedback |
| `FruitSpawner.cs` | Spawns items at random positions with weighted chances and a shrinking delay |
| `LevelManager.cs` | Level flow: intro, timer, score goals, win and lose panels |
| `Fruit.cs`, `Bomb.cs`, `Shield.cs` | Clean up items that hit the ground |

## Recent fixes

I came back to the project in December 2026 and fixed three things:

- **Timer:** two scripts were writing to the same text every frame. Now only `LevelManager` does.
- **Feedback:** every item used the same green particles, even bombs. Now good, bad and shield events have their own colours.
- **Physics:** the extra fall gravity moved from `Update` to `FixedUpdate`, so it runs in step with the physics.

## What I would improve next

- Retry restarts from level 1 instead of the current level.
- Use object pooling instead of creating and destroying every item.
- Give the falling items a shared base class, since their clean-up code is duplicated.

## About this repo

Built with Unity 2021.3 LTS and the Input System package. This repo has only the scripts I wrote and a gameplay clip, so it does not open as a full Unity project. The models, textures, sounds and effects come from third-party asset packs and are not included.
