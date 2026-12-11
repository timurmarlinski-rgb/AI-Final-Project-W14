# Image Prompt Log — AI Final Project W14

Student: Tim · Game: _TODO (set when the concept is chosen)_
Exported to `Image_log.pdf` for submission.

## Rules (from the assignment)
- Write each row **immediately after** generating the image, **before** sending the next prompt.
- One row per prompt, **in order**, rejected results included.
- **Copy the full prompt text.** A paraphrased or summarised prompt counts as a missing entry.
- Name the **tool and the model**.
- Every image used in the game appears here with the prompt that made it. An image you drew or found yourself is labelled as such ("Self-made" / "Found: source").
- Keep every AI image, rejected ones too, in `Assets_generated/`.
- Minimum: **5 different images used in the game**, **3 assets with ≥ 2 iterations each**, one visual style.

## Visual style (fill once, reuse in every prompt)
- Style keywords: _TODO_
- Palette: _TODO_
- Background rule (e.g. transparent PNG): _TODO_
- Things to always avoid (e.g. "no text"): _TODO_

## Asset overview

| Asset # | Asset name | Iterations | Final file in game | Status |
|---|---|---|---|---|
| A1 | _TODO_ | 0 | — | not started |
| A2 | _TODO_ | 0 | — | not started |
| A3 | _TODO_ | 0 | — | not started |
| A4 | _TODO_ | 0 | — | not started |
| A5 | _TODO_ | 0 | — | not started |

## Log (one row per prompt, in order)

| # | Asset # · name | Tool · model | Prompt (copied in full) | Iter. | Result file | Decision | Reason (1–2 lines) | Used in |
|---|---|---|---|---|---|---|---|---|
| | | | | | | | | |

<!--
Copy this row template for each new image:
| 1 | A1 · Player sprite | <tool> · <model> | <full prompt, unchanged> | 1 | Assets_generated/Rejected/player_v1.png | Rejected | <reason> | none |
-->

## Workflow — after every image generation
1. Save the image straight away with a descriptive name: `<asset>_v<iteration>.png` (e.g. `player_v1.png`).
2. Put it in the right folder:
   - kept → `Assets_generated/<Category>/` (Player, NPC, Environment, Backgrounds, UI)
   - rejected → `Assets_generated/Rejected/`
3. Copy the **exact** prompt from the tool into a new row above. Add tool and model name.
4. Write Accepted/Rejected and a 1–2 line reason.
5. If accepted, note where it is used (e.g. `Game/Assets/Art/player.png`). Copy (don't move) it into the Unity project.
6. Save the chat/screenshot of the image tool into `Logs/AI_Chat_Log/` (needed for `AI_chat_log.pdf`).
7. Commit: `git add Assets_generated Logs && git commit -m "image: <asset> v<n> (<accepted|rejected>)"`.
