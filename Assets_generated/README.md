# Assets_generated

Every AI-generated image, kept **and rejected**. Name: `<asset>_v<iteration>.png`. Kept images go in their category folder, rejected ones in `Rejected/`, style references (not AI-made by us, or found) in `Reference/` and labelled as such in the image log. Images used in Unity are **copied** into `Game/Assets/Art/`.

## Files
| File | Tool | Status | Used in the game as |
|---|---|---|---|
| `NPC/characters_sheet.png` | ChatGPT | kept (iteration 2) | `player`, `father`, `mother`, `bubble_lamp` |
| `Environment/furniture_sheet.png` | ChatGPT | kept | 24 house sprites (floors, wallpaper, stairs, furniture, lamps, cellar hatch) |
| `UI/fingers_sheet.png` | ChatGPT | kept | `hand_0` … `hand_3` (strike counter) |
| `Rejected/characters_sheet_v1_gemini.jpg` | Gemini | rejected (iteration 1): soft illustration style, no crisp pixel outline | not used |
| `Rejected/furniture_sheet_v2_claude.png` | Claude Code (Pillow script) | rejected (iteration 2): too plain next to the ChatGPT art | not used |
| `Rejected/fingers_sheet_v2_claude.png` | Claude Code (Pillow script) | rejected (iteration 2): blocky hand, less character | not used |

The sprites were cut from these sheets by a script and live in `Game/Assets/Resources/Art/`. Prompts and reasons: `Logs/Image_Prompt_Log/Image_Log.md`.
