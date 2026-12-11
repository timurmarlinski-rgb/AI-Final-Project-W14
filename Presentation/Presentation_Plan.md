# Final Presentation Plan — 5 minutes

Game: **Mind the Corners** (2D platformer). A strong extra story for point 5: the concept itself was redesigned from first-person 3D to 2D with AI help (`Documentation/TRANSFORMATION_3D_TO_2D.md`) — what was kept, what was replaced, and why.

"Show your process, not a sales pitch." The lecturer may ask you to open any file and explain it.

| # | Point (PDF) | Time | Content to prepare | Source material |
|---|---|---|---|---|
| 1 | **The game** — play ~1 minute | 1:00 | Live build, or the video if the build fails | `Build/`, `Presentation/Video/` |
| 2 | **One image story** — base prompt, iterations, what you kept and why | 1:00 | _TODO: asset #_ — v1 vs v2 side by side, the prompt change, the reason | `Image_Log.md`, `Assets_generated/` |
| 3 | **One code story** — prompt, plan, result, test, correction | 1:00 | _TODO: prompt #_ — show the prompt, the plan, the red→green test | `Vibe_Coding_Log.md`, `Tests/TEST_LOG.md` |
| 4 | **Where the AI was wrong** — what, how detected, what you did | 1:00 | _TODO_ — specific case (optional: big-prompt comparison) | `DEVELOPMENT_PROGRESS.md` "AI was wrong" table |
| 5 | **How AI changed my way of working** vs building from scratch | 1:00 | _TODO_ — concrete, usable advice | own notes |

Be specific (PDF): not "the AI sometimes made mistakes" but "the test stayed green when I set X to 0, so I asked for …". If the AI invented a function, setting or source, say so.

## Slide/screen outline (draft)
1. Title + one-line game description
2. Gameplay (live / video)
3. Image story: prompt v1 → image v1 (rejected, why) → prompt v2 → image v2 (kept)
4. Code story: prompt text → plan → commit → test red/green
5. Where the AI was wrong
6. How my workflow changed + one piece of advice
7. Admitted failures / not verified

## Gameplay video requirements
- [ ] **≥ 2 minutes** of **continuous** play (no cuts)
- [ ] Includes a **death and a retry**
- [ ] Recorded from the **final build** (same version as submitted)
- [ ] Serves as backup if the live build fails
- [ ] Saved as `Presentation/Video/Video.mp4` → copied to the submission folder

## Recording checklist
1. Make the final packaged build and zip it.
2. Run the build (not the editor) at the resolution you will present.
3. Record with **Win + Alt + R** (Xbox Game Bar) or OBS Studio, if installed.
4. Play: start → explore → **die** → **restart** → reach the goal (or loop → result screen).
5. Check: length ≥ 2:00, no cuts, audio optional, file plays.
6. Rename to `Video.mp4`, put in `Presentation/Video/`.

## Rehearsal
- [ ] Timed run-through ≤ 5:00
- [ ] Can open and explain each script in `Game/Assets/Scripts/`
- [ ] Video plays on the presentation machine
