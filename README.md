# Mind the Corners — AI Final Project W14

Timur Marlinski · individual project

A 2D side-scrolling platformer about a removals man who must carry a box of plates out of a family's townhouse **without letting it bump into anything**, while the father watches with a baseball bat. Built with an AI coding agent, with every image and coding prompt logged.

> **Status (2026-12-17): playable slice, one level, start to finish.** Built on branch `big-prompt-build` from one large prompt (see "AI coding agent" below). Win, both lose states, restart, title and pause screens were played in the Unity Editor. **2026-12-18:** packaged Windows build made and launched; 2:30 gameplay video recorded from that build (two cellar deaths and retries), plus a 53 s video of 3 strikes, the father catching the player, and a retry.

## Game concept
You carry the box from the attic down through a cut-away house to the front door, where the van waits. The box sits above your head and counts as part of you: hit a beam, a lamp or a vase with it, or land too hard, and you get a **strike**. The father counts strikes on his fingers (the hand in the top-left corner); on the third he bursts in through the nearest door and chases you. The mother calls out hints at tricky spots. Full design: [`Documentation/GDD.md`](Documentation/GDD.md).

## Starting point
**My own game** (assignment option 3): a slice of my game briefing *Mind the Corners*, originally a first-person 3D concept, redesigned as a 2D platformer.
- Game briefing: [`Documentation/GAME_BRIEFING.md`](Documentation/GAME_BRIEFING.md)
- How and why it changed from 3D: [`Documentation/TRANSFORMATION_3D_TO_2D.md`](Documentation/TRANSFORMATION_3D_TO_2D.md)

## Development tools
| Tool | Use |
|---|---|
| Unity 6000.3.28f1 (Unity 6.3 LTS), Universal 2D template | Game engine |
| Git + GitHub | Version control |
| Claude Code (desktop app), model Claude Opus 5.5, Act mode | Coding agent (see `Logs/Vibe_Coding_Log/`) |
| ChatGPT (OpenAI image generation); Gemini for one rejected try | The three AI sprite sheets (see `Logs/Image_Prompt_Log/Image_Log.md`) |

## How to install / open the project
1. Install **Unity Hub** and **Unity 6000.3.28f1** (tested only with this version).
2. Clone the repository: `git clone https://github.com/timurmarlinski-rgb/AI-Final-Project-W14.git` and check out the branch with the game (`git checkout big-prompt-build`, until it is merged).
3. Unity Hub → **Add** → **Add project from disk** → select the `Game/` folder.
4. Open it with 6000.3.28f1. The first open rebuilds `Library/` (a few minutes).

