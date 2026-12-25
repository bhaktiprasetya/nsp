# Build, Test and Deployment

Tags: **[EXECUTED]** = run during the initial analysis on Linux. **[NOT EXECUTED]** = copied from repository files, not run. **No build, restore, test or deployment was performed.** Other labels: `README.md`.

## Prerequisites

| Component | Needs | Basis |
|---|---|---|
| All | Windows | IIS, Windows Services, .NET Framework, backslash paths |
| Web | MSBuild with web targets, .NET Framework 4.8 Developer Pack, `nuget.exe`, Telerik Reporting 2024 Q3 installed locally | csproj; edition ASSUMED |
| Web, local run | IIS Express | `Web/NSP/SKILL-build-run.md` |
| Batch | MSBuild, .NET Framework 4.7.2 Developer Pack, `nuget.exe`; Office on the host for Excel Interop (SUSPECTED) | csproj |
| BatchScheduler | .NET SDK that can build net6.0 | csproj |
| Database | SSDT build targets, SqlPackage, SQL Server 2016 or later; `sqlcmd` for migrations | sqlproj, CI |
| Database test | SQL Server LocalDB, PowerShell | `Database/EA021_DB/TestData/Test_XD11.ps1` |
| Talend | Open Studio for Big Data 7.3.1, Java 1.8 | `Talend/workspace/NSP/talend.project` |

- Visual Studio: the solutions were saved by VS2022 (17.4), but CI uses VS2017 BuildTools (MSBuild 15.0).
- Toolchain check on the analysis machine, `command -v dotnet msbuild nuget sqlcmd pwsh` [EXECUTED]: none available. Java 21 and Maven are there, but Talend needs Java 1.8.

## Build commands

In CI, `nuget` and `msbuild` are full paths held in the variables `NUGET_PATH` and `MSBUILD_PATH`. Folder = working directory.

| Component | Folder | Command | Status |
|---|---|---|---|
| Web | `Web` | `nuget restore` | [NOT EXECUTED] |
| Web | `Web` | `msbuild NSP/NSP.csproj /t:Build /p:Configuration=Release /clp:ErrorsOnly` | [NOT EXECUTED] |
| Web, local debug | `Web` | `msbuild NSP/NSP.csproj /t:Build /p:Configuration=Debug /verbosity:minimal` | [NOT EXECUTED] |
| NSPBatch | `Batch` | `nuget restore` | [NOT EXECUTED] |
| NSPBatch | `Batch` | `msbuild NSPBatch/NSPBatch.csproj /t:Build /p:Configuration=Release /clp:ErrorsOnly` | [NOT EXECUTED] |
| Batch service | `Batch` | `msbuild BatchService/BatchService.csproj /t:Build /p:Configuration=Release /clp:ErrorsOnly` | [NOT EXECUTED] |
| Scheduler | `BatchScheduler` | `dotnet restore` | [NOT EXECUTED] |
| Scheduler | `BatchScheduler` | `dotnet msbuild NSPJob/NSPJob.csproj /t:Build /p:Configuration=Release /clp:ErrorsOnly` | [NOT EXECUTED] |
| Dashboard (commented out in CI) | `BatchScheduler` | `dotnet msbuild NSPJobDashboard/NSPJobDashboard.csproj /t:Build /p:Configuration=Release /clp:ErrorsOnly` | [NOT EXECUTED] |
| Database | `Database` | `msbuild EA021_DB/EA021_DB.sqlproj /t:Rebuild /p:Configuration=Release /clp:ErrorsOnly` | [NOT EXECUTED] |
| Local web run | any | `iisexpress.exe /path:<Web/NSP folder> /port:8080` | [NOT EXECUTED] |

- `EA021_ODB`, Talend and `ManualPublishTool` have no scripted build command in the repository.
- `Web/NSP/SKILL-build-run.md` has the full local build, run and smoke-check procedure. Its paths are specific to one developer machine, and it contains a login: do not copy it.
- `MvcBuildViews` is `false`: **a successful build does not check Razor views.** Open the screen to check them.
- A clean clone may fail to build because of missing HintPath targets (SUSPECTED; see `KNOWN_ISSUES.md`).

## Tests

- **There is no unit or integration test project**, and CI has no test stage.
- The only automated check is `Database/EA021_DB/TestData/Test_XD11.ps1`. It creates a temporary LocalDB database, loads the XD11 tables, view and procedures, and asserts result codes of `SP_XD11_CHANGE`. It does not use an application database.
  - `powershell -File Database/EA021_DB/TestData/Test_XD11.ps1` [NOT EXECUTED]
- The XD05, XD09 and XD10 scripts in `Database/EA021_DB/TestData/` are simulation seeds and cleanups. They change data: run them only on a disposable database.
- `Database/EA021_DB/dbo/Stored Procedures/SP_TESTING.sql` is a procedure, not a test.
- Do not claim that tests pass. State what was checked and how.

## Validation without a Windows toolchain

Run from the repository root (bash).

1. Review the change: `git status --short` and `git diff` [EXECUTED]
2. Find whitespace errors: `git diff --check` [EXECUTED]
3. Find Web files that are not in the project file [EXECUTED]:

