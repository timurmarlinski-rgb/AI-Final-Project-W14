# Image Prompt Log — AI Final Project W14

Student: Timur Marlinski · Game: Mind the Corners (2D platformer)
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
- Style keywords: pixel art, 2D side view, cosy domestic interior, slapstick comedy, readable silhouettes
- Palette: warm wood browns, cream and mustard wallpaper, teal accents, soft shadows, flat colours
- Background rule: characters and props as PNG with transparent background; the house background as a full image
- Always avoid: text, logos, blood, realistic violence (12+ rule)

## Asset overview

| Asset # | Asset name | Iterations | Final file in game | Status |
|---|---|---|---|---|
| A1 | Character sheet: player (removals man with box), father with bat, mother with "Mind the lamp!" bubble | 2 (v1 Gemini rejected, v2 ChatGPT kept) | `player.png`, `father.png`, `mother.png`, `bubble_lamp.png` | used |
| A2 | Furniture / platform tileset (floors, stairs, beams, lamps, vase, wallpaper, doors, cellar hatch, furniture) | 2 (v1 ChatGPT kept, v2 Claude Code rejected) | 24 sprites (`floor_a`, `wallpaper`, `lamp_hanging`, `cellar_hatch`, …) | used |
| A3 | Strike counter UI: the father's hand, 0–3 fingers | 2 (v1 ChatGPT kept, v2 Claude Code rejected) | `hand_0` … `hand_3` | used |

The three kept sheets give **32 in-game sprites**. The coding agent (Claude Code) cut them into separate PNGs and removed the backgrounds with a script; no image in the game was drawn or found by hand. Background colours and level layout are not images (the house is built from the tiles in code).

**Iterations:** A1, A2 and A3 each have two. The second tries of A2 and A3 (rows 5 and 6) were made on 2026-12-18, after the ChatGPT sheets were already in the game, and were made with a different tool: Claude Code drew them with a Python script (Pillow), because no image tool was open in that session. They are kept only as rejected comparisons.

## Prompt source
The three prompts were drafted with Claude (claude.ai project chat, 2026-12-17) from the GDD, then pasted into the image tools. The same character prompt was sent to Gemini and to ChatGPT.

## Log (one row per prompt, in order)

### 1 · A1 character sheet · Gemini (Google; model name not shown in the app) · iteration 1 · **Rejected**
- **Result file:** `Assets_generated/Rejected/characters_sheet_v1_gemini.jpg`
- **Decision and why:** rejected. The figures are smooth illustrations, not crisp pixel art: soft shading, no hard dark outline, so they would not match the pixel-art tiles and UI.
- **Used in:** none.
- **Prompt (copied in full):**
```
Pixel-art character sheet for a 2D side-scrolling comedy platformer called "Mind the Corners". Side view (profile, facing right), full body, 3 characters standing in a row on a plain flat light-grey background with even spacing. 64×64-pixel sprite style scaled up crisply (no blur, no anti-aliasing), limited palette of flat cosy colours, a clean 1-px dark outline, simple 2–3 tone shading, readable silhouettes. Tone: light slapstick cartoon, family-friendly (12+), no blood or realistic violence.

1. THE REMOVALS MAN (player, left): a big, strong, slightly clumsy and polite mover in his 30s. Blue work overalls over a white T-shirt, red cap, brown work boots, work gloves. Broad shoulders, round friendly face, small moustache, a slightly nervous, focused expression. He holds a brown cardboard box labelled "PLATES – FRAGILE" above his head with both arms, the box sticking out a little in front of him. Pose: careful mid-step, knees slightly bent.

2. THE FATHER (the judge, centre): a stocky, middle-aged homeowner in his 50s, balding with a grey side fringe and a thick bushy moustache. Beige cardigan over a checked shirt, brown trousers, slippers. Holds a wooden baseball bat resting on his shoulder in one hand; the other hand is raised, counting on his fingers (two fingers up). Expression: suspicious and grumpy, eyebrows lowered, comically stern, not scary.

3. THE MOTHER (the guide, right): a warm, energetic woman in her late 40s, curly auburn hair in a loose bun, round glasses. Floral apron over a green sweater and long skirt, comfortable shoes. One hand cupped beside her mouth as if calling out a warning, the other pointing forward. A small white pixel speech bubble above her reading "Mind the lamp!". Expression: helpful, worried-but-kind.

All three in the same scale and art style, consistent lighting from the top-left, characters clearly distinguishable by colour (blue / beige-brown / green). No text other than the box label and the speech bubble. No background scenery.
```

