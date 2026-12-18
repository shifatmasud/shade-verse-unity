# Shade Verse — Unity

A 3D web-swinging game built for low-end phones — the ones most games ignore.
Swing through a procedural night city collecting light. Butter-smooth on a
Galaxy M02s-class device is the whole point.

- **Web original (playable today):** [shade-verse.vercel.app](https://shade-verse.vercel.app/)
- **This repo:** the Unity port. Core loop done; Unity WebGL build in progress.
  The web build is **not** the Unity build — stated plainly so nobody is misled.

## Play

Hold **Space** (or tap/hold) to swing on a fixed-rope pendulum, release to fly.
**A/D** steer. Collect 40 light orbs; 90-second timer, +2s per orb. **R** restarts.

## Run locally

1. Clone this repo.
2. Open the repo root as a project in Unity **6000.0.23f1** (Unity Hub → Add →
   select the cloned folder). The Unity project lives at the repo root —
   `Assets/`, `Packages/`, and `ProjectSettings/` are right here, not in a
   subfolder or zip.
3. Open `Assets/Scenes/Main.unity` and press **Play**.

## Project structure

```text
Assets/
  Scenes/Main.unity          Minimal bootstrap scene
  Scripts/ShadeVerseGame.cs  Builds the whole game in code at runtime
Packages/manifest.json       Unity package dependencies
ProjectSettings/             Unity version and build settings
test-swing.mjs               Node check of the pendulum math
```

## Tech

- Unity **6000.0.23f1**, Built-in Render Pipeline (Standard shader, fog, ambient)
- One C# file builds everything in code at runtime
  (`Assets/Scripts/ShadeVerseGame.cs`) — no prefabs, no scene wiring to break
  in a cloud build. `Assets/Scenes/Main.unity` is a minimal bootstrap scene.
- `test-swing.mjs` mirrors the pendulum math in Node: 10 swing/release cycles
  travel ~411 units forward. Run: `node test-swing.mjs`

## Build

- **Unity Build Automation:** connect this repo, WebGL target, Unity 6000.0.23f1,
  branch `main`. Project is at the repo root.
- **GameCI (GitHub Actions):** `.github/workflows/unity-webgl.yml` is included.
  It is manual-only (`workflow_dispatch`) until the repo secrets
  `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` are set
  (free Personal license via [game.ci/docs/github/activation](https://game.ci/docs/github/activation)).
  Never commit license files or passwords.

## Status

Solo project by Shifat Masud (Bangladesh). Prototype; launch planned 2027
(Web + Android). AI-assisted development, disclosed honestly.
