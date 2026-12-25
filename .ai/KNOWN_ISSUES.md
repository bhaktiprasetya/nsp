# Known Issues

Status: **CONFIRMED** = visible in source, not reproduced at runtime. **SUSPECTED** = depends on runtime, data or closed-source code. Numbers after a path are lines and may drift. "Suggested action" is a recommendation; nothing was changed. Ask before fixing an issue outside your task.

## Confirmed bugs and data risks

| ID | Component | Description | Evidence | Status | Impact | Suggested action |
|---|---|---|---|---|---|---|
| KI-01 | Batch | Queue status is always "Completed Successfully"; the child exit code is read but not used, and there is no timeout | `Batch/BatchHandler/CED/Handler/CSTDBatchHandler.cs`:67, `Batch/Common/STD/Util/CSTDJobUtil.cs`:83, 133 | CONFIRMED | Failed batches look successful; a hung job blocks its slot | Diagnose with `TB_R_LOG_H`/`TB_R_LOG_D`, not queue status |
| KI-02 | Database | `Sp_ASN03_SubmitASN` has no TRY or transaction, processes all `TB_T_ASN` rows regardless of user, then truncates the table | `Database/EA021_DB/dbo/Stored Procedures/Sp_ASN03_SubmitASN.sql`:408 | CONFIRMED | Partial ASN; users can mix data | Add a transaction and user scope |
| KI-03 | Database | Same procedure: variables declared `VARCHAR` without length hold one character | `Database/EA021_DB/dbo/Stored Procedures/Sp_ASN03_SubmitASN.sql`:25-28, 51 | CONFIRMED | Truncated supplier name and sub-supplier code | Give explicit lengths; check stored data |
| KI-04 | Database | Same procedure: ASN and sub-manifest numbers use `COUNT(1) + 1` without a lock | `Database/EA021_DB/dbo/Stored Procedures/Sp_ASN03_SubmitASN.sql`:175-188 | CONFIRMED; duplicates SUSPECTED | Duplicate numbers | Use a locked sequence |
| KI-05 | Batch | Upload catches a failed row insert, logs it and still commits; mandatory and length checks are disabled | `Batch/NSPBatch/Common/Upload/XLSXUploadProcessor.cs`:87, 365-378 | CONFIRMED | Partial uploads reported as good | Count row errors and roll back |
| KI-06 | Scheduler | GR02 and OD02 do not raise the error flag when the file is missing after FTP upload | `BatchScheduler/NSPJob/Job/InterfaceGRFromNSPToADMJob.cs`:368, `BatchScheduler/NSPJob/Job/InterfaceOrderFromNSPToADMJob.cs`:306 | CONFIRMED | Records flagged as sent but not delivered | Raise `ErrorFlag` in the else branch |
| KI-07 | Scheduler | ASN10 catches insert and flag-update errors per row and still commits | `BatchScheduler/NSPJob/Job/InterfaceDeliveryNoteASNtoSurrounding.cs`:111, 229, 256 | CONFIRMED | Failed rows may be lost | Propagate the error and roll back |
| KI-08 | Scheduler | OD01 can advance its watermark after the kanban step fails | `BatchScheduler/NSPJob/Job/InterfaceOrderFromSurrToNSPJob.cs`:118, 183-219 | CONFIRMED | Orders or kanban data skipped | Advance only after all steps succeed |
| KI-09 | Scheduler | FR01 runs its procedure even if the insert step failed | `BatchScheduler/NSPJob/Job/InterfaceForecastFromSurroundingToNSPJob.cs`:134-160 | CONFIRMED | Forecast built from incomplete data | Skip when `ErrorFlag` is set |
| KI-10 | Database | GR02 and OD02 process procedures only `PRINT` in CATCH | `Database/EA021_DB/dbo/Stored Procedures/SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS.sql`:393, `Database/EA021_DB/dbo/Stored Procedures/SP_OD02_SEND_ORDER_PART_TO_ADM_BATCH_PROCESS.sql`:370 | CONFIRMED | Hidden failures | Rethrow or write the process log |
| KI-11 | Batch | Exception logging dereferences null at the end of the inner-exception chain | `Batch/BatchService/CED/Daemon/CSTDBatchDaemon.cs`:473-476 | CONFIRMED | Can stop the polling thread | Test for null before use |
| KI-12 | Database | Mandatory check `COALESCE(x, NULL) = NULL` is never true | `Database/EA021_DB/dbo/Stored Procedures/SP_MD03_PartMasterMaintenance_Upload.sql`:95 | CONFIRMED | Missing `VALID_FROM` not reported | Use `IS NULL` |
| KI-13 | Talend | INV05 joins `A.VANNING_NO = A.VANNING_NO` and compares `INVOICE_DT` with the wrong alias | `Talend/workspace/NSP/process/NSP/NSP_INV05_SPEXToSurrounding_0.1.item`:291 | CONFIRMED; inflated sums SUSPECTED | Duplicate rows, wrong totals | Correct the alias in Talend Studio |
| KI-14 | Talend | RC03 tests `SYSTEM_VALUE = NULL` | `Talend/workspace/NSP/process/NSP/NSP_RC03_PackingPartSurrToSPEX_0.1.item`:269 | CONFIRMED | Null values skip the default | Use `IS NULL` |
| KI-15 | Talend | GR04 fills `TB_T_DAILY_ORDER_MANIFEST_TALENT`, which nothing in the repo clears | `Talend/workspace/NSP/process/NSP/NSP_GR04_IPPCStoNSP_0.1.item` | CONFIRMED; stale updates SUSPECTED | Growth, old statuses reapplied | Confirm the cleanup owner |
| KI-16 | Web | Case label lock is not released when no labels are generated | `Web/NSP/Controllers/ASN/CaseLabelPrintingController.cs`:225-232 | CONFIRMED | Users blocked with MNSPSTD101E | Release in `finally` |
| KI-17 | Web | Part master `SaveAdd.sql` inserts into `TB_M_SUB_SUPPLIER` | `Web/NSP/SQL/Master/PartMasterMaintenance/SaveAdd.sql`:32 | CONFIRMED; user reach SUSPECTED | Wrong table written | Check whether the action is reachable |
| KI-18 | Web | `DownloadTxt` tests `ManifestNo` twice and never `poNumber` | `Web/NSP/Controllers/Ordering/ServicePartOrderController.cs`:275-280 | CONFIRMED | Missing validation | Test `poNumber` |
| KI-19 | Web | `SystemMasterRepository` swallows exceptions | `Web/NSP/Models/Common/SystemMasterRepository.cs`:40, 56 | CONFIRMED | DB errors appear as null references or missing settings | Log the exception |
| KI-20 | Web | CORS allow-list check is reversed, so listed origins never match | `Web/NSP/Controllers/Common/BaseController.cs`:401 | CONFIRMED | Allowed origins are refused | Compare against each entry; security review first |
| KI-21 | Web | `AddPartOptions.sql` is used by code but is not in `NSP.csproj` | `Web/NSP/SQL/Master/CrossDockPartMaster/AddPartOptions.sql` | CONFIRMED; runtime failure SUSPECTED | Lookup fails after a packaged deploy | Add it to the project |
| KI-22 | Web | Repository methods refer to missing SQL files, for example `ASN/SubSupplierMaintenance/Generate` | `Web/NSP/Models/Master/SubSupplierMaintenance/SubSupplierMaintenanceRepository.cs`:83 | CONFIRMED | Error if called; probably dead code | Confirm, then remove |
| KI-23 | Scheduler | Binning area `GetFailedData.sql` uses temp tables of the part master job | `BatchScheduler/NSPJob/Sql/InterfaceBinningAreaMasterFromSurrToNSP/GetFailedData.sql` | CONFIRMED | Failure report wrong or broken | Correct the table names |
| KI-24 | Web, Database, Batch | Global `##` temp tables and whole-table clears in shared temp tables | `Web/NSP/SQL/ASN/DeliveryNoteASNCreation/ASNSaveEdit.sql`:97, `Database/EA021_DB/dbo/Stored Procedures/SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS.sql`:59 | CONFIRMED use; collisions SUSPECTED | Parallel runs interfere | Use `#` tables or a process ID |
| KI-25 | Database | `TB_T_LOCK` has no unique key and its check-then-insert is not atomic | `Database/EA021_DB/dbo/Tables/TB_T_LOCK.sql`, `Database/EA021_DB/dbo/Stored Procedures/Sp_Common_LockingProcess.sql`, `Web/NSP/SQL/Common/Transaction/AddLock.sql`:3 | SUSPECTED | Two holders, or stale locks after a crash | Unique key or `sp_getapplock` |
| KI-26 | Database | `TB_S_ORDER_PART_TO_ADM` has `PART_NO` as its only key | `Database/EA021_DB/dbo/Tables/TB_S_ORDER_PART_TO_ADM.sql`:110 | SUSPECTED | Key violation for one part on two manifests | Confirm the key design |
| KI-27 | Talend | Jobs commit two databases in sequence; PM03 and GR03 re-evaluate the "unsent" filter when flagging | `Talend/workspace/NSP/process/NSP/NSP_PM03_NSPtoIFAST_0.1.item`, `Talend/workspace/NSP/process/NSP/NSP_GR03_NSPToIPPCS_0.1.item` | SUSPECTED | Duplicates, or rows flagged but not sent | Flag by captured keys |
| KI-28 | Database, Scheduler | XD10 submit writes `SEND_ASN_FLAG = 'M'`, but job ASN10 selects only null, empty, `N` or `0`; no other reader of `M` was found | `Database/EA021_DB/dbo/Stored Procedures/SP_XD10_SUBMIT_ASN.sql`:314, `BatchScheduler/NSPJob/Sql/InterfaceDeliveryNoteASNtoSurrounding/GetASN.sql`:52-55 | CONFIRMED; intent of `M` UNKNOWN | Cross dock ASNs are not sent to Surrounding by ASN10 | Ask the owner what `M` means before changing either side |
| KI-29 | Database | GR01, partial PO part: the branch selects lines where `DELIVERY_QTY` is less than `DELIVERY_QTY_ACTUAL`; the manifest branch uses greater. The comparison looks inverted | `Database/EA021_DB/dbo/Stored Procedures/SP_GR01_UpdateGRStatus.sql`:370, 376 (compare 278) | SUSPECTED | Short receipts may not set the PO part to STATUS 1 | Confirm the rule with the owner, then test with a short receipt |

