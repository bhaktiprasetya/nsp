# Workflow: Code Review

## When to use
Reviewing a diff, branch or merge request, or your own change before handing it over.
The output is findings. Do not modify code during a review unless the user asks for fixes.

## 1. Required context
- Read: `AGENTS.md`, `.ai/CODING_STANDARDS.md` (affected component), `.ai/SECURITY.md`, and the affected area of `.ai/BUSINESS_RULES.md`.
- Use `.ai/KNOWN_ISSUES.md` to separate new defects from existing ones.
- Add `.ai/DATABASE.md` for SQL changes and `.ai/DATA_FLOW.md` when several components change.
- Skip: `.ai/PROJECT_OVERVIEW.md` and documentation of untouched components.
- Source: the diff first, then the full changed method, its callers and the SQL it runs.

## 2. Investigation steps
1. Learn the intent from the request, spec or commit message. If it is unknown, say so in the review.
2. List changed files with `git diff --stat` and group them by component. Flag files unrelated to the intent.
3. For each change, read the surrounding code and find callers with `rg`. A diff alone hides contract breaks.
4. Locate the function in `.ai/CODE_MAP.md` and follow the chain: controller -> repository -> SQL file -> procedure.
5. Compare against `.ai/BUSINESS_RULES.md`; note any rule changed without being requested.
6. Go through the checklist in section 3. Verify each suspicion in code before reporting it.

## 3. Implementation rules
These rules cover how to review and what to check. Every finding needs evidence, and style-only remarks stay out unless they break a documented convention.

**Behavior and compatibility**
- [ ] Business logic is preserved, or the change was requested
- [ ] Procedure parameters, result columns, return codes, routes and JSON shape stay compatible for all callers
- [ ] `<BatchId>Main` names, the `#:#` parameter format and message IDs are unchanged
- [ ] No unrelated refactor, reformatting, package or framework change; no edit in `Web/NSP/Tdk-Lib`

**SQL and transactions**
- [ ] Input is bound, not concatenated, in C#, SQL files and `EXEC(...)`; iBATIS uses `#x#`, not `$x$`, for input
- [ ] Any dynamic SQL is limited to an allow-list and uses `sp_executesql` with parameters
- [ ] Multi-statement writes use one transaction with `XACT_ABORT ON`, TRY/CATCH, rollback and a rethrow or explicit error result
- [ ] Errors are not swallowed (`PRINT` only, empty catch)
- [ ] No new global `##` table and no unfiltered delete of a shared `TB_T_` table; rows are scoped by process ID
- [ ] Number generation and check-then-insert are safe with two concurrent users
- [ ] Null comparisons use `IS NULL`; variables have explicit lengths; syntax works on SQL Server 2016
- [ ] No destructive statement without an explicit request

**Project files**
- [ ] New, moved or removed files are reflected in `Web/NSP/NSP.csproj`, `Batch/NSPBatch/NSPBatch.csproj` or the right `.sqlproj`
- [ ] New scheduler SQL has a copy-to-output entry in `BatchScheduler/NSPJob/NSPJob.csproj`
- [ ] New SQL keys, iBATIS maps, menu items, messages and `TB_M_BATCH` rows exist

**Security**
- [ ] No credential, host or connection value added in code, config, docs or logs; quote only file and key name
- [ ] State-changing actions have `[HttpPost]`, `[ValidateJsonAntiForgeryToken]` and, except for arrays, `[ValidateExtraPayload]`
- [ ] Permission and company filter are enforced on the server; client-sent flags are not trusted
- [ ] `[SanitizeInput]` is not counted as protection; output is encoded, with no new `Html.Raw` on user data
- [ ] File names and paths from the client are normalized and restricted to the expected folder
- [ ] Users do not see raw exception text

**Resources, status and logging**
- [ ] DB contexts and connections close in `finally`; `TB_T_LOCK` rows are released on every path
- [ ] Final process status is written on success, business error, system error and no data
- [ ] Success is logged after the action, not before; scheduler failures throw
- [ ] Send flags and watermarks move only after the target write succeeds

**Documentation**
- [ ] Affected `.ai` documents and `.ai/CHANGELOG.md` are updated where the change is significant

### Severity
| Level | Meaning |
|---|---|
| Critical | Data loss or corruption, exploitable vulnerability, exposed secret, or a break in production flow |
| High | Wrong result, broken contract, missing transaction or project entry; fix before merge |
| Medium | Fails in an edge case, weak error handling, or missing validation with limited reach |
| Low | Maintainability or convention issue with a concrete cost |

### Output format
Order by severity, one entry per root cause:
```
[HIGH] <short title>
Location: <path>:<line>
Evidence: <what the code does, CONFIRMED or SUSPECTED>
Impact: <who or what is affected, with a concrete scenario>
Suggestion: <smallest fix>
```
Then list: pre-existing issues (separately), questions, checks EXECUTED and NOT EXECUTED, and a verdict: approve, approve with changes, or request changes. If there are no findings, say so and state what was not verified.

## 4. Validation steps
Without the toolchain:
- Open each cited line and confirm that it says what the finding claims.
- Check project includes, SQL keys and parameter names with `rg`.
- Scan the diff for secrets without printing their values.

Needs Windows or a dev database (`.ai/BUILD_AND_TEST.md`): MSBuild, SSDT build, IIS Express or a batch run. Report as EXECUTED or NOT EXECUTED. Never write "builds" or "works" from reading alone.

## 5. Completion criteria
- [ ] Every changed file reviewed, or the gap stated
- [ ] Each finding has severity, `file:line`, evidence and a suggestion
- [ ] New and pre-existing issues separated
- [ ] Limits of the review stated (not built, not run, TDK source unavailable)
- [ ] Newly confirmed pre-existing issues proposed for `.ai/KNOWN_ISSUES.md`
- [ ] No code changed, committed or pushed without explicit permission
