# Tests — strategy and evidence

The test **code** lives inside the Unity project (`Game/Assets/Tests/EditMode` and `Game/Assets/Tests/PlayMode`) because Unity only compiles tests there. This folder holds the **strategy, results and evidence**.

## Lecturer requirement
- The agent-built system has at least one automated test.
- Show it **fails when you break one number on purpose**, and passes again when restored.
- A test that only repeats the implementation's own arithmetic, or stays green with a speed of 0, does not count.

## Strategy (to finalise once the system exists — no test is written before that)
1. The test drives the **real** component (calls its update/step method for N frames, or runs it in PlayMode), not a copy of its formula.
2. It asserts an **observable behaviour** (position reached, state changed, turned at an edge, restart reset position), not an internal number.
3. It reads its inputs from `Tuning.cs`, so breaking one number in `Tuning.cs` changes the behaviour and the test goes red.
4. Before accepting any test, ask: *"Would this still pass if the feature did nothing?"* If yes, reject it (that is a correction row in the vibe coding log).

## How to execute tests
**Editor:** Window → General → Test Runner → EditMode or PlayMode → Run All.

**Command line** (close Unity first; run from the repo root):
```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe" -batchmode -projectPath Game -runTests -testPlatform EditMode -testResults Tests\results_editmode.xml -logFile Tests\unity_test.log
```
Use `-testPlatform PlayMode` and `results_playmode.xml` for PlayMode tests. Open the XML: the top `<test-run>` element shows `result`, `passed` and `failed`.

## Verification checklist (per test)
- [ ] Test name says what behaviour it checks
- [ ] Runs green on the unchanged code (real run, result saved)
- [ ] One number in `Tuning.cs` changed on purpose → test **red** (screenshot + XML saved)
- [ ] Number restored → test **green** again (screenshot + XML saved)
- [ ] Recorded in `TEST_LOG.md`
- [ ] The breaking change was **not committed** (or was reverted in a logged commit)

See `TEST_LOG.md` for the record template.
