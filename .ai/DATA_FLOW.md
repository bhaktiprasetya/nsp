# DATA_FLOW - how requests and data move through NSP

File lookup is in [CODE_MAP.md](CODE_MAP.md); rules in [BUSINESS_RULES.md](BUSINESS_RULES.md); schema in [DATABASE.md](DATABASE.md).
Marks: **VERIFIED** = read in code or job files. **ASSUMED** = inferred, usually run order or runtime behaviour. "SURR" = Surrounding system (Oracle).

## System context

| From | To | Mechanism | Section |
|---|---|---|---|
| Browser | Web | HTTP / jQuery AJAX | 1 |
| Web | NSP DB | PetaPoco SQL files and procedures | 1, 2 |
| Web | Batch | Row in `TB_R_BATCH_QUEUE` (EA021_ODB) + file in the upload directory | 3 |
| Scheduler | SURR, ADM, IFAST | Oracle DB, FTP, HTTP | 4, 5 |
| Talend | IPPCS, SPEX, IFAST, SURR | Direct DB | 6 |

The components never call each other directly. They meet only in shared tables, the queue and files.

## 1. Web request handling

1. **Routing.** `Web/NSP/Common/App_Start/RouteConfig.cs`: attribute routes first, then `{controller}/{action}/{id}`.
2. **Global filters**, registered in `Startup` of `Web/NSP/Global.asax.cs`: `AntiSessionFixationAttribute`, `ExceptionHandlerAttribute`, `CustomFilterAttribute` (security headers).
3. **Base controller.** Screens derive from `BaseController` (`Web/NSP/Controllers/Common/BaseController.cs`), which derives from the closed-source TDK `PageController`. The platform handles authentication and keeps the user in session (`Lookup.Get<User>()`). Authorization is switched off (`IgnoreAuthorization = true`).
4. **Screen check.** Each screen's `Startup()` sets the title and calls `FunctionIDRepository.CheckValidUrl` with the Referer. An invalid Referer throws `RefererException`.
5. **Action.** POST actions normally carry `[ValidateJsonAntiForgeryToken]` and `[ValidateExtraPayload]`. Model rules run through `CustomModelValidatorProvider` (`Web/NSP/Common/Validation/CustomValidator.cs`).
6. **Repository.** `XxxRepository.Instance.Method()` opens `DatabaseManager.Instance.GetContext()` (default connection `NSP`), calls `db.Fetch` / `SingleOrDefault` / `Execute` with an SQL key, and closes the context.
7. **SQL.** Key `ASN/ChangeOrderNumber/Search` resolves to `Web/NSP/SQL/ASN/ChangeOrderNumber/Search.sql`. The file holds a query or an `EXEC` of a procedure.
8. **Response.** Older screens return partial views or `ShowInfoMessages` / `ShowErrorMessages` (HTTP 400 + `_MessagePanel`). XD10 and XD11 return JSON `{ ok, messageId, message, data }`. Texts come from `TB_M_MESSAGE`.

**Login:** `OtpController.Auth` checks the Referer, runs `AjaxLogin` (platform check against the `SecurityCenter` DB), then `LoginRepository.CheckLockLogin`. Success returns the `/Home` URL. The order means credentials are checked before the lockout; see [KNOWN_ISSUES.md](KNOWN_ISSUES.md).

**Errors:** unhandled exceptions reach `ExceptionHandlerAttribute.OnException`, which logs with NLog to `ErrorLog/logfile.txt` under the site root and returns:

| Case | Result |
|---|---|
| `RefererException` | HTTP 400, `Error.cshtml` partial |
| AJAX request | HTTP 400, `_MessagePanel.cshtml` with the exception message |
| Other request | HTTP 500, `Error.cshtml` |
| XD10, XD11 | Own `OnException` in `AsnCrossDockCreationController` and `ChangeOrderNumberController`: NLog, then JSON with a generic message ID for AJAX calls |

Many older actions catch exceptions themselves and return `ex.Message`, so nothing reaches the NLog file.

## 2. Core transaction flows

### 2.1 ASN creation and submit (ASN03) - VERIFIED

