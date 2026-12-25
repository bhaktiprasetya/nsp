# Business Rules

Rules found in NSP code and SQL. Tables: `DATABASE.md`. Record movement: `DATA_FLOW.md`. Defects: `KNOWN_ISSUES.md`.

## Legend

| Tag | Meaning |
|---|---|
| VERIFIED | Read directly in the referenced method, SQL file or procedure. It says what the code does, not that the business confirmed it, and nothing was executed |
| ASSUMED | Inferred from names, comments or related code. Confirm before relying on it |

- **Type**: validation, status transition, processing condition, constraint.
- Procedure names without a path are in the folder `Stored Procedures` under `Database/EA021_DB/dbo`; the file for each is listed in `DATABASE.md`.
- `GROUP/CODE` means a `TB_M_SYSTEM` row. Its value lives in the database, not in this repository.
- `MNSP...` codes are message IDs in `TB_M_MESSAGE`.
- "PRA" is the purchase order copy in `TB_R_PRA_DAILY_ORDER_*`; "ASN" data is in `TB_R_DAILY_ORDER_*`.
- Company `1000` is the internal company; any other company code is treated as a supplier.

## ASN (delivery note creation and case labels)

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-ASN-01 | An ASN row needs a delivery quantity other than 0 (MNSPSTD103E) and a case number (MNSPSTD113E) | validation | `Web/NSP/Controllers/ASN/DeliveryNoteCreationController.cs` SaveEditASN | VERIFIED |
| BR-ASN-02 | Delivery date must fall between today plus `ASN_DELIVERY/DATE_FROM_DLV` and today plus `ASN_DELIVERY/DATE_TO_DLV` (MNSPSTD120E) | validation | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/ASNSaveEdit.sql` | VERIFIED |
| BR-ASN-03 | Total delivery quantity for a PO line cannot exceed its remaining quantity (MNSPASN006E) | constraint | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/ASNSaveEdit.sql` | VERIFIED |
| BR-ASN-04 | RIT is mandatory and cannot be `RSXX` (MNSPSTD102E); case number is exactly 8 characters (MNSPSTD127E) | validation | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/ASNSaveEdit.sql` | VERIFIED |
| BR-ASN-05 | A case number is rejected (MNSPSTD121E) when it repeats the same manifest item, or when supplier, date, RIT or route differ from its other rows | constraint | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/ASNSaveEdit.sql` | VERIFIED |
| BR-ASN-06 | BR-ASN-05 exists because one physical case travels in one delivery | constraint | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/ASNSaveEdit.sql` | ASSUMED |
| BR-ASN-07 | A case label must exist in `TB_R_CASE_LABEL_LAST_SEQ` and must not already be used by another ASN | constraint | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/IsCaseNoCantbeUsed.sql` | VERIFIED |
| BR-ASN-08 | The first 6 case characters are supplier or sub-supplier code, plant and initial palletize; the pool for them must exist | validation | `Web/NSP/Controllers/ASN/DeliveryNoteCreationController.cs` SaveEditASN | VERIFIED |
| BR-ASN-09 | Only PO lines with `REMAIN_QTY > 0` can be selected | processing condition | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/SubmanifestSearch.sql` | VERIFIED |
| BR-ASN-10 | A user can hold at most `ASN_CREATION/MAX_RECORD` working rows (MNSPASN008E) | constraint | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/SubmanifestSubmit.sql` | VERIFIED |
| BR-ASN-11 | "Delete all" by company 1000 removes every user's working rows; other users remove only their own | processing condition | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/ASNDeleteAllRow.sql` | VERIFIED |
| BR-ASN-12 | Submit takes a global application lock, so one submit runs at a time for all users (MNSPSTD101E) | processing condition | `Web/NSP/Controllers/ASN/DeliveryNoteCreationController.cs` SubmitASN, SubmitSubmanifest | VERIFIED |
| BR-ASN-13 | Submit creates the ASN with STATUS 0 and FTP, ASN and GR send flags 0, reduces PRA `REMAIN_QTY`, then empties `TB_T_ASN` | status transition | `Sp_ASN03_SubmitASN` | VERIFIED |
| BR-ASN-14 | ASN number = supplier + plant + day + month code + year + sequence. The sequence is a row count plus 1 | processing condition | `Sp_ASN03_SubmitASN` | VERIFIED |
| BR-ASN-15 | Label generation: quantity above 0 and at most 100, pool initialized, enough unused labels | validation | `SP_ASN02_ValidateGenerateCaseLabel` | VERIFIED |
| BR-ASN-16 | Label print quantity is also limited by `CASE_LABEL/MAX_PRINT`, and a supplier can print only for its own code | validation | `Web/NSP/Controllers/ASN/CaseLabelPrintingController.cs` Generate | VERIFIED |
| BR-ASN-17 | Only company 1000 or "admin" users can initialize label sequences | constraint | `Web/NSP/Controllers/ASN/CaseLabelPrintingController.cs` InitializeSequences | VERIFIED |
| BR-ASN-18 | Upload checks mandatory (MNSPASN001E), duplicate (002E), format (003E) and length (004E) | validation | `SP_ASN04_SubManifest_Upload` | VERIFIED |
| BR-ASN-19 | Uploaded delivery quantity cannot exceed remaining quantity (MNSPASN009E); delivery date cannot be before today (MNSPASN010E) | validation | `SP_ASN04_SubManifest_Upload` | VERIFIED |
| BR-ASN-20 | Only upload rows with `ERR_FLAG = 'N'` reach `TB_T_ASN`, so a file can load partially | processing condition | `SP_ASN04_SubManifest_Upload` | VERIFIED |
| BR-ASN-21 | An ASN is sent to Surrounding when `SEND_ASN_FLAG` is null, empty, `N` or `0` and `SEND_ASN_DT` is null or 1900-01-01. The flag then becomes `Y` | processing condition | `BatchScheduler/NSPJob/Sql/InterfaceDeliveryNoteASNtoSurrounding/GetASN.sql`, `BatchScheduler/NSPJob/Sql/InterfaceDeliveryNoteASNtoSurrounding/UpdateASN.sql` | VERIFIED |

