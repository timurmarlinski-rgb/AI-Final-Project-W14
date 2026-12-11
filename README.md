# AI Final Project W14 — _TODO: game title_

Individual final delivery (W14) for the Artificial Intelligence course: a playable vertical slice built prompt by prompt with an AI coding agent, plus an image prompt log and a vibe coding prompt log.

## Project description
_TODO — two or three lines on what the slice is._

## Game concept
_TODO — fill in after Milestone 2._

## Starting point
_TODO — one of: the class game / class mechanics with my theme / my own game._
Game briefing: _TODO — link to the briefing if used._

## Development tools
| Tool | Use |
|---|---|
| Unity 6000.3.28f1 (Unity 6.3 LTS) | Game engine |
| Git + GitHub | Version control, one commit per coding prompt |
| _TODO coding agent + model_ | Vibe coding (see `Logs/Vibe_Coding_Log/`) |
| _TODO image tool + model_ | AI images (see `Logs/Image_Prompt_Log/`) |

## How to install / open the project
1. Install **Unity Hub** and **Unity 6000.3.28f1** (any 6000.3.x LTS should work; not tested on other versions).
2. `git clone <TODO repo URL>`
3. Unity Hub → **Add** → **Add project from disk** → select the `Game/` folder.
4. Open it with 6000.3.28f1. The first open rebuilds the `Library/` folder (a few minutes).

## How to run the game
- **Packaged build:** unzip `Build/<TODO>.zip` and run `<TODO>.exe`.
- **From the editor:** open `Game/Assets/Scenes/<TODO>.unity` and press **Play**.

## Controls
_TODO_

## Game objective
_TODO — goal, win condition, lose condition, restart key._

## AI-generated assets
All AI images, kept and rejected, are in `Assets_generated/`. Every prompt is in `Logs/Image_Prompt_Log/Image_Log.md`.
| Image in game | File | Asset # in log |
|---|---|---|
| _TODO_ | | |

## AI coding agent and its role
_TODO — tool, model, what it built. Every prompt is in `Logs/Vibe_Coding_Log/Vibe_Coding_Log.md`, one commit each._

## Agent type
_TODO — name the agent-built system and its type (reflex / model-based / goal-based / utility / learning) with a one-line reason based on what the code actually does._

## Automated tests
_TODO — test name, what behaviour it checks, which number breaks it._

## How to execute tests
Unity → **Window → General → Test Runner** → EditMode / PlayMode → **Run All**.
Command line (Unity closed):
```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe" -batchmode -projectPath Game -runTests -testPlatform EditMode -testResults Tests\results_editmode.xml
```

## Known limitations
_TODO_

## Placeholders
Every placeholder (rough art, missing menus, missing animation, missing sound, etc.) is listed here.
- _TODO_

## GitHub repository
_TODO — link (also in `Repository.txt`)._