### 2 · A1 character sheet · ChatGPT (OpenAI; model name not shown in the app) · iteration 2 · **Kept**
- **Result file:** `Assets_generated/NPC/characters_sheet.png`
- **Decision and why:** kept. Crisp pixel art with a dark outline and flat colours that match the other two sheets; the three characters are easy to tell apart and the box label and speech bubble are readable. The grey background was removed when the sheet was cut.
- **Used in:** `player.png`, `father.png`, `mother.png`, `bubble_lamp.png` (in `Game/Assets/Resources/Art/`).
- **Prompt (copied in full):** the same prompt as row 1, unchanged, sent to ChatGPT instead of Gemini.

### 3 · A2 furniture / platform tileset · ChatGPT (OpenAI; model name not shown in the app) · iteration 1 · **Kept**
- **Result file:** `Assets_generated/Environment/furniture_sheet.png`
- **Decision and why:** kept. Same pixel-art style and palette as the characters; it has every platform object the level needs (floors, stairs, bed, bookcase, wardrobe, beams, lamps, vase, cellar hatch). It is not a strict 32×32 grid and adds extra furniture (plant, chairs, window, pictures), which was useful as decoration. The flat magenta background keys out cleanly.
- **Used in:** 24 sprites, e.g. `floor_a/b/c`, `wallpaper`, `lamp_hanging`, `vase_shelf`, `door`, `cellar_hatch`.
- **Prompt (copied in full):**
```
Pixel-art tileset sheet for a 2D side-scrolling comedy platformer set inside a cosy family townhouse, side view. 32×32-pixel tiles arranged in a neat grid on a transparent (or flat magenta) background, crisp pixels, no blur or anti-aliasing, clean 1-px dark outlines, simple 2–3 tone shading, light from the top-left. Flat cosy palette: warm wood browns, cream, muted greens and terracotta.
Include: wooden floorboard tiles (left edge, middle, right edge), a broken staircase step, a bookshelf top usable as a ledge, a wardrobe top, a bed with a striped duvet as a platform, a low ceiling beam, a hanging ceiling lamp, a fragile vase on a small shelf, a wall segment with floral wallpaper, a doorframe, and an open cellar hatch (dark hole with a wooden lid).
Every tile shares the same scale and style and must tile seamlessly where it repeats. Readable, game-ready, no text, no characters.
```

### 4 · A3 strike counter hand · ChatGPT (OpenAI; model name not shown in the app) · iteration 1 · **Kept**
- **Result file:** `Assets_generated/UI/fingers_sheet.png`
- **Decision and why:** kept. Four readable frames (fist, 1, 2, 3 fingers with anger mark, shake lines and bat) in the same style; readable at small size in the corner. The background came out black instead of transparent; it was removed when the sheet was cut.
- **Used in:** `hand_0.png` … `hand_3.png` (top-left strike counter).
- **Prompt (copied in full):**
```
Pixel-art UI element for a 2D comedy platformer: a set of 4 frames of a stocky middle-aged man's hand with a beige cardigan sleeve, shown from the front, counting strikes. Frame 1: closed fist (0 strikes). Frame 2: one finger raised. Frame 3: two fingers raised. Frame 4: three fingers raised, the hand shaking with anger, with small red cartoon anger marks and a tiny wooden baseball bat behind it.
Each frame is 48×48 pixels, laid out side by side on a transparent background, with crisp pixels, no anti-aliasing, a thick 1-px dark outline and flat cosy colours (skin tone, beige, brown). The frames get more comic and angrier from left to right, in a slapstick tone that stays family-friendly. Readable at small size in a screen corner. No text.
```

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