## Security

Details, evidence and the secrets table are in `SECURITY.md`.

| ID | Component | Description | Evidence | Status | Impact | Suggested action |
|---|---|---|---|---|---|---|
| KI-30 | All | Credentials committed in config, CI, Talend (13 of 14 `.item` jobs, 11 `DEV.properties`) and the Web guides | `.gitlab-ci.yml` and the `SECURITY.md` table | CONFIRMED | Credential exposure | Rotate and move to a secret store |
| KI-31 | Web | `FileController` returns and deletes any path given by the caller | `Web/NSP/Controllers/Common/FileController.cs`:31, 72 | CONFIRMED; access without login SUSPECTED | File disclosure and deletion | Restrict to the download folder |
| KI-32 | Web | `IgnoreAuthorization = true`; no visible role checks | `Web/NSP/Global.asax.cs`:31 | CONFIRMED | Users may open any screen by URL | Confirm TDK behavior, add checks |
| KI-33 | Web | `[SanitizeInput]` has no effect in MVC | `Web/NSP/Common/Validation/SanitizeInput.cs`:10 | CONFIRMED | False sense of XSS protection | Use an MVC filter or output encoding |
| KI-34 | Web | Dynamic SQL from input: NQC save, Lookup, Report Painter | `Web/NSP/SQL/NQC/NQCCalculation/SaveEditNQC.sql`:29 | CONFIRMED | SQL injection | Bind parameters |
| KI-35 | Web | User is stored in the session before the lock check | `Web/NSP/Controllers/OtpController.cs`:71-77 | CONFIRMED; bypass SUSPECTED | Account lockout ineffective | Check the lock first |
| KI-36 | Batch | Mail helper accepts any TLS certificate process-wide | `Batch/Common/STD/Util/CSTDEmailUtil.cs`:36 | CONFIRMED | Interception risk | Remove the callback |

