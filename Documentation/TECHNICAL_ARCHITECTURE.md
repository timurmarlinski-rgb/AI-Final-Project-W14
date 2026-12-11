# Technical Architecture — Mind the Corners (2D)

_Everything below the "Engine and setup" section is **[Planned]**. No scripts exist yet. The table "Systems" is filled in only when a script is committed._

## Engine and setup (verified 2026-12-11)
- Unity **6000.3.28f1** (Unity 6.3 LTS), project root `Game/`, template **Universal 2D** (URP 17.3.0 with `Renderer2D`).
- Editor default behaviour mode: 2D. Physics 2D gravity: (0, −9.81).
- **Input:** `activeInputHandler: 1` = **new Input System only** (`com.unity.inputsystem` 1.20.1). The old `Input.GetKey` API will **not** work; use the Input System (`Keyboard.current` or the template's `Assets/Settings/InputSystem_Actions.inputactions`).
- **Tests:** `com.unity.test-framework` 1.6.0 is installed.
- 2D packages present: sprite, tilemap (+ extras), sprite shape, 2D animation, Aseprite and PSD importers.
- Starting scene: `Assets/Scenes/SampleScene.unity` (template default; will be renamed/replaced by the level scene in a logged prompt).
- Build target: Windows standalone.

## Planned layout
| Path | Purpose |
|---|---|
| `Game/Assets/Scripts/Tuning.cs` | Every gameplay number (static class) |
| `Game/Assets/Scripts/` | Runtime scripts, one class per file |
| `Game/Assets/Tests/EditMode/` | Logic tests + `.asmdef` |
| `Game/Assets/Tests/PlayMode/` | Tests that run frames/physics + `.asmdef` |
| `Game/Assets/Art/` | Sprites used in the game (copied from `Assets_generated/`) |
| `Game/Assets/Scenes/` | The level scene |

## Planned scripts [Planned]
| Script | Responsibility |
|---|---|
| `Tuning.cs` | All numbers from GDD §9 |
| `PlayerController.cs` | Run, jump (grounded check), crouch-carry; `Rigidbody2D` + body `BoxCollider2D` |
| `CarriedBox.cs` | Pick-up (E), the box collider on the player, detects bumps (`OnCollisionEnter2D`, checks `Collision2D.otherCollider` is the box collider and `relativeVelocity` ≥ `BumpMinSpeed`) and hard landings |
| `StrikeCounter.cs` | Counts strikes with `StrikeCooldown`; raises an event on each strike and at `MaxStrikes` |
| `FatherAgent.cs` | **Agent-built system.** Patrol → Alert → Chase state machine; entry points for chase; catch = lose |
| `MotherHint.cs` | Shows a speech bubble within `MotherHintRadius` ("should have") |
| `GameState.cs` | Playing / Won / Lost, restart (R), resets player, box, strikes and father |
| `GoalVan.cs` | Trigger at the van: win if carrying the box |
| `CameraFollow.cs` | Smooth follow inside level bounds (or Cinemachine only if already installed — it is **not**, so plain script) |
| `StrikeUI.cs` | Finger-count icon and win/lose message |

Design rule for tests: behaviour methods take `dt` (e.g. `FatherAgent.Step(float dt, Vector2 playerPos)`) so a test can drive the real code for N steps.

## Game state flow [Planned]
`Playing` → (box reaches van) → `Won`
`Playing` → (caught by father **or** fell below `KillHeightY`) → `Lost`
any state → **R** → reset → `Playing`

## Agent-built system [Planned]
- System: the father (`FatherAgent.cs`).
- Expected agent type: **model-based** (internal state — strike count / anger mode — decides how he reacts to the same percept).
- Final type + one-line reason goes in README **after** the code exists.

## Systems (filled in as they are committed)
| Script | Responsibility | Built by prompt # | Tested by |
|---|---|---|---|
| — | — | — | — |
