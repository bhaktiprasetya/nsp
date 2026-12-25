# Database

Schema, procedures and access patterns, from static reading of `Database/` and its callers. Nothing was built, executed or connected to. Rules: `BUSINESS_RULES.md`. Movement between systems: `DATA_FLOW.md`. Defects: `KNOWN_ISSUES.md`. Change steps: `workflows/DATABASE_CHANGE.md`.

Unlabelled statements are VERIFIED in files. **[NP]** = the file exists but is not in the `.sqlproj`, so a project publish does not deploy it.

## Technology and projects

T-SQL, schema `dbo`, SQL Server Data Tools projects in the solution `Database/EA021_DB.sln`. Oracle appears only as a remote system.

| Unit | Path | Target | Purpose |
|---|---|---|---|
| EA021_DB | `Database/EA021_DB/EA021_DB.sqlproj` | SQL Server 2016 (`Sql130`) | Main application database |
| EA021_ODB | `Database/EA021_ODB/EA021_ODB.sqlproj` | SQL Server 2016 (`Sql130`) | On-demand batch queue |
| GLOBAL_SC | `Database/GLOBAL_SC` | none | **Not a project**: four insert scripts for the shared Security Center database |

- Scripts name the deployed databases differently from the projects (for example `EA021_NSP_DB`). Check every `USE` statement before running a script.
- The projects are **not a complete schema**. See "Objects without DDL".

## Access layers

| Component | How SQL is called | SQL location | Connection key names (values never belong here) |
|---|---|---|---|
| Web | TDK database context, `Fetch`, `SingleOrDefault` and `Execute` with a file key such as `Common/Login/CheckLockLogin`. In these files `@NAME` is a parameter and `@@name` is an escaped local variable | `Web/NSP/SQL` | `NSP` (default), `ODB`, `SecurityCenter`, `ORACLE`. Code also asks for `SPEX`, `IPPCS`, `IFAST`, `RCS` and `EFAKTUR`, which the committed files do not define |
| Batch | iBATIS.NET XML maps; ADO.NET in NQC synchronization; Dapper in StockInquiry | `Batch/NSPBatch/Resources/SqlMapping`, `Batch/NSPBatch/Sql` | `db_*`, `bfw_db_*`, `spex_db_*`, `ifast_db_*`, `ippcs_db_*`, `surrounding_db_*` in `SystemConfig.xml` |
| Scheduler | Dapper and `SqlBulkCopy`; Oracle managed driver | `BatchScheduler/NSPJob/Sql` | `Default`, `NSP`, `DPV`, `OVS`, `DOM` under `ConnectionStrings` in `appsettings.json` |
| Talend | `tMSSql*` and `tOracle*` components | Inside the job files in `Talend/workspace/NSP/process/NSP` | Context groups `NSP_DB_*`, `SPEX_DB_*`, `IPPCS_DB_*`, `IFAST_DB_*`, `SURR_DB_*`; PM01 and TPS01 use their own names |

## Naming conventions seen

| Pattern | Use |
|---|---|
| `TB_M_`, `TB_R_`, `TB_T_` | Master, transaction, temporary or inbound staging |
| `TB_S_`, `TB_H_`, `TB_L_` | Outbound staging, history, log |
| `TB_x_H0nnn_*`, `TB_x_Bnn_*` | Copy of a Surrounding interface table |
| `_H` and `_D` suffix | Header and detail |
| `SP_` or `Sp_` + function code (ASN, GR, MD, OD, XD) | Procedure owned by that function |
| `Sp_Common_*` | Shared log, message, setting and lock procedures |
| `CREATED_BY`, `CREATED_DT`, `CHANGED_BY`, `CHANGED_DT` | Audit columns. `TB_M_SUPPLIER` has a misspelled `CRETAED_BY`; keep it |

The prefix meanings are ASSUMED from usage. Casing of `SP_` and `Sp_` is inconsistent.

## Tables

75 distinct tables: 72 in `Database/EA021_DB/dbo/Tables` and 3 in `Database/EA021_ODB/dbo/Tables`. The file name is the table name plus `.sql` unless noted. Three tables also have a second file ending in `_1`. Bold rows are domain headings.

