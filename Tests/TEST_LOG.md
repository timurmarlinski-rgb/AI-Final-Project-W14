# Test Log — red/green evidence

Record each real run. Never fill in a result you did not see.

| Date | Test name | Code state | Number changed (file: name old → new) | Result (passed/failed) | Evidence file | Commit |
|---|---|---|---|---|---|---|
| | | unchanged | — | | | |
| | | broken on purpose | | | | not committed |
| | | restored | | | | |

## Procedure: recording a failing test and its correction
1. Run the test on the current commit → record **green** (save `results_*.xml` as `evidence/<test>_1_green.xml` + Test Runner screenshot).
2. Change **one** number in `Tuning.cs` (e.g. speed → 0). Do not commit.
3. Run the test → it must be **red**. Record it with the failure message (`evidence/<test>_2_red.xml` + screenshot).
   - If it stays green, the test cannot fail → log this in the vibe coding log and write a correction prompt.
4. Restore the number (`git restore Game/Assets/Scripts/Tuning.cs`).
5. Run again → **green**. Record it (`evidence/<test>_3_green.xml`).
6. Commit the evidence: `git add Tests && git commit -m "test evidence: <test> red/green"`.
