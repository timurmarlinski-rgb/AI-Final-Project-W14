# Mind the Corners — Game Design Document (2D platformer)

_Version 2.0, 2026-12-11. Status labels: **[Planned]** = designed, not built yet. Nothing in this document is implemented yet; labels change to **[Done]** only after the feature exists, is committed and was checked._

Briefing: `GAME_BRIEFING.md`. Why it changed from 3D: `TRANSFORMATION_3D_TO_2D.md`.

---

## 1. Overview
A 2D side-scrolling platformer set inside a cut-away family townhouse. The player carries a box from the attic to the removals van outside. The box is part of the player's hitbox, so the challenge is to move through the house **without the box touching anything**. The father NPC counts every bump and chases the player after the third.

Slice scope (W14): **one level, 2–3 minutes, one object (box), win + lose + restart.**

## 2. Player controls [Planned]
| Action | Keyboard | Gamepad (if the Input System asset maps it) |
|---|---|---|
| Run left / right | A / D or ← / → | Left stick |
| Jump | Space | South button |
| Crouch-carry (hold) | S or ↓ | Left stick down |
| Pick up the box | E | West button |
| Restart level | R | — |

Input uses Unity's **Input System** package (the project is set to the new Input System only) and the template's `InputSystem_Actions` asset where its actions fit.

## 3. Mechanics

### 3.1 Movement and jumping [Planned]
- Side-view run with acceleration-free, responsive control (velocity set directly from input).
- Jump only when grounded (ground check under the feet). Fixed jump speed; gravity from Physics 2D.
- Movement uses `Rigidbody2D` + `BoxCollider2D`; all numbers in `Tuning.cs`.

### 3.2 Carrying the box (the core mechanic) [Planned]
- Before pick-up: the box stands at the start; press **E** near it to pick it up.
- While carried: the box is a **second collider on the player** (above the head, slightly forward). It collides with the level like the body does, so a low ceiling really stops your jump.
- **Crouch-carry** (hold S): the box is lowered to chest height, move speed × `CrouchSpeedMultiplier`, jump × `CrouchJumpMultiplier`. This is the 2D replacement for rotating and tilting the object in 3D.
- The player cannot put the box down in the slice (keeps the rules simple).

### 3.3 Strikes [Planned]
A strike happens when:
- the **box collider** touches level geometry, a hazard or a fragile prop with an impact speed ≥ `BumpMinSpeed`, or
- the player lands with a downward speed ≥ `HardLandingSpeed` (the box "rattles": plates clink).

Fairness rules (from the original feature ideas):
- **Cooldown:** after a strike, no new strike for `StrikeCooldown` seconds, so one scrape is one strike, not ten.
- **Feedback:** the box flashes, a crack/dent appears, the father raises one more finger, a sound plays (if sound is added).
- Gentle sliding contact below `BumpMinSpeed` is a warning flash only.

`MaxStrikes` = 3.

### 3.4 Win, lose and restart [Planned]
- **Win:** the player reaches the van's trigger zone while carrying the box → win message with time and strikes.
- **Lose:** (a) the father catches the player after strike 3, or (b) the player falls below `KillHeightY` (the open cellar hatch).
- **Restart:** R at any time, or after win/lose. Puts the player at the start, box back at its start position, strikes = 0, father back to patrol.
- **Checkpoints:** not in the slice (a 2–3 min level restarts quickly). Planned for longer levels later.

## 4. Characters

### Removals man (player) [Planned]
Sprite: side view, overalls and cap, box held above the head. Idle / run / jump poses can be one static sprite in the slice (placeholder animation, declared in README).

### The father — NPC, agent-built system [Planned]
Behaviour states:
| State | When | What he does |
|---|---|---|
| **Patrol** | strikes < 3 | Walks between two points on his floor at `FatherPatrolSpeed`, turns at each end |
| **Alert** | a strike just happened | Stops, faces the player, raises fingers = strike count (short pause) |
| **Chase** | strikes = 3 | Moves towards the player at `FatherChaseSpeed`; touching the player = lose |

Because the house has several floors, the father does not do NPC platforming. Before strike 3 he patrols the living room and his "Alert" reaction is shown by the UI hand icon wherever the player is. On strike 3 he **bursts in through the door entry point nearest to the player's floor** and chases along that floor; if the player drops to another floor, he re-enters there. `FatherChaseSpeed` is higher than the carrying player's speed, so a chase almost always ends in a catch (cartoon-style), unless the van is very close. Planned agent type: **model-based** — he keeps an internal state (strike count/anger) that changes how he reacts to the same situation. *Final classification will be written in the README only after the code exists and is checked.*

### The mother — guide NPC [Planned, "should have"]
Static at 2–3 tricky spots. When the player comes within `MotherHintRadius`, a speech bubble shows a hint. Ignoring her has no penalty.

## 5. Level design — "Moving Day: The Box" [Planned]
Cut-away townhouse, played from top to bottom and then out of the front door. Each section adds one idea:

| # | Section | New idea | Platforms and obstacles |
|---|---|---|---|
| 1 | **Attic bedroom** (start) | Pick up the box; low roof beams | Bed and toy chest as first jumps; beams teach crouch-carry |
| 2 | **Upstairs hall** | Hanging lamps over gaps | Jump between wardrobe tops; lamps hang into the jump arc |
| 3 | **Broken stairwell** | Vertical drops, hard landings | Missing steps; climb down shelf units instead of falling |
| 4 | **Living room** | The father patrols here | Sofa, table and shelves with fragile vases; mother hints at the door |
| 5 | **Front garden → van** | Goal | Steps, open cellar hatch (fall = lose), van ramp (goal) |

Target time: 2–3 minutes for a new player, tuned in Milestone 4.

Camera: follows the player horizontally and vertically with light smoothing; level bounds keep it inside the house.

## 6. Art direction [Planned]
- Pixel art, side view, flat cosy colours, warm wallpaper and wood tones; characters readable against the background.
- One shared style line used in every image prompt (recorded in the image log).
- Required AI images (≥ 5, in one style): **player**, **father**, **mother** or **box**, **platform/furniture tiles**, **house background**, **UI strike icon** (father's hand with 1/2/3 fingers).

## 7. UI [Planned]
- Top-left: strike counter (father's hand icon + number).
- Centre message on win / lose with "Press R to restart".
- No main menu in the slice (declared placeholder).

## 8. Sound
Optional and not assessed. If added, logged like an image.

## 9. Tuning numbers (all in `Tuning.cs`) [Planned]
`MoveSpeed`, `JumpSpeed`, `CrouchSpeedMultiplier`, `CrouchJumpMultiplier`, `BumpMinSpeed`, `HardLandingSpeed`, `StrikeCooldown`, `MaxStrikes`, `FatherPatrolSpeed`, `FatherChaseSpeed`, `FatherAlertTime`, `MotherHintRadius`, `KillHeightY`, `PlayerStartPosition`, `BoxStartPosition`.

## 10. Testable behaviour (for the "test that can fail") [Planned]
Candidates, chosen when the system exists:
- Father switches from Patrol to Chase on the 3rd strike and **moves towards** the player (breaks if `MaxStrikes` or `FatherChaseSpeed` is changed).
- Father on patrol turns at both ends and never leaves his strip (breaks if `FatherPatrolSpeed` = 0).
- Two bumps inside `StrikeCooldown` count as one strike (breaks if `StrikeCooldown` = 0).
- Restart puts the player back at `PlayerStartPosition` and strikes at 0.

## 11. Out of scope for the slice ("Not now")
Menus, save, score table, extra levels and objects, checkpoints, animation beyond simple sprites, sound, gamepad tuning.