```mermaid
sequenceDiagram
    participant U as User
    participant C as DeliveryNoteCreationController
    participant L as LockProcess (TB_T_LOCK)
    participant R as DeliveryNoteCreationRepository
    participant DB as NSP DB
    U->>C: SubmitSubmanifest (selected PO lines)
    C->>L: CheckLock, RegisterLock
    C->>R: SubmitSubmanifest
    R->>DB: SubmanifestSubmit.sql inserts TB_T_ASN
    C->>L: ReleaseLock
    U->>C: SaveEditASN (qty, case no, date, route, RIT)
    C->>R: IsCaseNoCantbeUsed, SaveAdd
    R->>DB: ASNSaveEdit.sql validates and updates TB_T_ASN
    U->>C: SubmitASN
    C->>L: CheckLock, RegisterLock
    C->>R: SubmitASN
    R->>DB: Sp_ASN03_SubmitASN
    DB-->>C: SUCCESS or error text
    C->>L: ReleaseLock
    C-->>U: _MessagePanel
```

- `Sp_ASN03_SubmitASN` reads `TB_T_ASN`, inserts `TB_R_DAILY_ORDER_MANIFEST` and `TB_R_DAILY_ORDER_PART`, reduces the remaining quantity in `TB_R_PRA_DAILY_ORDER_PART`, then truncates `TB_T_ASN`.
- NOTE: the procedure has no transaction and handles every user's rows. The `TB_T_LOCK` row is what serialises it. See KNOWN_ISSUES.md.
- Alternative input: `Upload` queues batch ASN04, which loads `TB_T_ASN` from Excel (section 5).
- Documents: ASN Inquiry `Generate` runs Telerik layouts through `ReportUtil.CreateReport` with `Sp_ASN07_GenerateDeliveryNote` and `Sp_ASN08_GenerateSupplierManifest`.
- Next step: scheduler job ASN10 sends unsent ASNs to SURR `TB_R_SUPPLIER_ASN` and sets `SEND_ASN_FLAG`.

### 2.2 Order to goods receipt to ADM and IPPCS

Each step is VERIFIED on its own. The order across schedulers is ASSUMED.

```mermaid
sequenceDiagram
    participant S as SURR (Oracle)
    participant J as NSPJob
    participant DB as NSP DB
    participant A as ADM (FTP)
    participant T as Talend
    participant I as IPPCS
    J->>S: OD01 read PO and kanban
    J->>DB: TB_T_B03, TB_T_B16, then SP_OD0S1
    J->>A: OD02 order TXT and CTF
    Note over DB: ASN created in web (2.1)
    J->>S: ASN10 write TB_R_SUPPLIER_ASN
    J->>S: GRS01 read receiving update
    J->>DB: TB_T_H0204, then SP_GR01_UpdateGRStatus
    J->>A: GR02 receipt TXT and CTF
    T->>I: GR03 send STATUS 2, NSP becomes 3
    I->>T: GR04 receive flags 4 to 7
    T->>DB: update TB_R_DAILY_ORDER_MANIFEST.STATUS
```

- **OD01** `InterfaceOrderFromSurrToNSPJob`: staging `TB_T_B03_PO_DOMESTIC`, `TB_T_B16_KANBAN_FILE` -> `SP_OD0S1_INTERFACE_DATA_FINAL_ORDER`. That procedure is only a stub in the repo, so the staging-to-`TB_R_PRA_DAILY_ORDER_*` logic is **UNVERIFIED**.
- **OD03** `InterfaceDDDFromSurrToNSPJob` later adjusts quantities in `TB_R_PRA_DAILY_ORDER_PART`, `_MANIFEST` and `_KANBAN`.
- **GRS01** `InterfaceStatusGRFromSurroundingToNSPJob`: `ExecSPGR01` calls `SP_GR01_UpdateGRStatus`, which sets STATUS 1 (partial) or 2 (complete) on ASN and PO tables.
- **GR02** `InterfaceGRFromNSPToADMJob`: `DoProcessTxt` and `DoProcessCTF`; sets `SEND_GR_ADM_FLAG`. It filters by `TB_M_SYSTEM` `SEND_GR_TO_ADM`.
- **BN01** `InterfaceUpdateBinningStatusFromSurrToNSPJob`: binning status through `SP_BN01_UPDATE_BINNING_STATUS` (not in `Database/`).
- The business meaning of STATUS 4 to 7 is UNKNOWN.

### 2.3 Cross dock: demand to ASN (XD)

