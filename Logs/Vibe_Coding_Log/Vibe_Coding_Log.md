# Vibe Coding Prompt Log — AI Final Project W14

Student: Tim · Game: _TODO_
Exported to `Vibe_coding_log.pdf` for submission.

## Rules (from the assignment)
- **Write the row before you send the next prompt.** One row per prompt, in order, failures included.
- **Copy the full prompt text.** Paraphrasing or summarising counts as a missing entry.
- Name the **tool**, the **model** and the **mode (Plan or Act)**.
- **Each prompt has its own commit**, and Git history shows the prompts in the order used.
- At least **one** row where you **corrected or rejected** the output, with the reason.
- Keep rejected output (file name or screenshot is enough) in `Logs/AI_Chat_Log/`.
- Prompts are specific: **Goal / Context (files) / Constraints (numbers) / Done (check) / Not now**.
- Minimum **5 prompts**. A log with no matching commits, or clearly written after the fact, earns at most half the criterion.

## Summary table

| # | Mode | Tool · model | Short title | Commit | Test result | Kept / corrected / rejected |
|---|---|---|---|---|---|---|
| | | | | | | |

---

## Entry template (copy for every prompt)

### Prompt N — <short title>

| Field | Value |
|---|---|
| 1. Prompt number | N |
| 2. Mode | Plan / Act / Plan, then Act |
| 3. Coding tool | _e.g. Cline in VS Code / Claude Code_ |
| 4. Model | _exact model name shown by the tool_ |
| 6. Objective | _one line_ |
| 7. Files modified | _from `git show --stat <hash>`_ |
| 8. Commit hash | _from `git log -1 --format=%h`_ |
| 9. Build / test result | _what you actually ran and saw (e.g. "EditMode tests: 3 passed, 0 failed"), or "not run"_ |

**5. Complete original prompt (copied, unchanged):**
```
Goal:
Context:
Constraints:
Done:
Not now:
```

**Plan returned by the agent (if Plan mode):** _paste or link screenshot in `Logs/AI_Chat_Log/`_

**10. What worked:**

**11. What failed:**

**12. My correction or decision (and why, 1–2 lines):**

---

## Log entries

_(No prompts sent yet. Add the first entry before sending the second prompt.)_

### Prompt 1 — whole game from one big prompt (COMPARISON, branch `big-prompt-build`)

| Field | Value |
|---|---|
| 1. Prompt number | 1 (comparison row, see assignment "one big prompt against prompt by prompt") |
| 2. Mode | Act (no separate Plan step) |
| 3. Coding tool | Claude Code, desktop app, driving the open Unity Editor |
| 4. Model | Claude Opus 5.5 |
| 6. Objective | Build the complete playable slice in `Game/` from the three AI sprite sheets |
| 7. Files modified | `Game/Assets/Scripts/*` (14 files incl. `Tuning.cs`, `FatherBrain.cs`), `Game/Assets/Editor/ArtImporter.cs`, `Game/Assets/Tests/EditMode/*`, `Game/Assets/Resources/Art/*` (32 sprites), `Assets_generated/*/…_sheet.png`, README, logs |
| 8. Commit hash | first commit on branch `big-prompt-build` (`prompt 1 (comparison): …`) |
| 9. Build / test result | Unity compiled with no errors. EditMode: 7 passed, 0 failed. `FatherPatrolSpeed = 0` → 6 passed, 1 failed. Restored → 7 passed. Played in the editor: title, strikes, chase + catch, cellar fall, restart, win screen (87 s, 0 strikes). |

**5. Complete original prompt (copied, unchanged):**
```
Build the complete, fully playable game "Mind the Corners" directly from scratch inside the currently open Unity Editor project "E:\IADE\AI IADE\AI_FINAL_PROJECT_W14\Game

First, carefully read the teacher's assignment document and all existing project documentation. Treat the teacher's requirements as the primary specification and follow them strictly.

Use the three attached generated images as the actual game assets: the character sprite sheet, environment tileset, and counting-hand UI sprite sheet. Import and integrate them properly into Unity.

Implement the entire game: gameplay mechanics, player controls, physics, levels, environment, interactions, obstacles, UI, animations, scoring, sound effects, menus, win/lose conditions, and everything else required by the assignment.

Do not just create a prototype, documentation, or implementation plan. Actually build the complete game inside Unity, make it playable, test it, and fix errors. Make all necessary creative and technical decisions independently while keeping the original game concept and teacher's requirements intact.

Start working immediately.
```
(Attachments: assignment PDF, `characters.png`, `fingers.png`, `furniture.png`.)

**Plan returned by the agent:** none (Act). The agent put the work on branch `big-prompt-build` so `main` can still show prompt-by-prompt history, as the assignment asks for the big-prompt comparison.

**10. What worked:** compiles first time; tests drive the real `FatherBrain`; title → play → win/lose → restart loop works; all 32 sprites come from the three AI sheets.

**11. What failed (found by the agent while play-testing, each fixed in the same prompt):**
- Unity imported the PNGs before the agent's import script compiled, so sprites came in as "Multiple" with centre pivots. Detected by reading the `.meta` files; fixed by writing the settings into the `.meta` files.
- The box collider was wider than the body, so the box landed on the cabinet edge and the player hung there (and got a strike). Fixed: `BoxWidth` 1.1 → 0.76.
- Dresser, TV cabinet and table lamp (1.5–1.6 high) were taller than the jump (1.53). Fixed: furniture ≤ 1.4, `JumpSpeed` 9.5 → 10.
- Shelf "stairwells" forced drops that counted as hard landings unless you crouched. Replaced by real steps (1.25 each).
- The second hall lamp could not be passed by walking off the bookcase. Moved it (x 46.8 → 47.8, bottom 11.3 → 11.5).
- Gaps showed sky under the hall floor and the living room. Filled.
- Two keys at once (move + crouch) could not be sent by the agent's input tool, so it added Shift as a third crouch key.

**12. My correction or decision (and why, 1–2 lines):** _TODO Tim: keep or reject; merge to `main` or keep as comparison only._