## Technical debt

| ID | Component | Description | Evidence | Status | Impact | Suggested action |
|---|---|---|---|---|---|---|
| KI-40 | Batch, Scheduler | Transfer posting exists twice, with three differing SQL files | `Batch/NSPBatch/Sql/TransferPostingToIFAST/`, `BatchScheduler/NSPJob/Sql/TransferPostingToIFAST/` | CONFIRMED | Fixes miss one copy | Ask which one is authoritative |
| KI-41 | Web | Stock Taking Period Maintenance and IRIS files are not in `NSP.csproj` (15 files) | `Web/NSP/Controllers/Master/StockTakingPeriodMaintenanceController.cs`, `Web/NSP/Controllers/IrisController.cs` | CONFIRMED | Not compiled or deployed | Confirm intent before editing |
| KI-42 | Web | Intak Period and Stock Taking Period maintain the same table with different rules | `Web/NSP/SQL/Master/StockTakingPeriodMaintenance/SaveEdit.sql` | CONFIRMED | Conflicting behavior if both go live | Decide on one screen |
| KI-43 | Batch, Scheduler | Template, sample and dead code | `Batch/NSPBatch/Common/BatchTemplateMain.cs`, `BatchScheduler/NSPJob/Job/SampleJob.cs`, `BatchScheduler/NSPJob/Job/FileArchivingAndPurging.cs`, `Batch/NSPBatch/Program/invoiceverification/InvoiceVerificationMain.cs`, `Batch/BatchHandler/CED/Daemon/CSTDBatchDaemon.cs` | CONFIRMED | Misleads searches | Do not use as reference |
| KI-44 | Database | 39 SQL files in `EA021_DB` and 4 in `EA021_ODB` are not in the `.sqlproj`; they include live procedures (TM02, NQC, Intak) and the unused `Sp_NSP_RegisterODBQueue` (Web uses `Web/NSP/SQL/Common/ODB/Queue.sql`) | `Database/EA021_DB/dbo/Stored Procedures/tm02_upload.sql`, `Database/EA021_ODB/dbo/Store Procedures/RegisterODBQueue.sql` | CONFIRMED | Not in the dacpac; "drop objects not in source" would remove them | Deploy by hand; never enable that option |
| KI-45 | Database | No DDL for 6 application tables: `TB_R_NQC_CALC`, `TB_R_BREAKDOWN_PART_CALC`, `TB_R_CHILD_PART_CALC`, `TB_M_PART_DOCK_MAPPING`, `TB_T_PART_LIST`, `TB_S_ORDER_TO_ADM` | `Database/EA021_DB/dbo/Stored Procedures/sp_NQC_Calculation_Batch.sql`, `Database/EA021_DB/dbo/Functions/OrderToADMGenerateSequenceNumber.sql` | CONFIRMED | Columns cannot be verified | Export DDL from the live DB |
| KI-46 | Database, Web, Batch, Scheduler | 14 procedures called by code have no definition in the repo: 8 from Web, 4 from Batch, 2 from Scheduler. The list is in `DATABASE.md`, "Objects without DDL". `SP_OD0S1_INTERFACE_DATA_FINAL_ORDER` exists only as a stub | `Web/NSP/SQL/Ordering/ServicePartOrder/SearchDetail.sql`, `Batch/NSPBatch/Resources/SqlMapping/ForecastInquiryUpload/ForecastInquiryUpload.xml`, `BatchScheduler/NSPJob/Sql/InterfaceUpdateBinningStatusFromSurrToNSP/CallSPBN01.sql`, `Database/EA021_DB/dbo/Stored Procedures/SP_OD0S1_INTERFACE_DATA_FINAL_ORDER.sql` | CONFIRMED | Logic cannot be reviewed | Export from the live DB |
| KI-47 | Database | Duplicate definitions of driver data, order assignment and TM01 upload; the project includes inconsistent variants | `Database/EA021_DB/dbo/Stored Procedures/TM01_Upload_1.sql`, `Database/EA021_DB/dbo/Stored Procedures/tm01_upload.sql`, `Database/EA021_DB/dbo/Tables/TB_R_DRIVER_DATA.sql` | CONFIRMED; build error SUSPECTED | Wrong version edited | Ask which one is deployed |
| KI-48 | Database | Hard-coded `USE` database names and `ALTER`-only procedure files | `Database/EA021_DB/dbo/Stored Procedures/Create_Sp_IntakMaintenance_Delete.sql`:1, `Database/EA021_DB/dbo/Stored Procedures/sp_NQC_Calculation_Batch.sql` | CONFIRMED | Runs against the wrong database, or fails | Review before running |
| KI-49 | Database | Developer-local shell paths in the queue seed that runs post-deploy | `Database/EA021_ODB/dbo/Data/Seed_CrossDockPartMasterUploadBatch.sql` | CONFIRMED | Batch does not start on a server | Set the shell per environment |
| KI-50 | Database | Archiving and purging run dynamic DELETE from config, without a transaction | `Database/EA021_DB/dbo/Stored Procedures/Sp_CO01_ProcessDbArchiving.sql`, `Database/EA021_DB/dbo/Stored Procedures/Sp_CO01_ProcessDbPurging.sql` | CONFIRMED | Data loss on bad config | Never run without authorization |
| KI-51 | Build | HintPaths point to uncommitted `bin\Debug` and `libs` files | `Batch/NSPBatch/NSPBatch.csproj`, `Batch/BatchService/BatchService.csproj`, `Batch/BatchHandler/BatchHandler.csproj` | CONFIRMED; clean build failure SUSPECTED | Works only on prepared machines | Move to packages or a committed folder |
| KI-52 | CI | A `Batch/Common` change does not redeploy the batch service; no tests and no approval gate | `.gitlab-ci.yml` | CONFIRMED | Stale library; direct deploys | Extend triggers, add a gate |
| KI-53 | CI | The Web CI file targets another project (RSC) | `Web/.gitlab-ci.yml` | CONFIRMED | Confusing; unused | Remove after confirmation |
| KI-54 | Web | Server-side idle logout module is not registered | `Web/NSP/Common/App_Start/AutoLogoutModule.cs`:13 | CONFIRMED | No server idle logout | Decide whether it is needed |
| KI-55 | All | Marker counts (TODO, FIXME, HACK, XXX): Web 44 (nearly all vendored AngularJS), Database 3, Talend 11 (generated), Batch and BatchScheduler 0 | `Database/EA021_DB/Seed_CrossDockPartMasterMessages.sql`:2, `Database/EA021_DB/dbo/Tables/TB_M_H0125_DESTINATION.sql`:1, `Database/EA021_DB/dbo/Tables/TB_M_PART_CANDIDATE.sql`:6 | CONFIRMED | The 3 database items are open questions | Resolve with the business owner |
| KI-56 | Database, Web | Opposite Max Case/Day rules: the XD02 upload rejects a value **above** the allocated total; the screen rejects a value **below** it. A procedure comment says the upload rule was confirmed and the screen needs separate approval | `Database/EA021_DB/dbo/Stored Procedures/SP_XD02_Batch_CrossDockPartMasterUpload.sql`:178-180, `Web/NSP/SQL/Master/CrossDockPartMaster/UpdatePart.sql`:1-5 | CONFIRMED | A value accepted by one path can be rejected by the other | Do not align either side without approval |

