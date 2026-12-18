# Vibe Coding Prompt Log — AI Final Project W14

Student: Timur Marlinski · Game: Mind the Corners (2D platformer)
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
| 1 | Act | Claude Code · Claude Opus 5.5 | Whole game from one big prompt (**comparison**, branch `big-prompt-build`) | 4776663 | EditMode 7/7; red with `FatherPatrolSpeed = 0` | Kept (comparison branch) |
| 2 | Act | Claude Code · Claude Opus 5.5 | Final submission packaging: build, video, PDFs (no game code) | 97b76a8 | tests not re-run (no code change); build launched | Kept |
| 3 | Act | Claude Code · Claude Opus 5.5 | 3-strike video, image log details, folder name (no game code) | a533b7f | build played: 3 strikes → caught → R | Kept |
| 4 | Act | Claude Code · Claude Opus 5.5 | **Correction**: build was `Game.exe`; product name → Mind the Corners | 9a99f47 | rebuilt: `Mind the Corners.exe`, window title "Mind the Corners" | Corrected (fixes prompt 1 output) |
| 5 | Act | Claude Code · Claude Opus 5.5 | Try counter in the HUD and on the end screens | see entry 5 | EditMode 7/7; build: "Try 3" in HUD and on the lose screen | Kept |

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

**12. My correction or decision (and why, 1–2 lines):** Kept. It runs start to finish and the patrol test goes red when one number is broken, so I submit this build. It stays on its own branch `big-prompt-build` as the comparison row; I did not rebuild the game prompt by prompt, so `main` has no game prompts (see the gap note under prompt 2).

### Prompt 2 — final submission packaging (no game code)

| Field | Value |
|---|---|
| 1. Prompt number | 2 (not a game-code prompt: build, video, PDFs and docs only) |
| 2. Mode | Act |
| 3. Coding tool | Claude Code, desktop app, driving the open Unity Editor, Windows Game Bar and the built game |
| 4. Model | Claude Opus 5.5 |
| 6. Objective | Make the packaged Windows build, the gameplay video, the PDF logs and the submission folder; update README and logs |
| 7. Files modified | `README.md`, `Build/README.md`, `Logs/Vibe_Coding_Log/Vibe_Coding_Log.md`, `Logs/export_pdf.py` (new, Markdown → PDF export), `Game/ProjectSettings/ShaderGraphSettings.asset` (one line Unity added on its own) |
| 8. Commit hash | 97b76a8 (`prompt 2: final submission packaging …`), plus 47bc608 (project settings Unity rewrote during the build), branch `big-prompt-build` |
| 9. Build / test result | Unity build (File → Build Profiles → Windows, Intel 64-bit) succeeded in about 5 min, 128 MB. `Game.exe` launched; title screen, play, cellar fall (lose), R restart all worked in the build. EditMode tests were **not** re-run in this prompt (no code changed). |

