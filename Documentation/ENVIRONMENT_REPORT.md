# Environment Report

Inspected on 2026-12-11 by the coding assistant (Claude, via Claude Code on Tim's Windows PC). Nothing was installed or reconfigured during the inspection.

## Machine

| Item | Value |
|---|---|
| OS | Windows 11 Pro (10.0.26300) |
| Working directory | `E:\IADE\AI IADE` |
| Project root | `E:\IADE\AI IADE\AI_FINAL_PROJECT_W14` |
| Disk C: | 38.1 GB free |
| Disk D: | 67.7 GB free |
| Disk E: | 423.4 GB free (project drive — plenty for Unity Library + builds + video). File system: **exFAT** |

**exFAT note:** exFAT does not record file ownership, so Git refused the new repo ("dubious ownership"). Fixed by *adding* one line to the global Git config (existing settings untouched): `safe.directory=E:/IADE/AI IADE/AI_FINAL_PROJECT_W14`. Your other E: repos already have the same kind of entry.

## Installed tools

| Tool | Status | Version / location |
|---|---|---|
| Git | ✅ installed | 2.56.0.windows.2 |
| Git LFS | ✅ installed (global filters configured) | 3.8.0 |
| Git identity | ✅ configured globally | `user.name=timurmarlinski-rgb`, `user.email` set |
| GitHub CLI (`gh`) | ❌ **not installed** | — |
| GitHub Desktop | ✅ installed | 3.6.11 |
| Node.js | ✅ installed | v24.22.0 (not needed for the game) |
| Python | ⚠️ `python` command points to the Microsoft Store alias; `py` launcher works | 3.13.17 via `py` (not needed for the game) |
| VS Code (`code`) | ❌ **not found** (not on PATH, not in the standard install folders) | — |
| JetBrains Rider | ✅ installed | 2026.2.2 (`D:\APPS\JetBrains Rider 2026.2.2`) |
| Unity Hub | ✅ installed (Microsoft Store/MSIX version) | 4.0.3 |
| Unity Editor | ✅ installed | **6000.3.28f1** (Unity 6.3 LTS line) and 6000.6.7f1 |
| winget | ✅ available | v1.30.320 |

## Unity

- Hub default project folder is already `E:\IADE\AI IADE` (good: matches our location).
- Existing Unity projects found (left untouched): `E:\Unity Projects\JumpBirdGame`, `AngryBirds`, `the accelerator operator`, `ion beam therapy`, `E:\IADE\Creative Programming\LisbonCityExplore`. None is this assignment.
- `E:\IADE\AI IADE` was empty before setup: no duplicate project folder existed.
- Attempt to create the Unity project from the command line (`Unity.exe -batchmode -createProject`) **failed to launch** (exit code −2147020345, no log written). The project will be created through Unity Hub instead (manual step, see below).
- **Recommended editor: 6000.3.28f1** — it is on the Unity 6.3 LTS (long-term support) line, which is the safest for a graded build. The briefing's "Unity 3.2 LTS" does not exist as a version; 6.3 LTS is most likely what was meant. *(Confirmed: Tim used 6000.3.28f1.)*

### Update 2026-12-11 (after Tim's manual steps)
- Tim created `Game/` in Unity Hub: **6000.3.28f1, Universal 2D** template (URP 17.3.0, 2D renderer).
- New Input System only (`activeInputHandler: 1`), Test Framework 1.6.0 installed, 2D default behaviour mode.
- `gh` installed and signed in by Tim.

## GitHub

- `gh` is not installed, so GitHub authentication from the command line could not be checked.
- GitHub Desktop is installed and may already be signed in; this was not checked (it stores credentials we should not read).
- Git Credential Manager ships with Git for Windows and will handle HTTPS push sign-in.

## Coding agent

- The PDF mentions **"VS Code with Cline, or another coding agent"**. VS Code is not installed; Rider is.
- Claude Code (this assistant) is available and can serve as the logged coding agent. **Decision for Tim:** which coding agent and model you will log for the 5+ prompts.

## Missing dependencies and why they matter

| Missing | Needed for | Simplest fix |
|---|---|---|
| GitHub CLI `gh` | Creating the private repo and checking auth from the terminal | `winget install --id GitHub.cli -e` then `gh auth login` |
| Unity project in `Game/` | Everything in the game | ✅ Done by Tim (6000.3.28f1, Universal 2D) |
| VS Code + Cline *(optional)* | Only if you want the lecturer's suggested coding-agent setup | `winget install --id Microsoft.VisualStudioCode -e`, then install the Cline extension. Not required if you log Claude Code or another agent instead. |
| PDF export *(later)* | `Image_log.pdf`, `Vibe_coding_log.pdf`, `AI_chat_log.pdf` | No install needed: open the `.md` in a Markdown viewer or browser and Print → Save as PDF. Decide later. |

## Recommended actions
1. Install `gh` and sign in (manual, ~3 minutes).
2. Create the Unity project via Unity Hub (manual, ~5 minutes).
3. Decide the coding agent + model to log.
