# Workflow: New Feature

## When to use
Adding a screen, an action on a screen, an on-demand batch, a scheduled job or an ETL job, or extending a business rule.
For schema or procedure work inside the feature, also follow `DATABASE_CHANGE.md`.

## 1. Required context
- Read: `AGENTS.md`, `.ai/CODE_MAP.md` (relevant module), `.ai/CODING_STANDARDS.md` (relevant component), `.ai/BUSINESS_RULES.md` (relevant area).
- Web screen: also `Web/NSP/AGENTS.md` and only the matching pattern in `Web/NSP/AGENTS-SCREEN-PATTERNS.md` (A = CRUD, B = header-detail).
- Batch or job: also `.ai/DATA_FLOW.md`. New data: `.ai/DATABASE.md`. Uploads, downloads or new permissions: `.ai/SECURITY.md`.
- Skip: `.ai/DEPENDENCIES.md` (unless a package seems necessary), `.ai/PROJECT_OVERVIEW.md`, patterns you are not using.

## 2. Investigation steps
1. Confirm requirement, component and ID (function code such as `XD10`, batch ID or job name). Ask when a rule, status or permission is ambiguous.
2. For a new screen, look for its spec in `Web/NSP/docs/specs`. The Web guide requires `Status: ready`; stop and ask if it is missing or draft.
3. Check `.ai/CODE_MAP.md` and `rg` for an existing screen, repository, SQL file or procedure that already does part of the job.
4. Pick one compiled reference implementation of the same kind and read it end to end. Check `.ai/KNOWN_ISSUES.md` so you do not copy a known defect.
5. List every file you will add or change, including project files, seeds and menus, before editing.

| Building | Good reference |
|---|---|
| CRUD screen | `Web/NSP/Controllers/Common/SystemMasterMaintenanceController.cs` |
| Header-detail, JSON, procedure-based screen | `Web/NSP/Controllers/ASN/AsnCrossDockCreationController.cs` |
| Excel upload batch | `Batch/NSPBatch/CrossDockPartMasterUpload/CrossDockPartMasterUploadMain.cs` |
| Scheduled interface | A job of the same direction in `BatchScheduler/NSPJob/Job` |

## 3. Implementation rules
General: follow the reference, keep the diff minimal, use parameterized SQL, add no library or framework change, never touch `Web/NSP/Tdk-Lib` or credentials, and preserve existing behavior.

### New screen in Web
Work in this order. `{M}` is the module and `{S}` the screen; all paths are under `Web/NSP`.
1. Database objects and messages, if any (`DATABASE_CHANGE.md`).
2. Model `Models/{M}/{S}/{S}.cs`: properties mirror DB columns; `ConditionalAttribute` action names must equal controller method names.
3. SQL files `SQL/{M}/{S}/*.sql`: the key in code is `{M}/{S}/FileName`.
4. Repository `Models/{M}/{S}/{S}Repository.cs`: singleton; open the context per method and close it in `finally`.
5. Controller `Controllers/{M}/{S}Controller.cs`: inherit `BaseController`; set the title and check the Referer in `Startup()`; POST actions take `[HttpPost]`, `[ValidateJsonAntiForgeryToken]` and `[ValidateExtraPayload]` (not on array parameters).
6. Views `Views/{M}/{S}/{S}.cshtml` plus `_` partials. Existing screens use this path and name, although the pattern guide shows `Index.cshtml`.
7. Menu: add the item to `Web/NSP/Configurations/Menu-DEV.xml` and `Web/NSP/Configurations/Menu-Local.xml`. Security Center scripts are in `Database/GLOBAL_SC`; the function ID belongs in `TB_M_FUNCTION`.
8. Add each file to `Web/NSP/NSP.csproj`: `Compile` for `.cs`, `Content` for `.sql`, `.cshtml` and `.js`.
- Enforce permissions and company filtering on the server. A hidden menu or button is not authorization, and `[SanitizeInput]` does nothing on MVC actions.

### New batch (on-demand)
1. Create `<BatchId>Main` extending `CSTDBaseReport`, starting from the reference batch in section 2, not from the empty `BatchTemplateMain`. The class name is the dispatch key, so the batch ID must match exactly.
2. Add the DTO and an iBATIS XML under `Batch/NSPBatch/Resources/SqlMapping`, and register that XML in the matching config in `Batch/NSPBatch/Resources/IBatisNetConfig`.
3. Add all files to `Batch/NSPBatch/NSPBatch.csproj` (the XML must be copied to output, as in existing entries).
4. Register it in `TB_M_BATCH` (EA021_ODB). Model the script on `Database/EA021_ODB/dbo/Data/Seed_CrossDockPartMasterUploadBatch.sql`, but ask for the real SHELL path.
5. Enqueue from Web with `RegisterODB` in `Web/NSP/Controllers/Common/BaseController.cs`. The queue `BATCH_ID` is normally the **controller name**, and the batch that runs is the first token of `PARAMETER`; the `TB_M_BATCH` row must match the queue `BATCH_ID`. See how `Web/NSP/Controllers/Master/CrossDockPartMasterController.cs` handles this.
6. Log start, detail and final status to `TB_R_LOG_H` and `TB_R_LOG_D`: 0 success, 1 business error, 2 system error, 3 no data, 4 in progress.
7. Filter temporary rows by process ID. Do not clear a whole `TB_T_` table or use global `##` tables.

### New scheduled job
1. Add the class in `BatchScheduler/NSPJob/Job`, with the two skip attributes from `BatchScheduler/NSPJob/Common` that existing jobs use.
2. Put SQL in a job folder under `BatchScheduler/NSPJob/Sql`; add a `CopyToOutputDirectory` entry in `BatchScheduler/NSPJob/NSPJob.csproj` and match file casing. The `.cs` file is included automatically.
3. Register it in `BatchScheduler/NSPJob/JobConfig.json`: name, type, cron, time zone, queue. Confirm the cron with the user and check for overlap with jobs on the same tables.
4. Log through `DBLogger` and throw `JobFailedException` on failure, so Hangfire does not show a false success.
5. Set send flags and watermarks only after the target confirms the write.

### New Talend job (outline only)
- **Talend Studio 7.3.1 is required.** Do not hand-write `.item` files or edit generated Java.
- Deliver a design: source and target, mapping, filter, flag update, commit order, error handling, context variable names (never values).
- Reference jobs are in `Talend/workspace/NSP/process/NSP`. Scheduling is not defined in this repository; ask who owns it.

## 4. Validation steps
Without the toolchain:
- Every new file is in its project file; every SQL key, XML statement and job type resolves to a real file or class.
- Parameter names and types match across C#, SQL and procedure; message IDs exist in a seed script.
- Menu URL equals the controller route; XML and JSON files keep their format.
- `git diff` contains only the feature and no secret.

Needs Windows or a dev database (`.ai/BUILD_AND_TEST.md`): MSBuild, IIS Express run, batch run with a sample file, SSDT build and publish. Razor errors do not appear at build time, so open the page.
Report each as EXECUTED or NOT EXECUTED; there are no unit tests to run.

## 5. Completion criteria
- [ ] Requirement or spec met; assumptions and open questions listed
- [ ] All files registered; menu, function, message and `TB_M_BATCH` needs covered or handed over
- [ ] Server-side validation, permission and company checks in place
- [ ] Validation reported as EXECUTED or NOT EXECUTED
- [ ] `.ai/CODE_MAP.md` and `.ai/CHANGELOG.md` updated, plus business rules, data flow or database docs if affected
- [ ] Manual deployment steps and their order stated
- [ ] Nothing committed or pushed without explicit permission
