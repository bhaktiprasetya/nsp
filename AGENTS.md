# AGENTS.md - NSP Repository

Primary entry point for every AI coding agent. Read this file first, then load only what the task needs.

**Source code, configuration, and verified tests are authoritative when documentation conflicts with implementation.** Next in order: this file, `.ai/*`, then the Web guides in `Web/NSP/`.

## Project Identity

NSP ("New Service Part System", Toyota Motor Manufacturing Indonesia) manages service-part ordering, ASN/delivery, goods receipt, cross dock, NQC, forecast and stock data exchange. It has five components that integrate through databases, not project references: `Web/` (user screens), `Batch/` (on-demand jobs run from a queue), `BatchScheduler/` (cron interfaces), `Database/` (SQL Server schema) and `Talend/` (ETL to partner systems).

## Essential Context

- **Web:** ASP.NET MVC 5.2.9 on .NET Framework 4.8, C#/Razor/jQuery, on the closed-source `Toyota.Common.*` (TDK) DLLs. Not ASP.NET Core.
- **Batch:** .NET Framework 4.7.2: a Windows Service polls a queue and launches the `NSPBatch` console EXE; iBATIS.NET and ADO.NET.
- **Scheduler:** .NET 6 Windows Service with Hangfire 1.7.33 and Dapper; schedules in `BatchScheduler/NSPJob/JobConfig.json`.
- **Database:** SSDT projects targeting SQL Server 2016 (`Sql130`): `EA021_DB` (main) and `EA021_ODB` (batch queue).
- **Talend:** Open Studio for Big Data 7.3.1, Java 1.8, 14 jobs. Edit in Talend Studio only.
- Data access is SQL files, stored procedures, PetaPoco (TDK), iBATIS or Dapper. No Entity Framework, no DI container in Web.
- There is no unit or integration test project and no root solution. A matching push to `master` triggers CI build **and deploy** (`.gitlab-ci.yml`).

## Documentation Navigation

| File | Read when |
|---|---|
| `.ai/README.md` | You need the index or the status-label conventions |
| `.ai/PROJECT_OVERVIEW.md` | First contact with the project, or finding which module owns a feature |
| `.ai/ARCHITECTURE.md` | A change crosses layers or components |
| `.ai/CODE_MAP.md` | Always, to locate files before searching |
| `.ai/BUSINESS_RULES.md` | Touching validation, status, calculation or permissions |
| `.ai/DATABASE.md` | Touching tables, procedures, SQL files or seeds |
| `.ai/DATA_FLOW.md` | Tracing a record between Web, batch, Talend and partners |
| `.ai/CODING_STANDARDS.md` | Writing code or SQL |
| `.ai/DEPENDENCIES.md` | Package, DLL or version questions |
| `.ai/BUILD_AND_TEST.md` | Building, validating or deploying |
| `.ai/SECURITY.md` | Auth, input, files, dynamic SQL or secrets |
| `.ai/KNOWN_ISSUES.md` | Debugging, or before relying on existing behavior |
| `.ai/CHANGELOG.md` | Checking or recording documentation changes |
| `Web/NSP/AGENTS.md` | Web screen work: detailed rules, spec workflow |
| `Web/NSP/AGENTS-SCREEN-PATTERNS.md` | Creating a screen; read only the matching pattern (A1, A2, A-Modal, B) |
| `Web/NSP/SKILL-build-run.md` | Building and smoke-testing Web on Windows |

## Progressive Context Loading

1. Read `AGENTS.md`.
2. Identify the task type.
3. Load the relevant workflow.
4. Consult `.ai/CODE_MAP.md`.
5. Load only the relevant docs.
6. Inspect only the affected source files and their dependencies.
7. Expand context only when necessary.
8. Implement and validate.

**Avoid:** reading the whole repo; loading all Markdown at once; re-reading unchanged files; duplicating docs; large code blocks in docs; verbose docs.

**Exclude from search** (vendored, binary or generated): `Web/NSP/bin`, `Web/NSP/Tdk-Lib`, `Web/NSP/Content/UI`, `Web/NSP/Content/Bootstrap4/plugins`, `Talend/workspace/.JETEmitters`, `Talend/workspace/.Java`, `Talend/workspace/NSP/poms`. Some SQL files are UTF-16 and are missed by plain grep.

## Task Routing

