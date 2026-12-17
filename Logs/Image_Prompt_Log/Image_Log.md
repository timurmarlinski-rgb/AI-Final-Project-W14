# Image Prompt Log — AI Final Project W14

Student: Tim · Game: Mind the Corners (2D platformer)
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
_Draft from the GDD; confirm or change before the first prompt, then keep it fixed._
- Style keywords: pixel art, 2D side view, cosy domestic interior, slapstick comedy, readable silhouettes
- Palette: warm wood browns, cream and mustard wallpaper, teal accents, soft shadows, flat colours
- Background rule: characters and props as PNG with transparent background; the house background as a full image
- Always avoid: text, logos, blood, realistic violence (12+ rule)

## Asset overview (planned)

| Asset # | Asset name | Iterations | Final file in game | Status |
|---|---|---|---|---|
| A1 | Player — removals man carrying a box | 0 | — | not started |
| A2 | Father NPC with baseball bat | 0 | — | not started |
| A3 | Platform / furniture tiles (floor, shelf, wardrobe top) | 0 | — | not started |
| A4 | House cut-away background | 0 | — | not started |
| A5 | UI strike icon (father's hand, 1–3 fingers) | 0 | — | not started |
| A6 | Mother NPC (optional) | 0 | — | not started |

## Log (one row per prompt, in order)

| # | Asset # · name | Tool · model | Prompt (copied in full) | Iter. | Result file | Decision | Reason (1–2 lines) | Used in |
|---|---|---|---|---|---|---|---|---|
| 1 | A1+A2+A6 · characters sheet (player with box, father with bat, mother + bubble) | _TODO Tim: tool · model_ | _TODO Tim: paste the exact prompt_ | _TODO_ | Assets_generated/NPC/characters_sheet.png | Kept | _TODO Tim_ | player.png, father.png, mother.png, bubble_lamp.png (cut by the coding agent) |
| 2 | A5 · counting-hand UI sheet (fist, 1, 2, 3 fingers) | _TODO_ | _TODO_ | _TODO_ | Assets_generated/UI/fingers_sheet.png | Kept | _TODO_ | hand_0..hand_3.png |
| 3 | A3+A4 · furniture / environment sheet | _TODO_ | _TODO_ | _TODO_ | Assets_generated/Environment/furniture_sheet.png | Kept | _TODO_ | 24 sprites: floor_a/b/c, wallpaper, beams, lamps, vase, doors, cellar hatch, furniture |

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
