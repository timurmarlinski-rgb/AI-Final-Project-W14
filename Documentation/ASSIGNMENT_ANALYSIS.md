# Assignment Analysis — Final delivery W14 (Individual)

Source: `Assignment_final_project.pdf` (6 pages), read in full on 2026-12-11.
Everything marked **[PDF]** is quoted or closely paraphrased from the lecturer's document. Everything marked **[Note]** is my interpretation or a project-specific observation, not a lecturer requirement.

---

## 1. What the assignment is about

[PDF] In W14 you deliver a **playable vertical slice** of your game and **two prompt logs**, and you **present** your work in the last class. This replaces the partial submissions (W8–W10) and the W12 critical position.

[PDF] **"You will be assessed on how you work with AI, not how good your game is. A small slice that runs, with honest prompts, scores higher than a large one you cannot explain."**

[Note] The core of the grade is *process evidence*: honest, in-order logs that match the Git history, and being able to explain every line you ship.

## 2. Exactly what I need to create

| # | Deliverable [PDF] | What it contains [PDF] |
|---|---|---|
| 1 | Vertical slice | A small part of the game that runs from start to end, with a 1–2 minute video as backup |
| 2 | Image prompt log | Every image prompt sent, in order, with the images |
| 3 | Vibe coding prompt log | Every prompt sent to the coding agent, in order, each with its commit |
| 4 | Final presentation | 5 minutes in the last class |

### Scope — pick ONE [PDF]
- **A. One level**, played from start to goal, with a win and a lose state. A new player needs **2–3 minutes** to finish it.
- **B. A 2-minute game loop** (survive, collect or defend) that repeats and ends with a **result screen**.

### Starting point — pick ONE [PDF]
- **The class game** — class prompts for Pip, platforms and the guard; they count as the first logged prompts.
- **Class mechanics, your theme** — keep class prompts, use own characters/setting/art style from the game briefing.
- **Your own game** — small slice of your game briefing, your own prompts in the class format. The PDF warns a genre the class did not cover may be harder for the free model, so cut the slice small.
- All three are assessed the same way.

[Note] **Open decision for Tim:** which starting point. The existing project briefing is "Mind the Corners" (first-person physics carrying puzzle, Unity). That is "your own game" and is *not* the class genre (2D platformer with Pip and a guard), so it carries more risk. The Briefing (3 levels) and Instructions (10 levels) also conflict and both say "Unity 3.2 LTS", which does not exist. **For W14, the PDF scope (one level of 2–3 min, or a 2-minute loop) overrides both documents.**

### Suggested plan [PDF]
| When | Goal |
|---|---|
| First week | Player and agent-built system, with the test that fails (class game: Pip, platforms and the guard). Make and log first 3 images. |
| Second week | Goal, win or lose state and restart (optional prompt in part 1). Make 2 more images. Lay out and tune the level. |
| Last half week | README, clean-clone check, video and presentation. |

[PDF] "Write each log row as you go. It costs minutes. Writing the logs at the end costs hours and points."

## 3. All technical requirements (Minimum requirements) [PDF]

- ☐ **Runs.** Starts from a **clean clone** using the steps in `README.md`, or from a **packaged build**. "The lecturer does not fix anything."
- ☐ **Playable start to finish.** Player controls, one goal, a win or lose state and a way to restart. Someone who has never seen the game can play it **without help**.
- ☐ **Five images.** At least 5 *different* AI-made images **used in the game** (e.g. player, NPC, platform/tile, background, UI element). They share **one visual style**.
- ☐ **One system built with the coding agent.** NPC behaviour, an agentic system or a piece of gameplay code. README names its **agent type** (reflex, model-based, goal-based, utility or learning) and says why **in one line**.
- ☐ **A test that can fail.** At least one automated test; you show it **fails when you break one number on purpose**.
- ☐ **AGENTS.md** in repo root: your game, your files, your rules for the agent (can start from the game briefing).
- ☐ **README.md** with run steps, the chosen starting point (with link to game briefing if used), and a list of placeholders.

### Placeholders and sound [PDF]
- Menus, animation, extra levels and final-quality art may be rough or missing.
- Sound is optional and not assessed; **if added, log it like an image**.
- **List every placeholder in README.** A declared placeholder is fine; **a hidden one costs points**.

### Optional goal/win/lose/restart prompt [PDF, page 3]
The PDF provides an optional prompt (Goal / Context / Constraints / Done / Not now). If used: send it in **Plan mode**, replace the file name with your own, and log it like any other prompt. Before saying go, check the plan names only the expected files and that the test would fail if restart did nothing.