## PO (purchase order, OD)

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-PO-01 | PO and kanban extraction from Surrounding is incremental, using a watermark kept in the Surrounding database | processing condition | `BatchScheduler/NSPJob/Job/InterfaceOrderFromSurrToNSPJob.cs` | VERIFIED |
| BR-PO-02 | Staged POs become PRA orders in the procedure called after extraction. The committed procedure is a stub, so its rules cannot be read | processing condition | `SP_OD0S1_INTERFACE_DATA_FINAL_ORDER` | ASSUMED |
| BR-PO-03 | PRA orders go to ADM when `SEND_PO_ADM_FLAG = 'N'` and `SEND_PO_ADM_DT` is null | processing condition | `SP_OD02_SEND_ORDER_PART_TO_ADM_BATCH_PROCESS` | VERIFIED |
| BR-PO-04 | Only rows with validation status OK and not yet sent are written to the order file | processing condition | `SP_OD02_SEND_ORDER_PART_TO_ADM_BATCH_PROCESS` | VERIFIED |
| BR-PO-05 | After the job runs without an error flag, `SEND_PO_ADM_FLAG` becomes `Y` with a send date | status transition | `BatchScheduler/NSPJob/Sql/InterfaceOrderPartFromNSPToADM/UpdateFlagPRADOM.sql` | VERIFIED |