**5. Complete original prompt (copied, unchanged):**
```
You are now responsible for the complete FINAL SUBMISSION & DELIVERY of the Unity game project “Mind the Corners”.
Work directly with the existing Unity project located inside the “IADE AI” folder. Do NOT rebuild or redesign the game. The game development is a separate task. Your responsibility is everything required to prepare, organize, document, package, and deliver the final academic submission.
1. Read the requirements first
Carefully inspect the teacher's assignment document, especially every section concerning final submission, deliverables, documentation, file formats, folder structure, builds, GitHub integration, repository requirements, and delivery procedures. Also inspect all existing project documentation. Treat the teacher's instructions as the definitive checklist. Do not skip anything.
2. Create the final submission folder
Inside the existing “IADE AI” directory, create a separate, clearly named folder:
`Mind the Corners - Final Submission`
Organize all final deliverables inside it professionally, following the teacher's exact requirements.
3. Prepare all deliverables
Generate, export, and organize EVERYTHING required by the assignment, including (but not limited to):

* Complete Unity project/source files, if required.
* Final playable game build in the required platform and format.
* Project documentation and technical documentation.
* Game design document and development report, if required.
* Screenshots demonstrating the final game and its features.
* Gameplay recording/video, if required.
* README with clear installation, launch, and gameplay instructions.
* Any additional presentations, reports, PDFs, or supporting materials requested by the teacher.

Do not create unnecessary documents if they are not required. Make sure every deliverable is complete, consistent, correctly named, and ready for submission.
4. GitHub integration
Inspect the existing Git repositories, remotes, branches, commit history, and the teacher's GitHub requirements.
Prepare the repository and integrate the final project according to the assignment instructions. Commit all necessary final changes with professional commit messages. Push to the correct repository and branch if the required remote and permissions are available. Never invent repository URLs, overwrite unrelated work, expose credentials, or force-push without explicit authorization. If teacher access or an invitation is required, identify exactly what remains to be done.
5. Quality control
Before declaring the submission complete:

* Verify that all required files actually exist.
* Check that the Unity project opens correctly.
* Verify that the final build launches and is playable.
* Check all documentation and exported files.
* Ensure no unnecessary temporary files, cache folders, or broken references are included.
* Verify GitHub synchronization and commit status.
* Compare the final folder against the teacher's original submission checklist, item by item.

IMPORTANT: Do not stop after creating a folder or writing a plan. Actually execute the entire submission and delivery workflow. Make independent decisions wherever necessary, prioritize the teacher's exact requirements, and only ask me questions if an essential action genuinely requires my authorization or missing information.
At the end, provide a concise final delivery report listing:

1. Everything created and its exact location.
2. Final build location and how to launch it.
3. GitHub repository, branch, commits, and push status.
4. Every teacher requirement and whether it has been fulfilled.
5. Anything that still requires my manual action.

Your objective is to leave me with a complete, professionally organized, verified, submission-ready final project that I can deliver to my teacher immediately. Start now.
```
Follow-up message in the same chat, while the agent was recording (copied, unchanged):
```
make a video 2.5 min max. continue with the tasks
```

**10. What worked:** the build compiled and ran first time from the editor's Build Profiles window. The video was recorded from the real build with Windows Game Bar (game window only, microphone off) and cut to 2:30 with ffmpeg.

**11. What failed:**
- The agent could not win in the build: its input tool presses one key at a time, so it cannot hold → and Space together for the running jump over the cellar. Four tries fell in. The video therefore shows two deaths and retries, not a win. A win was played earlier in the editor.
- The agent's first launch passed `-screen-width 1600 -screen-height 900`; Unity remembers that size, so on this PC the game now opens in a 1600×900 window (a fresh PC gets full screen).
- The vibe coding log still has only this prompt and the comparison prompt; the assignment asks for at least 5 prompt-by-prompt game prompts with their own commits on `main`. Not faked.

**12. My correction or decision (and why, 1–2 lines):** Kept the build and the video. Because the agent could not show the father's chase in the first video, I asked for a second video with 3 strikes (prompt 3).

### Prompt 3 — second video, image log details, final folder (no game code)

| Field | Value |
|---|---|
| 1. Prompt number | 3 (not a game-code prompt) |
| 2. Mode | Act |
| 3. Coding tool | Claude Code, desktop app, driving the built game and Windows Game Bar |
| 4. Model | Claude Opus 5.5 |
| 6. Objective | Record a video with 3 strikes; log the rejected Gemini image and the ChatGPT images; name the folder `Marlinski_Timur_W14`; fill the open log decisions |
| 7. Files modified | `Logs/Image_Prompt_Log/Image_Log.md`, `Logs/Vibe_Coding_Log/Vibe_Coding_Log.md`, `README.md`, `Assets_generated/Rejected/characters_sheet_v1_gemini.jpg` (new) |
| 8. Commit hash | a533b7f (`prompt 3: …`), branch `big-prompt-build` |
| 9. Build / test result | Played in the build: walking into the attic beam with the box raised gave strikes 1, 2 and 3, the hand counted 0→3, "DAD IS COMING – RUN!", the father caught the player ("The father caught you!"), R reset strikes to 0. EditMode tests not re-run (no code changed). |

**5. Complete original prompt (copied, unchanged; an image was attached: the rejected Gemini character sheet):**
```
If anywhere in this documents needed, my name is Timur Marlinski. 1. create also a video where the main character in game gets 3 strikes. 2. Image that i attached is rejected image made with Gemini, other 3 images are made with ChatGPT and are in the game. 3. folder name Marlinski_Timur_W14. 4. Do not know teachers GitHub username, skip. 5. Make it yourself.             With all this info complete fully ready to submit folder
```

