# Mind the Corners — AI Final Project W14

A 2D side-scrolling platformer about a removals man who must carry a box out of a family's townhouse **without letting it bump into anything**, while the father watches with a baseball bat. Built prompt by prompt with an AI coding agent, with every image and coding prompt logged.

> **Status (2026-12-11): pre-production.** The design is done; **no gameplay is implemented yet**. Everything under "Controls", "Game objective" and "Agent type" describes the **planned** slice and will be updated as features are committed.

## Project description
Individual final delivery (W14) for the Artificial Intelligence course: a playable vertical slice, an image prompt log and a vibe coding prompt log.

## Game concept
You carry a box from the attic down through a cut-away house to the removals van. The box sits above your head and counts as part of you: hit a lamp, a beam or a shelf edge with it, or land too hard, and you get a **strike**. The father counts strikes on his fingers; on the third he bursts in and chases you. The mother calls out hints at tricky spots. Full design: [`Documentation/GDD.md`](Documentation/GDD.md).

## Starting point
**My own game** (assignment option 3): a slice of my game briefing *Mind the Corners*, originally a first-person 3D concept, redesigned as a 2D platformer.
- Game briefing: [`Documentation/GAME_BRIEFING.md`](Documentation/GAME_BRIEFING.md)
- How and why it changed from 3D: [`Documentation/TRANSFORMATION_3D_TO_2D.md`](Documentation/TRANSFORMATION_3D_TO_2D.md)
- Original 3D briefing (archived): [`Documentation/Original_3D_Concept/`](Documentation/Original_3D_Concept/)

## Development tools
| Tool | Use |
|---|---|
| Unity 6000.3.28f1 (Unity 6.3 LTS), Universal 2D template | Game engine |
| Git + GitHub | Version control, one commit per coding prompt |
| _TODO coding agent + model_ | Vibe coding (see `Logs/Vibe_Coding_Log/`) |
| _TODO image tool + model_ | AI images (see `Logs/Image_Prompt_Log/`) |

## How to install / open the project
1. Install **Unity Hub** and **Unity 6000.3.28f1** (tested only with this version).
2. Clone the repository: `git clone https://github.com/timurmarlinski-rgb/AI-Final-Project-W14.git`
3. Unity Hub → **Add** → **Add project from disk** → select the `Game/` folder.
4. Open it with 6000.3.28f1. The first open rebuilds `Library/` (a few minutes).

## How to run the game
- **Packaged build:** _TODO — unzip `<TODO>.zip` and run `<TODO>.exe`._
- **From the editor:** open `Game/Assets/Scenes/<TODO level scene>.unity` and press **Play**.

## Controls (planned)
| Action | Key |
|---|---|
| Run | A / D or ← / → |
| Jump | Space |
| Crouch-carry (lower the box) | hold S or ↓ |
| Pick up the box | E |
| Restart | R |

## Game objective (planned)
Carry the box from the attic to the removals van.
- **Win:** reach the van with the box.
- **Lose:** the father catches you after your 3rd strike, or you fall into the open cellar hatch.
- **Restart:** press R.

## AI-generated assets
All AI images, kept and rejected, are in `Assets_generated/`. Every prompt is in `Logs/Image_Prompt_Log/Image_Log.md`.
| Image in game | File | Asset # in log |
|---|---|---|
| _TODO_ | | |

## AI coding agent and its role
_TODO — tool, model, what it built. Every prompt is in `Logs/Vibe_Coding_Log/Vibe_Coding_Log.md`, one commit each._

## Agent type
_TODO — written after the father NPC exists. Planned: the father (`FatherAgent.cs`), expected **model-based**; the final type and one-line reason will be based on the committed code._

## Automated tests
_TODO — test name, what behaviour it checks, which number breaks it._

## How to execute tests
Unity → **Window → General → Test Runner** → EditMode / PlayMode → **Run All**.
Command line (Unity closed, from the repo root):
```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe" -batchmode -projectPath Game -runTests -testPlatform EditMode -testResults Tests\results_editmode.xml
```

## Known limitations
_TODO_

## Placeholders
- No main menu (planned placeholder).
- Characters use single static sprites, no animation (planned placeholder).
- No sound (optional, not assessed).
- _TODO — update as the game is built._

## GitHub repository
https://github.com/timurmarlinski-rgb/AI-Final-Project-W14 (private; also in `Repository.txt`)