## Delivery adjustment (OD03, DDD)

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-OD-01 | PO parts with STATUS 99 or 2 are not adjusted | processing condition | `BatchScheduler/NSPJob/Sql/InterfaceDDDFromSurrToNSP/UpdateDDD.sql` | VERIFIED |
| BR-OD-02 | An adjustment larger than remaining plus delivered quantity is skipped | constraint | `BatchScheduler/NSPJob/Sql/InterfaceDDDFromSurrToNSP/UpdateDDD.sql` | VERIFIED |
| BR-OD-03 | A part that is fully cancelled with nothing delivered gets STATUS 99. The PO manifest gets 99 when all its parts are 99, or 2 when delivered plus cancelled equals ordered | status transition | `BatchScheduler/NSPJob/Sql/InterfaceDDDFromSurrToNSP/UpdateDDD.sql` | VERIFIED |
| BR-OD-04 | Kanbans are cancelled (STATUS 99) starting from the highest serial number | processing condition | `BatchScheduler/NSPJob/Sql/InterfaceDDDFromSurrToNSP/UpdateDDD.sql` | VERIFIED |

## Receiving / GR

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-GR-01 | A receipt matches an ASN line on ASN number, PO number, PO item, part number and case number | processing condition | `SP_GR01_UpdateGRStatus` | VERIFIED |
| BR-GR-02 | Only ASN lines with STATUS 0, no actual quantity and no actual date accept a receipt. A line is therefore received once | processing condition | `SP_GR01_UpdateGRStatus` | VERIFIED |
| BR-GR-03 | A completely received manifest gets STATUS 2 and a complete date; a manifest with a short-received line gets STATUS 1 | status transition | `SP_GR01_UpdateGRStatus` | VERIFIED |
| BR-GR-04 | The PRA manifest is complete only when delivered equals ordered, part STATUS is 2 and remaining quantity is 0 | status transition | `SP_GR01_UpdateGRStatus` | VERIFIED |
| BR-GR-05 | The run commits only if at least one PRA complete or partial set was built; otherwise all updates roll back | processing condition | `SP_GR01_UpdateGRStatus` | VERIFIED |
| BR-GR-06 | GR goes to ADM for suppliers in `SEND_GR_TO_ADM/SUPPLIER_CD` with STATUS 2 or higher and no earlier send flag or date | processing condition | `SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS` | VERIFIED |
| BR-GR-07 | Any length violation blocks the whole GR file (receive no 11, invoice 10, PO 16, supplier 10, part 20) | validation | `BatchScheduler/NSPJob/Sql/InterfaceGRFromNSPToADM/GetLengthValidation.sql`, `BatchScheduler/NSPJob/Job/InterfaceGRFromNSPToADMJob.cs` | VERIFIED |
| BR-GR-08 | Receive number = year + converted month + day + 5-digit sequence from `TB_M_RECEIVENO` | processing condition | `SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS` | VERIFIED |
| BR-GR-09 | `SEND_GR_ADM_FLAG` becomes `Y` only when the job error flag is 0 | status transition | `BatchScheduler/NSPJob/Sql/InterfaceGRFromNSPToADM/UpdateFlagDOM.sql` | VERIFIED |