| Task | Workflow | Supporting docs |
|---|---|---|
| Bug fix | `.ai/workflows/BUGFIX.md` | KNOWN_ISSUES, BUSINESS_RULES, DATA_FLOW |
| New feature or screen | `.ai/workflows/FEATURE.md` | ARCHITECTURE, CODING_STANDARDS; Web: the `Web/NSP/` guides |
| New batch or scheduled job | `.ai/workflows/FEATURE.md` | ARCHITECTURE, DATA_FLOW, DATABASE |
| Refactor | `.ai/workflows/REFACTOR.md` | ARCHITECTURE, CODING_STANDARDS |
| Code review | `.ai/workflows/CODE_REVIEW.md` | CODING_STANDARDS, SECURITY, BUSINESS_RULES |
| Table, procedure or seed change | `.ai/workflows/DATABASE_CHANGE.md` | DATABASE, DATA_FLOW |
| Documentation | `.ai/workflows/DOCUMENTATION_UPDATE.md` | `.ai/README.md` |

## Engineering Rules

1. Preserve existing business logic unless a change is explicitly requested.
2. Maintain backward compatibility.
3. Follow existing coding conventions.
4. Make minimal, focused changes.
5. Avoid unrelated refactoring; mention unrelated issues instead of fixing them.
6. Preserve existing uncommitted user changes.
7. Do not upgrade frameworks or dependencies without approval.
8. Do not expose sensitive information.
9. Do not access production systems without authorization.
10. Do not execute destructive database operations.
11. Review the Git diff before completing a task.
12. Do not commit or push without explicit authorization.
13. Clearly report limitations and unverified results.
14. Request clarification when important business requirements are ambiguous.

**Web rules carried over from `Web/NSP/AGENTS.md` (details there):** implement a new screen only from a spec in `Web/NSP/docs/specs/` with `Status: ready`; ask before changing shared infrastructure or more than one screen; close the DB context in `finally`; use parameterized SQL; add no new JS/CSS library. Known corrections to that guide are in the Security and Compatibility sections below.

## Compatibility Constraints

- Keep target frameworks: Web 4.8, Batch 4.7.2, Scheduler net6.0. CI builds with VS2017 MSBuild 15, so assume C# 7.3 or lower for .NET Framework code (ASSUMED).
- Add every new `.cs`, `.cshtml` and `.sql` file to the old-style `.csproj` (Web, Batch) or `.sqlproj`; there are no wildcards. Files left out are not built or deployed.
- `Toyota.Common.*` DLLs have no source here. Do not replace or guess their behavior. Telerik Reporting needs a local install to build.
- A batch class name `<BatchId>Main` is its dispatch key, and `#:#` separates queue parameters. Renaming either breaks jobs.
- T-SQL must run on SQL Server 2016. In Web SQL files, `@@name` is an escaped local variable.
- Keep existing column names, including typos such as `CRETAED_BY`. Hosting is Windows (IIS and Windows Services).

## Security Requirements

- The repo contains **committed credentials** in config, CI, Talend and guide files. Never copy, print, quote or log them; refer to file and key name only. Add no new secrets.
- `[SanitizeInput]` has no effect on MVC actions, so do not rely on it; encode output and validate input on the server.
- State-changing Web actions need `[HttpPost]`, `[ValidateJsonAntiForgeryToken]` and, where the payload allows, `[ValidateExtraPayload]`.
- Menu visibility is not authorization (`IgnoreAuthorization = true`). See `.ai/SECURITY.md`.

## Execution Workflow and Validation

1. Restate the goal, assumptions and success criteria; check `git status`.
2. Read the affected files and one similar implementation, then make the smallest change.
3. Validate with what the environment allows, then review `git diff`.

Building needs Windows with .NET Framework, MSBuild, SSDT and Telerik. Without that toolchain nothing can be built or run: do static checks (project includes, SQL keys, callers) and report build and test as NOT EXECUTED. Commands are in `.ai/BUILD_AND_TEST.md`.

## Self-Maintaining Documentation

- When a feature, business rule, architecture, database interaction, dependency or execution flow changes, update only the affected sections of `.ai/*` and remove outdated references.
- Keep `.ai/CODE_MAP.md` in sync when files are added, moved or removed.
- Record significant changes in `.ai/CHANGELOG.md`. Do not update docs for minor formatting changes.

## Definition of Done

- [ ] Request met; no unrelated change; existing behavior preserved
- [ ] New files are in the project file; config and seed needs are stated
- [ ] Validation done, with EXECUTED / NOT EXECUTED reported
- [ ] No secrets in code, docs, logs or output
- [ ] Affected `.ai/*` docs updated
- [ ] `git diff` reviewed; nothing committed or pushed without authorization
- [ ] Assumptions, limitations and open questions reported
