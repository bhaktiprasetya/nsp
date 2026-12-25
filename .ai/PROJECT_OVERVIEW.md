# Project Overview

Statements are VERIFIED by static reading unless labelled. Labels are defined in `README.md`.

## Application purpose

NSP ("New Service Part System") is an internal web and batch system of Toyota Motor Manufacturing Indonesia (TMMIN), also used by suppliers. It receives service-part orders from an upstream system, lets suppliers and TMMIN staff prepare deliveries (ASN), tracks goods receipt, plans cross-dock parts, and exchanges master, forecast, stock and receipt data with partner systems.

Company `1000` is TMMIN; any other company is treated as a supplier and mostly sees its own data.

## Main functionalities

- **Ordering:** service part order inquiry, order text and kanban PDF download; order import from Surrounding; order export to ADM.
- **ASN / delivery:** case label sequences and printing, ASN creation (screen or Excel), ASN submission, delivery note and manifest PDFs, ASN interface to Surrounding.
- **Goods receipt:** receipt and binning status from Surrounding, GR export to ADM, GR exchange with IPPCS.
- **Cross dock (XD codes):** part and destination master with upload (XD02, XD03), DAD volume calculation (XD05), order-to-PO mapping (XD09), ASN cross-dock creation (XD10), order number change (XD11).
- **Master data:** part master (screen, upload, interface), sub-supplier, supplier, dock, calendar.
- **NQC:** production schedule, NQC calculation and synchronization, child part upload, part-dock mapping inquiry.
- **Forecast:** inquiry, upload, interface from Surrounding, transfer to IPPCS.
- **Timeline:** driver data (TM01) and order assignment (TM02) upload and inquiry.
- **Stock and inventory:** stock inquiry, transfer posting to IFAST, inventory-taking periods, yellow line and CY stock calculation.
- **Administration:** log monitoring, system master, configurable SQL reports (Report Painter), DB archiving and purging.

## Technology stack

| Component | Technology | Version | Solution / project path |
|---|---|---|---|
| Web | ASP.NET MVC on .NET Framework | 5.2.9 on 4.8 | `Web/NSP.sln` |
| Web platform | TDK `Toyota.Common.*` DLLs, no source | UNVERIFIED | `Web/NSP/Tdk-Lib/` |
| Web UI | Bootstrap 4, AdminLTE, jQuery | 4.4.1, 3.0.4, 3.7.1 | `Web/NSP/Content/Bootstrap4/` |
| Web reports | Telerik Reporting | 18.2.24.806 | `Web/NSP/Report/` |
| Batch | .NET Framework, iBATIS.NET | 4.7.2, 1.6.2 | `Batch/NSPBatch.sln` |
| Scheduler | .NET, Hangfire, Dapper | 6.0, 1.7.33, 2.0.123 | `BatchScheduler/NSPJob.sln` |
| Database | SSDT, SQL Server 2016 provider | `Sql130` | `Database/EA021_DB.sln` |
| ETL | Talend Open Studio for Big Data | 7.3.1 (Java 1.8) | `Talend/workspace/NSP/talend.project` |
| Publish helper | WPF, .NET Framework | 4.8 | `Web/ManualPublishTool/ManualPublishTool.sln` |

Full package list: `DEPENDENCIES.md`.

## Major modules

| Module | Size | Location |
|---|---|---|
| Web screens | 21 compiled business screens, plus login and home | `Web/NSP/Controllers/`, `Web/NSP/Models/`, `Web/NSP/Views/`, `Web/NSP/SQL/` |
| Batch queue service | 1 Windows Service and its handler | `Batch/BatchService/`, `Batch/BatchHandler/` |
| On-demand batches | 16 runnable jobs | `Batch/NSPBatch/` |
| Shared batch library | Base classes, DB, logging | `Batch/Common/` |
| Scheduled interfaces | 15 real jobs (CO01 is registered twice) | `BatchScheduler/NSPJob/Job/` |
| Job dashboard | Hangfire UI only | `BatchScheduler/NSPJobDashboard/` |
| Main schema | 72 tables with DDL in the repo | `Database/EA021_DB/` |
| Queue schema | 3 tables | `Database/EA021_ODB/` |
| Security Center scripts | Loose menu and function inserts | `Database/GLOBAL_SC/` |
| ETL jobs | 14 jobs | `Talend/workspace/NSP/process/NSP/` |

