# Technical Architecture

_Status: empty until the game concept is chosen (Milestone 2). Do not fill in systems that do not exist yet._

## Engine and setup
- Unity 6000.3.28f1 (Unity 6.3 LTS), Windows standalone build.
- Unity project root: `Game/`.
- Tests: Unity Test Framework (`com.unity.test-framework`, included in new Unity projects — verify in `Game/Packages/manifest.json` after creation).

## Planned layout (from AGENTS.md)
| Path | Purpose |
|---|---|
| `Game/Assets/Scripts/Tuning.cs` | Every gameplay number |
| `Game/Assets/Scripts/` | Runtime scripts, one class per file |
| `Game/Assets/Tests/EditMode/` | Fast logic tests (own `.asmdef`) |
| `Game/Assets/Tests/PlayMode/` | Tests that run the scene/frames (own `.asmdef`) |
| `Game/Assets/Art/` | Images used in the game (copied from `Assets_generated/`) |
| `Game/Assets/Scenes/` | The slice scene |

## Systems
| Script | Responsibility | Built by prompt # | Tested by |
|---|---|---|---|
| _TODO_ | | | |

## Agent-built system
- System: _TODO_
- Agent type: _TODO (reflex / model-based / goal-based / utility / learning)_
- Why (one line, based on the real code): _TODO_

## Game state flow
_TODO — e.g. Playing → Won / Lost → (R) → Playing._
