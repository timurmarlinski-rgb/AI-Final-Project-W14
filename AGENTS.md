# AGENTS.md — rules for the coding agent

## The project
Individual AI final project (W14): a **playable vertical slice** of a Unity game, built prompt by prompt with a coding agent. The grade is about **how we work with AI**: every prompt is logged, every prompt has one commit, and Tim must be able to explain every file.

- Game: **Mind the Corners**, a 2D side-scrolling platformer. A removals man carries a box down through a cut-away house to the van; the box is part of his hitbox, every bump is a strike, and after 3 strikes the father chases him. Briefing: `Documentation/GAME_BRIEFING.md`. Design: `Documentation/GDD.md`.
- Starting point: own game (redesigned from a 3D concept; see `Documentation/TRANSFORMATION_3D_TO_2D.md`). There is **no 3D** in this project.
- Scope: **one level**, start to van, win + lose + restart, 2–3 minutes for a new player.
- Engine: Unity **6000.3.28f1** (Unity 6.3 LTS), Universal 2D template, PC (Windows).
- Physics: **Physics 2D only** (`Rigidbody2D`, `Collider2D`, `OnCollisionEnter2D`). Never use 3D `Rigidbody`/`Collider`.
- Input: the project uses the **new Input System only**. `UnityEngine.Input.GetKey` will throw; use `UnityEngine.InputSystem` (`Keyboard.current`) or `Assets/Settings/InputSystem_Actions.inputactions`.

## What the agent is expected to do
- Implement exactly what the current prompt asks (Goal / Context / Constraints / Done / Not now). Nothing more.
- In **Plan mode**: list the files you will create or change, the numbers you will add to `Tuning`, and the test you will write. Do not edit files.
- In **Act mode**: make the change, build, run the tests, and report the real results.

## Folder structure
```
AI_FINAL_PROJECT_W14/
├── Game/                    Unity project (the only place for game code)
│   ├── Assets/
│   │   ├── Scripts/         Runtime C# (one class per file)
│   │   ├── Scripts/Tuning.cs  ALL gameplay numbers live here
│   │   ├── Tests/EditMode/  EditMode tests + .asmdef
│   │   ├── Tests/PlayMode/  PlayMode tests + .asmdef
│   │   ├── Art/             Images copied from Assets_generated/ that the game uses
│   │   └── Scenes/
│   ├── Packages/            manifest.json (do not add packages without a reason)
│   └── ProjectSettings/
├── Assets_generated/        Every AI image, kept and rejected (not used directly by Unity)
├── Documentation/           Planning and analysis docs
├── Logs/                    Image log, vibe coding log, AI chat exports
├── Tests/                   Test strategy and test evidence (the test code is in Game/Assets/Tests)
├── Presentation/, Build/, Submission/
├── AGENTS.md, README.md, Repository.txt
```
_(Folders under `Game/Assets/` are created when first needed, not in advance.)_

## Architecture
Scripts in `Game/Assets/Scripts/` (assembly `MindTheCorners`): `Tuning` (all numbers), `GameManager` (state, restart, score; creates itself in any scene), `LevelBuilder` (builds the level from the sprites), `PlayerController` (run, jump, crouch-carry, box collider, bumps, hard landings), `StrikeCounter`, `FatherBrain` (the agent, plain C#, tested) + `FatherAgent` (puts it in the scene), `MotherHint`, `Hazard` (lamps swing, vases fall), `CameraFollow`, `GameUI` (IMGUI screens and HUD), `Sfx` (synthesised sounds), `Art` (loads sprites from `Resources/Art`). Editor: `Game/Assets/Editor/ArtImporter.cs`. Tests: `Game/Assets/Tests/EditMode/`.

## Coding conventions
- C#, one public class per file, file name = class name.
- `PascalCase` for classes, methods and public fields; `camelCase` for locals and private fields.
- Movement and timers multiply by `Time.deltaTime` (or `Time.fixedDeltaTime` in `FixedUpdate`).
- **All tuning numbers in `Tuning.cs`** (speeds, distances, timers, positions, thresholds). No magic numbers in behaviour scripts.
- Keep logic that tests need in plain methods that can be called from a test (e.g. a `Step(float dt)` method), so tests drive the **real** code.
- Short comments only where the *why* is not obvious.

## Principles
1. Prefer simple and understandable code.
2. Avoid unnecessary abstractions.
3. Do not introduce new dependencies (packages, assets) without a clear reason, stated in the plan.
4. Do not modify unrelated files.
5. Never claim a test passed without executing it. Paste the real output.
6. Never invent functions, classes, Unity APIs or project settings. If unsure, say so.
7. Explain important technical decisions in one or two lines.
8. Keep the game understandable enough for Tim to explain during the presentation.
9. Every significant implementation has a verification step (build, test, or a described manual check).
10. Preserve the actual development history: no rewriting, squashing or back-dating commits.

## Files to avoid modifying unnecessarily
- `Game/ProjectSettings/*` and `Game/Packages/manifest.json` — only when the prompt asks.
- `*.meta` files — let Unity manage them; never delete a `.meta` of a file that still exists.
- Scenes (`*.unity`) — only when the prompt names the scene.
- `Logs/`, `Assets_generated/`, `Documentation/` — Tim maintains these; the agent may add a log row only when asked.
- `.gitignore`, `AGENTS.md` — only when asked.

## How to run the project
1. Open Unity Hub → Add → select `Game/` → open with 6000.3.28f1.
2. Open the level scene: `Assets/Scenes/SampleScene.unity` (only camera + 2D global light; the level is built from code when Play starts).
3. Press Play.

## How to run tests
- In the editor: **Window → General → Test Runner** → EditMode / PlayMode → **Run All**.
- From the command line (Unity must be closed):
  ```powershell
  & "C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe" -batchmode -projectPath Game -runTests -testPlatform EditMode -testResults Tests\results_editmode.xml -logFile Tests\unity_test.log
  ```
  Then read `Tests/results_editmode.xml` (`result="Passed"` / `"Failed"`).

## Where configuration and tuning belong
- Gameplay numbers: `Game/Assets/Scripts/Tuning.cs` (static class with `public const` or `public static` fields).
- No numbers in scenes that tests depend on unless also mirrored from `Tuning`.

## Documenting every coding prompt
Before sending a prompt, Tim writes it into `Logs/Vibe_Coding_Log/Vibe_Coding_Log.md` (full text, mode, tool, model). After the agent finishes, Tim fills in what worked, what failed and his decision.

## One commit per coding prompt
After each prompt is checked:
```powershell
git add -A
git commit -m "prompt N: <short title>"
```
- Exactly **one** commit per prompt, including the code and the log row.
- The commit hash goes into the row at the start of the next prompt (or a tiny `log: hash for prompt N` commit).
- Rejected output: still commit the log row (and revert the code with `git restore` if rejected). The rejection must be visible in the log.

## Verifying changes
1. Unity compiles with no errors (Console is clean).
2. Tests run and the real result is reported.
3. For a new test: break one number in `Tuning.cs` on purpose → test must go **red** → restore → **green**. Record both in `Tests/TEST_LOG.md`.
4. Play the scene and check the "Done" condition of the prompt by hand.
