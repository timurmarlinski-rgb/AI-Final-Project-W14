# Project Plan — AI Final Project W14

Rule of thumb from the PDF: **a small slice that runs, with honest prompts, beats a large one you cannot explain.**
Scope (PDF): **A.** one level, start → goal, win + lose, 2–3 min for a new player, **or B.** a repeating 2-minute loop ending in a result screen.

## Milestone 1 — Environment and infrastructure
- [x] Assignment analysis (`ASSIGNMENT_ANALYSIS.md`)
- [x] Project folders
- [x] Local Git repo on `main`, Unity `.gitignore`
- [ ] Unity project created in `Game/` (manual, Unity Hub)
- [ ] `gh` installed + signed in; private repo `AI-Final-Project-W14` created and pushed (needs Tim's OK)
- [x] AGENTS.md, README.md (with TODOs)
- [x] Image log + vibe coding log templates

## Milestone 2 — Game concept and scope
- [ ] Choose starting point: class game / class mechanics + own theme / own game
- [ ] Choose scope A (one level) or B (2-minute loop)
- [ ] Define the slice in 5 lines: controls, goal, win, lose, restart
- [ ] Pick the agent-built system and its likely agent type
- [ ] Define the visual style (one sentence + palette) used in every image prompt
- [ ] Fill in AGENTS.md "The project" + README concept/starting point
- [ ] Choose and record coding tool + model and image tool + model

## Milestone 3 — AI-generated visual assets (in parallel with M4)
- [ ] ≥ 5 different images used in the game (e.g. player, NPC, tile/prop, background, UI)
- [ ] ≥ 3 assets with ≥ 2 iterations each
- [ ] Rejected versions kept in `Assets_generated/Rejected/`
- [ ] Every prompt logged **immediately**
- [ ] First 3 images in week 1, 2 more in week 2 (PDF suggested plan)

## Milestone 4 — Gameplay implementation (one prompt = one commit)
Planned prompt sequence (to be refined in M2; each is a real prompt, logged before the next):
1. Player controls
2. Agent-built system (NPC / gameplay logic) + its test
3. Make the test genuinely fail-able (if the first test cannot fail — likely a correction row)
4. Goal, win state, lose state, restart (the PDF's optional prompt, adapted)
5. Level layout / tuning / images wired in
- [ ] Environment, goal, win, lose, restart all working
- [ ] A new player can finish without help

## Milestone 5 — Testing and correction
- [ ] Automated test on the agent-built system (drives the real code)
- [ ] Break one number in `Tuning.cs` → red → restore → green; recorded in `Tests/TEST_LOG.md` with screenshots
- [ ] At least one correction/rejection in the vibe coding log

## Milestone 6 — Finalization (last half week)
- [ ] Clean-clone check (fresh clone → open in Unity → play → tests) following README only
- [ ] Packaged Windows build, zipped
- [ ] Gameplay video ≥ 2 min, continuous, death + retry, same build
- [ ] Export Image_log.pdf, Vibe_coding_log.pdf, AI_chat_log.pdf
- [ ] README completed (no TODOs left; placeholders listed)
- [ ] Presentation rehearsed (5 min)
- [ ] `Submission/surname_name_W14/` assembled and shared with read access

---

## Git workflow for coding prompts (mandatory)

**Lecturer rules:** ≥ 5 coding prompts, each with its own commit; history in the order used; ≥ 1 correction/rejection; never written after the fact.
**Our rules:** never fake commits, never invent prompts, never claim a test ran when it did not.

### For every coding prompt
1. **Write the prompt** in `Goal / Context / Constraints / Done / Not now` format.
2. **Log it first:** copy the full text into `Logs/Vibe_Coding_Log/Vibe_Coding_Log.md` (new entry: number, mode, tool, model, objective).
3. **Send it** to the coding agent (Plan mode first for anything non-trivial). Save the chat/screenshot to `Logs/AI_Chat_Log/`.
4. **Check the plan:** only the expected files? numbers in `Tuning`? a test that could fail? If not, reply with a correction — that correction is a **new prompt** (new row, new commit).
5. **Act**, then verify: Unity compiles, tests run (paste the real result), play the scene.
6. **Fill in** what worked / what failed / your decision.
7. **Commit once:**
   ```powershell
   git add -A
   git status            # check nothing unexpected
   git commit -m "prompt N: <short title>"
   git log -1 --format=%h  # copy this hash
   ```
8. Put the hash into row N at the start of prompt N+1 (it is then committed with N+1). Push when convenient: `git push`.

### If the output is rejected
- Still log the row (prompt, what was wrong, why rejected).
- Throw away the code with `git restore .` (and `git clean -fd Game/Assets` for new files — check first), keep the log row, commit: `prompt N: <title> (rejected)`.

### Never
- `git commit --amend` on a pushed prompt commit, `git rebase`, `--date` back-dating, or squashing.
- One commit for several prompts.

## Image workflow
See `Logs/Image_Prompt_Log/Image_Log.md` → "Workflow". Commit images + log row together: `image: <asset> v<n> (accepted|rejected)`.

## Open decisions (Tim)
1. Starting point and scope (M2).
2. Coding agent + model to log (PDF mentions VS Code + Cline; VS Code is not installed).
3. Image tool + model.
4. Unity version: 6000.3.28f1 (6.3 LTS) recommended.