| Table | Purpose |
|---|---|
| **Purchase order / preliminary order (PRA)** | |
| TB_R_PRA_DAILY_ORDER_MANIFEST | PO/manifest header with remaining and received quantity. PK MANIFEST_NO |
| TB_R_PRA_DAILY_ORDER_PART | PO lines, REMAIN_QTY balance. PK MANIFEST_NO, MANIFEST_ITEM |
| TB_R_PRA_DAILY_ORDER_KANBAN | Kanban serials per PO line. PK MANIFEST_NO, MANIFEST_ITEM, KANBAN_SERIAL_NO |
| TB_T_B03_PO_DOMESTIC | Inbound domestic PO staging. PK PO_NO, PO_ITEM_NO |
| TB_T_B16_KANBAN_FILE | Inbound kanban staging. PK PO_NO, PO_ITEM_NO, KANBAN_SERIAL_NO |
| TB_S_ORDER_PART_TO_ADM | Outbound order-part staging to ADM. PK PART_NO only |
| TB_T_ORDER_PART_TO_ADM_INTERFACE | Rendered text lines for the order interface file (STAGE, DATA) |
| **ASN / delivery** | |
| TB_R_DAILY_ORDER_MANIFEST | ASN / sub-manifest header, GR status, send flags. PK MANIFEST_NO, SUB_MANIFEST_NO |
| TB_R_DAILY_ORDER_PART | ASN lines by case. PK MANIFEST_NO, MANIFEST_ITEM, SUB_MANIFEST_NO, CASE_NO |
| TB_T_DAILY_ORDER_MANIFEST | Staging mirror of the header; no PK |
| TB_T_DAILY_ORDER_PART | Staging mirror of the part table; no PK |
| TB_T_DAILY_ORDER_MANIFEST_TALENT | SUB_MANIFEST_NO + STATUS staging written by Talend GR04 |
| TB_T_ASN | Working set submitted by ASN03 (no PROCESS_ID column) |
| TB_T_ASN_UPLOAD | Excel upload staging for ASN04 |
| TB_R_CASE_LABEL_LAST_SEQ | Case label pool. PK supplier, plant, INITIAL_PALLETIZE, CASE_LABEL_LAST_SEQ |
| TB_R_CASE_LABEL_POOL | Legacy pool, kept during migration to the table above |
| **Goods receipt / stock** | |
| TB_T_H0204_RECEIVING_UPDATE | Inbound receiving updates consumed by GR01 |
| TB_S_GR_TO_ADM | Outbound GR staging to ADM |
| TB_T_ORDER_TO_ADM_INTERFACE | Rendered text lines for the GR interface file |
| TB_M_RECEIVENO | Daily receive-number sequence (YEAR, MONTH, DAY, SEQ_NO) |
| TB_R_STOCK | Stock transactions from Surrounding (Talend TPS01). PK TRANSACTION_DT, MAT_NO, SLOC_CD |
| TB_R_TRANSFER_POSTING | Material transfer postings, SEND_TO_IFAST flag. PK PROCESS_ID, PROCESS_KEY |
| **Cross dock (XD)** | |
| TB_R_H0253_ORDER_CONTROL_PRE | Customer order control source, mapping/cancel/replacement flags. 8-column PK |
| TB_R_INSTRUCTION_H | Cross-dock instruction header. PK ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT |
| TB_R_INSTRUCTION_D | Order-to-PO-to-case allocation, incl. replacement columns |
| TB_M_PART_CANDIDATE | Cross-dock part master. PK PART_NO, PERIOD |
| TB_M_PART_CANDIDATE_DEST | Destination split per part. PK PART_NO, PERIOD, DEST_CODE, ORDER_TYPE |
| TB_T_PART_CANDIDATE | XD02 upload staging. PK PROCESS_ID, SEQ_NO |
| TB_T_PART_CANDIDATE_DEST | XD03 upload staging. PK PROCESS_ID, SEQ_NO |
| TB_H_PART_CANDIDATE | Field-level change history |
| TB_R_PART_MAD_RESULT | XD05 MAD calculation result. PK PERIOD, PART_NO |
| TB_R_ACTUAL_DEMAND_SUMMARY | Monthly actual demand (MAD/DAD) synced from Surrounding |
| TB_H_STG_APPOLE_EXPORT | Outbound AP POLE export staging, SYNC_STATUS |
| TB_H_STG_APPOLE_KANBAN | Outbound AP POLE kanban staging, SYNC_STATUS |
| TB_H_STG_GTOPAS | Outbound GTOPAS staging, SYNC_STATUS |
| **Master data** | |
| TB_M_PART_MASTER | Part master, with SEND_TO_IPPCS/SPEX/IFAST flags and dates. 5-column PK incl. VALID_FROM |
| TB_T_PART_MASTER | Part master temp target written by MD03 upload |
| TB_T_PART_UPLOAD | Part master upload staging |
| TB_T_H0124_PROCUREMENT_CONTROL | Inbound procurement control (part/supplier attributes) staging |
| TB_M_SUPPLIER | Supplier mapping. PK GT_SUPPLIER_CD, GT_SUPPLIER_PLANT_CD |
| TB_M_SUB_SUPPLIER | Sub-supplier. PK SUB_SUPPLIER_CD |
| TB_M_DOCK | Dock. PK DOCK_CD |
| TB_M_H0125_DESTINATION | Export destination. PK DESTINATION_CD |
| TB_M_H0131_CALENDAR | Working calendar. PK CALENDAR_CD, YEAR, MONTH |
| **Forecast / NQC / production schedule** | |
| TB_T_H0252_PRELIMINARY_CAL | Inbound preliminary order calculation |
| TB_T_FORECAST | Forecast in IPPCS layout, written by Talend MF01 |
| TB_R_PRODUCTION_SCHEDULE [NP] | Daily production schedule (D1..D31) |
| TB_T_PROD_SCHEDULE [NP] | Production schedule upload staging |
| TB_T_CHILD_UPLOAD [NP] | NQC child part upload staging |
| TB_R_NCS [NP] | Forecast per part/dock/day |
| TB_R_LPOP_H [NP] | Forecast consolidation header. PK in file `TB_R_LPOP_H.sql` |
| **Logistics route data (TM)** | |
| TB_R_DRIVER_DATA | Route driver data (route, run, date, logistic point, arrival). Alternate file `TB_R_DRIVER_DATA_1.sql` [NP] |
| TB_T_DRIVER_DATA | Upload staging. Project uses `TB_T_DRIVER_DATA_1.sql`; `TB_T_DRIVER_DATA.sql` is [NP] |
| TB_R_ORDER_ASSIGNMENT | Supplier/dock route assignment. Project uses `TB_R_ORDER_ASSIGNMENT_1.sql`; `TB_R_ORDER_ASSIGNMENT.sql` is [NP] |
| TB_T_ORDER_ASSIGNMENT [NP] | Upload staging |
| **Inventory taking (IT)** | |
| TB_M_INTAK_PERIOD [NP] | Inventory taking period. File `Create_TB_M_INTAK_PERIOD.sql` |
| TB_R_YELLOW_LINE_CY_STOCK_HEADER [NP] | Period totals. File `Create_TB_R_YELLOW_LINE_CY_STOCK_HEADER.sql` |
| TB_R_YELLOW_LINE_CY_STOCK_DETAIL [NP] | Per-part qty/amount. File `Create_TB_R_YELLOW_LINE_CY_STOCK_DETAIL.sql` |
| **System, log, configuration** | |
| TB_M_SYSTEM | Key/value settings. PK SYSTEM_TYPE, SYSTEM_CD |
| TB_M_MESSAGE | Message catalog. PK MSG_ID |
| TB_M_MODULE | Module registry; parent of the log header |
| TB_M_FUNCTION | Function registry; parent of the log header |
| TB_M_INTERFACE_FILE | File interface configuration (paths and login columns; never copy its values) |
| TB_M_UPLOAD_CONFIG_H | Upload definition: target table and sheet |
| TB_M_UPLOAD_CONFIG_D | Upload columns and validation settings |
| TB_R_LOG_H | Process log header; PROCESS_STS holds the result |
| TB_R_LOG_D | Process log lines |
| TB_T_LOCK | Application lock rows |
| TB_M_DB_ARCHIVE_PURGE_CONFIG | Database archive and purge configuration |
| TB_H_DB_ARCHIVE_PURGE | Database archive and purge history |
| TB_M_FILE_ARCHIVE_PURGE_CONFIG | File archive and purge configuration |
| TB_H_FILE_ARCHIVE_PURGE | File archive and purge history |
| **Batch control (EA021_ODB)** | |
| TB_M_BATCH | Batch registry: SHELL (executable), concurrency, priority. PK BATCH_ID |
| TB_R_BATCH_QUEUE | Pending requests: BATCH_ID, PARAMETER. PK QUEUE_NO |
| TB_L_BATCH_STATUS_LOG | Execution status history; no PK |