**10. What worked:** the 3-strike lose state and restart work in the build and are now on video.

**11. What failed:** Game Bar's Win+Alt+R records the window that has focus. The first try recorded only 9 seconds; the second recorded the Claude app window instead of the game (deleted, not used). Clicking the game window first fixed it.

**12. My correction or decision (and why, 1–2 lines):** Kept. The image log prompts are the ones drafted in the project chat; I confirmed which tool made which image.

### Prompt 4 — correction: the build is called "Game" (fixes prompt 1)

| Field | Value |
|---|---|
| 1. Prompt number | 4 |
| 2. Mode | Act |
| 3. Coding tool | Claude Code, desktop app, using the Unity editor (Player Settings, Build Profiles) |
| 4. Model | Claude Opus 5.5 |
| 6. Objective | Correct a mistake left by prompt 1: the Unity product name was still the template's "Game" |
| 7. Files modified | `Game/ProjectSettings/ProjectSettings.asset` (productName), `README.md`, `Build/README.md` |
| 8. Commit hash | 9a99f47 |
| 9. Build / test result | New build succeeded (1 min 26 s). The exe is `Mind the Corners.exe` and the window title is "Mind the Corners". The build was made after prompt 5, so it holds both changes. |

**Who wrote this prompt:** Timur asked Claude Code to add the missing prompts itself ("make this part yourself as needed"). Claude Code wrote prompts 4 and 5 below and then carried them out. They are logged here as written, before the work.

**5. Complete original prompt (copied, unchanged):**
```
Goal: correct the build name. The packaged game is Game.exe and its window title says "Game" because the Unity product name was left at the template value.
Context: Game/ProjectSettings/ProjectSettings.asset (Player Settings > Product Name), README.md, Build/README.md.
Constraints: change only the product name to "Mind the Corners"; no code or gameplay change.
Done: a new Windows build is called "Mind the Corners.exe", the window title says Mind the Corners, and no README still says Game.exe.
Not now: icons, company name, version number.
```

**10. What worked:** the rename and the rebuild; READMEs updated.

**11. What failed:** saving the project also dropped the Input System actions from `preloadedAssets`. That was an unrelated side effect, so I put the line back before committing.

**12. My correction or decision (and why, 1–2 lines):** Corrected. This is the correction row: prompt 1's output was kept, but its exe name was wrong for a submitted game.

### Prompt 5 — try counter

| Field | Value |
|---|---|
| 1. Prompt number | 5 |
| 2. Mode | Act |
| 3. Coding tool | Claude Code, desktop app |
| 4. Model | Claude Opus 5.5 |
| 6. Objective | Show the player how many tries they have made, so a retry after a loss feels like progress |
| 7. Files modified | `Game/Assets/Scripts/GameManager.cs` (`Tries`, +1 in `StartGame`), `Game/Assets/Scripts/GameUI.cs` (HUD line, win and lose panels) |
| 8. Commit hash | see the summary table (`prompt 5: …` commit) |
| 9. Build / test result | EditMode tests in the Unity Test Runner: 7 passed, 0 failed. In the build: Enter, then R twice → HUD "Try 3"; three bumps → "The father caught you! That was try 3." (screenshot `10_try_counter_build.jpg`). No new unit test: the change is a counter and two labels, checked by hand in the build. |

**5. Complete original prompt (copied, unchanged):**
```
Goal: count the tries. Every time a run starts (Enter on the title, R, or "play again"), add 1 to a try counter that lasts until the game is closed.
Context: GameManager.cs (StartGame), GameUI.cs (DrawHud, the win and lose panels).
Constraints: show "Try N" under the timer in the HUD, add "Try N" to the win panel and "That was try N." to the lose panel; the counter does not change the score and is not saved.
Done: start the game, press R twice -> HUD says Try 3; lose -> the panel says That was try 3; the EditMode tests still pass.
Not now: saving the counter, a statistics screen.
```

**10. What worked:** everything in "Done" on the first try.

**11. What failed:** nothing.

**12. My correction or decision (and why, 1–2 lines):** Kept. Small and visible, and the retry loop is what the assignment's video has to show.
