# Transformation: first-person 3D → 2D side-scrolling platformer

_2026-12-11. Decision by Tim: starting point = **own game** (Mind the Corners), redesigned as a 2D platformer. Unity project created with the **Universal 2D** template._

## 1. What the original game was
A first-person 3D physics puzzle comedy. A removals man carries a family's belongings out of their house without dropping, scratching or bumping anything. The father watches with a baseball bat and counts strikes; after 3 he chases you and the level restarts. The mother guides with directions. The house works like a maze; the object must be rotated and tilted through doors, corners and stairs. Core reference: the wire loop game / Operation ("do not touch the edges").

**What made it unique:** solo precision carrying under observation — the object is the thing you must protect, and being watched is the pressure.

## 2. How each element was transformed

| Original (3D) | Status | 2D platformer version | Why |
|---|---|---|---|
| Removals man, family house, carry-out task | **Kept** | Same character, same house, same task | Core identity |
| Title "Mind the Corners" | **Kept** | Same | The box still must not touch corners |
| "Do not touch the edges" (wire loop) | **Kept, re-expressed** | The carried box is an extra collider above/in front of the player; any bump is a strike | Same rule, readable in side view |
| Strikes, 3 strikes, father reacts louder | **Kept** | Strike counter, father's finger count, cooldown so one scrape = one strike | Directly portable |
| Father with bat, chase after strike 3 | **Adapted** | Father patrols a floor; on strike 3 he bursts in on the player's floor and chases; caught = lose | 2D NPC can't path through a 3D maze; entry points avoid NPC platforming |
| Mother gives directions | **Adapted** | Speech-bubble hints at tricky spots, optional | Same role, simpler to build |
| Rotating and tilting the object | **Replaced** | **Crouch-carry**: lower the box to pass under beams (slower, smaller jump) | Rotation in 3D has no clear 2D meaning; height is the 2D equivalent |
| House as a maze of rooms and corridors | **Replaced** | Cut-away house: floors become platforming sections (beds, wardrobes, shelves, broken stairs) | A side-view platformer needs vertical structure, not a top-down maze |
| Stairs (carry up/down) | **Adapted** | Broken stairwell section: drop down via shelves; hard landing = strike | Turns stairs into platforming |
| Drop/scratch/bump | **Adapted** | Bump = box contact; drop = hard landing; scratch = merged with bump | Fewer, clearer rules |
| Reaching the van = level complete | **Kept** | Van at street level is the goal | Same goal |
| Lose = after 3 strikes, restart | **Kept + extended** | Caught by father, or fall into the open cellar hatch; R to restart | Assignment requires win, lose, restart |
| First-person camera | **Replaced** | Side-view camera following the player | 2D genre |
| Low-poly 3D with pixelated look | **Adapted** | Pixel art 2D sprites, same flat cosy colours | Closest 2D equivalent of the original look |
| 3 or 10 levels (box → grand piano) | **Kept as vision, cut for W14** | W14 slice = 1 level with the box; object ladder kept as future levels | Assignment scope: one level, 2–3 min |
| "Unity 3.2 LTS" | **Corrected** | Unity 6000.3.28f1 (Unity 6.3 LTS) | "3.2 LTS" does not exist |
| Proximity glow, lean/peek, spotter cam (feature ideas) | **Removed** | — | They solved "the object blocks the first-person view", which no longer exists in side view |
| Debounced impacts, object as health bar, father counts on fingers (feature ideas) | **Kept** | Strike cooldown, box shows damage, finger-count UI | Still the right answer in 2D |
| Real-time 3D physics, ContinuousDynamic Rigidbody | **Replaced** | Physics 2D: `Rigidbody2D`, `BoxCollider2D` | 2D engine path |
| Audience, tone, 12+ limits, references | **Kept** | Same | Identity |

## 3. Files

### Preserved (unchanged)
- `Documentation/Original_3D_Concept/Briefing.docx`, `Instructions.docx`, `References.docx`, `feature-ideas.md` — archived copies of the shared-folder originals, marked superseded.
- The originals in the project's shared folder were **not** changed or deleted.
- `Documentation/ENVIRONMENT_REPORT.md` history, `Logs/*` templates, `Tests/*`, `Submission/README.md`, `.gitignore`.

### Created
- `Documentation/GAME_BRIEFING.md` — 2D briefing (the briefing the README links to)
- `Documentation/GDD.md` — game design document
- `Documentation/TRANSFORMATION_3D_TO_2D.md` — this file
- `Documentation/Original_3D_Concept/README.md`
- `Game/README.md`
- `Game/` — the Unity project (created by Tim in Unity Hub, Universal 2D template; unchanged by me)

### Modified
- `README.md`, `AGENTS.md` — 2D concept, controls, starting point, briefing link
- `Documentation/PROJECT_PLAN.md` — Milestone 2 decisions, 2D prompt sequence
- `Documentation/TECHNICAL_ARCHITECTURE.md` — 2D technical plan
- `Documentation/ASSIGNMENT_ANALYSIS.md` — open decision resolved
- `Documentation/ENVIRONMENT_REPORT.md` — Unity project details
- `Documentation/DEVELOPMENT_PROGRESS.md` — journal entry
- `Presentation/Presentation_Plan.md` — game name, image story candidates
- `Logs/Image_Prompt_Log/Image_Log.md` — visual style and planned assets

### Removed
- Nothing.

### Source code
- **None written.** The Unity project has no scripts yet. Game code must be written through logged coding-agent prompts (one commit each), so writing it now would break the assignment's main rule. The technical plan in `TECHNICAL_ARCHITECTURE.md` is what prompt 1 onward will implement.