[Note] This prompt shows the **class prompt format**: `Goal / Context / Constraints / Done / Not now`. All our prompts should use it.

## 4. All mandatory deliverables (submission checklist) [PDF, page 6]

- ☐ `Video.mp4`, at least **2 minutes** of continuous play
- ☐ A packaged build for your platform, or exact run steps in the README
- ☐ Repository link with read access: `AGENTS.md`, `README.md`, tests and **one commit per coding prompt**
- ☐ `Image_log.pdf` and `Vibe_coding_log.pdf`
- ☐ `Assets_generated/` with every image the AI made for the game, **rejected ones included**
- ☐ `AI_chat_log.pdf` — the chat that resulted in the images and the game ("from VS Code with Cline, or another coding agent. The same for the images.")

Folder to submit (one shared folder, read access for the lecturer):
```
surname_name_W14/
  Video.mp4             2 minutes or more, continuous play
  Build/                zipped build, run steps in README
  Repository.txt        link to the repo, read access for the lecturer
  Image_log.pdf         every image prompt, in order
  Vibe_coding_log.pdf   every coding prompt, in order, with commits
  AI_chat_log.pdf       the chat log (coding agent, and the same for images)
  Assets_generated/     all AI images, kept and rejected
```

[Note] **Video length inconsistency in the PDF:** page 1 says "1 to 2-minute video", page 2 says "at least 1 to 2 minutes", page 6 says "**at least 2 minutes**". Plan for **≥ 2 minutes** to satisfy all of them.

## 5. All documentation requirements

- `README.md` — run steps, starting point (+ briefing link), placeholders, agent type + one-line reason. [PDF]
- `AGENTS.md` — game, files, rules for the agent. [PDF]
- Image log and vibe coding log, exported as PDF. [PDF]
- `AI_chat_log.pdf`. [PDF]
- [Note] Extra internal docs (this folder) are for our organisation only; the lecturer does not require them.

## 6. All Git and GitHub requirements [PDF]

- Repository link with read access for the lecturer.
- **One commit per coding prompt.** "Your git history must show the prompts in the order you used them."
- Repo must contain `AGENTS.md`, `README.md`, tests.
- Must run from a **clean clone** using README steps.
- "A log with **no matching commits**, or one clearly **written after the fact**, earns **at most half** of its criterion."
- Optional big-prompt comparison must live on a **separate branch or folder** so main history stays in order.

[Note] The PDF does not say "GitHub" explicitly; it says "repository link with read access". GitHub (private + lecturer added as collaborator) satisfies this.

## 7. All AI image-generation requirements [PDF]

- At least **5 different** AI images **used in the game**, in **one visual style**.
- Log minimum: **3 assets, each with at least 2 iterations**.
- **Every image in the game** must appear in the log **with the prompt that made it**.
- An image you drew or found yourself is **labelled as such**.
- Keep **all** AI images, rejected ones too, in `Assets_generated/`.
- Log columns: `# | Asset and tool | Prompt (copied) | Result | Decision and why | Used in`.

## 8. All coding-agent requirements [PDF]

- Minimum **5 prompts**, each with **its own commit**.
- At least **one** prompt where you **corrected or rejected** the output.
- Name the **tool**, the **model**, and the **mode (Plan or Act)**.
- Copy the **full prompt text** — "Paraphrasing or summarizing a prompt counts as a missing entry."
- Keep rejected output (file name or screenshot is enough).
- Give the reason for each decision in one or two lines.
- Prompts should be **specific: goal, files, numbers, a done check and what not to do** (assessment table).
- Log columns: `# | Mode and model | Prompt (copied) | Commit and files | Check and your correction`.
- "Write the row before you send the next prompt. One row per prompt, in order, failures included."

### Optional: one big prompt vs prompt by prompt [PDF]
Ask a coding agent for a complete game in one big prompt (incl. briefing), compare with the prompt-by-prompt game (time, rounds, runs?, failing test?, closeness to briefing, how much code you can explain). Separate branch/folder, logged as one row marked **comparison**, max 1 hour, no paid tool needed. Present it in 1 minute in "where the AI was wrong". Does **not** replace the 5 logged prompts.

## 9. All testing requirements [PDF]

- The agent-built system has **at least one automated test**.
- You **show it fails when you break one number on purpose** (and, per the example, passes again after restoring it).
- [PDF example of what NOT to do] a guard test that stayed green with `PatrolSpeed = 0`, i.e. a test that "could not fail"; and a jump test that "only checked its own arithmetic".
- The optional prompt's test must "fail if restart did nothing".