## Views, functions and sequence

| Object | Purpose | Path |
|---|---|---|
| VW_XD11_CONTROL | One row per six-column order key with a match count, so ambiguous keys can be rejected | `Database/EA021_DB/dbo/Views/VW_XD11_CONTROL.sql` |
| FN_XD_MESSAGE | Formats a message with three parameters | `Database/EA021_DB/dbo/Functions/FN_XD_MESSAGE.sql` |
| Fn_Common_FilterParam | Parses grid filter values | `Database/EA021_DB/dbo/Functions/Fn_Common_FilterParam.sql` |
| Fn_Common_SplitString | Splits a delimited string | `Database/EA021_DB/dbo/Functions/Fn_Common_SplitString.sql` |
| Fn_XD_GetOperationType | Cross dock sync operation type 1 to 5 | `Database/EA021_DB/dbo/Functions/Fn_XD_GetOperationType.sql` |
| OrderToADMGenerateSequenceNumber | Next 5-digit receive number; reads a table without DDL | `Database/EA021_DB/dbo/Functions/OrderToADMGenerateSequenceNumber.sql` |
| SEQUENCE_ProcessID | Source of log process IDs | `Database/EA021_DB/dbo/Sequences/SEQUENCE_ProcessID.sql` |

## Stored procedures

