# Setup Execution Report — 2026-12-11

## 1. What I found in the assignment
- 4 deliverables: vertical slice (+ video backup), image prompt log, vibe coding prompt log, 5-minute presentation.
- Grading: slice 35, vibe coding log 25, image log 20, presentation 20. **"Assessed on how you work with AI, not how good your game is."**
- Scope: one level (2–3 min, win + lose) **or** a 2-minute loop with a result screen.
- Hard rules: ≥ 5 coding prompts, each with its own commit, in order, ≥ 1 correction; full prompt text (paraphrase = missing); ≥ 5 AI images in the game in one style, 3 assets × 2 iterations; test that goes red when one number is broken; AGENTS.md + README (run steps, starting point, placeholders, agent type + one-line reason).
- Biggest risks: build fails with no video → slice scores **0**; logs without matching commits or written afterwards → **max half** of the criterion.
- The PDF contradicts itself on video length (1–2 min vs ≥ 2 min). Plan for **≥ 2 minutes**.
- The project briefing (Mind the Corners) conflicts with the PDF scope (3 or 10 levels vs one level) and says "Unity 3.2 LTS", which doesn't exist. The PDF wins for W14.
- Full detail: `Documentation/ASSIGNMENT_ANALYSIS.md`.

## 2. Software and tools
Installed: Git 2.56 + Git LFS 3.8, GitHub Desktop 3.6.11, Unity Hub 4.0.3, Unity **6000.3.28f1 (6.3 LTS)** and 6000.6.7f1, Rider 2026.2.2, Node 24.22, Python 3.13 (`py`), winget.
Missing: **GitHub CLI (`gh`)**, VS Code (only needed if you use Cline). Details: `Documentation/ENVIRONMENT_REPORT.md`.

## 3. Folders created
`AI_FINAL_PROJECT_W14/` with `Assets_generated/{Player,NPC,Environment,Backgrounds,UI,Rejected,Reference}`, `Documentation/`, `Logs/{Image_Prompt_Log/Generated_Images,Vibe_Coding_Log,AI_Chat_Log}`, `Build/`, `Tests/`, `Presentation/Video/`, `Submission/`.
**Not yet:** `Game/` — Unity must create it (my command-line attempt failed to launch Unity).
Change from your spec: Phase 1 said `PROJECT_DOCUMENTATION/`, the target structure said `Documentation/`. I used `Documentation/`.

## 4. Files created
- Root: `AGENTS.md`, `README.md` (TODO sections), `.gitignore` (Unity + large outputs), `Repository.txt` (TODO).
- `Documentation/`: `ASSIGNMENT_ANALYSIS.md`, `ENVIRONMENT_REPORT.md`, `PROJECT_PLAN.md` (milestones + Git workflow), `TECHNICAL_ARCHITECTURE.md`, `DEVELOPMENT_PROGRESS.md` (journal + "AI was wrong" table), `FINAL_CHECKLIST.md`, this report.
- `Logs/`: `Image_Log.md`, `Vibe_Coding_Log.md` (templates, no entries), README files.
- `Tests/`: `README.md` (strategy, how to run, checklist), `TEST_LOG.md` (red/green procedure). No test code yet, on purpose.
- `Presentation/Presentation_Plan.md` (5 points, video + recording checklist), `Submission/README.md` (what to copy where).

## 5. Git
- Repo initialised on `main`, identity already configured globally.
- One commit: `b9c5af6 setup: project infrastructure, docs and log templates (no game code)`.
- Ignore rules verified (`Game/Library`, `Build/*`, `Submission/*` excluded).
- E: is exFAT, so I *added* a `safe.directory` line to your global Git config (nothing else changed).

## 6. GitHub
Not connected. `gh` isn't installed, so I couldn't check sign-in, and I won't create the repo without your OK.

## 7. Manual steps remaining
Create the Unity project in Hub, install + sign in to `gh`, then confirm repo creation. Later: lecturer access, PDF exports, video, build.

## 8. Errors / blockers
- `Unity.exe -batchmode -createProject` exited with −2147020345 and wrote no log → use Unity Hub.
- `gh` missing.
- `python` points to the Store alias (harmless; `py` works).

## 9. Next three actions
1. Decide the starting point (class game / class mechanics + your theme / your own game). This also picks the Unity template (2D vs 3D).
2. Create the Unity project + install `gh`, reply `ready`.
3. Choose and note the coding agent + model and the image tool + model, then send prompt 1 (logged first).

## 10. Infrastructure checklist
| Item | Status |
|---|---|
| Assignment analysis | ✅ |
| Environment report | ✅ |
| Folder structure | ✅ (except `Game/`) |
| Unity project in `Game/` + `Game/README.md` | ⏳ manual (Hub) |
| Git init on `main`, `.gitignore` | ✅ |
| First commit | ✅ |
| `gh` installed + authenticated | ⏳ manual |
| Private GitHub repo + remote + push | ⏳ needs your OK |
| AGENTS.md / README.md | ✅ (TODOs until concept chosen) |
| Image + vibe coding log templates | ✅ |
| Test strategy + red/green procedure | ✅ (no test until system exists) |
| Presentation plan + video checklist | ✅ |
| Submission structure documented | ✅ |
| Project plan + Git workflow | ✅ |
