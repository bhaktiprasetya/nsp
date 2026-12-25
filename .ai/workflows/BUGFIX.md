# Workflow: Bug Fix

## When to use
Existing behavior is wrong: an error, bad data, a stuck or silently failing job, or a broken screen.
If the "bug" is really a new or changed rule, use `FEATURE.md`. If the fix is mainly a table or procedure, also follow `DATABASE_CHANGE.md`.

## 1. Required context
- Read: `AGENTS.md`, the matching rows of `.ai/CODE_MAP.md`, and the affected area in `.ai/KNOWN_ISSUES.md` and `.ai/BUSINESS_RULES.md`.
- Add only when needed: `.ai/DATA_FLOW.md` (wrong data crossing components), `.ai/DATABASE.md` (procedure or table), `.ai/SECURITY.md` (auth, input, files).
- Skip: `.ai/PROJECT_OVERVIEW.md`, `.ai/DEPENDENCIES.md`, other workflows, `Web/NSP/AGENTS-SCREEN-PATTERNS.md`.

Start from the symptom:

| Symptom | Look first at |
|---|---|
| HTTP 400 on opening or posting | Referer check in `Web/NSP/Models/Common/FunctionIDRepository.cs`, anti-forgery token, model attributes |
| Error panel with an `MNSP...` ID | Grep the ID in `Web/NSP`, then `Database`; the text lives in `TB_M_MESSAGE` |
| Grid empty, wrong rows or count | The screen's `Search.sql` and `Count.sql` (filters must match), company filter in the controller |
| JavaScript or layout problem | The screen view, then `Web/NSP/Content/Bootstrap4/common` |
| "Another process is running" | Stale row in `TB_T_LOCK`; find the code path that returns without releasing it |
| Batch queued, nothing happens | `TB_M_BATCH` row for the queue's `BATCH_ID`, then `Batch/BatchService/CED/Daemon/CSTDBatchDaemon.cs` |
| Batch "Completed Successfully" but no result | Queue status is not proof. Check `TB_R_LOG_H` and `TB_R_LOG_D` by process ID |
| Scheduled job "Succeeded" but no data | `TB_R_LOG_H`, then the class in `BatchScheduler/NSPJob/Job` and its SQL in `BatchScheduler/NSPJob/Sql` |
| Data missing between NSP, SPEX, IPPCS, IFAST | Send flags, then the Talend job in `Talend/workspace/NSP/process/NSP` |

## 2. Investigation steps
1. Write down expected behavior, actual behavior, and the input or process ID. Ask if expected behavior is unclear.
2. Check `.ai/KNOWN_ISSUES.md`. If the bug is listed, start from that evidence and confirm it still applies.
3. Find the screen or batch ID in `.ai/CODE_MAP.md`, then follow the chain in order:
   - Web: view and script -> controller action -> repository method -> SQL file -> procedure.
   - Batch: `<BatchId>Main` class -> iBATIS XML or SQL file -> procedure.
   - Scheduler: job class -> `.sql` files -> procedure.
4. Check the file is actually deployed: listed in `Web/NSP/NSP.csproj`, `Batch/NSPBatch/NSPBatch.csproj` or the `.sqlproj`. A missing entry can itself be the root cause.
5. Search with `rg`, not plain `grep`: some SQL files are UTF-16 and grep misses them.
6. Compare with a sibling screen or job that works.
7. Reproduce if a safe dev environment exists. Otherwise trace the exact input through the code and say the bug was not reproduced.

### Root cause before fix
State all three before editing:
- **Cause:** the file and line where behavior first goes wrong, not where it surfaces.
- **Evidence:** code, log or data that supports it. Label it CONFIRMED or SUSPECTED.
- **Why this fix is enough:** the other callers and paths that share the cause.

If the cause is only SUSPECTED, say so and propose how to confirm it. Do not stack speculative fixes.

## 3. Implementation rules
- Fix the cause with the smallest diff. No cleanup, renaming or reformatting around it.
- Preserve existing business logic. If the fix changes a rule in `.ai/BUSINESS_RULES.md`, get confirmation first.
- Do not hide the error: no empty catch, no default value that masks bad data, no removed validation.
- Keep SQL parameterized. In Web SQL files `@NAME` is a bound parameter and `@@name` is a local variable.
- Close the DB context in `finally`; release any `TB_T_LOCK` lock on every path, including early returns.
- Keep procedure parameters, result columns and return codes stable. Other components may read them.
- Do not modify `Web/NSP/Tdk-Lib`, target frameworks, package versions or credentials.
- Fix procedures in `Database`, never only on a server. Do not repair production data; supply a reviewed script instead.
- Do not edit generated Talend Java. Report the change needed in Talend Studio.

### Regression scope
- `rg -n "<PROCEDURE_OR_TABLE>" Web/NSP/SQL Web/NSP/Models Batch BatchScheduler Database Talend/workspace/NSP/process` and review every hit.
- Shared code has a wide reach: `Web/NSP/Controllers/Common/BaseController.cs`, `Web/NSP/Models/Common`, `Batch/Common/STD`, `BatchScheduler/NSPJob/Common`.
- Transfer posting exists twice (StockInquiry batch and the TPS02 job) with different SQL. Check both, and ask before aligning them.

## 4. Validation steps
Without the toolchain (always do these):
- `git diff` contains only the fix. Every changed line traces to the root cause.
- SQL keys used in code resolve to existing files with the same casing, and new files are in the project file.
- Parameter names match between C#, SQL file and procedure.
- Walk through the failing input, one normal input and one boundary input against the new code. Record the result as reasoning, not as a test run.

Needs Windows or a dev database (see `.ai/BUILD_AND_TEST.md`):
- MSBuild of the affected project; IIS Express smoke test (`Web/NSP/SKILL-build-run.md`); running the batch; SSDT build.
- There are no unit tests in this repository. Do not claim "tests pass".
- Report each step as EXECUTED (with result) or NOT EXECUTED (with reason).

## 5. Completion criteria
- [ ] Root cause stated with file, line and evidence level
- [ ] Minimal diff; business logic and contracts preserved
- [ ] Other users of the changed procedure, SQL file or shared class checked and listed
- [ ] Validation reported as EXECUTED or NOT EXECUTED
- [ ] `.ai/KNOWN_ISSUES.md` entry removed or updated if the bug was listed; other affected docs updated
- [ ] `.ai/CHANGELOG.md` updated if the fix changes behavior, a rule or a flow
- [ ] Any data correction, seed or manual deployment step stated for the user
- [ ] Unrelated issues reported, not fixed
- [ ] Nothing committed or pushed without explicit permission