58 files define 56 distinct procedures. EA021_DB files are in the folder `Stored Procedures` under `Database/EA021_DB/dbo`; the file name equals the procedure name unless noted. The one EA021_ODB procedure is in `Store Procedures` under `Database/EA021_ODB/dbo`.

### Core procedures

**Tx**: XA = TRY/CATCH, explicit transaction and `XACT_ABORT ON`. TRY = TRY/CATCH only. None = neither.

| Procedure | Called by | Input | Effect and output | Tx |
|---|---|---|---|---|
| Sp_ASN02_GenerateCaseLabel | Web Case Label Printing | Supplier, dock, quantity, user | Takes sequences from the label pool | XA, applock |
| Sp_ASN03_SubmitASN | Web Delivery Note Creation | User | Turns all `TB_T_ASN` rows into ASN header and lines, lowers PRA remaining quantity, truncates `TB_T_ASN`. Returns a message | **None** |
| SP_ASN04_SubManifest_Upload | Batch SubManifestUpload | Process ID, user | Validates `TB_T_ASN_UPLOAD`, loads valid rows to `TB_T_ASN`. Outputs error flag and result | TRY, lock table |
| SP_GR01_UpdateGRStatus | Scheduler GRS01 | User | Applies `TB_T_H0204_RECEIVING_UPDATE` to ASN and PRA tables with STATUS 1 or 2 | TRY and transaction, conditional commit |
| SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS | Scheduler GR02 | Process ID | Rebuilds `TB_S_GR_TO_ADM`, validates, numbers receipts, returns file lines | TRY, CATCH only prints |
| SP_OD02_SEND_ORDER_PART_TO_ADM_BATCH_PROCESS | Scheduler OD02 | Process ID | Rebuilds `TB_S_ORDER_PART_TO_ADM` from unsent PRA orders, returns file lines | TRY, CATCH only prints |
| SP_MD03_PartMasterMaintenance_Upload | Batch PartMasterMaintenanceUpload | Process ID, user | Validates `TB_T_PART_UPLOAD`, loads `TB_T_PART_MASTER`. The Web submit then merges to the master | TRY, lock table |
| SP_XD02_Batch_CrossDockPartMasterUpload | Batch CrossDockPartMasterUpload | Process ID, user | Validates staging; writes part candidates, history and partner staging. Errors go to `TB_R_LOG_D` | XA, THROW |
| SP_XD03_Batch_PartDestinationMappingUpload | Batch CrossDockPartDestinationMappingUpload | Process ID, user | Validates staging; writes destination mapping and partner staging | XA, THROW |
| SP_XD05_Batch_DADVolumeCalculation | Batch CrossDockPartMasterDADCalculation | Process ID, user, source period | Computes next-period demand, part status and destination split | XA, applock, THROW |
| SP_XD09_MAPPING_CUSTOMER_ORDER_PO | Web ASN Cross Dock (re-map) | User, debug flag; returns process ID | Allocates customer orders to PO lines and case labels in `TB_R_INSTRUCTION_H` and `TB_R_INSTRUCTION_D` | XA, applock, savepoint per part; no THROW |
| SP_XD10_SUBMIT_ASN | Web ASN Cross Dock | Case JSON, date, route, RIT, company, user | Creates ASN header and lines, updates PRA balance, instructions, labels and order control. Returns OK, message ID, message | XA, applock |
| SP_XD11_CHANGE | Web Change Order Number | Selection JSON, company, user | Writes replacement order columns and flags. Returns `OK` or `M1` to `M10` | XA, applock |
| sp_NQC_Calculation_Batch [NP] | Batch NQCCalculation | Month, system, process ID, user | Deletes and recreates NQC, NCS and LPOP data of the month | TRY, lock table |
| sp_NQCChildPart_Upload [NP] | Batch NQCChildPartUpload | Process ID, user, type | Validates child parts, updates NQC, NCS and LPOP | TRY, lock table |
| sp_ProductionSchedule_Upload [NP] | Batch ProductionScheduleUpload | Process ID, user | Validates and replaces the production schedule | TRY, lock table |

