# Space Shooter

A small arcade-style 3D space shooter built with **Unity 6** and the **Universal Render Pipeline (URP)**. You fly a ship along the bottom of the screen and shoot at asteroids falling from above.

> Work in progress. Movement, shooting and asteroid spawning work. Collisions, scoring, audio and win/lose screens are not built yet.

![Gameplay screenshot: the ship firing a burst of lasers at falling asteroids](Docs/screenshot.png)

## Features

- **Horizontal ship movement:** move left and right using the Horizontal input axis.
- **Screen wrap:** fly off one side of the screen and you come back in on the other side (x = ±10).
- **Shooting:** press Space to fire projectiles straight up. They are destroyed once they leave the top of the screen.
- **Burst fire:** a coroutine fires a 3-shot burst with 0.1 s between shots. Burst mode is on by default. If you turn it off, each press fires a single shot.
- **Falling asteroids:** four asteroids fall continuously. When an asteroid drops below the screen, it respawns at the top with a random:
  - horizontal position (between −8 and 8)
  - fall speed (3–9 units/s)
  - scale (4–7)

## Controls

| Action      | Key                    |
|-------------|------------------------|
| Move left   | `A` / `Left Arrow`     |
| Move right  | `D` / `Right Arrow`    |
| Fire        | `Space`                |

## Getting Started

### Requirements

- **Unity 6000.6.9f1** or a compatible Unity 6 version
- Universal Render Pipeline 17.6.0 (Unity installs it automatically from `Packages/manifest.json`)

### Running the game

1. Clone the repository:
   ```bash
   git clone <https://github.com/anantlahamge07/SpaceShooter.git>
   ```
2. Open the project folder in **Unity Hub** (*Add → Add project from disk*).
3. Open `Assets/Scenes/SampleScene.unity`.
4. Press **Play**.

## Project Structure

```
Assets/
├── Player.cs                 # Ship movement, screen wrap, single and burst shooting
├── Projectile.cs             # Moves projectiles up and destroys them off-screen
├── Asteroid.cs               # Asteroid fall and randomized respawn
├── Prefabs/
│   ├── Asteroid.prefab       # Asteroid mesh + SphereCollider + Asteroid script
│   └── Projectile.prefab     # Projectile + CapsuleCollider + Rigidbody + Projectile script
├── Scenes/
│   ├── SampleScene.unity     # Main game scene
│   └── SpaceShooter/         # Art and audio assets (models, textures, materials, sounds)
├── Settings/                 # URP render pipeline assets (PC and Mobile)
└── InputSystem_Actions.inputactions
```

## Scripts

### `Player.cs`
Reads `Input.GetAxis("Horizontal")` and moves the ship at a speed of 11 units/s. When the ship reaches x = ±10, it is moved to the opposite edge. Pressing Space instantiates the `projectile` prefab, either once or as a burst through the `FireBurst()` coroutine.

| Field        | Default | Description                      |
|--------------|---------|----------------------------------|
| `speed`      | `11.0`  | Ship movement speed              |
| `projectile` | —       | Projectile prefab (set in the Inspector) |
| `burstMode`  | `true`  | Fire a burst instead of a single shot |
| `burstCount` | `3`     | Shots per burst                  |
| `burstDelay` | `0.1`   | Seconds between burst shots      |

### `Projectile.cs`
Moves up at 10 units/s and destroys itself once it passes y = 5.3.

### `Asteroid.cs`
Falls down the screen. Below y = −5.3 it calls `ResetAsteroid()`, which moves it back to the top with a new random position, speed and size.

## Assets

The `Assets/Scenes/SpaceShooter/` folder contains:

- **Models:** `SimpleShip.fbx` (the player ship), `SimpleShip_MeshCollider.fbx`, `Asteroid.fbx`, `FARFighter.3ds`
- **Textures:** ship and asteroid textures, star backgrounds (`Stars.png`, `Stars_large.png`)
- **UI images:** `SpaceShooter_Start.png`, `SpaceShooter_Win.png`, `SpaceShooter_Lose.png`
- **Audio:** `LASER.WAV`, `explosion.wav`

## Roadmap

- [x] Left/right movement
- [x] Screen wrap
- [x] Shooting and burst fire
- [x] Falling asteroids with randomized respawn
- [ ] Projectile–asteroid collision and explosions
- [ ] Player–asteroid collision and lives
- [ ] Score and UI
- [ ] Laser and explosion sound effects
- [ ] Start, win and lose screens
- [ ] Switch from the legacy `Input` API to the new Input System actions

## Built With

- [Unity 6](https://unity.com/)
- [Universal Render Pipeline](https://docs.unity3d.com/6000.6/Documentation/Manual/urp/urp-introduction.html)