## Repository hygiene

| ID | Component | Description | Evidence | Status | Impact | Suggested action |
|---|---|---|---|---|---|---|
| KI-60 | Web | Build output committed: 149 files, about 50 MB | `Web/NSP/bin` | CONFIRMED | Noise and large clones | Untrack after confirming nobody needs it |
| KI-61 | Web | Third-party binaries, about 40 MB; largest file 17.7 MB | `Web/NSP/Tdk-Lib` | CONFIRMED | Large repo, but needed to build | **Do not delete** |
| KI-62 | All | IDE state and user files | `.vs`, `Web/.idea` | CONFIRMED | Noise | Untrack |
| KI-63 | All | Leftovers | `.gitignore.bak`, `Web/UpgradeLog.htm`, `Web/NSP/Configurations/Database-DEVBackup.config` | CONFIRMED | Confusing; the last one holds credentials | Remove after confirmation |
| KI-64 | Talend, Web | 279 tracked files match ignore rules, mostly generated Talend code | `Talend/workspace/NSP/poms`, `Talend/workspace/.Java`, `Web/NSP/Configurations/Database-Local.config` | CONFIRMED | Search noise; credentials | Untrack |
| KI-65 | Batch, Web | 29 `.xlsx` files; most are functional templates, some look like samples | `Batch/UploadASNCreation.xlsx`, `Web/NSP/Content/UploadFile` | CONFIRMED | Possible business data | Review the samples |
| KI-66 | Web | 167 duplicated item includes in the project file | `Web/NSP/NSP.csproj` | CONFIRMED | Harder merges | Clean up separately |

