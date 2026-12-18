# Shade Verse — Unity

A 3D web-swinging game built for low-end phones — the ones most games ignore.
Swing through a procedural night city collecting light. Butter-smooth on a
Galaxy M02s-class device is the whole point.

- Web original (playable today): https://shade-verse.vercel.app/
- This repo: the Unity port. Core loop done; Unity WebGL build in progress.
  The web build is **not** the Unity build — stated plainly so nobody is misled.

## Play

Hold **Space** (or tap/hold) to swing on a fixed-rope pendulum, release to fly.
**A/D** steer. Collect 40 light orbs; 90-second timer, +2s per orb. **R** restarts.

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
  It needs repo secrets `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`
  (free Personal license via https://game.ci/docs/github/activation).
  Never commit license files or passwords.

## Status

Solo project by Shifat Masud (Bangladesh). Prototype; launch planned 2027
(Web + Android). AI-assisted development, disclosed honestly.