| Step | Component | Data | Mark |
|---|---|---|---|
| 1. Demand sync | Talend `ActualDemandSummarySync` | SURR -> `TB_R_ACTUAL_DEMAND_SUMMARY` | VERIFIED |
| 2. Part and destination master | `CrossDockPartMasterController` `SavePart`, `SaveDestination`; batches XD02, XD03 | `TB_M_PART_CANDIDATE`, `TB_M_PART_CANDIDATE_DEST`, history, `TB_H_STG_*` | VERIFIED |
| 3. DAD calculation | `CalcDAD` -> batch XD05 -> `SP_XD05_Batch_DADVolumeCalculation` | Source period -> next period; `TB_R_PART_MAD_RESULT` and masters | VERIFIED |
| 4. Send master changes | none in repo | `TB_H_STG_APPOLE_EXPORT`, `TB_H_STG_APPOLE_KANBAN`, `TB_H_STG_GTOPAS` | sender UNKNOWN |
| 5. Map orders to PO | `AsnCrossDockCreationController.ReMap` -> `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | `TB_R_H0253_ORDER_CONTROL_PRE` + PO + label pool -> `TB_R_INSTRUCTION_H/_D` | VERIFIED; loader of `TB_R_H0253` UNKNOWN |
| 6. Replace cancelled order | `ChangeOrderNumberController.Change` -> `SP_XD11_CHANGE` | Replacement columns in `TB_R_INSTRUCTION_D` | VERIFIED |
| 7. Hold, check, label | `HoldPart`, `HoldCase`, `CreateAsn`, `GenerateCaseLabel` | `SP_XD10_*` | VERIFIED |
| 8. Submit ASN | `SubmitAsn` -> `SP_XD10_SUBMIT_ASN` | `TB_R_DAILY_ORDER_MANIFEST/_PART`, PO balance, label pool | VERIFIED |

- `SP_XD10_SUBMIT_ASN`, `SP_XD09_*` and `SP_XD11_CHANGE` use `sp_getapplock`, `XACT_ABORT` and one transaction. This is the reference pattern, unlike ASN03.
- `CreateAsn` only validates; nothing is written until `SubmitAsn`. An XD ASN uses the same tables as 2.2, but it is written with `SEND_ASN_FLAG = 'M'`, which ASN10 does not select (KI-28). How it reaches SURR is UNKNOWN.

## 3. On-demand batch flow (web -> queue -> batch)

```mermaid
flowchart LR
    A[Screen action] -->|1 StartLog| LOG[(TB_R_LOG_H / D)]
    A -->|2 RegisterQueue| Q[(ODB TB_R_BATCH_QUEUE)]
    D[BatchService CSTDBatchDaemon.run] -->|3 poll, join TB_M_BATCH| Q
    D -->|4 CSTDBatchHandler.ExecuteHandler| E[NSPBatch.exe]
    D -->|5 move row| H[(ODB TB_L_BATCH_STATUS_LOG)]
    E -->|6 IdMain.ExecuteReport| SP[(Staging table, procedure)]
    E -->|7 detail and status| LOG
    M[Log Monitoring] --> LOG
```

1. `BaseController.RegisterODB` calls `LogMonitoringRepository.StartLog` to get a process ID, then writes "waiting" log lines.
2. `ODBRepository.RegisterQueue` runs `Web/NSP/SQL/Common/ODB/Queue.sql` on the `ODB` connection:
   - `QUEUE_NO` = process ID.
   - `BATCH_ID` = **web controller name**, not the batch name. TM01, TM02 and Cross Dock put the batch name there; report painter uses `RegisterODBInvoice`, which also stores the batch name.
   - `PARAMETER` = `batchId#:#user#:#processId#:#parameter#:#company#:#`. The first token selects the class.
3. `CSTDBatchDaemon` joins the queue to `TB_M_BATCH` for shell path, priority and concurrency flag. A missing `TB_M_BATCH` row for the `BATCH_ID` value means the item never runs.
4. The daemon starts a thread with `CSTDBatchHandler.Run` -> `ExecuteHandler` -> `CSTDJobUtil.RunProcess`, then calls `CSTDBatchDAO.MoveQueueToHistory`.
5. `Batch/NSPBatch/Program.cs` finds `<batchId>Main` by reflection and calls `ExecuteReport`. An unknown batch ID is only written to log4net.
6. The class logs through `CSTDDBLogUtil` and sets `PROCESS_STS`: 0 success, 1 business error, 2 system error, 3 no data, 4 in progress, 5 timeout.

> **NOTE:** `TB_L_BATCH_STATUS_LOG` always receives "Completed Successfully", even when the shell fails to start or the batch fails. The exit code is read but not used (KI-01). Judge success only by `TB_R_LOG_H.PROCESS_STS` and `TB_R_LOG_D`. See [KNOWN_ISSUES.md](KNOWN_ISSUES.md).