### Other procedures

| Procedure | Purpose | Called by |
|---|---|---|
| SP_ASN02_InitializeCaseLabelSequences | Creates a label pool (XA) | Web Case Label Printing |
| SP_ASN02_ValidateGenerateCaseLabel | Checks quantity and label availability | Web Case Label Printing |
| Sp_ASN07_GenerateDeliveryNote | Delivery note report data | Web Delivery Note ASN Inquiry |
| Sp_ASN08_GenerateSupplierManifest | Supplier manifest report data | Web Delivery Note ASN Inquiry |
| Sp_OD06_GenerateKanbanReport | Kanban report data | Web Service Part Order |
| SP_XD10_SEARCH | Paged cross dock headers | Web ASN Cross Dock |
| SP_XD10_EXPAND | Case detail of a header | Web ASN Cross Dock |
| SP_XD10_CREATE_ASN_CHECK | Validates a selection, returns delivery data | Web ASN Cross Dock |
| SP_XD10_CASE_LABEL_DATA | Label print data | Web ASN Cross Dock |
| SP_XD10_GENERATE_CASE_LABEL | Reassigns case numbers (XA) | Web ASN Cross Dock |
| SP_XD10_HOLD_CASE | Holds or releases cases (XA) | Web ASN Cross Dock |
| SP_XD10_HOLD_PART | Holds or releases a header (XA) | Web ASN Cross Dock |
| SP_XD11_SEARCH | Paged original orders | Web Change Order Number |
| SP_XD11_EXPAND | Replacement candidates | Web Change Order Number |
| Sp_IntakMaintenance_SaveAdd [NP] | Adds a period. File `Create_Sp_IntakMaintenance_SaveAdd.sql` | Web Intake Period, Yellow Line Stock |
| Sp_IntakMaintenance_SaveEdit [NP] | Edits a period. File `Create_Sp_IntakMaintenance_SaveEdit.sql` | Web Intake Period |
| Sp_IntakMaintenance_Delete [NP] | Deletes a period. File `Create_Sp_IntakMaintenance_Delete.sql` | Web Intake Period |
| Sp_YellowLineandCYStock_DownloadDetail [NP] | Stock detail. File `Create_Sp_YellowLineandCYStock_DownloadDetail.sql` | Web Yellow Line Stock |
| TM01_Upload | Merges `TB_R_DRIVER_DATA`. Files `TM01_Upload_1.sql` and `tm01_upload.sql` [NP] | Batch TM01 |
| TM02_Upload [NP] | Merges `TB_R_ORDER_ASSIGNMENT`. File `tm02_upload.sql` | Batch TM02 |
| SP_GR02_SEND_ORDER_TO_ADM_BATCH_GENERATE_CTF | Control file lines for GR | Scheduler GR02 |
| SP_OD02_SEND_ORDER_PART_NSP_TO_ADM_BATCH_GENERATE_CTF | Control file lines for orders; copied from the GR version with GR defaults | Scheduler OD02 |
| Sp_OD02_GetDataOrderNSPToADM | Reads `TB_S_ORDER_PART_TO_ADM` | no caller found |
| SP_OD0S1_INTERFACE_DATA_FINAL_ORDER | **Stub** in this repository: only selects messages | Scheduler OD01 |
| Sp_CO01_ProcessDbArchiving | Archives by configured dynamic SQL. **Destructive** | Scheduler CO01 |
| Sp_CO01_ProcessDbPurging | Purges by configured dynamic SQL. **Destructive** | Scheduler CO01 |
| Sp_CO01_SendMail | Error mail through Database Mail | no direct caller found |
| Sp_CO01_UpdateStatusHistoryDb | Archive history status | no direct caller found |
| Sp_CO01_UpdateStatusMasterConfigDb | Archive configuration status | no direct caller found |
| Sp_Common_GenerateLog | Alternative way to open a log | no direct caller found |
| Sp_Common_LogWriteHeader | Opens a log with status 4 | Web, scheduler, procedures |
| Sp_Common_LogWriteDetail | Adds a log line; own transaction, no TRY | Web, scheduler, procedures |
| Sp_Common_LogWriteFinish | Closes a log with its result | Web, scheduler, procedures |
| Sp_Common_GetMessage | Message lookup | Scheduler FR01 and MD02, procedures |
| Sp_Common_GetSystemMaster | Setting lookup | no direct caller found |
| Sp_Common_LockingProcess | Takes a `TB_T_LOCK` row; not atomic | Upload, GR01 and NQC procedures |
| Sp_Common_UnlockFunction | Releases a lock row | Procedures |
| Sp_NSP_RegisterODBLog [NP] | Opens a log for a queued batch. File `RegisterODBLog.sql` | no direct caller found |
| Sp_NSP_RegisterODBQueue [NP] | Adds a queue row in EA021_ODB. File `RegisterODBQueue.sql` | none; Web uses `Web/NSP/SQL/Common/ODB/Queue.sql` |
| SP_TESTING | Test only | no caller found |