## Cross dock parts (XD02, XD03, XD05)

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-XDP-01 | Part status, number, name, period, Min MAD, PCS/Case and Max Case/Day are required and numbers cannot be negative. Editing is allowed only in the current period | validation | `Web/NSP/Controllers/Master/CrossDockPartMasterController.cs` SavePart | VERIFIED |
| BR-XDP-02 | Part + period is unique, and part + period + destination + order type is unique (error 51001) | constraint | `Web/NSP/Controllers/Master/CrossDockPartMasterController.cs` SavePart, `Web/NSP/SQL/Master/CrossDockPartMaster/InsertDestination.sql` | VERIFIED |
| BR-XDP-03 | Allocated Case/Day cannot exceed the part's Max Case/Day (51002); an earlier period cannot be changed (51003) | constraint | `Web/NSP/SQL/Master/CrossDockPartMaster/UpdateDestination.sql` | VERIFIED |
| BR-XDP-04 | Setting a part to status 2 (inactive) sets its destination allocations to 0. A change resets `SYNC_STATUS` to 0 and writes staging rows | status transition | `Web/NSP/SQL/Master/CrossDockPartMaster/UpdatePart.sql` | VERIFIED |
| BR-XDP-05 | Part upload: valid part master entry today, part number up to 12 characters, whole non-negative numbers, no duplicate part + period, and the period must be next month. Any error rejects the file | validation | `SP_XD02_Batch_CrossDockPartMasterUpload` | VERIFIED |
| BR-XDP-06 | Part status must exist in `TB_M_SYSTEM` type `XDOCK_PART_STATUS` | validation | `SP_XD02_Batch_CrossDockPartMasterUpload` | VERIFIED |
| BR-XDP-07 | Mapping upload: part + period, destination and order type (`XDOCK_ORDER_TYPE`) must exist, and the file plus current mapping cannot exceed Max Case/Day | validation | `SP_XD03_Batch_PartDestinationMappingUpload` | VERIFIED |
| BR-XDP-08 | Uploads accept `.xlsx` with exact headers, and the loaded row count must equal the expected count | validation | `Batch/NSPBatch/CrossDockPartMasterUpload/CrossDockPartMasterUploadMain.cs`, `Batch/NSPBatch/CrossDockPartDestinationMappingUpload/CrossDockPartDestinationMappingUploadMain.cs` | VERIFIED |
| BR-XDP-09 | DAD calculation: target period = source + 1 month. A part is active when average MAD is at least Min MAD, otherwise inactive | status transition | `SP_XD05_Batch_DADVolumeCalculation` | VERIFIED |
| BR-XDP-10 | A destination is kept when its MAD is at least the part's Min MAD. Max Case/Day is split by each destination's share of the kept total | processing condition | `SP_XD05_Batch_DADVolumeCalculation` | VERIFIED |
| BR-XDP-11 | The screen blocks a new calculation while an XD05 log is in progress (`PROCESS_STS = '4'`) | processing condition | `Web/NSP/SQL/Master/CrossDockPartMaster/IsDADCalculationRunning.sql` | VERIFIED |
| BR-XDP-12 | Operation type for partner sync: 1 capacity decreased, 2 increased, 3 unchanged, 4 part absent last month, 5 destination added or removed. Candidate parts (status 0) produce none | processing condition | `Database/EA021_DB/dbo/Functions/Fn_XD_GetOperationType.sql` | VERIFIED |

## Cross dock ASN and order change (XD09, XD10, XD11)

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-XD-01 | Mapping takes orders with ORDER_STATUS 7, UPD_STATUS other than 2, not yet mapped, whose header is not held. Oldest order first | processing condition | `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | VERIFIED |
| BR-XD-02 | A PO line qualifies with cross dock flag `X` and remaining quantity. One line must cover the whole need, oldest PO first; otherwise the row stays a draft without PO (MNSPXD00019E) | processing condition | `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | VERIFIED |
| BR-XD-03 | A part without PCS/Case is skipped (MNSPXD00020E). Cases fill up to PCS/Case | processing condition | `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | VERIFIED |
| BR-XD-04 | A label pool holds 1,296 labels (00 to ZZ). An exhausted pool rolls back that part only (MNSPXD00022E) | constraint | `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | VERIFIED |
| BR-XD-05 | Re-mapping keeps held and submitted rows. Cancelled orders (UPD_STATUS 2) lose their unsubmitted rows | processing condition | `SP_XD09_MAPPING_CUSTOMER_ORDER_PO` | VERIFIED |
| BR-XD-06 | Hold, un-hold and re-map are for company 1000 only (MNSPXD00008E) | constraint | `Web/NSP/Controllers/ASN/AsnCrossDockCreationController.cs` | VERIFIED |
| BR-XD-07 | A submitted case cannot be held. Hold is `HOLD_STS = '1'`; release sets null | status transition | `SP_XD10_HOLD_CASE` | VERIFIED |
| BR-XD-08 | One ASN covers one supplier, sub-supplier, route and RIT (MNSPXD00004E), and that route and RIT must be in the order assignment for the date, supplier and dock (MNSPXD00012E) | validation | `SP_XD10_SUBMIT_ASN` | VERIFIED |
| BR-XD-09 | Submit rejects held cases (MNSPXD00048E), used labels (MNSPXD00011E) and rows outside the user's company (MNSPXD00003E) | validation | `SP_XD10_SUBMIT_ASN` | VERIFIED |
| BR-XD-10 | At most 999 ASN numbers per prefix (MNSPXD00014E) and sub-manifest sequences 00 to ZZ (MNSPXD00015E) | constraint | `SP_XD10_SUBMIT_ASN` | VERIFIED |
| BR-XD-11 | Submit creates the ASN with STATUS 0, moves PRA quantity from remaining to delivered, marks labels used, instructions submitted and orders mapped, in one transaction | status transition | `SP_XD10_SUBMIT_ASN` | VERIFIED |
| BR-XD-12 | Order change: the original must be cancelled (UPD_STATUS 2) and submitted, and not already replaced | validation | `SP_XD11_CHANGE` | VERIFIED |
| BR-XD-13 | The replacement must be received (UPD_STATUS 6, ORDER_STATUS 7), held with a case, unused, and dated after the original | validation | `SP_XD11_CHANGE` | VERIFIED |
| BR-XD-14 | Original and replacement must have the same part, supplier and unit count. Ambiguous order keys are rejected | validation | `SP_XD11_CHANGE`, `Database/EA021_DB/dbo/Views/VW_XD11_CONTROL.sql` | VERIFIED |
| BR-XD-15 | Order change search needs a created-date range with From not after To | validation | `Web/NSP/Controllers/ASN/ChangeOrderNumberController.cs` ValidRange | VERIFIED |