## Documentation conflicts

Source code wins. The `Web/NSP` guides were not corrected.

| ID | Component | Description | Evidence | Status | Impact | Suggested action |
|---|---|---|---|---|---|---|
| KI-70 | Web docs | Guide calls `[SanitizeInput]` the XSS control; it has no effect | `Web/NSP/AGENTS.md` 3.8 vs `Web/NSP/Common/Validation/SanitizeInput.cs` | CONFIRMED | Unsafe assumption | Follow `SECURITY.md` |
| KI-71 | Web docs | Guide says all queries are parameterized; NQC, Lookup and Report Painter are not | `Web/NSP/AGENTS.md` 3.8 vs KI-34 | CONFIRMED | Unsafe assumption | Keep the rule for new code |
| KI-72 | Web docs | Log path `Logs\nsp-{date}.log` vs `ErrorLog/logfile.txt` | `Web/NSP/AGENTS.md` 7.1 vs `Web/NSP/NLog.config`:29 | CONFIRMED | Logs not found | Use the `NLog.config` path |
| KI-73 | Web docs | Main view `Index.cshtml` vs actual `{Screen}.cshtml` | `Web/NSP/AGENTS.md` Part 5 vs `Web/NSP/Views/Ordering/ServicePartOrder/ServicePartOrder.cshtml` | CONFIRMED | Wrong file names | Use the screen name |
| KI-74 | Web docs | Guide does not say that new files must be added to the project file | `Web/NSP/AGENTS.md` vs `Web/NSP/NSP.csproj` | CONFIRMED | Files not deployed | Follow `CODING_STANDARDS.md` |
| KI-75 | Web docs | XD11 review cites a missing spec, `docs/specs/change-order-number.md` (missing in repo) | `Web/NSP/docs/DR/XD11-Review.md` | CONFIRMED | Dead reference | Ask for the spec |
| KI-76 | Web docs | Dock Maintenance spec is a draft with no implementation | `Web/NSP/docs/specs/dock-maintenance.md` | CONFIRMED | Could be read as existing | Do not implement until `ready` |