The remaining file, `trigger_NQC_sync_IPPCS.sql` [NP], is a manual script that queues `NQCSynchronization`. It defines no procedure or trigger. "No direct caller" covers Web, batch and scheduler source; another procedure or a manual user may still call it.

## Key relationships

Five foreign keys are declared, marked `FK`. Every other line is `logical`: a join used in SQL without a constraint (ASSUMED as a relationship).

```mermaid
erDiagram
    TB_M_MODULE ||--o{ TB_M_FUNCTION : "FK"
    TB_M_MODULE ||--o{ TB_R_LOG_H : "FK"
    TB_M_FUNCTION ||--o{ TB_R_LOG_H : "FK"
    TB_R_LOG_H ||--o{ TB_R_LOG_D : "FK"
    TB_R_INSTRUCTION_H ||--o{ TB_R_INSTRUCTION_D : "FK"
    TB_R_H0253_ORDER_CONTROL_PRE ||--o{ TB_R_INSTRUCTION_D : "logical, 6 columns"
```

```mermaid
erDiagram
    TB_R_PRA_DAILY_ORDER_MANIFEST ||--o{ TB_R_PRA_DAILY_ORDER_PART : "logical MANIFEST_NO"
    TB_R_PRA_DAILY_ORDER_PART ||--o{ TB_R_PRA_DAILY_ORDER_KANBAN : "logical item"
    TB_R_PRA_DAILY_ORDER_MANIFEST ||--o{ TB_R_DAILY_ORDER_MANIFEST : "logical MANIFEST_NO"
    TB_R_DAILY_ORDER_MANIFEST ||--o{ TB_R_DAILY_ORDER_PART : "logical SUB_MANIFEST_NO"
    TB_R_PRA_DAILY_ORDER_PART ||--o{ TB_R_INSTRUCTION_D : "logical item"
    TB_M_PART_CANDIDATE ||--o{ TB_M_PART_CANDIDATE_DEST : "logical PART_NO, PERIOD"
```