## Master data, forecast and NQC

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-MD-01 | Part master submit is rejected if any staged row is past `VALID_TO` | validation | `Web/NSP/SQL/Master/PartMasterMaintenance/Submit.sql` | VERIFIED |
| BR-MD-02 | A part is matched on part, dock, supplier, supplier plant and valid-from. A non-empty package type, kanban or re-export code clears the IFAST, SPEX and IPPCS send flags so the part is resent | processing condition | `Web/NSP/SQL/Master/PartMasterMaintenance/Submit.sql` | VERIFIED |
| BR-MD-03 | A new valid-from date from Surrounding closes the previous row one day earlier | status transition | `BatchScheduler/NSPJob/Sql/InterfacePartMasterFromSurroundingToNSPJob/UpdateOrInsertPartMaster.sql` | VERIFIED |
| BR-MD-04 | Dock sync ignores location group codes longer than 2 characters | validation | `BatchScheduler/NSPJob/Sql/InterfaceBinningAreaMasterFromSurrToNSP/InsertMBinningAreaMaster.sql` | VERIFIED |
| BR-MD-05 | Sub-supplier code is unique across all suppliers (MNSPSTD011E) | constraint | `Web/NSP/SQL/Master/SubSupplierMaintenance/SaveAdd.sql` | VERIFIED |
| BR-FC-01 | A forecast row cannot be deleted when `MANUAL_FLAG = 'N'`, or when it is manual and already sent to IPPCS. The flags come from the browser request | validation | `Web/NSP/Controllers/Forecast/ForecastInquiryController.cs` DeleteRow | VERIFIED |
| BR-FC-02 | The forecast interface targets the month after the current month | processing condition | `BatchScheduler/NSPJob/Job/InterfaceForecastFromSurroundingToNSPJob.cs` | VERIFIED |
| BR-NQC-01 | Changing dock or car family requires a matching Part Dock Mapping | validation | `Web/NSP/SQL/NQC/NQCCalculation/SaveEditNQC.sql` | VERIFIED |
| BR-NQC-02 | Calculation needs a production schedule and part list for the month and replaces that month's results | processing condition | `sp_NQC_Calculation_Batch` | VERIFIED |
| BR-NQC-03 | Suppliers in `NCS_CALCULATION/EXCLUDE_SUPPLIER_IMPORT` are excluded | processing condition | `sp_NQC_Calculation_Batch` | VERIFIED |
| BR-NQC-04 | Production schedule: month is current or later, and plant, purpose and source type must be in the configured lists | validation | `sp_ProductionSchedule_Upload` | VERIFIED |
| BR-NQC-05 | Only unsent NCS rows go to IPPCS. A group already consolidated there (status 1) is not replaced | processing condition | `Batch/NSPBatch/Program/nqcsynchronization/NQCSynchronizationMain.cs` | VERIFIED |
| BR-TM-01 | Driver data needs supplier, plant and dock codes. Order assignment also rejects duplicates and route dates before today | validation | `Batch/NSPBatch/Master/TM01Main.cs`, `Batch/NSPBatch/Master/TM02Main.cs` | VERIFIED |