**Debug order:** Log Monitoring by process ID -> `TB_R_LOG_D` -> queue row (still queued means service down or no `TB_M_BATCH` row) -> log4net files on the batch host.

## 4. Scheduled job flow (NSPJob)

1. `BatchScheduler/NSPJob/Program.cs` loads `BatchScheduler/NSPJob/JobConfig.json` with `UseRecurringJob`. Hangfire stores state in SQL Server (`ConnectionStrings:Default`).
2. A job's `Execute` is guarded by `SkipConcurrentExecution` and `SkipWhenPreviousJobIsRunning`, then calls `ProcessData`.
3. Typical inbound `ProcessData`: `DBLogger.WriteLogHeader` -> read SURR (`GetData`, chunks) -> `WriteChunkData` (bulk copy to a `##` temp table) -> SQL file loads the `TB_T_*` staging table -> procedure or merge -> `DBLogger.WriteLogFinish`.
4. On failure the code logs details, rolls back where it can, and throws `JobFailedException`. Automatic retry is off: the next cron or a manual trigger runs it again.
5. **Monitoring:** Hangfire dashboard (NSPJob root, or `BatchScheduler/NSPJobDashboard/Program.cs` on the same storage) shows technical state. `TB_R_LOG_H`, user "Scheduler", shows business state. A Hangfire "Succeeded" job can still have failed: GR02 and OD02 finish with status 2 without throwing.

| Time (SE Asia) | Jobs |
|---|---|
| 01:30 - 03:30 | MD01, MD02 + MD05, MD04, FR01 (day 15 to 31) |
| 04:00 - 05:30 | GRS01, OD01 + BN01, OD02 |
| 06:30 - 07:30 | GR02 + OD03, TPS02 (day 1) |
| Hourly | ASN10 (minute 55, 05 to 01), CO01 (01 to 23) |
| 23:30 | CM01 |

Order between jobs depends only on these times; no job waits for another.

## 5. Files, FTP and Excel

### Excel upload (all upload screens) - VERIFIED

1. The screen's `Upload` action checks the extension, saves `<name>_<timestamp>.xlsx` to the directory in `TB_M_SYSTEM` `COMMON` / `UPLOAD_DIR`, and calls `RegisterODB` with the full path. Web and batch host must see the same path.
2. The batch opens the path (`reportParameters[3]`) and runs `XlsxUploadProcessor.Upload`, which maps columns using `TB_M_UPLOAD_CONFIG_H/_D` and fills the `TB_T_*` table. XD02 and XD03 build the mapping in code.
3. A procedure validates the staging rows and moves them on.

| Upload | Staging | Procedure | Final or next table |
|---|---|---|---|
| ASN04 | `TB_T_ASN_UPLOAD` | `SP_ASN04_SubManifest_Upload` | `TB_T_ASN`, then SubmitASN |
| MD03 | `TB_T_PART_UPLOAD` | `SP_MD03_PartMasterMaintenance_Upload` | `TB_T_PART_MASTER`, then web `Submit` merges into `TB_M_PART_MASTER` |
| XD02 / XD03 | `TB_T_PART_CANDIDATE` / `TB_T_PART_CANDIDATE_DEST` | `SP_XD02_*` / `SP_XD03_*` | candidate masters |
| FR03 | `TB_T_FORECAST_UPLOAD` | `SP_FR03_ForecastMaintenance_Data` | `TB_T_FORECAST` (ASSUMED; procedure not in repo) |
| TM01 / TM02 | `TB_T_DRIVER_DATA` / `TB_T_ORDER_ASSIGNMENT` | `TM01_Upload` / `TM02_Upload` | `TB_R_DRIVER_DATA` / `TB_R_ORDER_ASSIGNMENT` |
| NQC01 / NQC06 | `TB_T_PROD_SCHEDULE` / `TB_T_CHILD_UPLOAD` | `sp_ProductionSchedule_Upload` / `sp_NQCChildPart_Upload` | `TB_R_PRODUCTION_SCHEDULE` / NQC, NCS, LPOP |

NOTE: most uploads continue after a failed row insert; XD02 and XD03 compare the loaded row count and fail instead.

### Downloads

