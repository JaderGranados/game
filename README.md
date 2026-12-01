# Top-Down Shooter

A 3D top-down shooter built with Unity 6 (URP). It is a learning project: it is being built from scratch, step by step, with a lightweight architecture and good practices (small assemblies, ScriptableObject configs, object pooling, and EditMode tests for the game logic).

## Current State

Implemented so far:

- Arena scene (`Arena`) with a top-down camera.
- Player movement and mouse aiming, using the Input System.
- Shooting with pooled projectiles, configured through ScriptableObject assets.
- Health and damage (`IDamageable`, `HealthComponent`).
- Pure C# game logic (`Health`, `WaveMath`) covered by EditMode tests.

Enemies, waves, score/Game Over, and HUD are planned next. The roadmap is in `.agents/rules/05-flujo-de-trabajo.md`.

## Tech Stack

- C#
- Unity 6000.3.28f1 (Unity 6.3 LTS), Universal Render Pipeline
- Unity Input System
- Unity Test Framework (EditMode tests)
- Git LFS for large assets (see `.gitattributes`)

## Project Structure

```text
TopDownShooter/                      Unity project
  Assets/_Project/
    Scenes/                          Arena scene
    Scripts/Core/                    TopDown.Core: engine-independent logic (Health, WaveMath)
    Scripts/Runtime/                 TopDown.Runtime: Input, Player, Combat MonoBehaviours
    ScriptableObjects/               Input reader and player/weapon configs
    Prefabs/, Art/, Input/, Tests/
.agents/rules/                       Project rules for AI agents (architecture, style, testing)
AGENTS.md                            Guide for AI agents working on this repo
```

## Open and Run

1. Install Unity Hub and the Unity editor version `6000.3.28f1` (see `TopDownShooter/ProjectSettings/ProjectVersion.txt`).
2. Make sure Git LFS is installed, then clone the repository.
3. Add the `TopDownShooter` folder as a project in Unity Hub and open it.
4. Open `Assets/_Project/Scenes/Arena.unity` and press Play.

## Run the Tests

In the Unity editor, open Window > General > Test Runner and run the EditMode tests (assembly `TopDown.Tests.EditMode`).