## Stock taking and transfer posting

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-ST-01 | An intake period must be new in both the period master and the stock header (MNSPSTD011E) | constraint | `Sp_IntakMaintenance_SaveAdd` | VERIFIED |
| BR-ST-02 | Edit and delete fail if another user changed or removed the record (`CHANGED_DT` comparison) | validation | `Sp_IntakMaintenance_SaveEdit`, `Sp_IntakMaintenance_Delete` | VERIFIED |
| BR-ST-03 | A period with stock detail rows cannot be deleted | constraint | `Sp_IntakMaintenance_Delete` | VERIFIED |
| BR-TP-01 | Stock is eligible for posting when `STATUS_SEND_TP` is null, empty, 0 or 3 | processing condition | `BatchScheduler/NSPJob/Sql/TransferPostingToIFAST/InsertStock.sql` | VERIFIED |
| BR-TP-02 | Posting succeeds when the IFAST message text contains "success" | processing condition | `Batch/NSPBatch/StockInquiry/StockInquiryMain.cs` | VERIFIED |
| BR-TP-03 | The posting button depends on `AUTH/TRANSFER_POSTING`. The posting action itself does not check it | constraint | `Web/NSP/Controllers/TransferPosting/StockInquiryController.cs` | VERIFIED |

## User, authentication and authorization

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-AU-01 | 5 recorded login attempts lock the user for 1 minute. Every attempt is counted, and success clears the count | constraint | `Web/NSP/Common/Constant.cs`, `Web/NSP/SQL/Common/Login/CheckLockLogin.sql` | VERIFIED |
| BR-AU-02 | One-time password is switched off in code | processing condition | `Web/NSP/Controllers/OtpController.cs` Auth | VERIFIED |
| BR-AU-03 | An idle session expires after 1,800 seconds through a page-side check | processing condition | `Web/NSP/Common/Constant.cs` MaxTimeOut | VERIFIED |
| BR-AU-04 | A user outside company 1000 whose username lacks "admin" sees only their own company's data. Each action applies this itself | constraint | `Web/NSP/Controllers/ASN/DeliveryNoteCreationController.cs` SearchSubmanifest | VERIFIED |
| BR-AU-05 | Screen access relies on the Referer matching a registered function URL | validation | `Web/NSP/Models/Common/FunctionIDRepository.cs` CheckValidUrl | VERIFIED |
| BR-AU-06 | Menu and role permissions come from the shared Security Center | constraint | `Database/GLOBAL_SC/Insert_TB_M_AUTHORIZATION.sql` | ASSUMED |

## Upload and file

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-UP-01 | Upload screens accept a file whose name contains `.xlsx` (MNSPASN005E) and store it in `COMMON/UPLOAD_DIR` | validation | `Web/NSP/Controllers/Forecast/ForecastInquiryController.cs` Upload | VERIFIED |
| BR-UP-02 | Excel columns, sheet and target table come from `TB_M_UPLOAD_CONFIG_H` and `TB_M_UPLOAD_CONFIG_D`. The mandatory and length checks in the reader are switched off | processing condition | `Batch/NSPBatch/Common/Upload/XLSXUploadProcessor.cs` | VERIFIED |
| BR-UP-03 | Report Painter queries must start with SELECT or WITH, without `SELECT *` or data-changing keywords | validation | `Web/NSP/Common/Validation/SqlValidation.cs` | VERIFIED |