- `TB_R_INSTRUCTION_D` lacks two columns of the order control key, so XD11 rejects keys that match more than one order.
- `CASE_NO` = supplier (4) + plant (1) + initial palletize (1) + sequence (2). It links to `TB_R_CASE_LABEL_LAST_SEQ` only by this composition.

## Transaction and error handling

| Pattern | Where | Notes |
|---|---|---|
| XA with `sp_getapplock` | XD and ASN02 write procedures | Use this for new work. Batch procedures rethrow; screen procedures return a result row or code. XD11 returns a code for business errors and rethrows unexpected ones |
| TRY without a transaction | ASN04, MD03, NQC, production schedule, TM, GR02, OD02, CO01 | A failure can leave partial data. Errors go to `TB_R_LOG_D` or are only printed |
| Neither | ASN03 and Intake maintenance | Multi-statement writes can be left half done |
| Global `##` temp tables | GR01, GR02, MD03, some Web SQL | Parallel runs can collide (SUSPECTED) |

- `RAISERROR` is not actively used in the procedures here. Some Web SQL files use it, such as `Web/NSP/SQL/Master/SubSupplierMaintenance/SaveAdd.sql`.
- **NOTE** `Sp_ASN03_SubmitASN` has no transaction and declares some `VARCHAR` variables without a length, which keeps one character only. See `KNOWN_ISSUES.md`.
- Writes across two databases (Talend, NQC synchronization, ASN10, BN01) commit one after the other, not atomically.

## Queue, log and lock tables

| Table | Status column | Values and lifecycle |
|---|---|---|
| TB_M_BATCH | `RUNNING_COUNT`, `CONCURRENCY_FLAG` | Running count goes up and down per run. Flag 0 allows parallel runs |
| TB_R_BATCH_QUEUE | none | A row waits here and is deleted on pick-up. `QUEUE_NO` equals the process ID. `PARAMETER` is `#:#`-separated: batch, user, process ID, parameter, company |
| TB_L_BATCH_STATUS_LOG | `CURRENT_STATUS`, `BATCH_RESULT` | 0 on pick-up, 2 when finished. The result text is always success |
| TB_R_LOG_H | `PROCESS_STS` | 4 in progress, 0 success, 1 business error, 2 system error, 3 no data, 5 timeout |
| TB_R_LOG_D | `MSG_TYPE` | Message type, such as I (information) or E (error) |
| TB_T_LOCK | none | One row per held lock; also stores login attempts with function `LOGIN`. No primary key |

Use `TB_R_LOG_H`, not the queue log, to decide whether a batch succeeded.

## Objects without DDL

Used by code, but not defined in `Database/`: 14 procedures (8 from Web, 4 from Batch, 2 from Scheduler) and the tables below. `SP_OD0S1_INTERFACE_DATA_FINAL_ORDER` is defined, but only as a stub. Get the live definition from the database owner before changing dependent code.

**Procedures**

| Procedure | Used by |
|---|---|
| sp_GenerateCaseLabel | `Web/NSP/SQL/ASN/CaseLabelPrinting/Search.sql` |
| Sp_ASN08_GenerateCaseLabelZIP | `Web/NSP/Controllers/ASN/DeliveryNoteASNInquiryController.cs` |
| Sp_GetOrderDetails, Sp_GetOrderDetailsCount, Sp_GetOrderDetailsDownload, GET_SPEXOrderRAWData_2 | SQL files in `Web/NSP/SQL/Ordering/ServicePartOrder` |
| Sp_YellowLineandCYStock_DownloadHeader, Sp_YellowLineandCYStock_DownloadWorksheet | `Web/NSP/Controllers/InventoryTaking/YellowLineandCYStockController.cs` |
| Sp_YellowLineandCYStock_Calculation, Sp_YellowLineandCYStock_GetMasterPart | Batch YellowLineCYStockCalculation |
| SP_FR03_ForecastMaintenance_Data | Batch ForecastInquiryUpload |
| sp_NQCInterfacing_NQCBridge | Batch NQCInterfacingNQCBridge |
| SP_BN01_UPDATE_BINNING_STATUS | Scheduler BN01 |
| SP_FR01_TEMPORARY_DATAS | Scheduler FR01 |

