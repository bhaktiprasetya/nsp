# Dependencies

Versions are VERIFIED from `packages.config`, project files and vendored file headers. Nothing was restored or scanned for vulnerabilities. Labels: `README.md`.

## Projects

| Project | Target framework | Output | Project file |
|---|---|---|---|
| NSP (web) | .NET Framework 4.8 | Library (MVC web app) | `Web/NSP/NSP.csproj` |
| ManualPublishTool | .NET Framework 4.8 | WinExe (WPF) | `Web/ManualPublishTool/ManualPublishTool.csproj` |
| NSPBatch | .NET Framework 4.7.2 | Exe | `Batch/NSPBatch/NSPBatch.csproj` |
| Common | .NET Framework 4.7.2 | Library | `Batch/Common/Common.csproj` |
| BatchHandler | .NET Framework 4.7.2 | Library | `Batch/BatchHandler/BatchHandler.csproj` |
| BatchService | .NET Framework 4.7.2 | Exe (Windows Service) | `Batch/BatchService/BatchService.csproj` |
| NSPJob | net6.0 | ASP.NET Core host (Windows Service) | `BatchScheduler/NSPJob/NSPJob.csproj` |
| NSPJobDashboard | net6.0 | ASP.NET Core web | `BatchScheduler/NSPJobDashboard/NSPJobDashboard.csproj` |
| EA021_DB | SSDT, `Sql130` | dacpac | `Database/EA021_DB/EA021_DB.sqlproj` |
| EA021_ODB | SSDT, `Sql130` | dacpac | `Database/EA021_ODB/EA021_ODB.sqlproj` |

Project references: NSPBatch uses Common; BatchHandler uses Common; BatchService uses BatchHandler and Common; NSPJobDashboard uses NSPJob. Web references no other project.

## Main packages

| Package | Version | Used by | Notes |
|---|---|---|---|
| Microsoft.AspNet.Mvc | 5.2.9 | Web | Razor and WebPages 3.2.9 |
| Microsoft.AspNet.WebApi | 5.2.7 | Web | Do not mix its filters with MVC filters |
| Microsoft.AspNetCore.* | 2.2.x | Web | References only; unsupported. The app is **not** ASP.NET Core |
| NLog / NLog.Web | 4.7.2 / 4.9.2 | Web | |
| NWebsec, NWebsec.Mvc | 6.0.0 | Web | Security headers |
| HtmlSanitizer | 8.1.870 | Web | |
| iTextSharp | 5.5.13.3 | Web | Legacy; check the license |
| Telerik.Reporting | 18.2.24.806 | Web | Commercial; HintPath points to a machine install |
| Zen.Barcode.Core.Code128 | 3.1.0 | Web | |
| NPOI | 2.5.1 | Web, Common, NSPBatch | Same version everywhere |
| SharpZipLib | 1.2.0 | Web, Common, NSPBatch | |
| Oracle.ManagedDataAccess | 12.2.20230118 | Web, Common, NSPBatch | |
| IBatisNet45 | 1.6.2 | Common, BatchHandler, NSPBatch | Discontinued framework |
| Castle.Core | 3.3.3 | Common, BatchHandler, NSPBatch | |
| Dapper | 2.0.123 | NSPBatch, NSPJob, NSPJobDashboard | |
| Microsoft.Office.Interop.Excel | 15.0.4795.1000 | NSPBatch | Needs Office on the host (SUSPECTED) |
| ReportViewer Common / WebForms | 10.0.40219.1 | NSPBatch | Legacy |
| Microsoft.AspNet.SignalR.Client | 2.4.3 | Common | |
| Hangfire (Core, AspNetCore, SqlServer) | 1.7.33 | NSPJob, NSPJobDashboard | |
| Hangfire.Console | 1.4.2 | NSPJob, NSPJobDashboard | |
| Hangfire.RecurringJobExtensions | 1.1.6 | NSPJob, NSPJobDashboard | Reads `JobConfig.json` |
| Serilog.AspNetCore | 6.1.0 | NSPJob, NSPJobDashboard | |
| System.Data.SqlClient | 4.8.6 | NSPJob, NSPJobDashboard | Superseded by Microsoft.Data.SqlClient |

## Same library, different versions

| Library | Versions |
|---|---|
| Newtonsoft.Json | Web 11.0.1; Batch and BatchScheduler 13.0.2 |
| log4net | Common, BatchHandler 2.0.4; NSPBatch 2.0.15 |
| Portable.BouncyCastle | Common, NSPBatch 1.8.6; Web 1.8.9 |
| FluentFTP | NSPBatch 50.1.0; NSPJob 50.0.1 |
| Oracle.ManagedDataAccess.Core | NSPBatch 2.19.270; BatchScheduler 3.21.130 |
| EPPlus | NSPBatch 8.5.3; an unreferenced older DLL in `Web/NSP/Tdk-Lib/` |
| System.Text.Encodings.Web | Web 4.5.0; NSPBatch 6.0.0 |
| System.Memory / System.Buffers | Web 4.5.5 / 4.5.1; NSPBatch 4.6.0 / 4.6.0 |
| System.Runtime.CompilerServices.Unsafe | Web 6.0.0; NSPBatch 6.1.0 |
| dotnet-ef (tool manifest) | NSPJob 9.0.0; NSPJobDashboard 7.0.10; no EF package is referenced |

