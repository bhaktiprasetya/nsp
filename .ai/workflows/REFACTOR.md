# Workflow: Refactor

## When to use
Changing structure without changing behavior, and only when it was requested.
If any output, message, status, timing or side effect must change, use `FEATURE.md` or `BUGFIX.md` instead. Never mix a refactor with either.

## 1. Required context
- Read: `AGENTS.md`, `.ai/CODE_MAP.md` (affected rows), `.ai/ARCHITECTURE.md` (affected component), `.ai/CODING_STANDARDS.md`.
- Check the affected area in `.ai/KNOWN_ISSUES.md` and `.ai/BUSINESS_RULES.md`: odd-looking code may be a rule, or a defect callers depend on.
- Add `.ai/DATABASE.md` when SQL or procedures move.
- Skip: `.ai/PROJECT_OVERVIEW.md`, `.ai/BUILD_AND_TEST.md` until validation, and docs of other components.
- Typical files. Web: controller, repository and SQL folder of one screen. Batch: one `<BatchId>Main` folder. Scheduler: one job class and its SQL folder.

## 2. Investigation steps
1. Agree the scope: which files, which goal, and what is out of scope.
2. Record the current contract before editing:
   - public signatures, routes, JSON shape, view names and `ViewData` keys;
   - SQL parameters, result columns, order and types;
   - message IDs, status codes, log entries, transaction boundaries.
3. Find every caller with `rg` across `Web/NSP`, `Batch`, `BatchScheduler`, `Database` and `Talend/workspace/NSP/process`.
4. Look for references the compiler cannot see:
   - SQL keys as strings, iBATIS statement IDs, action names in `ConditionalAttribute`, URLs in JavaScript;
   - `<BatchId>Main` resolved by reflection; job types in `BatchScheduler/NSPJob/JobConfig.json`;
   - procedure names inside `.trdp` reports, `TB_M_SYSTEM`, `TB_M_BATCH` or Talend jobs.
5. Check whether the code is live: listed in the project file and reachable. Do not refactor dead code unless asked.
6. If you cannot establish the current behavior, stop and report instead of guessing.

### High-risk areas: ask before touching
| Area | Why |
|---|---|
| Procedures shared by several callers, such as the `Sp_Common_` family | Result shape, locks and logging are contracts for several components |
| `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | Order allocation with an app lock and a savepoint per part |
| `Web/NSP/Controllers/Common/BaseController.cs` and classes on TDK base types | Every screen depends on them; TDK source is not available |
| `Web/NSP/Global.asax.cs`, `Web/NSP/Common/App_Start`, `Web/NSP/Common/Validation` | Startup, routing and security filters |
| `Batch/Common/STD` | Used by all batches and the queue service; CI does not redeploy the service for a change here |
| Dynamic SQL: report painter, lookup dropdown, archive and purge | Text is assembled at run time; static checks cannot prove equivalence |
| `Sp_ASN03_SubmitASN` and the GR and NQC procedures | Stock and order data, with missing or partial transactions |
| The two transfer posting versions | Their SQL differs, and which one is intended is unknown |

## 3. Implementation rules
- Behavior-preserving means the same inputs give the same rows, messages, statuses, logs and side effects.
- Work in small steps, one kind of change at a time: rename, extract or move.
- No unrelated refactoring. Report other issues; do not fix them here.
- Do not fix a bug silently during a refactor. Report it and wait.
- Do not rename tables, columns (including typos such as `CRETAED_BY`), procedures, batch IDs, routes or message IDs.
- Do not add a layer, DI container, ORM or package. Do not convert project formats, C# versions or frameworks. Web stays on .NET Framework 4.8.
- Do not reformat whole files. Keep existing indentation, line endings, BOM and encoding; some SQL files are UTF-16.
- Update the project file when a file moves. Keep moved SQL files and their string keys together.
- Do not delete existing dead code unless asked. Remove only imports or variables that your change orphaned.
- Keep SQL statement order, isolation, lock hints and transaction scope unchanged.

## 4. Validation steps
There are no unit tests, so equivalence must be shown another way.

Without the toolchain:
- Compare before and after with `git diff --stat`, then `git diff -w` to separate real edits from whitespace.
- Compare signatures: list public methods, routes and procedure parameters before and after; the lists must match.
- Compare SQL: same columns, aliases, filters, joins, ordering and parameters. Diff moved files with `git diff -M`.
- Search the old name: zero remaining references, including strings, XML, JSON and `.cshtml`.
- Check project file entries for every moved, added or removed file.
- Trace one success path and one failure path through old and new code.

Needs Windows or a dev database (`.ai/BUILD_AND_TEST.md`):
- Build before and after, so existing errors are not blamed on the refactor.
- Run old and new SQL with the same input on a dev database and compare results with `EXCEPT` in both directions. For procedures that write, use a transaction that is rolled back, or a disposable database.
- Compare a generated file or JSON response before and after.

Report each check as EXECUTED or NOT EXECUTED. If neither build nor output comparison was run, state that equivalence rests on static review only.

## 5. Completion criteria
- [ ] Scope as agreed; no functional change and no unrelated edits
- [ ] Contracts recorded and shown to be unchanged
- [ ] All callers checked, including string-based references
- [ ] High-risk areas untouched, or changed with explicit approval
- [ ] Validation reported as EXECUTED or NOT EXECUTED
- [ ] `.ai/CODE_MAP.md` updated for moved or renamed files; `.ai/ARCHITECTURE.md` only if structure changed
- [ ] `.ai/CHANGELOG.md` updated if the refactor is significant
- [ ] Bugs found along the way reported separately
- [ ] Nothing committed or pushed without explicit permission
