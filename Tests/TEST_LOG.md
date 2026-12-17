# Test Log — red/green evidence

Record each real run. Never fill in a result you did not see.

| Date | Test name | Code state | Number changed (file: name old → new) | Result (passed/failed) | Evidence file | Commit |
|---|---|---|---|---|---|---|
| 2026-12-17 | FatherBrainTests (4) + StrikeCounterTests (3) | unchanged | — | 7 passed, 0 failed | evidence/patrol_1_green.jpg | prompt 1 (branch big-prompt-build) |
| 2026-12-17 | Patrol_TurnsAtBothEnds_AndNeverLeavesHisStrip | broken on purpose | Tuning.cs: FatherPatrolSpeed 1.6 → 0 | 6 passed, 1 failed: "never reached the right end. Expected 79 But was 70" | evidence/patrol_2_red_speed0.jpg | not committed |
| 2026-12-17 | all 7 | restored | FatherPatrolSpeed 0 → 1.6 | 7 passed, 0 failed | evidence/patrol_3_green_restored.jpg | prompt 1 |
| 2026-12-17 | all 7 | final code (after play-test tuning: BoxWidth, JumpSpeed, CameraSize, level layout) | — | 7 passed, 0 failed | evidence/all_4_green_final_code.jpg | prompt 1 |

## Procedure: recording a failing test and its correction
1. Run the test on the current commit → record **green** (save `results_*.xml` as `evidence/<test>_1_green.xml` + Test Runner screenshot).
2. Change **one** number in `Tuning.cs` (e.g. speed → 0). Do not commit.
3. Run the test → it must be **red**. Record it with the failure message (`evidence/<test>_2_red.xml` + screenshot).
   - If it stays green, the test cannot fail → log this in the vibe coding log and write a correction prompt.
4. Restore the number (`git restore Game/Assets/Scripts/Tuning.cs`).
5. Run again → **green**. Record it (`evidence/<test>_3_green.xml`).
6. Commit the evidence: `git add Tests && git commit -m "test evidence: <test> red/green"`.