## 10. All presentation requirements [PDF]

5 minutes, last class. "Show your process, not a sales pitch." Five points, ~1 minute each:
1. **Your game** — play ~1 minute, live or from the video.
2. **One image story** — base prompt, iterations, what you kept and why.
3. **One code story** — prompt, plan, result, test and your correction.
4. **Where the AI was wrong** — what it got wrong, how you detected it, what you did.
5. **How AI changed your way of working**, compared with developing a game from scratch.

- Any tool is allowed **if it is in your log**.
- The lecturer **may ask you to open a file and explain it**.
- Be specific (PDF gives weak vs specific examples).
- If the AI invented a function, source, setting or game that does not exist, **say so**. "Hiding it costs you points."

## 11. Grading criteria and weights [PDF]

| Criterion | Weight | Good looks like |
|---|---|---|
| **Playable slice** | **35** | Runs from clean clone or packaged build with no help. Played start to finish, win or lose state and restart. Video matches the build. One agent-built system, agent type named, a test that fails when you break one number. |
| **Vibe coding log** | **25** | ≥ 5 prompts, each with its commit. Prompts are specific: goal, files, numbers, a done check and what not to do. ≥ 1 correction or rejection with its reason. |
| **Image prompt log** | **20** | ≥ 5 AI images in the game, one style. ≥ 3 assets with ≥ 2 iterations each, reason for every decision. |
| **Final presentation** | **20** | Specific cases. You can explain your own build. Shows where AI was wrong and how detected. Admits failures and what was not verified. Usable advice. |

[PDF] "A simple system, well recorded and honestly judged, is worth more than a complex one with outputs copied without checking."

### Priority order (by weight and by risk)
1. **Build runs from a clean clone + video exists** — a failing build with no video scores **0** for the 35%.
2. **Vibe coding log ↔ commits match, written live** — otherwise capped at half of 25%.
3. **Agent-built system + test that really fails** — part of the 35%.
4. **Image log written live, 3 assets × 2 iterations, rejected kept** — 20%.
5. **Presentation with specific "AI was wrong" cases** — collect them *while* working.

## 12. Potential mistakes that lose points

| Mistake | Consequence [PDF] |
|---|---|
| Build fails and there is no video | Slice scores **0** |
| Log has no matching commits / written after the fact | Max **half** of that criterion |
| Paraphrased or summarised prompt | Counts as a **missing entry** |
| Hidden placeholder | Costs points |
| Test that cannot fail (e.g. green with speed 0) | Fails the "test that can fail" requirement |
| Image in the game not in the log | Requirement not met |
| Images not in one style | Image criterion |
| Rejected images deleted | `Assets_generated/` incomplete |
| No correction/rejection in the coding log | Vibe coding criterion |
| Agent type missing or no one-line reason | Slice criterion |
| Can't explain a file when asked | Presentation criterion |
| Hiding that the AI invented something | Costs points |
| README steps don't work on a clean clone ("lecturer does not fix anything") | Slice criterion |
| Video < 2 min, not continuous, no death + retry, or doesn't match the build | Slice criterion |
| Too-large scope / uncovered genre for the free model | Risk of nothing running |
| [Note] Committing several prompts in one commit, or squashing/rewriting history | Breaks "one commit per prompt, in order" |
| [Note] Repo private without lecturer access | Lecturer can't open `Repository.txt` link |

## 13. Complete final submission checklist

See `Documentation/FINAL_CHECKLIST.md` (the living checklist). Summary:

- [ ] Slice: one level 2–3 min **or** 2-min loop with result screen
- [ ] Controls, one goal, win/lose, restart, playable without help
- [ ] ≥ 5 AI images used in game, one style
- [ ] Image log: ≥ 3 assets × ≥ 2 iterations, reasons, used-in, rejected kept
- [ ] ≥ 5 coding prompts, each its own commit, in order, ≥ 1 correction/rejection, tool + model + mode
- [ ] Agent-built system, agent type + one-line reason in README
- [ ] Automated test; shown red with one broken number, green when restored
- [ ] AGENTS.md, README.md (run steps, starting point + briefing link, placeholders)
- [ ] Clean-clone check passed
- [ ] Packaged build zipped
- [ ] Video.mp4 ≥ 2 min continuous, death + retry, matches build
- [ ] Image_log.pdf, Vibe_coding_log.pdf, AI_chat_log.pdf
- [ ] Repository.txt with link; lecturer has read access
- [ ] `surname_name_W14/` shared folder with read access
- [ ] 5-minute presentation covering the 5 points
