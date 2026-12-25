# Coding Standards

Conventions **observed in this repository**, not an ideal style guide. Statements are VERIFIED by static reading unless labelled (labels: `README.md`). When a file already follows another local style, follow that file.

Detailed Web patterns are in `Web/NSP/AGENTS-SCREEN-PATTERNS.md` and `Web/NSP/AGENTS.md`; they are not repeated here. Where they disagree with code, see `KNOWN_ISSUES.md` (Documentation conflicts).

## Naming

| Item | Convention | Example |
|---|---|---|
| Web controller | `{Screen}Controller` | `Web/NSP/Controllers/Master/CrossDockPartMasterController.cs` |
| Web repository | `{Screen}Repository`, used as `.Instance` | `Web/NSP/Models/Master/CrossDockPartMaster/CrossDockPartMasterRepository.cs` |
| Web search model | `{Screen}Search` | `SubSupplierMaintenanceSearch` |
| Web main view | `{Screen}.cshtml` (not `Index.cshtml`) | `Web/NSP/Views/Ordering/ServicePartOrder/ServicePartOrder.cshtml` |
| Web partial view | leading underscore | `Web/NSP/Views/Ordering/ServicePartOrder/_ServicePartOrderGrid.cshtml` |
| Web SQL file | named after the operation, one folder per screen | `Web/NSP/SQL/Master/CrossDockPartMaster/UpdatePart.sql` |
| Model property | mirrors the DB column in `UPPER_SNAKE` | `PART_NO`, `SUPPLIER_CD` |
| Batch job | class `<BatchId>Main` plus DTO; **the name is the dispatch key** | `Batch/NSPBatch/CrossDockPartMasterUpload/CrossDockPartMasterUploadMain.cs` |
| Shared batch class | `CSTD` prefix | `Batch/Common/STD/Util/CSTDJobUtil.cs` |
| Scheduler job | `Interface<X>From<A>To<B>Job`; some omit `Job` | `BatchScheduler/NSPJob/Job/InterfaceCalendarFromSurrToNSPJob.cs` |
| Stored procedure | `Sp_` or `SP_` + screen/interface ID + action; casing is mixed | `SP_XD10_SUBMIT_ASN`, `Sp_ASN03_SubmitASN` |
| Table prefix | `TB_M_` master, `TB_R_` transaction, `TB_T_` temporary, `TB_S_` staging, `TB_H_` history, `TB_L_` log (meanings ASSUMED from usage) | `TB_R_LOG_H` |
| Screen / interface ID | area letters + two digits | `ASN03`, `XD10`, `GR02`, `OD01` |
| Message ID | `MNSP` + area + number + type `I`, `W`, `E` or `C` | `MNSPSTD101E` |
| Talend job | `NSP_<ID>_<Source>To<Target>`; one uses lowercase `to`, one has no ID | `NSP_GR03_NSPToIPPCS` |

## Web (`Web/NSP`)

### Structure per screen

| Layer | Folder |
|---|---|
| Controller | `Web/NSP/Controllers/` + module |
| Model, search model, repository | `Web/NSP/Models/` + module + screen |
| SQL | `Web/NSP/SQL/` + module + screen |
| Views | `Web/NSP/Views/` + module + screen |

- Controllers derive from `BaseController` (`Web/NSP/Controllers/Common/BaseController.cs`), use `[RoutePrefix]` and `[Route]`, and set the title and Referer check in `Startup()`. A few system controllers derive from plain `Controller`; do not copy that.
- Repositories get a context from `DatabaseManager.Instance.GetContext()` and close it in `finally`.
- The first argument of `db.Fetch`, `db.Execute` and `db.SingleOrDefault` is a **SQL key**: `"Master/X/Search"` resolves to the file `SQL/Master/X/Search.sql`.
- In those files `@NAME` is a bound parameter and `@@name` is an escaped local T-SQL variable (PetaPoco). Write `@@@FETCH_STATUS` for `@@FETCH_STATUS`.
- Paging: `CurrentPage` and `RowsPerPage` become `RowStart` and `PageSize`; views read `ViewData["Header"]` and `ViewData["Paging"]`.

### Filters on POST actions

- Current standard: `[HttpPost]`, `[ValidateJsonAntiForgeryToken]`, `[ValidateExtraPayload]`. Older screens apply them inconsistently.
- `[SanitizeInput]` is also present by convention, but it has no effect in MVC. See `SECURITY.md`.

### Results and errors

- User-facing text comes from `TB_M_MESSAGE` through `MessageRepository.Instance.getTextMessage(id, args)`. Do not hard-code messages.
- Save operations return `"SUCCESS"` or the error text.
- Older code returns `ex.Message` to the user. Newer code logs with NLog and returns a generic message: use the newer form.
- Screens with exclusive processing use `Web/NSP/Models/Common/LockProcess.cs`. Release the lock on every path.

## Batch (`Batch/`)

