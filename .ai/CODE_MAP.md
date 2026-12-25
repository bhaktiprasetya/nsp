# CODE_MAP - where things live in NSP

## How to use this map
1. Search this file for a business ID (`ASN03`, `XD02`, `GR02`), a screen name, a batch name or a table name.
2. Open only the files listed in the matching block or row. Do not scan whole folders.
3. To jump between web, batch, database and Talend for one ID, use [Cross-reference](#cross-reference-business-id-to-components).
4. Check [Not compiled / dead code](#not-compiled--dead-code) before editing an unfamiliar file.
5. Paths are relative to the repository root. If this map and the code disagree, the code wins: fix the map.

Related: [ARCHITECTURE.md](ARCHITECTURE.md), [DATA_FLOW.md](DATA_FLOW.md), [DATABASE.md](DATABASE.md), [BUSINESS_RULES.md](BUSINESS_RULES.md), [KNOWN_ISSUES.md](KNOWN_ISSUES.md).
Marks: **(+)** = procedure called by code but no definition under `Database/`. **UNVERIFIED** = not provable from the repo.

## Repository layout
| Folder | Solution / project | Responsibility |
|---|---|---|
| `Web/NSP/` | `Web/NSP.sln` -> `Web/NSP/NSP.csproj` | ASP.NET MVC 5 application (.NET Framework 4.8, Toyota TDK platform) |
| `Web/ManualPublishTool/` | `Web/ManualPublishTool/ManualPublishTool.sln` | WPF tool that builds partial web publish packages; does not deploy |
| `Batch/` | `Batch/NSPBatch.sln`: `Batch/BatchService/`, `Batch/BatchHandler/`, `Batch/NSPBatch/`, `Batch/Common/` | Queue-driven batches started from the web (.NET Framework 4.7.2) |
| `BatchScheduler/` | `BatchScheduler/NSPJob.sln`: `BatchScheduler/NSPJob/`, `BatchScheduler/NSPJobDashboard/` | Hangfire cron jobs and dashboard (net6.0) |
| `Database/` | `Database/EA021_DB.sln`: `Database/EA021_DB/`, `Database/EA021_ODB/`; loose scripts in `Database/GLOBAL_SC/` | SSDT projects: main DB, batch queue DB; Security Center inserts |
| `Talend/` | `Talend/workspace/NSP/talend.project` | 14 database-to-database ETL jobs (Talend 7.3.1) |
| `.gitlab-ci.yml` | - | Active CI pipeline. `Web/.gitlab-ci.yml` is a stale copy from another project |

**Exclude from search** (vendor, binary or generated): `Web/NSP/bin/`, `Web/NSP/Tdk-Lib/`, `Web/NSP/Content/Bootstrap4/plugins/`, `Web/NSP/Content/Bootstrap4/dist/`, `Web/NSP/Content/UI/`, `Talend/workspace/NSP/poms/`, `Talend/workspace/.Java/`, `Talend/workspace/.JETEmitters/`.
Exception: `Web/NSP/Content/Bootstrap4/dist/js/ChangeOrderNumber.js` is project code (XD11).

## Web application (Web/NSP)
Default pattern for module `<M>` and screen `<S>` (route `/<M>/<S>`):

| Part | Pattern under `Web/NSP/` |
|---|---|
| Controller | `Controllers/<M>/<S>Controller.cs` |
| Repository (singleton, `<S>Repository.Instance`) and models | `Models/<M>/<S>/<S>Repository.cs` |
| SQL text | `SQL/<M>/<S>/<Name>.sql`; the key passed to `db.Fetch` / `db.Execute` is `"<M>/<S>/<Name>"` |
| View | `Views/<M>/<S>/<S>.cshtml`; partials start with `_` |

Blocks below give exact paths. "Actions" are controller methods. "Repo" methods share the action name unless listed.
`UPLOAD_DIR` means the `TB_M_SYSTEM` row `COMMON` / `UPLOAD_DIR`. The menu is `Web/NSP/Configurations/Menu-DEV.xml` (21 screens).

### Module: Ordering / PO
#### Service Part Order Inquiry [OD06]
- Inquiry of PO manifests (header/detail) with Excel, TXT and Kanban PDF download. | Batch: none from this screen. Data arrives through OD01 / OD03 and leaves through OD02 (scheduler)
- Controller `Web/NSP/Controllers/Ordering/ServicePartOrderController.cs`: `Search`, `Download`, `DownloadCheck`, `DownloadTxt` (ZIP: SPEX raw TXT + Kanban PDF)
- Repo `Web/NSP/Models/Ordering/ServicePartOrder/ServicePartOrderRepository.cs`: `Search`, `Count`, `Download`, `DownloadSPEXDailyOrderRAWData`
- SQL `Web/NSP/SQL/Ordering/ServicePartOrder/`: `SearchHeader.sql`, `SearchDetail.sql`, `GetTXTRawSPEX.sql` | View `Web/NSP/Views/Ordering/ServicePartOrder/`
- DB: `TB_R_PRA_DAILY_ORDER_MANIFEST/_PART/_KANBAN`, `TB_R_DAILY_ORDER_MANIFEST/_PART`, `TB_M_SUPPLIER`, `TB_M_SUB_SUPPLIER`; `Sp_OD06_GenerateKanbanReport`, `Sp_GetOrderDetails` (+), `Sp_GetOrderDetailsCount` (+), `Sp_GetOrderDetailsDownload` (+), `GET_SPEXOrderRAWData_2` (+) | Note: report layout `Web/NSP/Report/Kanban.trdp`.

### Module: ASN / Delivery
#### ASN Creation [ASN03, ASN04]
- Build an ASN from open PO lines (sub-manifest) in the working table `TB_T_ASN`, then submit it. | Batch: ASN04 `SubManifestUpload` | Settings: `UPLOAD_DIR`, `ASN_DELIVERY` / `DATE_FROM_DLV`, `DATE_TO_DLV`, `ASN_CREATION` / `MAX_RECORD`
- Controller `Web/NSP/Controllers/ASN/DeliveryNoteCreationController.cs`: `SearchSubmanifest`, `SubmitSubmanifest`, `SearchASN`, `SaveEditASN`, `SubmitASN`, `DeleteRow`, `DeleteAllRow`, `Upload`, `GetCaseNoGridDropdown`, `GetRitGridDropdown`
- Repo `Web/NSP/Models/ASN/DeliveryNoteCreation/DeliveryNoteCreationRepository.cs`: `SaveAdd` (row save), `SubmitASN`, `SubmitSubmanifest`, `IsCaseNoCantbeUsed`
- SQL `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/`: `ASNSaveEdit.sql`, `ASNSubmitManifest.sql`, `SubmanifestSubmit.sql` | View `Web/NSP/Views/ASN/DeliveryNoteCreation/`
- DB: `TB_T_ASN`, `TB_R_CASE_LABEL_LAST_SEQ`, `TB_R_DRIVER_DATA`, `TB_R_DAILY_ORDER_PART`, `TB_R_PRA_DAILY_ORDER_*`, `TB_T_LOCK`; `Sp_ASN03_SubmitASN` | Note: **the SQL folder is `DeliveryNoteASNCreation`, not `DeliveryNoteCreation`.** Submit actions take a global lock (`LockProcess`).
#### ASN Inquiry [ASN07, ASN08]
- Search ASNs (also shows receiving and completion state) and print documents. | Batch: none; ASN data is sent out by ASN10 (scheduler)
- Controller `Web/NSP/Controllers/ASN/DeliveryNoteASNInquiryController.cs`: `Search`, `Download`, `DownloadCheck`, `Generate` (ZIP of PDFs)
- Repo `Web/NSP/Models/ASN/DeliveryNoteASNInquiry/DeliveryNoteASNInquiryRepository.cs`: `Search`, `Count`, `GetCaseNo`, `GetSubManifestNoByASNO`
- SQL `Web/NSP/SQL/ASN/DeliveryNoteASNInquiry/`: `SearchHeader.sql`, `SearchDetail.sql` | View `Web/NSP/Views/ASN/DeliveryNoteASNInquiry/`
- DB: `TB_R_DAILY_ORDER_MANIFEST/_PART`, `TB_R_PRA_DAILY_ORDER_*`; `Sp_ASN07_GenerateDeliveryNote`, `Sp_ASN08_GenerateSupplierManifest`, `Sp_ASN08_GenerateCaseLabelZIP` (+) | Note: layouts `Web/NSP/Report/DeliveryNote.trdp`, `Web/NSP/Report/SupplierManifest.trdp`, `Web/NSP/Report/SupplierManifestNoBorder.trdp`, `Web/NSP/Report/CaseLabelZip.trdp`.
#### Case Label Printing [ASN01, ASN02]
- Create case label sequences and print labels. | Settings: `CASE_LABEL` / `MAX_PRINT`
- Controller `Web/NSP/Controllers/ASN/CaseLabelPrintingController.cs`: `Search`, `InitializeSequences`, `Generate`, `Image`, `Download`
- Repo `Web/NSP/Models/ASN/CaseLabelPrinting/CaseLabelPrintingRepository.cs`: `ValidateGenerate`, `Generate`, `InitializeSequences`
- SQL `Web/NSP/SQL/ASN/CaseLabelPrinting/`: `Generate.sql`, `InitialCaseLabel.sql`, `ValidateGenerate.sql` | View `Web/NSP/Views/ASN/CaseLabelPrinting/`
- DB: `TB_R_CASE_LABEL_LAST_SEQ` (through procedures), `TB_T_LOCK`; `Sp_ASN02_GenerateCaseLabel`, `SP_ASN02_InitializeCaseLabelSequences`, `SP_ASN02_ValidateGenerateCaseLabel`, `sp_GenerateCaseLabel` (+, in `Search.sql`) | Note: lock function ID is `ASN01`, procedures are `ASN02`. Layout `Web/NSP/Report/CaseLabel.trdp`.

### Module: Receiving / GR
There is **no receiving screen**. GR status is loaded by GRS01, sent by GR02 (scheduler) and exchanged with IPPCS by Talend GR03/GR04. Users see the result in ASN Inquiry. See [Scheduler](#scheduler-batchscheduler) and [Talend](#talend-talend).

### Module: Cross Dock (XD)
XD10 and XD11 use the newer pattern: actions return JSON `{ ok, messageId, message, data }`, the controller overrides `OnException`, and logic sits in stored procedures. Cross Dock Part Master keeps its save logic in SQL files.

#### Cross Dock Part Master [XD02, XD03, XD05]
- Maintain cross-dock parts per period and their destination allocation; upload; DAD calculation. | Batch: XD02, XD03, XD05 | Settings: `UPLOAD_DIR`
- Controller `Web/NSP/Controllers/Master/CrossDockPartMasterController.cs`: `Main`, `SearchParts`, `SearchDestinations`, `SavePart`, `SaveDestination`, `DeleteDestination`, `PartHistory`, `CalcDAD`, `UploadPartFile`, `UploadDestinationFile`, `DownloadParts`, `DownloadDestinations`
- Repo `Web/NSP/Models/Master/CrossDockPartMaster/CrossDockPartMasterRepository.cs`: `SavePart`, `SaveDestination`, `IsDADCalculationRunning`, `GetSystemMonth`
- SQL `Web/NSP/SQL/Master/CrossDockPartMaster/`: `InsertPart.sql`, `UpdatePart.sql`, `InsertDestination.sql`, `UpdateDestination.sql`, `DeleteDestination.sql` | View `Web/NSP/Views/Master/CrossDockPartMaster/`
- DB: `TB_M_PART_CANDIDATE`, `TB_M_PART_CANDIDATE_DEST`, `TB_H_PART_CANDIDATE`, `TB_H_STG_APPOLE_EXPORT`, `TB_H_STG_APPOLE_KANBAN`, `TB_H_STG_GTOPAS`, `TB_M_H0125_DESTINATION`, `TB_M_PART_MASTER`; `Fn_XD_GetOperationType` | Note: `AddPartOptions.sql` is used by `SearchAddPartOptions` but is missing from `NSP.csproj`.
#### ASN Cross Dock Creation [XD10, XD09]
- Review instructions mapped to POs, hold parts/cases, re-map orders, print labels and submit the ASN.
- Controller `Web/NSP/Controllers/ASN/AsnCrossDockCreationController.cs`: `Search`, `Expand`, `HoldPart`, `HoldCase`, `ReMap` (XD09), `CreateAsn` (check only), `GenerateCaseLabel`, `DownloadCaseLabel`, `SubmitAsn`
- Repo `Web/NSP/Models/ASN/AsnCrossDockCreation/AsnCrossDockCreationRepository.cs`: `CreateAsnCheck`, `SubmitAsn`, `ReMap`, `GetCaseLabelData`, `GetRouteRits`
- SQL `Web/NSP/SQL/ASN/AsnCrossDockCreation/`: one file per procedure, for example `SubmitAsn.sql`, `ReMap.sql` | View `Web/NSP/Views/ASN/AsnCrossDockCreation/`
- DB: `TB_R_INSTRUCTION_H/_D`, `TB_R_H0253_ORDER_CONTROL_PRE`, `TB_R_ORDER_ASSIGNMENT`, `TB_R_PRA_DAILY_ORDER_*`, `TB_R_DAILY_ORDER_*`; `SP_XD10_SEARCH`, `SP_XD10_EXPAND`, `SP_XD10_HOLD_PART`, `SP_XD10_HOLD_CASE`, `SP_XD10_CREATE_ASN_CHECK`, `SP_XD10_GENERATE_CASE_LABEL`, `SP_XD10_CASE_LABEL_DATA`, `SP_XD10_SUBMIT_ASN`, `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | Note: review notes in `Web/NSP/docs/DR/XD10-Review.md`; test seeds in `Database/EA021_DB/TestData/README.md`.
#### Change Order Number [XD11]
- Replace a cancelled customer order with another order. | Settings: `XD11` / `CREATED_DATE_FROM`, `CREATED_DATE_TO`
- Controller `Web/NSP/Controllers/ASN/ChangeOrderNumberController.cs`: `Search`, `Expand`, `Change`, `Download`
- Repo `Web/NSP/Models/ASN/ChangeOrderNumber/ChangeOrderNumberRepository.cs`: `Search`, `Expand`, `Change`, `Defaults`, `StatusOptions`
- SQL `Web/NSP/SQL/ASN/ChangeOrderNumber/`: `Search.sql`, `Expand.sql`, `Change.sql` | View `Web/NSP/Views/ASN/ChangeOrderNumber/`
- DB: `TB_R_INSTRUCTION_D`, `TB_R_H0253_ORDER_CONTROL_PRE`, view `VW_XD11_CONTROL`; `SP_XD11_SEARCH`, `SP_XD11_EXPAND`, `SP_XD11_CHANGE` | Note: tokens in `Web/NSP/Models/ASN/ChangeOrderNumber/ChangeOrderNumber.cs` (`IssueToken`, `ReadToken`); Excel in `Web/NSP/Models/ASN/ChangeOrderNumber/ChangeOrderNumberExcel.cs`; JS in `Web/NSP/Content/Bootstrap4/dist/js/ChangeOrderNumber.js`; test `Database/EA021_DB/TestData/Test_XD11.ps1`.

### Module: Master Data
#### Part Master Maintenance [MD03]
- Maintain part master; upload to staging, review, then submit to master. | Batch: MD03 `PartMasterMaintenanceUpload` (loads `TB_T_PART_MASTER`; `Submit.sql` merges it into `TB_M_PART_MASTER`) | Settings: `UPLOAD_DIR`
- Controller `Web/NSP/Controllers/Master/PartMasterMaintenanceController.cs`: `Search`, `SaveAdd`, `SaveEdit`, `Delete`, `Upload`, `UploadData`, `SearchUpload`, `SaveEditUpload`, `Submit`, `CancelUploadData`, `Download`
- Repo `Web/NSP/Models/Master/PartMasterMaintenance/PartMasterMaintenanceRepository.cs`: `Search`, `SaveEdit`, `SearchUpload`, `Submit`, `DeleteAll`
- SQL `Web/NSP/SQL/Master/PartMasterMaintenance/`: `Search.sql`, `SaveEdit.sql`, `Submit.sql`, `UploadSearch.sql` | View `Web/NSP/Views/Master/PartMasterMaintenance/`
- DB: `TB_M_PART_MASTER`, `TB_T_PART_MASTER`, `TB_T_PART_UPLOAD`, `TB_M_SUPPLIER`, `TB_M_SUB_SUPPLIER` | Note: `SaveAdd.sql` writes to `TB_M_SUB_SUPPLIER` (copy error, see KNOWN_ISSUES.md).
#### Sub Supplier Maintenance
- CRUD of sub-suppliers.
- Controller `Web/NSP/Controllers/Master/SubSupplierMaintenanceController.cs`: `Search`, `SaveAdd`, `SaveEdit`, `Delete`
- Repo `Web/NSP/Models/Master/SubSupplierMaintenance/SubSupplierMaintenanceRepository.cs`: `Search`, `Count`, `SaveAdd`, `SaveEdit`, `Delete`
- SQL `Web/NSP/SQL/Master/SubSupplierMaintenance/`: `Search.sql`, `SaveAdd.sql` | View `Web/NSP/Views/Master/SubSupplierMaintenance/`
- DB: `TB_M_SUB_SUPPLIER`

### Module: NQC / Production schedule
#### Production Schedule Maintenance [NQC01]
- Search and upload the monthly production schedule. | Batch: NQC01 `ProductionScheduleUpload` | Settings: `UPLOAD_DIR`
- Controller `Web/NSP/Controllers/NQC/ProductionScheduleController.cs`: `Search`, `Upload`, `DownloadTemplate`, `Download`
- Repo `Web/NSP/Models/NQC/ProductionSchedule/ProductionScheduleRepository.cs`: `Search`, `Count`
- SQL `Web/NSP/SQL/NQC/ProductionSchedule/`: `Search.sql` | View `Web/NSP/Views/NQC/ProductionSchedule/`
- DB: `TB_R_PRODUCTION_SCHEDULE`
#### NQC Calculation Retrieval [NQC02, NQC03, NQC05, NQC06]
- Run the NQC calculation, edit results, send to IPPCS or NQC Bridge, upload child parts. | Batch: NQC02 `NQCSynchronization`, NQC03 `NQCCalculation`, NQC05 `NQCInterfacingNQCBridge`, NQC06 `NQCChildPartUpload` | Settings: `UPLOAD_DIR`
- Controller `Web/NSP/Controllers/NQC/NQCCalculationController.cs`: `Search`, `Calculate` (NQC03), `Send` (NQC02 when system is IPPCS, else NQC05), `SaveEditIPPCS`, `SaveEditNQC`, `Upload` (NQC06), `Download`
- Repo `Web/NSP/Models/NQC/NQCCalculation/NQCCalculationRepository.cs`: `SearchIPPCS`, `SearchNQC`, `SaveEditIPPCS`, `SaveEditNQC`
- SQL `Web/NSP/SQL/NQC/NQCCalculation/`: `SearchIPPCS.sql`, `SearchNQC.sql`, `SaveEditNQC.sql` | View `Web/NSP/Views/NQC/NQCCalculation/`
- DB: `TB_R_NQC_CALC`, `TB_R_NCS`, `TB_M_PART_DOCK_MAPPING`
#### Part Dock Mapping Maintenance
- Read-only inquiry of part-dock mapping, despite the name.
- Controller `Web/NSP/Controllers/NQC/PartDockMappingMaintenanceController.cs`: `Screen`, `Search`, `Download`
- Repo `Web/NSP/Models/NQC/PartDockMappingMaintenance/PartDockMappingMaintenanceRepository.cs`: `Search`, `Download`, `GetSupplierOptions`
- SQL `Web/NSP/SQL/NQC/PartDockMappingMaintenance/`: `Search.sql`, `Download.sql` | View `Web/NSP/Views/NQC/PartDockMappingMaintenance/`
- DB: `TB_M_PART_DOCK_MAPPING` (no DDL in repo) | Note: Excel in `Web/NSP/Models/NQC/PartDockMappingMaintenance/PartDockMappingWorkbookWriter.cs`.

### Module: Forecast, Timeline, Stock
#### Forecast Inquiry [FR03]
- Inquiry, upload and manual row deletion of forecast data. | Batch: FR03 `ForecastInquiryUpload`; the table is also filled by Talend MF01 | Settings: `UPLOAD_DIR`
- Controller `Web/NSP/Controllers/Forecast/ForecastInquiryController.cs`: `Search`, `Upload`, `DeleteRow`, `Download`, `DownloadCheck`
- Repo `Web/NSP/Models/Forecast/ForecastInquiry/ForecastInquiryRepository.cs`: `Search`, `Count`, `DeleteRow`
- SQL `Web/NSP/SQL/Forecast/ForecastInquiry/`: `Search.sql`, `ForeDeleteRow.sql` | View `Web/NSP/Views/Forecast/ForecastInquiry/`
- DB: `TB_T_FORECAST`
#### Service Part Timeline Inquiry [TM01, TM02]
- Route driver data and order assignment. | Batch: TM01, TM02 | Settings: `UPLOAD_DIR`
- Controller `Web/NSP/Controllers/TimelineParent/TimelineController.cs`: `Search`, `Upload` (`DATA_TYPE` 0 = TM02 order assignment, else TM01 driver data), `Template`, `Download`, `DownloadCheck`
- Repo `Web/NSP/Models/TimelineParent/Timeline/TimelineRepository.cs`: `SearchDriver`, `SearchOrderAssignment`
- SQL `Web/NSP/SQL/TimelineParent/Timeline/`: `SearchDriver.sql`, `SearchOrderAssignment.sql` | View `Web/NSP/Views/TimelineParent/Timeline/`
- DB: `TB_R_DRIVER_DATA`, `TB_R_ORDER_ASSIGNMENT`
#### Stock Inquiry / Transfer Posting [TPS02]
- Stock transactions and on-demand transfer posting to IFAST. | Batch: TPS02 `StockInquiry`; monthly twin in the scheduler; stock is loaded by Talend TPS01 | Settings: `AUTH` / `TRANSFER_POSTING`, `IF_TP_NSP_TO_IFAST` / `TRANSACTION_DT`
- Controller `Web/NSP/Controllers/TransferPosting/StockInquiryController.cs`: `Search`, `Download`, `DoPosting`, `GetTPMessages`
- Repo `Web/NSP/Models/TransferPosting/StockInquiry/StockInquiryRepository.cs`: `Search`, `Count`, `GetTPMessages`
- SQL `Web/NSP/SQL/TransferPosting/StockInquiry/`: `Search.sql`, `TPMessages.sql` | View `Web/NSP/Views/TransferPosting/StockInquiry/`
- DB: `TB_R_STOCK`

### Module: Inventory / Stock taking
#### Intak Period Maintenance
- CRUD of the inventory-taking period.
- Controller `Web/NSP/Controllers/InventoryTaking/InTakPeriodMaintenanceController.cs`: `Search`, `SaveAdd`, `SaveEdit`, `Delete`
- Repo `Web/NSP/Models/InventoryTaking/InTakPeriodMaintenance/InTakPeriodMaintenanceRepository.cs`
- SQL `Web/NSP/SQL/InventoryTaking/InTakPeriodMaintenance/`: `Search.sql`, `SaveAdd.sql` | View `Web/NSP/Views/InventoryTaking/InTakPeriodMaintenance/`
- DB: `TB_R_YELLOW_LINE_CY_STOCK_HEADER`, `TB_M_INTAK_PERIOD`; `Sp_IntakMaintenance_SaveAdd`, `Sp_IntakMaintenance_SaveEdit`, `Sp_IntakMaintenance_Delete` (files are prefixed `Create_`)
#### Yellow Line and CY Stock [IT01]
- Run and review the yellow-line / container-yard stock calculation. | Batch: IT01 `YellowLineCYStockCalculation`
- Controller `Web/NSP/Controllers/InventoryTaking/YellowLineandCYStockController.cs`: `Search`, `SearchDetail`, `Calculate`, `DownloadHeader`, `DownloadDetail`, `DownloadWorksheet`
- Repo `Web/NSP/Models/InventoryTaking/YellowLineandCYStock/YellowLineandCYStockRepository.cs`: `Search`, `SearchDetail`, `Count`
- SQL `Web/NSP/SQL/InventoryTaking/YellowLineandCYStock/`: `Search.sql`, `SearchDetail.sql` | View `Web/NSP/Views/InventoryTaking/YellowLineandCYStock/`
- DB: `TB_R_YELLOW_LINE_CY_STOCK_HEADER/_DETAIL`; `Sp_YellowLineandCYStock_DownloadDetail`, `Sp_YellowLineandCYStock_DownloadHeader` (+), `Sp_YellowLineandCYStock_DownloadWorksheet` (+) | Note: downloads use raw ADO.NET inside the controller.

**Stock Taking Period Maintenance**: not compiled; see [Not compiled / dead code](#not-compiled--dead-code). Use Intak Period Maintenance instead.

### Module: Report
#### Report Painter Maintenance [0402 / 0403 settings]
- Define user-written SELECT reports, parameters and allowed users. | Settings: `0402` / `RESTRICTED_CHAR`
- Controller `Web/NSP/Controllers/Common/ReportPainterMaintenanceController.cs`: `Edit`, `SaveForm`, `Simulate`, `NewParameter`, `ViewUser`, `NewUser`
- Repo `Web/NSP/Models/ReportPainterMaintenance/ReportPainterMaintenanceRepository.cs`: `AddHeader`, `UpdateHeader`, `SyncDetail`, `SyncUser`, `Simulate`
- SQL `Web/NSP/SQL/Common/ReportPainterMaintenance/`: `AddHeader.sql`, `Simulate.sql` | View `Web/NSP/Views/Common/ReportPainterMaintenance/`
- DB: `TB_M_REPORT_PAINTER_H/_D/_USER` (no DDL in repo) | Note: query check in `Web/NSP/Common/Validation/SqlValidation.cs`.
#### Report Painter Retrieval [0403]
- Run a defined report through batch and download the file. | Batch: 0403 `ReportPainter` | Settings: `0403` / `PATH_DOWNLOAD`
- Controller `Web/NSP/Controllers/Common/ReportPainterRetrievalController.cs`: `Search`, `ShowParameter`, `RunBatch`, `Delete`, `Download`, `OpenDetail`
- Repo `Web/NSP/Models/ReportPainterRetrieval/ReportPainterRetrievalRepository.cs`: `Search`, `Count`, `Delete`
- SQL `Web/NSP/SQL/Common/ReportPainterRetrieval/`: `Search.sql`, `Delete.sql` | View `Web/NSP/Views/Common/ReportPainterRetrieval/`
- DB: `TB_M_REPORT_PAINTER_H/_D/_USER`

### Module: System
#### Log Monitoring
- View process logs written by web, batch and scheduler. First stop for any batch problem. | Settings: `ICS020803` / `REPORT_GENERATED_FILE`
- Controller `Web/NSP/Controllers/Common/LogMonitoringController.cs`: `Search`, `OpenDetail`, `SearchDetail`, `DownloadHeader`, `DownloadDetail`, `DownloadReport`, `GetStatusLog`
- Repo `Web/NSP/Models/Common/LogMonitoring/LogMonitoringRepository.cs`: `StartLog`, `WriteLog`, `FinishLog`, `GetProcessId`, `SearchLogHeader`, `SearchLogDetail`
- SQL `Web/NSP/SQL/Common/LogMonitoring/`: `StartLog.sql`, `WriteLog.sql`, `FinishLog.sql` | View `Web/NSP/Views/Common/LogMonitoring/`
- DB: `TB_R_LOG_H`, `TB_R_LOG_D`, `TB_M_FUNCTION`, `TB_M_MODULE`; `Sp_Common_LogWriteHeader`, `Sp_Common_LogWriteDetail`, `Sp_Common_LogWriteFinish`
#### System Master Maintenance
- CRUD of the key/value settings used by all components.
- Controller `Web/NSP/Controllers/Common/SystemMasterMaintenanceController.cs`: `Search`, `SaveAdd`, `SaveEdit`, `Delete`, `Download`
- Repo `Web/NSP/Models/Common/SystemMasterMaintenance/SystemMasterMaintenanceRepository.cs`
- SQL `Web/NSP/SQL/Common/SystemMasterMaintenance/`: `SaveAdd.sql`, `SaveEdit.sql` | View `Web/NSP/Views/Common/SystemMasterMaintenance/`
- DB: `TB_M_SYSTEM`

### Module: User / Auth
| Concern | Path | Notes |
|---|---|---|
| Login page | `Web/NSP/Controllers/LoginController.cs`, `Web/NSP/Views/Login/Login.cshtml` | `LoginController` -> `OtpController` -> `LoginPageV2Controller` -> platform `PageController` |
| Credential check | `Web/NSP/Controllers/OtpController.cs` | `Auth`, `MfaCallback`. OTP is switched off in code |
| Session login/logout | `Web/NSP/Controllers/Common/LoginPageV2Controller.cs` | `AjaxLogin`, `Logout`, `Lock`, `Unlock` |
| Lockout | `Web/NSP/Models/Common/LoginRepository.cs`, `Web/NSP/SQL/Common/Login/` | `CheckLockLogin`, `ReleaseLockLogin`; rows in `TB_T_LOCK`; limits in `Web/NSP/Common/Constant.cs` |
| Idle check | `Web/NSP/Controllers/LoginValidateController.cs` | `ValidateLogin`, called from the layout |
| Session fixation filter | `Web/NSP/Controllers/Common/AntiSessionFixationAttribute.cs` | Global filter |
| Screen access check | `Web/NSP/Models/Common/FunctionIDRepository.cs` | `CheckValidUrl` (Referer based); `TB_M_MENU` in the Security Center DB |
| Home | `Web/NSP/Controllers/HomeController.cs`, `Web/NSP/Views/Home/Home.cshtml` | `WidgetSettings` |

### Module: Lookup
| Concern | Path | Notes |
|---|---|---|
| Material / supplier lookup, dropdowns | `Web/NSP/Controllers/Common/LookupController.cs`, `Web/NSP/Models/Common/LookupRepository.cs`, `Web/NSP/SQL/Common/Lookup/`, `Web/NSP/Views/Common/Lookup/` | `SearchMaterial`, `SearchSupplier`, `GetDropdown`, `GetSupplierDropdown`; `Dropdown.sql` builds dynamic SQL from `TB_M_SYSTEM`. `GetTaxDate` uses the `EFAKTUR` connection, which no checked-in config defines |
| Material lookup popup | `Web/NSP/Controllers/Common/MaterialLookupController.cs`, `Web/NSP/Views/Common/MaterialLookup/` | `SearchMaterial`, `SearchMaterialGrid` |

### Module: File / Upload
| Concern | Path | Notes |
|---|---|---|
| Generated-file download | `Web/NSP/Controllers/Common/FileController.cs` | `Download`, `DownloadExcel`; reads then deletes the file; security risk, see KNOWN_ISSUES.md |
| Excel upload | `Upload` action of each screen | Saves `.xlsx` to `UPLOAD_DIR`, then `RegisterODB`. Parsing is done in `Batch/NSPBatch/` |
| Templates | `Web/NSP/Templates/Upload/`, `Web/NSP/Templates/Download/` | Per module folders |
| Web upload helpers | `Web/NSP/Common/Upload/` | Parallel copy of the batch upload classes; current upload actions do not parse in-process |

## Shared/infrastructure code in Web
| Path | Purpose |
|---|---|
| `Web/NSP/Global.asax.cs` | `MvcApplication`: `Startup` registers providers, global filters, view engine, routes; `Application_BeginRequest` adds CSP |
| `Web/NSP/Common/App_Start/RouteConfig.cs` | Attribute routes, then `{controller}/{action}/{id}` |
| `Web/NSP/Common/App_Start/CustomViewEngine.cs` | Resolves nested view folders |
| `Web/NSP/Controllers/Common/BaseController.cs` | `GetCurrentUser`, `GetCurrentCompany`, `RegisterODB`, `RegisterODBInvoice`, `RegisterODBWithoutLog`, `ShowInfoMessages`, `ShowErrorMessages`, `Download`; nested `ValidateJsonAntiForgeryTokenAttribute`, `EnableCorsAttribute` |
| `Web/NSP/Common/ExceptionHandler/ExceptionHandlerAttribute.cs` | Global exception filter (NLog + error partial). `RefererException.cs` in the same folder maps to HTTP 400 |
| `Web/NSP/Common/Validation/` | `CustomValidator.cs` (conditional validation), `Mandatory.cs`, `Length.cs`, `ValidateExtraPayloadAttribute.cs`, `CustomHeader.cs` (security headers), `SanitizeInput.cs` (no effect on MVC actions) |
| `Web/NSP/Controllers/Common/ErrorHandlerController.cs`, `Web/NSP/Controllers/Common/MessageController.cs`, `Web/NSP/Controllers/Common/FunctionIDController.cs` | `ErrorPage` returns the error view; the other two declare no active actions |
| `Web/NSP/Common/Constant.cs` | Login limits, timeout, DB context names |
| `Web/NSP/Common/Helpers/ReportUtil.cs` | `CreateReport`: Telerik report with connection and procedure injected |
| `Web/NSP/Common/Repositories/BaseRepo.cs`, `Web/NSP/Common/Helpers/BaseRepoHelper.cs` | Alternative repository helper |
| `Web/NSP/Models/Common/ODBRepository.cs`, `Web/NSP/SQL/Common/ODB/Queue.sql` | `RegisterQueue`: inserts the batch queue row |
| `Web/NSP/Models/Common/LockProcess.cs`, `Web/NSP/SQL/Common/Transaction/` | `CheckLock`, `RegisterLock`, `ReleaseLock` on `TB_T_LOCK` |
| `Web/NSP/Models/Common/MessageRepository.cs` | `getTextMessage`: text from `TB_M_MESSAGE` |
| `Web/NSP/Models/Common/SystemMasterRepository.cs` | `Search`, `SearchSystemCode`: `TB_M_SYSTEM` |
| `Web/NSP/Models/Common/NPOIWriter.cs` | Excel writer |
| `Web/NSP/Views/Shared/` | `_Layout.cshtml` (CSS/JS links), `_MessagePanel.cshtml`, `_UIPaging.cshtml`, `VerticalMenu.cshtml`, `Error.cshtml` |
| `Web/NSP/Content/Bootstrap4/common/` | Project JS: `tdk.crud.js`, `tdk.download.js`, `tdk.messagebox.js`, `csp-inline-handlers.js`, `csp-paging.js` |
| `Web/NSP/AGENTS.md`, `Web/NSP/AGENTS-SCREEN-PATTERNS.md`, `Web/NSP/SKILL-build-run.md` | Existing web coding rules, screen patterns, local run guide |

- There is **no** FilterConfig, BundleConfig or WebApiConfig; global filters are in `Global.asax.cs`.
- `Web/NSP/Web.config` sections: `appSettings`, `system.web` (`httpRuntime`, `httpCookies`, `authentication`, `customErrors`), `system.webServer` (modules, handlers), `runtime` (binding redirects), `nwebsec`.
- Every new `.cs`, `.sql` or `.cshtml` file must be added to `Web/NSP/NSP.csproj` by hand.

## Batch (Batch/)
| Project | Purpose | Entry point / key files |
|---|---|---|
| BatchService | Windows Service that polls the queue | `Batch/BatchService/Program.cs`; `Batch/BatchService/CED/Daemon/CSTDBatchDaemon.cs` (`run`) |
| BatchHandler | Starts the configured shell for one queue item | `Batch/BatchHandler/CED/Handler/CSTDBatchHandler.cs` (`Run`, `ExecuteHandler`) |
| NSPBatch | Console EXE; class `<batchId>Main` is found by reflection | `Batch/NSPBatch/Program.cs` (`Main`, `getTypeByName`) |
| Common | Shared base, DAO, log and DB helpers | `Batch/Common/STD/Base/CSTDBaseReport.cs` (`ExecuteReport`), `Batch/Common/STD/DAO/CSTDBatchDAO.cs`, `Batch/Common/STD/Util/CSTDDBLogUtil.cs`, `Batch/Common/STD/Util/CSTDDBUtil.cs`, `Batch/Common/STD/Util/CSTDMapper.cs`, `Batch/Common/STD/Util/CSTDJobUtil.cs` (`RunProcess`), `Batch/Common/STD/Util/CSTDSystemMasterHelper.cs` |

Supporting files in NSPBatch: `Batch/NSPBatch/Common/Upload/XLSXUploadProcessor.cs` (class `XlsxUploadProcessor`, method `Upload`), `Batch/NSPBatch/Common/Upload/UploadConfigs.cs`, iBATIS statements in `Batch/NSPBatch/Resources/SqlMapping/`, one connection map per database in `Batch/NSPBatch/Resources/IBatisNetConfig/`, `Batch/NSPBatch/Util/` (FTP, web API).

### On-demand batch catalog (16)
Trigger: web action -> queue -> BatchService. The class name is the dispatch key; renaming it breaks the batch.

| Function: batch ID | Class | Purpose | Web trigger | Tables / procedure / files |
|---|---|---|---|---|
| XD02: CrossDockPartMasterUpload | `Batch/NSPBatch/CrossDockPartMasterUpload/CrossDockPartMasterUploadMain.cs` | Upload cross-dock parts | `CrossDockPartMasterController.UploadPartFile` | xlsx -> `TB_T_PART_CANDIDATE` -> `SP_XD02_Batch_CrossDockPartMasterUpload` |
| XD03: CrossDockPartDestinationMappingUpload | `Batch/NSPBatch/CrossDockPartDestinationMappingUpload/CrossDockPartDestinationMappingUploadMain.cs` | Upload destination mapping | `CrossDockPartMasterController.UploadDestinationFile` | xlsx -> `TB_T_PART_CANDIDATE_DEST` -> `SP_XD03_Batch_PartDestinationMappingUpload` |
| XD05: CrossDockPartMasterDADCalculation | `Batch/NSPBatch/CrossDockPartMasterDADCalculation/CrossDockPartMasterDADCalculationMain.cs` | MAD/DAD for next period | `CrossDockPartMasterController.CalcDAD` | `SP_XD05_Batch_DADVolumeCalculation`; `TB_R_ACTUAL_DEMAND_SUMMARY` -> `TB_R_PART_MAD_RESULT`, candidates, staging |
| ASN04: SubManifestUpload | `Batch/NSPBatch/SubManifestUpload/SubManifestUploadMain.cs` | Upload ASN lines | `DeliveryNoteCreationController.Upload` | xlsx -> `TB_T_ASN_UPLOAD` -> `SP_ASN04_SubManifest_Upload` -> `TB_T_ASN` |
| MD03: PartMasterMaintenanceUpload | `Batch/NSPBatch/PartMasterMaintenanceUpload/PartMasterMaintenanceUploadMain.cs` | Upload part master | `PartMasterMaintenanceController.Upload` | xlsx -> `TB_T_PART_UPLOAD` -> `SP_MD03_PartMasterMaintenance_Upload` -> `TB_T_PART_MASTER` |
| FR03: ForecastInquiryUpload | `Batch/NSPBatch/ForecastInquiryUpload/ForecastInquiryUploadMain.cs` | Upload forecast | `ForecastInquiryController.Upload` | xlsx -> `TB_T_FORECAST_UPLOAD` -> `SP_FR03_ForecastMaintenance_Data` (+) |
| TM01: TM01 | `Batch/NSPBatch/Master/TM01Main.cs` | Upload driver data | `TimelineController.Upload` | xlsx -> `TB_T_DRIVER_DATA` -> `TM01_Upload` -> `TB_R_DRIVER_DATA` |
| TM02: TM02 | `Batch/NSPBatch/Master/TM02Main.cs` | Upload order assignment | `TimelineController.Upload` | xlsx -> `TB_T_ORDER_ASSIGNMENT` -> `TM02_Upload` -> `TB_R_ORDER_ASSIGNMENT` |
| NQC03: NQCCalculation | `Batch/NSPBatch/NQCCalculation/NQCCalculationMain.cs` | NQC calculation | `NQCCalculationController.Calculate` | IFAST part list -> `TB_T_PART_LIST` -> `sp_NQC_Calculation_Batch` |
| NQC06: NQCChildPartUpload | `Batch/NSPBatch/NQCChildPartUpload/NQCChildPartUploadMain.cs` | Upload child parts | `NQCCalculationController.Upload` | xlsx -> `TB_T_CHILD_UPLOAD` -> `sp_NQCChildPart_Upload` |
| NQC01: ProductionScheduleUpload | `Batch/NSPBatch/ProductionScheduleUpload/ProductionScheduleUploadMain.cs` | Upload production schedule | `ProductionScheduleController.Upload` | xlsx -> `TB_T_PROD_SCHEDULE` -> `sp_ProductionSchedule_Upload` |
| NQC05: NQCInterfacingNQCBridge | `Batch/NSPBatch/NQCInterfacingNQCBridge/NQCInterfacingNQCBridgeMain.cs` | Send NQC to the NQC Bridge | `NQCCalculationController.Send` | `sp_NQCInterfacing_NQCBridge` (+) -> xlsx by FTP + queue row in Datahub DB |
| NQC02: NQCSynchronization | `Batch/NSPBatch/Program/nqcsynchronization/NQCSynchronizationMain.cs` | Sync NCS/LPOP to IPPCS | `NQCCalculationController.Send` | `TB_R_NCS`, `TB_R_LPOP_H` -> same tables in IPPCS (inline SQL) |
| TPS02: StockInquiry | `Batch/NSPBatch/StockInquiry/StockInquiryMain.cs` | Transfer posting to IFAST | `StockInquiryController.DoPosting` | `TB_R_STOCK` -> `TB_R_TRANSFER_POSTING` -> zipped CSV to IFAST API; SQL in `Batch/NSPBatch/Sql/TransferPostingToIFAST/` |
| 0403: ReportPainter | `Batch/NSPBatch/Program/reportpainter/ReportPainterMain.cs` | Run a stored report query | `ReportPainterRetrievalController.RunBatch` | `TB_M_REPORT_PAINTER_H` query -> xlsx in `0403` / `PATH_DOWNLOAD` |
| IT01: YellowLineCYStockCalculation | `Batch/NSPBatch/YellowLineCYStockCalculation/YellowLineCYStockCalculationMain.cs` | Yellow-line / CY stock | `YellowLineandCYStockController.Calculate` | Oracle, SPEX, IFAST -> `TB_T_*` -> `Sp_YellowLineandCYStock_GetMasterPart` (+), `Sp_YellowLineandCYStock_Calculation` (+) |

- New batch = `<Id>Main` class + csproj entry + `TB_M_BATCH` row (example `Database/EA021_ODB/dbo/Data/Seed_CrossDockPartMasterUploadBatch.sql`) + a web trigger.
- Upload column definitions are data in `TB_M_UPLOAD_CONFIG_H/_D`, except XD02/XD03, which build the configuration in code.

## Scheduler (BatchScheduler/)
NSPJob is a Hangfire host running as a Windows Service. Entry `BatchScheduler/NSPJob/Program.cs`; schedules in `BatchScheduler/NSPJob/JobConfig.json` (matched by `job-type`; time zone SE Asia Standard Time).
Every job has `Execute` -> `ProcessData`, a `FunctionId` field, and SQL under `BatchScheduler/NSPJob/Sql/`. "SURR" = Surrounding system (Oracle).

| ID | Class (`BatchScheduler/NSPJob/Job/`) | Cron | SQL folder (`BatchScheduler/NSPJob/Sql/`) | What it does |
|---|---|---|---|---|
| CO01 | `DBArchivingAndPurgingJob.cs` | `0 1-23 * * *` (two entries: DB_PURGING, DB_ARCHIVING) | - | `Sp_CO01_ProcessDbPurging`, `Sp_CO01_ProcessDbArchiving`, driven by `TB_M_DB_ARCHIVE_PURGE_CONFIG` |
| OD01 | `InterfaceOrderFromSurrToNSPJob.cs` | `0 5 * * *` | `InterfaceOrderFromSurrToNSP/` | SURR PO + kanban -> `TB_T_B03_PO_DOMESTIC`, `TB_T_B16_KANBAN_FILE` -> `SP_OD0S1_INTERFACE_DATA_FINAL_ORDER` (stub in repo) |
| OD02 | `InterfaceOrderFromNSPToADMJob.cs` | `30 5 * * *` | `InterfaceOrderPartFromNSPToADM/` | `SP_OD02_SEND_ORDER_PART_TO_ADM_BATCH_PROCESS` -> TXT + CTF to ADM by FTP; sets `SEND_PO_ADM_FLAG` |
| OD03 | `InterfaceDDDFromSurrToNSPJob.cs` | `30 6 * * *` | `InterfaceDDDFromSurrToNSP/` | SURR DDD -> `TB_T_H0260_DDD_INFO_DETAIL` -> adjusts `TB_R_PRA_DAILY_ORDER_*` |
| ASN10 | `InterfaceDeliveryNoteASNtoSurrounding.cs` | `55 5-23,0-1 * * *` | `InterfaceDeliveryNoteASNtoSurrounding/` | `TB_R_DAILY_ORDER_*` -> SURR `TB_R_SUPPLIER_ASN`; sets `SEND_ASN_FLAG` |
| GR02 | `InterfaceGRFromNSPToADMJob.cs` | `30 6 * * *` | `InterfaceGRFromNSPToADM/` | `SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS`, `SP_GR02_SEND_ORDER_TO_ADM_BATCH_GENERATE_CTF` -> TXT + CTF to ADM by FTP; sets `SEND_GR_ADM_FLAG` |
| GRS01 | `InterfaceStatusGRFromSurroundingToNSPJob.cs` | `0 4 * * *` | `InterfaceStatusGRFromSurroundingToNSPJob/` | SURR receiving -> `TB_T_H0204_RECEIVING_UPDATE` -> `SP_GR01_UpdateGRStatus` |
| BN01 | `InterfaceUpdateBinningStatusFromSurrToNSPJob.cs` | `0 5 * * *` | `InterfaceUpdateBinningStatusFromSurrToNSP/` | SURR receiving operation -> `TB_T_H0208_RECEIVING_OPERATION` -> `SP_BN01_UPDATE_BINNING_STATUS` (+) |
| FR01 | `InterfaceForecastFromSurroundingToNSPJob.cs` | `30 3 15-31 * *` | `InterfaceForecastFromSurroundingToNSPJob/` | SURR preliminary calculation -> `TB_T_H0252_PRELIMINARY_CAL` -> `SP_FR01_TEMPORARY_DATAS` (+) |
| MD01 | `InterfaceMasterSupplierFromSurroundingToNSPJob.cs` | `30 1 * * *` | `InterfaceMasterSupplierFromSurroundingToNSPJob/` | SURR supplier -> `TB_M_SUPPLIER` |
| MD02 | `InterfacePartMasterFromSurroundingToNSPJob.cs` | `30 2 * * *` | `InterfacePartMasterFromSurroundingToNSPJob/` | SURR procurement control -> `TB_T_H0124_PROCUREMENT_CONTROL` -> `TB_M_PART_MASTER` |
| MD04 | `InterfaceMasterPickingOperationFromSurrToNSP.cs` | `30 3 * * *` | `InterfacePickingOperationFromSurrToNSP/` | `TB_M_H0107_PICKING_OPERATION`, full replace |
| MD05 | `InterfaceBinningAreaMasterFromSurrToNSPJob.cs` | `30 2 * * *` | `InterfaceBinningAreaMasterFromSurrToNSP/` | SURR binning area -> `TB_T_DOCK` -> `TB_M_DOCK` |
| CM01 | `InterfaceCalendarFromSurrToNSPJob.cs` | `30 23 * * *` | `InterfaceCalendarFromSurrToNSPJob/` | `TB_M_H0131_CALENDAR`, full replace |
| TPS02 | `TransferPostingToIFASTJob.cs` | `30 7 1 * *` | `TransferPostingToIFAST/` | Monthly transfer posting to IFAST. Twin of the StockInquiry batch with **different SQL** |

- Shared: `BatchScheduler/NSPJob/Common/DBLogger.cs` (`WriteLogHeader`, `WriteLogDetail`, `WriteLogFinish`), `BatchScheduler/NSPJob/Common/SkipConcurrentExecutionAttribute.cs`, `BatchScheduler/NSPJob/Common/SkipWhenPreviousJobIsRunningAttribute.cs`, `BatchScheduler/NSPJob/Common/JobFailedException.cs`, `BatchScheduler/NSPJob/Util/WebAPIUtil.cs`; DTOs in `BatchScheduler/NSPJob/Models/`.
- `BatchScheduler/NSPJobDashboard/Program.cs` maps the Hangfire dashboard on the same storage. It has no MVC controllers; Razor pages in `BatchScheduler/NSPJobDashboard/Pages/` are template pages. NSPJob also serves a dashboard at its own root.

## Database (Database/)
| What | Path pattern |
|---|---|
| Main DB project | `Database/EA021_DB/EA021_DB.sqlproj` |
| Queue DB project | `Database/EA021_ODB/EA021_ODB.sqlproj` |
| Table | `Database/EA021_DB/dbo/Tables/<TABLE>.sql`; Intak and yellow-line tables use prefix `Create_`; queue tables in `Database/EA021_ODB/dbo/Tables/` |
| Procedure | `Database/EA021_DB/dbo/Stored Procedures/<NAME>.sql`. Mixed case (`SP_`, `Sp_`, `sp_`): search case-insensitively |
| Function / view / sequence | `Database/EA021_DB/dbo/Functions/`, `Database/EA021_DB/dbo/Views/VW_XD11_CONTROL.sql`, `Database/EA021_DB/dbo/Sequences/SEQUENCE_ProcessID.sql` |
| Manual data scripts | `Database/EA021_DB/dbo/Data/`, `Database/EA021_ODB/dbo/Data/` |
| Migration / deploy | `Database/EA021_DB/Migrations/` (`Deploy_XD11.ps1`) |
| Test seeds | `Database/EA021_DB/TestData/` |
| Messages | `Database/EA021_DB/Seed_CrossDockPartMasterMessages.sql`, `Database/EA021_DB/Seed_XD09_XD10_Messages.sql`, `Database/EA021_DB/Seed_XD11_Messages.sql` |
| Menu / authorization | `Database/GLOBAL_SC/` |

File name can differ from object name: `RegisterODBLog.sql` defines `Sp_NSP_RegisterODBLog`; `TM01_Upload_1.sql` and `tm01_upload.sql` both define `TM01_Upload`. Some files are UTF-16 and are skipped by plain grep (`sp_NQC_Calculation_Batch.sql`, `sp_NQCChildPart_Upload.sql`, `Create_Sp_IntakMaintenance_SaveAdd.sql`).

| Domain | Core tables (details in DATABASE.md) |
|---|---|
| PO | `TB_R_PRA_DAILY_ORDER_MANIFEST`, `TB_R_PRA_DAILY_ORDER_PART`, `TB_R_PRA_DAILY_ORDER_KANBAN` |
| ASN / GR | `TB_R_DAILY_ORDER_MANIFEST`, `TB_R_DAILY_ORDER_PART`, `TB_T_ASN`, `TB_R_CASE_LABEL_LAST_SEQ`, `TB_T_H0204_RECEIVING_UPDATE`, `TB_S_GR_TO_ADM` |
| Cross dock | `TB_R_H0253_ORDER_CONTROL_PRE`, `TB_R_INSTRUCTION_H`, `TB_R_INSTRUCTION_D`, `TB_M_PART_CANDIDATE`, `TB_M_PART_CANDIDATE_DEST` |
| Master | `TB_M_PART_MASTER`, `TB_M_SUPPLIER`, `TB_M_SUB_SUPPLIER`, `TB_M_DOCK`, `TB_M_H0131_CALENDAR` |
| Forecast / NQC | `TB_T_FORECAST`, `TB_T_H0252_PRELIMINARY_CAL`, `TB_R_PRODUCTION_SCHEDULE`, `TB_R_NCS`, `TB_R_LPOP_H` |
| Stock / inventory | `TB_R_STOCK`, `TB_R_TRANSFER_POSTING`, `TB_R_YELLOW_LINE_CY_STOCK_HEADER`, `TB_R_YELLOW_LINE_CY_STOCK_DETAIL` |
| System | `TB_M_SYSTEM`, `TB_M_MESSAGE`, `TB_M_FUNCTION`, `TB_M_MODULE`, `TB_R_LOG_H`, `TB_R_LOG_D`, `TB_T_LOCK`, `TB_M_UPLOAD_CONFIG_H`, `TB_M_INTERFACE_FILE` |
| Queue (EA021_ODB) | `TB_M_BATCH`, `TB_R_BATCH_QUEUE`, `TB_L_BATCH_STATUS_LOG` |

## Talend (Talend/)
Files: `Talend/workspace/NSP/process/NSP/<job>_0.1.item`, with a `.properties` file beside each. Edit in Talend Studio only. No schedule is stored in the repo. `.item` files contain credentials: never quote them.

| Job (`<job>`) | Purpose | Source -> target |
|---|---|---|
| `ActualDemandSummarySync` | Demand sync, input for XD05 | SURR -> NSP `TB_R_ACTUAL_DEMAND_SUMMARY` |
| `NSP_TPS01_SurroundingStockToNSP` | Stock movements | SURR shipping/binning -> NSP `TB_R_STOCK` |
| `NSP_GR03_NSPToIPPCS` | Send completed GR | NSP `TB_R_DAILY_ORDER_*` (STATUS 2) -> IPPCS; NSP STATUS becomes 3 |
| `NSP_GR04_IPPCStoNSP` | Return receive status | IPPCS -> `TB_T_DAILY_ORDER_MANIFEST_TALENT` -> `TB_R_DAILY_ORDER_MANIFEST` |
| `NSP_MF01_NSPForcastToIPPCS` | Send forecast | `TB_T_H0252_PRELIMINARY_CAL` -> `TB_T_FORECAST` -> IPPCS |
| `NSP_PM01_NSPPartMasterToIPPCS` | Send part master | `TB_M_PART_MASTER` -> IPPCS |
| `NSP_PM02_NSPPartListToSPEX` | Send part list | `TB_M_PART_MASTER` -> SPEX |
| `NSP_PM03_NSPtoIFAST` | Send material master | `TB_M_PART_MASTER` -> IFAST/ICS |
| `NSP_INV05_SPEXToSurrounding` | Local invoice | SPEX -> SURR |
| `NSP_INV06_SPEXShipmentToSurrounding` | Shipment | SPEX -> SURR |
| `NSP_INV08_SPEXExportInvoiceToSurr` | Export invoice | SPEX -> SURR |
| `NSP_RC01_SurrReadyCargoToSPEX` | Ready cargo container update | SURR -> SPEX |
| `NSP_RC02_SurroundingToSPEX` | Vanning update | SURR -> SPEX |
| `NSP_RC03_PackingPartSurrToSPEX` | Packing completion | SURR -> SPEX |

INV and RC jobs never touch the NSP database.

## Configuration files index
Key names only. Files marked **S** contain secrets: do not quote, log or copy their values.

| File | Component | Keys / notes |
|---|---|---|
| `Web/NSP/Web.config` **S** | Web | `MfaUrl`, `MfaSecretKey`, auth, cookies, request size, binding redirects |
| `Web/NSP/Configurations/System.config` | Web | `Deployment-Context`, `Development-Stage`, `Default-Locale`, `Home-Folder` |
| `Web/NSP/Configurations/Database-DEV.config` **S**, `Web/NSP/Configurations/Database-DEVBackup.config` **S**, `Web/NSP/Configurations/Database-Local.config` **S** | Web | Connections `NSP`, `ODB`, `SecurityCenter`, `ORACLE` |
| `Web/NSP/Configurations/Menu-DEV.xml`, `Web/NSP/Configurations/Menu-Local.xml` | Web | Menu; Local lacks `NQCCalculation` |
| `Web/NSP/Configurations/SingleSignOn-DEV.config` | Web | `Url`; SSO is disabled in code |
| `Web/NSP/NLog.config` | Web | File target `ErrorLog/logfile.txt` |
| `Batch/Common/Resources/SystemConfig.xml` **S**, `Batch/BatchHandler/Resources/SystemConfig.xml` **S** | Batch | `db_*`, `bfw_db_*`, `spex_db_*`, `ifast_db_*`, `ippcs_db_*`, `surrounding_db_*`, `ftp_*`, `smtp_*` |
| `Batch/Common/Resources/Log4NetConfig/Log4net.xml`, `Batch/NSPBatch/app.config` | Batch | log4net appenders |
| `BatchScheduler/NSPJob/appsettings.json` **S** | Scheduler | `ConnectionStrings` (`Default`, `NSP`, `DPV`), `DashboardAuthc`, `Serilog` |
| `BatchScheduler/NSPJob/JobConfig.json` | Scheduler | Job type, cron, time zone, queue |
| `BatchScheduler/NSPJobDashboard/appsettings.json` **S** | Dashboard | `ConnectionStrings`, `DashboardAuthc` |
| `.gitlab-ci.yml` **S** | CI | Build/deploy jobs with path filters |
| `Web/build.xml`, `Batch/NSPBatch/copy-build.xml`, `Batch/BatchService/copy-build.xml`, `BatchScheduler/NSPJob/build.xml` | Deploy | Copy targets |

## Cross-reference: business ID to components
Web = screen block above; batch, job and procedure names as in the catalogs. "-" = none found.

| ID | Web screen | Batch / scheduler | Procedure | Talend / partner |
|---|---|---|---|---|
| ASN01, ASN02 | CaseLabelPrinting | - | `Sp_ASN02_GenerateCaseLabel` | - |
| ASN03 | DeliveryNoteCreation | - | `Sp_ASN03_SubmitASN` | - |
| ASN04 | DeliveryNoteCreation | batch SubManifestUpload | `SP_ASN04_SubManifest_Upload` | - |
| ASN07, ASN08 | DeliveryNoteASNInquiry | - | `Sp_ASN07_GenerateDeliveryNote`, `Sp_ASN08_GenerateSupplierManifest` | - |
| ASN10 | - | job InterfaceDeliveryNoteASNtoSurrounding | inline SQL | SURR |
| OD01 | ServicePartOrder (view) | job InterfaceOrderFromSurrToNSPJob | `SP_OD0S1_INTERFACE_DATA_FINAL_ORDER` | SURR |
| OD02 | - | job InterfaceOrderFromNSPToADMJob | `SP_OD02_SEND_ORDER_PART_TO_ADM_BATCH_PROCESS`, `SP_OD02_SEND_ORDER_PART_NSP_TO_ADM_BATCH_GENERATE_CTF` | ADM (FTP) |
| OD03 | - | job InterfaceDDDFromSurrToNSPJob | inline SQL | SURR |
| OD06 | ServicePartOrder | - | `Sp_OD06_GenerateKanbanReport` | - |
| GR01 / GRS01 | ASN Inquiry (view) | job InterfaceStatusGRFromSurroundingToNSPJob | `SP_GR01_UpdateGRStatus` | SURR |
| GR02 | - | job InterfaceGRFromNSPToADMJob | `SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS` | ADM (FTP) |
| GR03, GR04 | ASN Inquiry (view) | - | - | `NSP_GR03_NSPToIPPCS`, `NSP_GR04_IPPCStoNSP` |
| BN01 | - | job InterfaceUpdateBinningStatusFromSurrToNSPJob | `SP_BN01_UPDATE_BINNING_STATUS` (+) | SURR |
| XD02 | CrossDockPartMaster | batch CrossDockPartMasterUpload | `SP_XD02_Batch_CrossDockPartMasterUpload` | - |
| XD03 | CrossDockPartMaster | batch CrossDockPartDestinationMappingUpload | `SP_XD03_Batch_PartDestinationMappingUpload` | - |
| XD04 | - | - | - | `ActualDemandSummarySync` (watermark code XD04) |
| XD05 | CrossDockPartMaster | batch CrossDockPartMasterDADCalculation | `SP_XD05_Batch_DADVolumeCalculation` | uses XD04 data |
| XD06 and later interfaces | - | not in this repo | - | rows wait in `TB_H_STG_*` |
| XD09 | AsnCrossDockCreation (`ReMap`) | - | `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | - |
| XD10 | AsnCrossDockCreation | - | `SP_XD10_*` (8) | - |
| XD11 | ChangeOrderNumber | - | `SP_XD11_SEARCH`, `SP_XD11_EXPAND`, `SP_XD11_CHANGE` | - |
| MD01, MD04, MD05, CM01 | - | jobs, see scheduler table | inline SQL | SURR |
| MD02 | PartMasterMaintenance (view) | job InterfacePartMasterFromSurroundingToNSPJob | inline SQL | SURR |
| MD03 | PartMasterMaintenance | batch PartMasterMaintenanceUpload | `SP_MD03_PartMasterMaintenance_Upload` | - |
| PM01, PM02, PM03 | PartMasterMaintenance (`Submit` resets send flags) | - | - | `NSP_PM01_NSPPartMasterToIPPCS`, `NSP_PM02_NSPPartListToSPEX`, `NSP_PM03_NSPtoIFAST` |
| FR01 | - | job InterfaceForecastFromSurroundingToNSPJob | `SP_FR01_TEMPORARY_DATAS` (+) | SURR, then MF01 |
| FR03 | ForecastInquiry | batch ForecastInquiryUpload | `SP_FR03_ForecastMaintenance_Data` (+) | - |
| MF01 | ForecastInquiry (view) | - | - | `NSP_MF01_NSPForcastToIPPCS` |
| NQC01 | ProductionSchedule | batch ProductionScheduleUpload | `sp_ProductionSchedule_Upload` | - |
| NQC02 | NQCCalculation | batch NQCSynchronization | manual script `trigger_NQC_sync_IPPCS.sql` | IPPCS |
| NQC03 | NQCCalculation | batch NQCCalculation | `sp_NQC_Calculation_Batch` | IFAST (read) |
| NQC05 | NQCCalculation | batch NQCInterfacingNQCBridge | `sp_NQCInterfacing_NQCBridge` (+) | NQC Bridge / Datahub |
| NQC06 | NQCCalculation | batch NQCChildPartUpload | `sp_NQCChildPart_Upload` | - |
| TM01, TM02 | Timeline | batches TM01, TM02 | `TM01_Upload`, `TM02_Upload` | - |
| TPS01 | StockInquiry (view) | - | - | `NSP_TPS01_SurroundingStockToNSP` |
| TPS02 | StockInquiry | batch StockInquiry **and** job TransferPostingToIFASTJob | SQL files | IFAST API |
| IT01 | YellowLineandCYStock | batch YellowLineCYStockCalculation | `Sp_YellowLineandCYStock_Calculation` (+) | SURR, SPEX, IFAST (read) |
| 0403 | ReportPainterRetrieval | batch ReportPainter | query text in table | any configured DB |
| CO01 | - | job DBArchivingAndPurgingJob | `Sp_CO01_ProcessDbArchiving`, `Sp_CO01_ProcessDbPurging` | - |
| INV05, INV06, INV08, RC01, RC02, RC03 | - | - | - | SPEX <-> SURR only |

## Not compiled / dead code
Do not edit these expecting an effect. Do not delete them without approval.

| Path | State |
|---|---|
| `Web/NSP/Controllers/Master/StockTakingPeriodMaintenanceController.cs`, `Web/NSP/Models/Master/StockTakingPeriodMaintenance/`, `Web/NSP/SQL/Master/StockTakingPeriodMaintenance/`, `Web/NSP/Views/Master/StockTakingPeriodMaintenance/` | Screen not in `NSP.csproj` nor in the menu |
| `Web/NSP/Controllers/IrisController.cs`, `Web/NSP/Views/Shared/_IrisChatFloating.cshtml`, `Web/NSP/Views/Shared/_IrisChatInline.cshtml` | IRIS chat, not compiled or referenced |
| `Web/NSP/SQL/Master/CrossDockPartMaster/AddPartOptions.sql` | Used by code but not in `NSP.csproj` |
| `Web/NSP/Common/App_Start/AutoLogoutModule.cs` | Not registered |
| `Web/NSP/Common/App_Start/MessageListWriter.cs` | Called at startup; body commented out |
| `Web/NSP/Controllers/DefaultController.cs` | `Index` has no matching view |
| `Batch/BatchHandler/Program.cs`, `Batch/BatchHandler/CED/Daemon/CSTDBatchDaemon.cs` | Legacy daemon. The live one is in `Batch/BatchService/CED/Daemon/` |
| `Batch/NSPBatch/Common/BatchTemplateMain.cs` | Empty template |
| `Batch/NSPBatch/Program/invoiceverification/InvoiceVerificationMain.cs` | Fully commented out |
| `Batch/NSPBatch/Common/Upload/UploadMain.cs` | Helper, not a batch |
| `BatchScheduler/NSPJob/Job/SampleJob.cs` | Sample; cron never matches |
| `BatchScheduler/NSPJob/Job/FileArchivingAndPurging.cs` | Throws `NotImplementedException`; not scheduled |
| `BatchScheduler/NSPJob/Common/PermitAllAuthorizationFilter.cs` | No use found |
| `Web/.gitlab-ci.yml`, `Web/UpgradeLog.htm` | Leftovers from other projects |

Repository methods that point to missing SQL files: `PartMasterMaintenanceRepository.Generate` / `UpdateLastSeq`, `SubSupplierMaintenanceRepository.Generate` / `UpdateLastSeq`, `FunctionIDRepository.GetLockedProcessId`.

## UNVERIFIED
- 14 procedures called by code have no definition under `Database/`: from web, the 8 marked (+) in the Ordering, ASN and Yellow Line blocks; from batch, `SP_FR03_ForecastMaintenance_Data`, `sp_NQCInterfacing_NQCBridge`, `Sp_YellowLineandCYStock_GetMasterPart`, `Sp_YellowLineandCYStock_Calculation`; from scheduler, `SP_BN01_UPDATE_BINNING_STATUS`, `SP_FR01_TEMPORARY_DATAS`. They may exist only in the deployed databases. `SP_OD0S1_INTERFACE_DATA_FINAL_ORDER` is present but only as a stub.
- Deployed `TB_M_BATCH` rows (shell path, priority, concurrency) and any schedule changed by hand in Hangfire.
- When and where Talend jobs run, and which are live.
- Which TPS02 implementation is authoritative.
- What fills `TB_R_H0253_ORDER_CONTROL_PRE` and what sends `TB_H_STG_APPOLE_*` / `TB_H_STG_GTOPAS`: nothing in this repo does.
- IDs in screen titles come from code literals or procedure names; the official function list (`TB_M_FUNCTION`) is only partly in the repo.