## Compatibility constraints

- Dispatch depends on names: batch class `<BatchId>Main`, separator `#:#`, SQL keys and message IDs.
- Column typos are part of the contract, for example `CRETAED_BY` in `TB_M_SUPPLIER`. `TB_M_SYSTEM` is read with two column styles (`SYS_*` and `SYSTEM_*`).
- SQL and view paths assume a case-insensitive file system.
- Several SQL files are UTF-16; plain grep misses them.
- .NET Framework, MSBuild 15 and out-of-support .NET 6 limit upgrades. See `DEPENDENCIES.md`.

## Unknowns and open questions

| Question | Why it matters |
|---|---|
| When and where do Talend jobs run, and how do QAS and PRD get context values? | No schedule or release process is in the repo |
| What do `TB_R_DAILY_ORDER_MANIFEST.STATUS` values 4 to 7 mean? | Not defined in code or SQL |
| What fills `TB_R_H0253_ORDER_CONTROL_PRE`? | No writer found; XD09 to XD11 depend on it |
| Does `Development-Stage` in `Web/NSP/Configurations/System.config` select the config file? | Logic is in a TDK DLL (ASSUMED yes) |
| Which transfer posting version is authoritative? | KI-40 |
| Were Stock Taking Period and IRIS left out on purpose? | KI-41 |
| Where are the senders for GTOPAS and AP POLE (XD06 and similar)? | Only staging tables were found |
| Do deployed procedures match the repo? | Several exist only outside the project |
| Does a clean clone build? | Not testable without Windows tools |