## Batch processing and scheduler

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-BT-01 | A queued batch can start when its running count is 0 or its concurrency flag is 0. Higher priority runs first | processing condition | `Batch/Common/STD/DAO/CSTDBatchDAO.cs` | VERIFIED |
| BR-BT-02 | On pick-up the queue row moves to `TB_L_BATCH_STATUS_LOG` with status 0, and the row ends at status 2 | status transition | `Batch/Common/STD/DAO/CSTDBatchDAO.cs` | VERIFIED |
| BR-BT-03 | The business result is `TB_R_LOG_H.PROCESS_STS`: 0 success, 1 business error, 2 system error, 3 no data, 4 in progress, 5 timeout | status transition | `Batch/Common/STD/Util/CSTDDBLogUtil.cs` | VERIFIED |
| BR-BT-04 | A process that finds an existing `TB_T_LOCK` row for its reference stops | processing condition | `Sp_Common_LockingProcess` | VERIFIED |
| BR-BT-05 | Purging runs only for configuration rows with process `DB_PURGING` and `IS_DELETE = 'Y'` | processing condition | `Sp_CO01_ProcessDbPurging` | VERIFIED |
| BR-SC-01 | Schedules come from the job configuration in SE Asia Standard Time | processing condition | `BatchScheduler/NSPJob/JobConfig.json` | VERIFIED |
| BR-SC-02 | A failed job is not retried automatically, and a job is skipped while its previous run is active | processing condition | `BatchScheduler/NSPJob/Program.cs`, `BatchScheduler/NSPJob/Common/SkipWhenPreviousJobIsRunningAttribute.cs` | VERIFIED |

## Talend ETL

Job files are named `<job>_0.1.item` in `Talend/workspace/NSP/process/NSP`.

| ID | Rule | Type | Implemented in | Tag |
|---|---|---|---|---|
| BR-TL-01 | Completed GR (STATUS 2, not yet sent) goes to IPPCS, then becomes STATUS 3 with `SEND_GR_COMPLETE = 'Y'` | status transition | job `NSP_GR03_NSPToIPPCS` | VERIFIED |
| BR-TL-02 | IPPCS receive flags 4 to 7 are copied to the NSP manifest STATUS | status transition | job `NSP_GR04_IPPCStoNSP` | VERIFIED |
| BR-TL-03 | Part master rows valid today and not yet sent go to IPPCS; SPEX and IFAST each use their own send flag | processing condition | jobs `NSP_PM01_NSPPartMasterToIPPCS`, `NSP_PM02_NSPPartListToSPEX`, `NSP_PM03_NSPtoIFAST` | VERIFIED |
| BR-TL-04 | Forecast groups already consolidated in IPPCS (status 1) are not replaced | processing condition | job `NSP_MF01_NSPForcastToIPPCS` | VERIFIED |
| BR-TL-05 | GR03 runs after GR01, and GR04 after GR03. No schedule is stored in the repository | processing condition | jobs `NSP_GR03_NSPToIPPCS`, `NSP_GR04_IPPCStoNSP` | ASSUMED |

## Status transitions

Only values found in code are shown.

**ASN manifest** (`TB_R_DAILY_ORDER_MANIFEST.STATUS`)

```mermaid
stateDiagram-v2
    [*] --> S0: ASN03 or XD10 submit
    S0 --> S1: GR01 short receipt
    S0 --> S2: GR01 complete
    S2 --> S3: Talend GR03 sent to IPPCS
    S3 --> S4_S7: Talend GR04
```

- Values 4, 5, 6 and 7: meaning UNKNOWN. Labels are read from `TB_M_SYSTEM` type `ORDER_STATUS_ASN`, whose rows are not in the repository. GR04 does not check that the manifest was at 3 first (the arrow shows the expected order, ASSUMED).
- No code path from 1 to 2 was found: GR01 accepts only lines still at STATUS 0. Whether a partial manifest can be completed later is unverified.

**PO part** (`TB_R_PRA_DAILY_ORDER_PART.STATUS`)

