# Architecture

Statements are VERIFIED by static reading unless labelled. Labels are defined in `README.md`. Record-level flows are in `DATA_FLOW.md`; file lookup is in `CODE_MAP.md`.

## System architecture

```mermaid
flowchart LR
    USER([TMMIN / supplier user]) --> WEB[Web<br/>ASP.NET MVC 5]
    WEB --> NSP[(EA021_DB<br/>main)]
    WEB -->|login| SC[(Security Center)]
    WEB -->|enqueue| ODB[(EA021_ODB<br/>batch queue)]
    ODB -->|poll| SVC[BatchService<br/>+ BatchHandler]
    SVC -->|launch EXE| NB[NSPBatch]
    NB --> NSP
    SCH[NSPJob<br/>Hangfire] --> NSP
    SCH --> HF[(Hangfire storage)]
    DASH[NSPJobDashboard] --> HF
    TAL[Talend jobs] <--> NSP
    SCH <--> SURR[(Surrounding<br/>Oracle)]
    SCH -->|FTP| ADM[ADM]
    SCH -->|HTTP| IFAST[IFAST]
    NB <--> EXT[IFAST / SPEX / IPPCS<br/>Surrounding / NQC Bridge]
    TAL <--> EXT2[IPPCS / SPEX<br/>IFAST / Surrounding]
```

Key points:

- Components share **databases**, not code. A schema or procedure change can affect Web, Batch, Scheduler and Talend at once, so search all of them.
- The database is an integration surface: staging tables (`TB_T_*`, `TB_S_*`, `TB_H_STG_*`) and flag columns (`SEND_*_FLAG`, `STATUS`) carry state between jobs.
- `Batch/` and `BatchScheduler/` are independent platforms. The first runs user requests; the second runs cron schedules.
- The scheduler is the only NSP cron platform found in the repo. Talend has no schedule here (UNVERIFIED).

## Batch queue sequence

```mermaid
sequenceDiagram
    participant W as Web BaseController
    participant N as EA021_DB
    participant O as EA021_ODB
    participant D as BatchService daemon
    participant B as NSPBatch.exe
    W->>N: open process log (TB_R_LOG_H)
    W->>O: insert TB_R_BATCH_QUEUE
    D->>O: poll, join TB_M_BATCH for SHELL
    D->>B: run shell with split parameters
    D->>O: move row to TB_L_BATCH_STATUS_LOG
    B->>N: work, TB_R_LOG_D, final status
```

- `PARAMETER` is `batchId#:#userId#:#processId#:#parameter#:#company#:#`. The first token selects the class `<batchId>Main`.
- The queue row's `BATCH_ID` holds the **screen/controller name**, not the batch that runs. The actual batch is the first `PARAMETER` token.
- The shell path, concurrency flag and priority come from `TB_M_BATCH` rows. Live values are UNVERIFIED.
- `TB_L_BATCH_STATUS_LOG` always records success. Use `TB_R_LOG_H.PROCESS_STS` to judge the result.
- Relevant files: `Web/NSP/SQL/Common/ODB/Queue.sql`, `Batch/Common/STD/DAO/CSTDBatchDAO.cs`, `Batch/BatchHandler/CED/Handler/CSTDBatchHandler.cs`.

## Application layers

### Web (`Web/NSP/`)

| Layer | Location | Notes |
|---|---|---|
| View | `Web/NSP/Views/` | Razor plus jQuery AJAX; partials start with `_` |
| Controller | `Web/NSP/Controllers/` | One per screen, inherits `BaseController` |
| Repository | `Web/NSP/Models/` | Singleton beside its model classes; no service layer, no DI |
| Query | `Web/NSP/SQL/` | `"A/B/C"` resolves to `SQL/A/B/C.sql` |
| Stored procedure | `Database/EA021_DB/dbo/Stored Procedures/` | Holds the logic of the newer XD screens |

- A request passes through the global filters in `Web/NSP/Global.asax.cs`, the screen's `Startup()` Referer check, action attributes, then the repository.
- Older screens return partial views. Newer XD10/XD11 screens return JSON `{ ok, messageId, message, data }`.
- Heavy work and Excel parsing are queued. Web only stores the uploaded file and enqueues a batch.

### Batch (`Batch/`)

| Layer | Location | Notes |
|---|---|---|
| Service host | `Batch/BatchService/` | Starts the polling thread |
| Handler | `Batch/BatchHandler/` | Runs the configured shell |
| Job | `Batch/NSPBatch/` | `<BatchId>Main : CSTDBaseReport`, found by reflection |
| Statement | `Batch/NSPBatch/Resources/SqlMapping/` | iBATIS XML; StockInquiry uses `.sql` files instead |
| Shared library | `Batch/Common/STD/` | Mapper, DB utility, process log, system master |

BatchService and NSPBatch have no project reference. The only link is the shell path in `TB_M_BATCH`.

### Scheduler (`BatchScheduler/`)

| Layer | Location | Notes |
|---|---|---|
| Host | `BatchScheduler/NSPJob/Program.cs` | Hangfire server and dashboard in a Windows Service |
| Schedule | `BatchScheduler/NSPJob/JobConfig.json` | Cron, time zone, queue per job |
| Job | `BatchScheduler/NSPJob/Job/` | Read source, bulk copy to temp or staging, run SQL or a procedure |
| Query | `BatchScheduler/NSPJob/Sql/` | One folder per job, read at runtime |
| Logging | `BatchScheduler/NSPJob/Common/DBLogger.cs` | Writes `TB_R_LOG_H` / `TB_R_LOG_D` |