File-level lookup: `CODE_MAP.md`.

## System boundaries

NSP owns `EA021_DB` and `EA021_ODB`. Everything below is external.

| System | Direction (seen from NSP) | Mechanism | Used by |
|---|---|---|---|
| Surrounding ("DPV", Oracle) | In and out | Direct DB | Scheduler, some batches, Talend |
| ADM | Out | FTP: text file plus control file | Scheduler (OD02, GR02) |
| IFAST | In and out | HTTP upload, direct DB | StockInquiry batch, TPS02 job, NQC and yellow line batches, Talend PM03 |
| IPPCS | In and out | Direct DB | NQCSynchronization batch, Talend GR03, GR04, MF01, PM01 |
| SPEX | In and out | Direct DB | Yellow line batch, Talend PM02 |
| NQC Bridge / Datahub | Out | Excel through FTP, plus DB insert | NQCInterfacingNQCBridge batch |
| Security Center DB | In | Direct DB | Web login |
| GTOPAS, AP POLE | Out | Staging tables only; the sender is not in this repo (UNVERIFIED) | Cross dock |

- Six Talend jobs (INV05, INV06, INV08, RC01, RC02, RC03) move data between SPEX and Surrounding and never touch the NSP database.
- Email: database mail is used by `Database/EA021_DB/dbo/Stored Procedures/Sp_CO01_SendMail.sql`. The Batch SMTP helper is reached only from a legacy path. Web sends none.
- No reference to SAP was found in application code or SQL.

## Entry points

| Component | Entry point |
|---|---|
| Web startup | `Web/NSP/Global.asax.cs` |
| Web routing | `Web/NSP/Common/App_Start/RouteConfig.cs` |
| Web login | `Web/NSP/Controllers/LoginController.cs`, `Web/NSP/Controllers/OtpController.cs` |
| Web menu | `Web/NSP/Configurations/Menu-DEV.xml` |
| Batch service | `Batch/BatchService/Program.cs` |
| Queue poller (live) | `Batch/BatchService/CED/Daemon/CSTDBatchDaemon.cs` |
| Batch EXE | `Batch/NSPBatch/Program.cs` |
| Scheduler | `BatchScheduler/NSPJob/Program.cs` |
| Job schedules | `BatchScheduler/NSPJob/JobConfig.json` |
| Dashboard | `BatchScheduler/NSPJobDashboard/Program.cs` |
| Database projects | `Database/EA021_DB/EA021_DB.sqlproj`, `Database/EA021_ODB/EA021_ODB.sqlproj` |
| Talend jobs | `Talend/workspace/NSP/process/NSP/` |
| CI/CD | `.gitlab-ci.yml` (`Web/.gitlab-ci.yml` is a stale leftover) |

`Batch/BatchHandler/CED/Daemon/CSTDBatchDaemon.cs` is a superseded class with the same name as the live poller.

## Present but inactive

- Not in `Web/NSP/NSP.csproj`, so not compiled: the Stock Taking Period Maintenance screen and `Web/NSP/Controllers/IrisController.cs`. Whether this is intended is UNVERIFIED.
- `Batch/NSPBatch/Program/invoiceverification/InvoiceVerificationMain.cs` is entirely commented out.
- `BatchScheduler/NSPJob/Job/FileArchivingAndPurging.cs` is not implemented or scheduled.
- OTP/MFA and single sign-on are switched off in Web code.

## Unverified items

- Whether a clean clone builds, and which version or configuration is deployed.
- Behavior inside the TDK DLLs: authentication, authorization, configuration selection.
- QAS and production configuration; none is in the repo beyond empty Talend contexts.
- Talend schedule, runtime server and release process.
- How `EA021_ODB`, `Database/GLOBAL_SC/`, Talend and the dashboard are deployed; CI does not cover them.
- DDL of tables used in SQL but missing here, for example `TB_R_NQC_CALC` and `TB_M_PART_DOCK_MAPPING`.
- Logic of 14 procedures called by code but not defined here (8 Web, 4 Batch, 2 Scheduler), and of `SP_OD0S1_INTERFACE_DATA_FINAL_ORDER`, which is only a stub. List: `DATABASE.md`.
- Whether deployed stored procedures match the repo.