```bash
cd Web/NSP
git ls-files | grep -E '\.(cs|cshtml|sql)$' | while IFS= read -r f; do
  tr '\\' '/' < NSP.csproj | grep -qiF "\"$f\"" || echo "$f"
done
```

   Expected baseline: 16 files (Stock Taking Period, IRIS, `AddPartOptions.sql`). Anything else is new. `git ls-files` lists only tracked files: add `-o --exclude-standard` for new ones.

4. The same check for `Database/EA021_DB/EA021_DB.sqlproj` with `\.sql$` [EXECUTED]. Baseline: 39 files. For `Database/EA021_ODB/EA021_ODB.sqlproj`: 4 files.
5. The same check for `Batch/NSPBatch/NSPBatch.csproj` with `\.(cs|sql|xml)$` [EXECUTED]. Baseline: 0 files.
6. Project files are well-formed XML: `xmllint --noout Web/NSP/NSP.csproj` [EXECUTED]

Also check by reading:

- Each SQL key in C# has a file under `Web/NSP/SQL/`, with the same casing.
- Each `@PARAM` in a SQL file is supplied by the caller.
- Callers of a changed procedure, table or class in **all** components (Web, Batch, BatchScheduler, Talend).
- A new batch has a class name, project entry and `TB_M_BATCH` seed; a new scheduled job has an entry in `BatchScheduler/NSPJob/JobConfig.json`.
- UTF-16 SQL files, which plain grep skips.
- No secret in the diff.

### Only possible on Windows

Compilation, Razor checks, dacpac build, `Test_XD11.ps1`, IIS Express smoke test, report rendering, service start, Talend job runs. Report these as NOT EXECUTED when unavailable.

## CI/CD

Active file: `.gitlab-ci.yml` (GitLab, Windows runner, PowerShell). Jobs run on `master` when matching paths change. **A matching push builds and deploys, with no approval gate and no tests.**

| Trigger path | Build job | Deploy job |
|---|---|---|
| `Web/NSP` | build-job | deploy-job: `Web/build.xml`, then stop/start IIS site `nsp` |
| `Database/EA021_DB` | build-db-job | deploy-db-job: SqlPackage publish |
| `Batch/NSPBatch`, `Batch/Common` | build-batch-job | deploy-batch-job: `Batch/NSPBatch/copy-build.xml` |
| `Batch/BatchService`, `Batch/BatchHandler` | build-bfw-job | deploy-bfw-job: `Batch/BatchService/copy-build.xml` between service stop/start |
| `BatchScheduler/NSPJob` | build-scheduler-job | deploy-scheduler-job: `BatchScheduler/NSPJob/build.xml` between service stop/start |

- A change only in `Batch/Common` does not rebuild the batch service, which also uses it.
- Web and database deployment share a stage with no defined order.
- Not covered: `Database/EA021_ODB`, `Database/GLOBAL_SC`, `Talend`, NSPJobDashboard (commented out), ManualPublishTool. SonarQube is commented out.
- **CONFIRMED issue:** `Web/.gitlab-ci.yml` belongs to another project. It builds `RSC/RSC.csproj` and restarts site `rsc`, and no `RSC` folder exists. Treat it as dead; the root file is the one in use.

## Deployment

Do not run any of these without explicit authorization.

| Step | Command or script | Status |
|---|---|---|
| Web package and copy to `C:\APP_DEPLOY\NSP` | `msbuild build.xml` in `Web` | [NOT EXECUTED] |
| Web site restart | `appcmd.exe stop site /site.name:nsp`, then `appcmd.exe start site /site.name:nsp` | [NOT EXECUTED] |
| NSPBatch copy to `C:\APP_BATCH\NSP` | `msbuild NSPBatch/copy-build.xml` in `Batch` | [NOT EXECUTED] |
| Batch service copy to `C:\APP_BFW\NSP` | `net stop "NSP Batch Service"`, `msbuild BatchService/copy-build.xml`, `net start "NSP Batch Service"` | [NOT EXECUTED] |
| Scheduler to `C:\APP_SCHEDULER\NSPJob` | `net stop "NSP Job Scheduler Service"`, `dotnet msbuild NSPJob/build.xml`, `net start "NSP Job Scheduler Service"` | [NOT EXECUTED] |
| Dashboard | `BatchScheduler/NSPJobDashboard/build.xml` | [NOT EXECUTED] |
| Database | `SqlPackage /Action:Publish` with the Release dacpac; the target is set in CI | [NOT EXECUTED] |
| XD11 objects only | `Database/EA021_DB/Migrations/Deploy_XD11.ps1` with `-Server`, `-Database`, `-SecurityDatabase` | [NOT EXECUTED] |

- All copy steps are additive: files deleted from source stay on the server.
- SQL files outside the `.sqlproj` are not in the dacpac and must be deployed by hand. Seeds for `GLOBAL_SC` and `EA021_ODB` are manual too.
- `Database/EA021_DB/Seed_XD11_Messages.sql` is neither in the project nor in the XD11 script. Run it separately.
- `Web/ManualPublishTool/` builds a partial web patch from Git changes. It never deploys. See `Web/ManualPublishTool/README.md`.

## Tested vs untested

| Area | State |
|---|---|
| File, project and path consistency | Checked statically [EXECUTED] |
| Compilation of any project, clean-clone build | Untested |
| Web screens, login, reports | Untested; no automated tests exist |
| Batch jobs, queue service, scheduler jobs | Untested; no automated tests exist |
| Stored procedures | Untested; only XD11 has a test script |
| Talend jobs | Untested |
| CI pipeline and deployment | Untested |