### 5 · A2 furniture / platform tileset · Claude Code (Claude Opus 5.5), drawn by a Python/Pillow script · iteration 2 · **Rejected**
- **Result file:** `Assets_generated/Rejected/furniture_sheet_v2_claude.png` (script: `Logs/Image_Prompt_Log/claude_drawn_iterations.py`)
- **Decision and why:** rejected. It is a strict 32×32 grid and keys out cleanly, but the shapes are flat boxes with almost no shading or detail, so it looks much plainer than the ChatGPT characters. The v1 ChatGPT sheet stays in the game.
- **Used in:** none.
- **Prompt (copied in full):**
```
Make a second iteration of the furniture / platform tileset to compare with the ChatGPT sheet. Use the same tileset prompt (below), but draw it yourself in code with Python and Pillow: 32×32 tiles on a flat magenta background, 1-px dark outline, the same palette, scaled up 6× with nearest-neighbour. Save it in Assets_generated/Rejected unless it is better than v1.

Pixel-art tileset sheet for a 2D side-scrolling comedy platformer set inside a cosy family townhouse, side view. 32×32-pixel tiles arranged in a neat grid on a transparent (or flat magenta) background, crisp pixels, no blur or anti-aliasing, clean 1-px dark outlines, simple 2–3 tone shading, light from the top-left. Flat cosy palette: warm wood browns, cream, muted greens and terracotta.
Include: wooden floorboard tiles (left edge, middle, right edge), a broken staircase step, a bookshelf top usable as a ledge, a wardrobe top, a bed with a striped duvet as a platform, a low ceiling beam, a hanging ceiling lamp, a fragile vase on a small shelf, a wall segment with floral wallpaper, a doorframe, and an open cellar hatch (dark hole with a wooden lid).
Every tile shares the same scale and style and must tile seamlessly where it repeats. Readable, game-ready, no text, no characters.
```

### 6 · A3 strike counter hand · Claude Code (Claude Opus 5.5), drawn by a Python/Pillow script · iteration 2 · **Rejected**
- **Result file:** `Assets_generated/Rejected/fingers_sheet_v2_claude.png` (same script)
- **Decision and why:** rejected. The four frames read clearly (fist, 1, 2, 3 fingers, anger marks and bat), but the hand is made of blocks with no sleeve cuff, knuckles or angry shake, so it has less character than the ChatGPT hand. The v1 ChatGPT sheet stays in the game.
- **Used in:** none.
- **Prompt (copied in full):**
```
Make a second iteration of the strike counter hand to compare with the ChatGPT sheet. Use the same hand prompt (below), but draw it yourself in code with Python and Pillow: four 48×48 frames on a transparent background, 1-px dark outline, scaled up 6× with nearest-neighbour. Save it in Assets_generated/Rejected unless it is better than v1.

Pixel-art UI element for a 2D comedy platformer: a set of 4 frames of a stocky middle-aged man's hand with a beige cardigan sleeve, shown from the front, counting strikes. Frame 1: closed fist (0 strikes). Frame 2: one finger raised. Frame 3: two fingers raised. Frame 4: three fingers raised, the hand shaking with anger, with small red cartoon anger marks and a tiny wooden baseball bat behind it.
Each frame is 48×48 pixels, laid out side by side on a transparent background, with crisp pixels, no anti-aliasing, a thick 1-px dark outline and flat cosy colours (skin tone, beige, brown). The frames get more comic and angrier from left to right, in a slapstick tone that stays family-friendly. Readable at small size in a screen corner. No text.
```