### Database and Talend

- `Database/EA021_DB/` is the SSDT main schema. Some live objects exist only as loose files outside the project. 14 procedures called by code (8 Web, 4 Batch, 2 Scheduler) have no definition in the repo. See `DATABASE.md`.
- Talend jobs are DB-to-DB: open connections, read, write the target, update the source flag, commit target then source. No parent job calls another.

## Module responsibilities

| Module | Owns | Does not own |
|---|---|---|
| Web | Screens, input validation, downloads, enqueueing | Excel parsing, long calculations, cron |
| BatchService / BatchHandler | Polling, concurrency, launching | Business logic, final business status |
| NSPBatch | Uploads, NQC, DAD, reports, transfer posting on demand | Scheduling |
| Batch/Common | Shared batch infrastructure | Job-specific rules |
| NSPJob | Timed interfaces with Surrounding, ADM, IFAST; archiving | User-triggered work |
| NSPJobDashboard | Second Hangfire UI | Registering or running jobs |
| EA021_DB | Business data, procedures, messages, process log | Queue state |
| EA021_ODB | Batch registry, queue, run history | Business data |
| Talend | Replication with IPPCS, SPEX, IFAST, Surrounding | User interaction |

## Component relationships

| From | To | Link |
|---|---|---|
| Web | NSPBatch | Queue row in `EA021_ODB`; uploaded file in a shared folder set in `TB_M_SYSTEM` |
| NSPBatch, NSPJob | Web | `TB_R_LOG_H/D`, shown in Log Monitoring |
| Web, NSPBatch | Database | `SP_XD02`, `SP_XD03`, `SP_XD05` through batch; `SP_XD09` to `SP_XD11` through Web |
| StockInquiry batch, TPS02 job | IFAST | Two separate implementations of transfer posting whose SQL differs |
| Part master (Web, MD02) | Talend PM01 to PM03 | `SEND_TO_*` flags on `TB_M_PART_MASTER` |
| GRS01 job | Talend GR03, GR04 | `TB_R_DAILY_ORDER_MANIFEST.STATUS`; run order ASSUMED |
| Talend ActualDemandSummarySync | XD05 batch | `TB_R_ACTUAL_DEMAND_SUMMARY`; run order ASSUMED |
| BatchService | Batch/Common | Project reference, but CI does not redeploy the service when only `Batch/Common` changes |

## Design patterns

| Pattern | Where | Status |
|---|---|---|
| Platform base controller | `Web/NSP/Controllers/Common/BaseController.cs` over TDK `PageController` | VERIFIED; `PageController` internals UNVERIFIED |
| Singleton repository, context closed in `finally` | `Web/NSP/Models/` | VERIFIED |
| SQL file per query, foldered per screen | `Web/NSP/SQL/`, `BatchScheduler/NSPJob/Sql/` | VERIFIED |
| Validation by action name | `Web/NSP/Common/Validation/CustomValidator.cs` | VERIFIED |
| Recursive view lookup | `Web/NSP/Common/App_Start/CustomViewEngine.cs` | VERIFIED |
| Reflection dispatch by naming convention | `Batch/NSPBatch/Program.cs` | VERIFIED |
| Template base class for batches | `Batch/Common/STD/Base/CSTDBaseReport.cs` | VERIFIED |
| Database-backed work queue | `Database/EA021_ODB/dbo/Tables/` | VERIFIED |
| Config-driven Excel upload to staging, then procedure | `Batch/NSPBatch/Common/Upload/XLSXUploadProcessor.cs` | VERIFIED |
| Overlap guard on scheduled jobs | `BatchScheduler/NSPJob/Common/SkipConcurrentExecutionAttribute.cs` | VERIFIED |
| Transactional procedure with `XACT_ABORT` and TRY/CATCH, often `sp_getapplock` | Newer XD and ASN02 procedures | VERIFIED; use as the model for new SQL |
| Staging tables as an outbox to GTOPAS / AP POLE | `TB_H_STG_*` with `SYNC_STATUS` | ASSUMED; no sender found |

## Architectural constraints

- **Closed platform:** Web depends on `Toyota.Common.*` binaries in `Web/NSP/Tdk-Lib/`. Login, session, menu and DB context behavior cannot be changed or fully verified here.
- **Windows only:** IIS for Web; Windows Services for BatchService and NSPJob; `\` paths in code.
- **Mixed runtimes:** .NET Framework 4.8 and 4.7.2, .NET 6 and Java 1.8. Code cannot be shared freely; some utilities are duplicated on purpose or by history (ASSUMED).
- **No distributed transactions:** cross-database jobs commit one database after another. Partial success and resend are possible.
- **Shared staging tables:** several uploads clear whole `TB_T_*` tables or use global `##` temp tables, so parallel runs can interfere.
- **Global locks:** `TB_T_LOCK` serializes some Web and batch operations across all users; rows can be left behind.
- **Weak server-side authorization:** `IgnoreAuthorization = true` and a Referer check. See `SECURITY.md`.
- **Explicit project includes:** Web, Batch and SSDT files must be listed in their project files.
- **No automated regression tests:** changes to shared procedures or `Batch/Common` need a manual impact review.
- **Deploy on push:** a push to `master` deploys changed Web, `EA021_DB`, batch and scheduler components with no approval gate in the pipeline file.

Known defects behind these constraints are listed in `KNOWN_ISSUES.md`.