- NSPBatch references both the .NET Framework and the `.Core` Oracle provider in a net472 project.
- Common and NSPBatch use different log4net versions. Binding redirects therefore matter: review `Batch/NSPBatch/app.config` and `Web/NSP/Web.config` when versions change.

## Local DLLs (TDK and others)

Location: `Web/NSP/Tdk-Lib/`, committed to Git and required by the build.

| DLL group | Role |
|---|---|
| `Toyota.Common.Web.Platform` | Base controllers, session login, settings, menu |
| `Toyota.Common.Database`, `Toyota.Common.Database.Petapoco` | `IDBContext`, SQL-file loading |
| `Toyota.Common.Credential`, `Toyota.Common.SSO.Lib` | Users and single sign-on |
| `Toyota.Common.Configuration`, `Toyota.Common.Download`, other `Toyota.Common.*` | Configuration and utilities |
| `TDKUtility`, `ServiceStack.Text` | Helpers |
| `Telerik.Reporting` | Copy only; the project references the machine install |

Implications:

- **No TDK source is in this repository.** Authentication enforcement, configuration selection and SQL-key resolution cannot be verified here. Mark such statements UNVERIFIED.
- The DLLs do not come from NuGet. `nuget restore` does not provide them, and deleting the folder breaks the build.
- `Web/NSP/bin/` also holds committed build output (86 DLLs). It is not the reference source.

## Front-end libraries

| Library | Version | Location |
|---|---|---|
| jQuery (main) | 3.7.1 | `Web/NSP/Content/Bootstrap4/plugins/jquery`, `Web/NSP/Scripts` |
| jQuery (old copies) | 3.4.1, 2.1.1 | `Web/NSP/Content/Bootstrap4/plugins/jquery_old`, `Web/NSP/Content/UI/jquery.min.js` |
| Bootstrap / AdminLTE | 4.4.1 / 3.0.4 | `Web/NSP/Content/Bootstrap4` |
| DataTables | 1.13.6 | `Web/NSP/Content/Bootstrap4/plugins` |
| pdfmake / summernote | 0.1.65 / 0.8.16 | `Web/NSP/Content/Bootstrap4/plugins` |
| AngularJS | 1.2.15 (two copies) | `Web/NSP/Content/angular`, `Web/NSP/Content/UI/angulerGridster` |
| jQuery Mobile | 1.4.5 | `Web/NSP/Content/Bootstrap4/plugins/jquery.mobile-1.4.5` |
| Dashboard: jQuery / Bootstrap | 3.5.1 / 5.1.0 | `BatchScheduler/NSPJobDashboard/wwwroot/lib` |

There is no npm, bundler or `package.json` build. Libraries are vendored files.

## Platforms

| Platform | Version |
|---|---|
| SQL Server | Target provider `Sql130` (SQL Server 2016). Installed version UNVERIFIED |
| `CREATE OR ALTER` in `Database/EA021_DB/Migrations/Deploy_XD11.ps1` | needs SQL Server 2016 SP1 or later |
| Oracle | Managed ODP.NET; no client install indicated |
| Talend Open Studio for Big Data | 7.3.1.20200219_1130 |
| Java (Talend) | 1.8 |

## Compatibility restrictions and legacy components

- .NET 6 support ended in November 2024. ASP.NET Core 2.2 packages, AngularJS and jQuery Mobile are unsupported.
- iBATIS.NET, iTextSharp 5, Ionic.Zip and Talend Open Studio are discontinued or legacy.
- .NET Framework 4.7.2 and 4.8 are still supported by Windows but limit package choices.
- CI builds with VS2017 MSBuild 15. Language features after C# 7.3 may fail there (SUSPECTED).
- HintPath targets missing on a clean clone: `NSPBatch.csproj` (2), `BatchService.csproj` (5) and `BatchHandler.csproj` (1) point to `bin\Debug` or `libs` folders that are not committed. See `KNOWN_ISSUES.md`.
- Licensing needs a review: EPPlus 8 (code declares non-commercial use), Telerik, iTextSharp 5.

## Upgrade policy

1. **Do not upgrade, add or remove a dependency without explicit approval.**
2. Do not retarget a project or change the SQL target platform without approval.
3. When approved, change one library at a time in every project that shares it, then check binding redirects and HintPaths.
4. State that build and runtime are unverified unless they were run on Windows.
5. Record the change here and in `CHANGELOG.md`.

## Unverified

- TDK DLL versions, compatibility limits and support status.
- Actual vulnerability exposure; no scan was run. Candidates are in `SECURITY.md`.
- License status of Telerik, EPPlus 8 and iTextSharp.
- Whether every listed package is really used at runtime.