- A job extends `CSTDBaseReport` and has a DTO. Several jobs keep SQL in iBATIS maps under `Batch/NSPBatch/Resources/SqlMapping/`; others use ADO.NET in code.
- Start from a recent job (`CrossDockPartMasterUploadMain`, `CrossDockPartDestinationMappingUploadMain`, `CrossDockPartMasterDADCalculationMain`). They use parameterized SQL and separate business errors from system errors.
- A new job also needs a `TB_M_BATCH` row. Example: `Database/EA021_ODB/dbo/Data/Seed_CrossDockPartMasterUploadBatch.sql`.
- Parameters arrive joined by `#:#`: batch ID, user ID, process ID, main parameter, company. Keep the order.
- Errors: catch at the top level, write a detail log, then set the header status. The queue status does not show failure (see `KNOWN_ISSUES.md`).

## Scheduler (`BatchScheduler/NSPJob`)

- A job implements `IRecurringJob`, usually with `[SkipConcurrentExecution]` and `[SkipWhenPreviousJobIsRunning]`, and is registered in `BatchScheduler/NSPJob/JobConfig.json`.
- Flow: `Execute`, then `ProcessData`. Throw `JobFailedException` when the success flag is false, so Hangfire shows the failure.
- SQL is in `BatchScheduler/NSPJob/Sql/` + job folder, read with `File.ReadAllText` and run with Dapper.
- Paths are built with backslashes and rely on a case-insensitive file system. Keep the file name casing equal to the code.

## Logging

| Component | Technical log | Process log |
|---|---|---|
| Web | NLog: `LogManager.GetCurrentClassLogger()`; output `ErrorLog/logfile.txt` (`Web/NSP/NLog.config`) | `TB_R_LOG_H`, `TB_R_LOG_D` |
| Batch | log4net: `LogManager.GetLogger(typeof(X))` (`Batch/NSPBatch/app.config`) | same tables |
| Scheduler | Serilog and the Hangfire console, `Log.Info(context, ...)` | same tables through `DBLogger` |
| T-SQL | none | `Sp_Common_LogWriteHeader`, `Sp_Common_LogWriteDetail`, `Sp_Common_LogWriteFinish` |

- Header status: `4` in progress, `0` success, `1` or `2` error.
- Write a success message after the action succeeds. Some existing jobs write it before.

## SQL (`Database/` and SQL files)

- **Reference pattern** (XD02, XD03, XD05, XD09, XD10, XD11, ASN02): `XACT_ABORT ON`, TRY/CATCH, one transaction, rollback in CATCH. Several use `sys.sp_getapplock`. Batch procedures rethrow with `THROW`; screen procedures return a code or message (XD11 also rethrows unexpected errors).
- **Legacy pattern** (uploads): TRY/CATCH without a transaction, with a `TB_T_LOCK` row and process log. Do not use it for new multi-statement writes.
- Use bound parameters. Existing dynamic SQL (Lookup, Report Painter, NQC save, archiving) is not a pattern to copy.
- Project files need plain `CREATE`; `CREATE OR ALTER` appears only in deployment scripts.
- Give every `VARCHAR` a length. Compare nulls with `IS NULL`. Avoid global `##` temp tables.
- Some files are UTF-16. Preserve the encoding when editing.

## Talend

- Edit in Talend Studio 7.3.1. The `.item` files are design sources; `Talend/workspace/NSP/poms` and `Talend/workspace/.Java` are generated.
- Connection settings are context parameters, for example `NSP_DB_Password`. Contexts are DEV, QAS and PRD; only DEV holds values. Never type a value into a component.

## Dependency management

- `packages.config` in Web and Batch, `PackageReference` in BatchScheduler. No lock files and no central version file.
- TDK DLLs are referenced by HintPath from `Web/NSP/Tdk-Lib/`.
- See `DEPENDENCIES.md` before touching any version.

## Formatting

- C#: Allman braces and 4 spaces. Some files use tabs, for example the NQC controllers and NQC batch jobs. Keep the style of the file.
- No repository-level `.editorconfig` or formatter configuration exists. Do not reformat files.
- Comments mix English and Indonesian. Use English for new comments (ASSUMED preference; confirm with the team).
- Preserve existing line endings, BOM and encoding.

## Do / Don't for agents

| Do | Don't |
|---|---|
| Follow the TDK pattern: controller, repository, SQL file | Introduce an ORM, a DI container or a new data access style |
| Add each new file to the `.csproj` or `.sqlproj` | Assume wildcards; only the SDK-style BatchScheduler projects have them |
| Stay on the current target frameworks and a C# 7.3 level in .NET Framework projects (ASSUMED limit) | Use newer language features there; CI builds with MSBuild 15 |
| Bind parameters in new SQL | Concatenate values into SQL, or rewrite old SQL without a request |
| Keep column names, including typos such as `CRETAED_BY` | Rename columns, batch classes, SQL keys or message IDs |
| Copy the newest similar screen or job | Copy `BatchTemplateMain`, `SampleJob` or commented-out code as if it were live |
| Search both `Batch/` and `BatchScheduler/` before changing shared behavior | Assume one copy; transfer posting and some helpers exist twice |