## How to run the game
- **From the editor:** open `Game/Assets/Scenes/SampleScene.unity` and press **Play**. The scene only holds the camera and the 2D global light; `GameManager` creates itself and builds the level from code when Play starts.
- **Packaged build (Windows 10/11, 64-bit):** unzip `MindTheCorners_Windows.zip` (in the submission folder's `Build/`), open the `MindTheCorners_Windows` folder and double-click **`Game.exe`**. No install needed. It opens in a borderless full-screen window. Made with File → Build Profiles → Windows → Build (Intel 64-bit, not a development build). The build is not in Git (too large; see `.gitignore`).

## Controls
| Action | Key |
|---|---|
| Start (title screen) | Enter |
| Run | A / D or ← / → |
| Jump | Space, W or ↑ |
| Lower the box (crouch-carry, slower, smaller jump) | hold S, ↓ or Shift |
| Pause / resume | Esc or P |
| Restart | R (any time) |
| Back to title | M (paused, won or lost) |

## Game objective
Carry the box from the attic, down the broken stairs, through the hall and the living room, and out of the front door.
- **Win:** reach the front door with the box. The win screen shows time, strikes, score (1000 − 250 per strike + time bonus) and the best score.
- **Lose:** the father catches you after your 3rd strike, or you fall into the open cellar in the living room.
- **Restart:** press R. Player, strikes, father, lamps and vases all reset.
- Played by me in the editor: a clean run took 87 s with 0 strikes, played with pauses between inputs. The 2–3 minute target for a new player is **not verified** with a real new player yet.

## AI-generated assets
All AI images, kept and rejected, are in `Assets_generated/`. Every prompt is in `Logs/Image_Prompt_Log/Image_Log.md`.
The three sheets were cut into 32 separate sprites (background removed, one PNG per object) by a script the agent wrote and ran outside Unity; the cut sprites are in `Game/Assets/Resources/Art/`.
| Image in game | Sheet (in `Assets_generated/`) | Sprites |
|---|---|---|
| Player, father, mother, "Mind the lamp!" bubble | `NPC/characters_sheet.png` | `player`, `father`, `mother`, `bubble_lamp` |
| Strike counter hand (0–3 fingers) | `UI/fingers_sheet.png` | `hand_0` … `hand_3` |
| Floors, beams, furniture, lamps, vase, wallpaper, doors, cellar hatch | `Environment/furniture_sheet.png` | 24 sprites (`floor_a`, `wallpaper`, `lamp_hanging`, `cellar_hatch`, …) |

## AI coding agent and its role
Claude Code (Opus 5.5) built the whole slice from one large prompt (logged as prompt 1, marked **comparison**, on branch `big-prompt-build`). It wrote every script, cut the sprite sheets, ran the tests in the Unity Test Runner and play-tested the level in the editor, fixing what it found (listed in the log). The assignment asks for prompt-by-prompt history on the main branch; this branch is the "one big prompt" comparison.

## Agent type
**The father (`FatherBrain.cs`, driven by `FatherAgent.cs`) is a model-based reflex agent:** he keeps an internal state (the strike count he has seen and his mode Patrol / Alert / Chase), so the same percept — where the player is — gives a different action depending on that remembered state.

## Automated tests
EditMode tests in `Game/Assets/Tests/EditMode/` drive the real `FatherBrain` and `StrikeCounter` step by step:
| Test | Checks | Shown to fail? |
|---|---|---|
| `Patrol_TurnsAtBothEnds_AndNeverLeavesHisStrip` | father reaches both ends of his patrol and stays inside it | yes: red with `FatherPatrolSpeed = 0` (see `Tests/TEST_LOG.md`) |
| `StrikeBelowMax_MakesHimAlert_ThenPatrolAgain` | a strike makes him stop and face the player, then patrol again | not checked yet |
| `ThirdStrike_StartsChase_AndMovesTowardsThePlayer` | strike 3 starts the chase at `FatherChaseSpeed` | not checked yet |
| `Chase_BurstsInOnThePlayersFloor_AndCatchesHim` | he re-enters on the player's floor and catches him | not checked yet |
| `TwoBumpsInsideCooldown_CountAsOneStrike` | one scrape = one strike | not checked yet |
| `StopsAtMaxStrikes_AndResetGoesBackToZero` | strike cap and reset | not checked yet |
| `Score_DropsWithStrikesAndTime` | score formula direction | not checked yet |

Result on 2026-12-17: **7 passed, 0 failed**; with `FatherPatrolSpeed = 0`: **6 passed, 1 failed** ("never reached the right end"); restored: 7 passed.

## How to execute tests
Unity → **Window → General → Test Runner** → EditMode → **Run All**.
Command line (Unity closed, from the repo root):
```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe" -batchmode -projectPath Game -runTests -testPlatform EditMode -testResults Tests\results_editmode.xml
```

## Known limitations
- The father ignores furniture in a chase (walks through it, cartoon style) and does not climb stairs: he "bursts in" through the door on the player's floor.
- The box hitbox is as wide as the body (narrower than the drawn box), so it does not snag on ledges the feet clear.
- Furniture colliders are rectangles around the sprites, so a few edges (bed headboard, plant on the bookcase) are approximate.
- Only tested in the Unity Editor on Windows at 1920×1080.

## Placeholders
- **Menus and HUD** use Unity's immediate-mode GUI with the default font (rough but working).
- **Animation** is done in code (walk bob, tilt, landing squash, crouch squash, lamp swing, falling vases); each character is one static AI sprite.
- **Sound** effects are synthesised in code (`Sfx.cs`), not recorded or AI-generated; no music.
- **No van sprite:** the front door is the goal, with an "EXIT → VAN" label.
- **Stairs, beams, walls and the dark filler** use the AI floor-plank tile, tiled and tinted, not stair art.
- The level is built from code in `LevelBuilder.cs`; the scene file is still the template's `SampleScene.unity`.
- The exe is called `Game.exe` (the Unity product name was left at the template's "Game").
- The video (2:30) shows two falls into the cellar and the retries, but not a win: it was played by the coding agent, which can only press one key at a time, so it could not make the running jump over the cellar. A win was played in the editor (see `Presentation/screenshots/win_screen.jpg`).

## GitHub repository
https://github.com/timurmarlinski-rgb/AI-Final-Project-W14 (private; also in `Repository.txt`)