**Tables**

| Group | Tables |
|---|---|
| Application, used by NQC, yellow line or ADM SQL | TB_R_NQC_CALC, TB_R_BREAKDOWN_PART_CALC, TB_R_CHILD_PART_CALC, TB_M_PART_DOCK_MAPPING, TB_T_PART_LIST, TB_S_ORDER_TO_ADM |
| Report Painter | TB_M_REPORT_PAINTER_H, TB_M_REPORT_PAINTER_D, TB_M_REPORT_PAINTER_USER |
| Batch and scheduler staging or masters | TB_T_PARAMETER, TB_T_FORECAST_UPLOAD, TB_T_DOCK, TB_M_H0107_PICKING_OPERATION, TB_T_H0208_RECEIVING_OPERATION, TB_T_H0260_DDD_INFO_DETAIL |
| Yellow line staging | The `TB_T_1900_*` tables, TB_T_DATUM_BC, TB_T_MATERIAL_VALUATION, TB_T_INITIAL_QTY |
| Lookups | TB_M_PART_INFO, TB_M_SUB_SYSTEM |
| Security Center | TB_M_MENU, TB_M_AUTHORIZATION |

Tables that belong to SPEX, IPPCS, IFAST or Surrounding are not listed.

## Seed and test data

| Item | Path |
|---|---|
| Fixture guide, order of use and expected results | `Database/EA021_DB/TestData/README.md` |
| XD05, XD09 and XD10 seeds and cleanup | `Database/EA021_DB/TestData` |
| Automated XD11 test on a throwaway LocalDB database (NOT EXECUTED) | `Database/EA021_DB/TestData/Test_XD11.ps1` |
| Dummy masters | `Database/EA021_DB/Seed_CrossDockDestinationDummy.sql`, `Database/EA021_DB/Seed_CrossDockPartMasterDummy.sql` |

Run these only in an isolated development database.

## Deployment and publish

**Never connect to or publish to production automatically.** A person must choose the target. All steps below are NOT EXECUTED.

| Item | Path |
|---|---|
| Post-deploy seed, main | `Database/EA021_DB/Seed_CrossDockPartMasterMessages.sql` (includes `Database/EA021_DB/Seed_XD09_XD10_Messages.sql`) |
| Post-deploy seed, queue | `Database/EA021_ODB/dbo/Data/Seed_CrossDockPartMasterUploadBatch.sql` |
| XD11 deployment script | `Database/EA021_DB/Migrations/Deploy_XD11.ps1` |
| XD11 columns | `Database/EA021_DB/Migrations/Migrate_XD11_ChangeOrderNumber.sql` |
| Label pool move, one time | `Database/EA021_DB/Migrations/Migrate_XD09_CaseLabelPool_To_TB_R_CASE_LABEL_LAST_SEQ.sql` |
| Missing messages | `Database/EA021_DB/Migrations/Seed_Missing_TB_M_MESSAGE.sql` |
| XD11 messages, manual | `Database/EA021_DB/Seed_XD11_Messages.sql` |
| Manual data inserts | `Database/EA021_DB/dbo/Data`, `Database/EA021_ODB/dbo/Data`, `Database/GLOBAL_SC` |

- No publish profile or database CI definition exists under `Database/`.
- [NP] objects need manual deployment. A publish that drops objects missing from the project would remove them.
- Most plain insert scripts are not safe to run twice. Some batch seeds contain developer-local executable paths; check them first.
- Three procedure files are UTF-16, so plain grep skips them: `sp_NQC_Calculation_Batch.sql`, `sp_NQCChildPart_Upload.sql`, `Create_Sp_IntakMaintenance_SaveAdd.sql`. The two NQC files use `ALTER PROCEDURE` and fail if the procedure does not exist.

## Unverified

- Whether deployed objects match these files, and the SQL Server version in each environment.
- Whether both projects build. Duplicate table files and the missing `TB_S_ORDER_TO_ADM` may cause errors.
- What loads `TB_R_H0253_ORDER_CONTROL_PRE`, and what sends the `TB_H_STG_*` rows to partners.
- Owners and definitions of the objects without DDL.
- Actual contents of `TB_M_BATCH`, `TB_M_SYSTEM`, `TB_M_INTERFACE_FILE` and the upload configuration.