- Grid to Excel: `BaseController.Download` streams from an SQL key, or `NPOIWriter`. Nothing is stored on disk.
- PDF: Telerik (`ReportUtil`) or iTextSharp (XD10 labels).
- Report painter (0403): batch writes xlsx to `0403` / `PATH_DOWNLOAD`; `FileController.DownloadExcel` returns it and deletes it.

### Outbound files and API

| Flow | Producer | Path |
|---|---|---|
| GR02, OD02 -> ADM | `DoProcessTxt` / `DoProcessCTF`: procedure returns text lines -> temp file -> `UploadFileToFTPAsync` | FTP target and folder from `TB_M_INTERFACE_FILE` |
| TPS02 -> IFAST | Batch `StockInquiryMain`, job `TransferPostingToIFASTJob`: `TB_R_STOCK` -> `TB_R_TRANSFER_POSTING` -> zipped CSV | HTTP multipart; base URL also from `TB_M_INTERFACE_FILE` |
| NQC05 -> NQC Bridge | Batch `NQCInterfacingNQCBridgeMain` | xlsx by FTP, then log and queue rows in the Datahub DB |

## 6. Talend ETL flow

Typical job: Prejob opens connections -> read source -> write target or temp tables -> update the source "sent" flag -> commit target, then source -> Postjob closes. The two commits are not atomic. No schedule exists in the repo.

| Job | Reads (written by) | Writes (read by) | Link status |
|---|---|---|---|
| ActualDemandSummarySync | SURR demand | `TB_R_ACTUAL_DEMAND_SUMMARY` (batch XD05) | VERIFIED tables, ASSUMED order |
| TPS01 | SURR shipping, binning | `TB_R_STOCK` (StockInquiry screen, TPS02) | VERIFIED tables, ASSUMED order |
| MF01 | `TB_T_H0252_PRELIMINARY_CAL` (job FR01) | `TB_T_FORECAST` (Forecast Inquiry), IPPCS | VERIFIED tables, ASSUMED order |
| GR03 | `TB_R_DAILY_ORDER_*` STATUS 2 (job GRS01) | IPPCS; STATUS 3 | VERIFIED tables, ASSUMED order |
| GR04 | IPPCS receive flag | `TB_R_DAILY_ORDER_MANIFEST.STATUS` (ASN Inquiry) | VERIFIED tables, ASSUMED order |
| PM01, PM02, PM03 | `TB_M_PART_MASTER` (job MD02, Part Master screen) | IPPCS, SPEX, IFAST; send flags | VERIFIED |
| INV05, INV06, INV08 | SPEX | SURR | VERIFIED; NSP DB not involved |
| RC01, RC02, RC03 | SURR | SPEX | VERIFIED; NSP DB not involved |

- Web and batch code never call Talend. Part Master `Submit` (upload merge, `Submit.sql`) clears the send flags when the staged row has a package type, kanban or re-export value, so the next PM01 to PM03 run resends the part.
- NQC02 also writes `TB_R_LPOP_H` in IPPCS, as MF01 does. Check both when changing that data.

## 7. Error handling and logging summary

| Component | Mechanism | Technical log | Business log |
|---|---|---|---|
| Web | `ExceptionHandlerAttribute`; XD10 and XD11 override `OnException` | NLog, `ErrorLog/logfile.txt` | `TB_R_LOG_H/_D` when a process ID is opened |
| BatchService | catch and log; always "Completed Successfully" | log4net, `Batch/Common/Resources/Log4NetConfig/Log4net.xml` | `TB_L_BATCH_STATUS_LOG` (do not trust the result text) |
| NSPBatch | catch in `ExecuteReport` and `Main`; no failure exit code is set | log4net, `Batch/NSPBatch/app.config` | `CSTDDBLogUtil` -> `TB_R_LOG_H/_D` |
| NSPJob | catch, rollback, `JobFailedException` | Serilog file + Hangfire console | `DBLogger` -> `TB_R_LOG_H/_D` |
| Procedures, newer (XD, ASN02) | TRY/CATCH, transaction, `THROW` or result code | - | Batch procedures write `TB_R_LOG_D` |
| Procedures, older | TRY/CATCH without transaction, `RESULT` / `ERR_FLAG`; GR02 and OD02 only `PRINT` | - | `Sp_Common_LogWriteDetail`, `Sp_Common_LogWriteFinish` |
| Talend | rollback on component error, `tLogRow` | Talend console | none found |

Message texts and IDs come from `TB_M_MESSAGE`. The process ID links the web message, queue row, batch arguments and log rows.