```mermaid
stateDiagram-v2
    [*] --> Open
    Open --> Partial_1: GR01
    Open --> Complete_2: GR01
    Open --> Cancelled_99: OD03
```

The initial value is unverified because the PO load procedure is a stub. `TB_R_PRA_DAILY_ORDER_MANIFEST.STATUS` uses the same values, and OD03 can also set it to 2.

**Batch queue** (`EA021_ODB`)

```mermaid
stateDiagram-v2
    [*] --> Queued: row in TB_R_BATCH_QUEUE
    Queued --> Log_0: moved to TB_L_BATCH_STATUS_LOG
    Log_0 --> Log_2: handler finished, success or not
```

**Transfer posting** (`TB_R_STOCK.STATUS_SEND_TP`)

```mermaid
stateDiagram-v2
    [*] --> Eligible: null, empty or 0
    Eligible --> Prepared_1: InsertStock
    Prepared_1 --> Sent_2: message contains success
    Prepared_1 --> Failed_3: otherwise
    Failed_3 --> Prepared_1: next run
```

Other flags: cross dock part status 0 candidate, 1 active, 2 inactive. Order control `UPD_STATUS` 2 cancel, 6 receive. `ORDER_STATUS` 7 is required for mapping, but its label is UNKNOWN.

## Known rule conflicts and gaps

CONFIRMED = visible in code. SUSPECTED = the effect depends on runtime. Details: `KNOWN_ISSUES.md`.

| Topic | Conflict or gap | Tag |
|---|---|---|
| Transfer posting | Two SQL versions differ. The batch version uses a date window and posts at the previous month end; the scheduler version has no window and re-dates older rows to today. Which one is intended is unknown | CONFIRMED |
| Max Case/Day | Upload (XD02) requires Max Case/Day to be **at most** the allocated total; the screen requires the allocated total to be at most Max Case/Day. A comment in the procedure says the upload rule was confirmed by the requester and that the screen may be aligned only after separate approval (KI-56) | CONFIRMED |
| ASN date | The screen uses a configured date window; upload only rejects past dates | CONFIRMED |
| Cross dock ASN to Surrounding | XD10 submit writes `SEND_ASN_FLAG = 'M'`, which the sender (BR-ASN-21) does not select. Intent of `M` is unknown (KI-28) | CONFIRMED |
| GR to ADM filter | The procedure uses STATUS 2 or higher; the job's length check uses "not in" `SEND_GR_TO_ADM/STATUS`. The two can cover different rows | CONFIRMED |
| GR02 and OD02 | A file missing after transfer does not raise the error flag, so records can be marked sent | CONFIRMED |
| Excel upload | A failed row insert is only logged and the remaining rows are committed. XD02 and XD03 compare row counts afterwards | CONFIRMED |
| Part upload mandatory check | MD03 compares with NULL using `=`, so a missing value is not reported by that check | CONFIRMED |
| GR01 partial PO part | The partial branch selects lines where delivered is **less** than actual, while the manifest branch uses greater. The comparison looks inverted (KI-29) | SUSPECTED |
| ASN03 delivered quantity | Adds a SUM that is null when no earlier ASN line exists | SUSPECTED |
| ASN03 submit scope | Processes all users' rows without a transaction, and numbers come from a row count | CONFIRMED |
| Batch status | The queue log always ends as completed. Use `TB_R_LOG_H` for the real result | CONFIRMED |
| Period delete | The Stock Taking Period screen, which is not compiled, deletes with different rules from the Intake Period screen | CONFIRMED |

## Unverified / open questions

- Business meaning of ASN STATUS 4 to 7, `ORDER_STATUS` values other than 7, and `SEND_ASN_FLAG = 'M'`.
- How staged POs become PRA orders, and the rules in procedures without a definition here (list in `DATABASE.md`), including binning, forecast and yellow line stock.
- Which transfer posting version is authoritative, and which Max Case/Day comparison is correct.
- Whether the live procedures match this repository.
- Actual `TB_M_SYSTEM` values behind every configurable limit above.
- Whether company and "admin" name checks are the intended authorization model.
