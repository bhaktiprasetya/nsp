# Security

Findings come from static reading. CONFIRMED = visible in code, not exploited or reproduced. SUSPECTED = depends on runtime or on closed-source TDK DLLs. No secret value, host or user name appears in this file. Keep it that way.

## Authentication and session

- Web login is a custom TDK session login over Forms-auth configuration in `Web/NSP/Web.config`. Users come from the Security Center database, registered in `Web/NSP/Global.asax.cs` (`Startup`). Entry: `Web/NSP/Controllers/LoginController.cs` and `Web/NSP/Controllers/OtpController.cs`.
- `EnableAuthentication` is `true` (`Web/NSP/Global.asax.cs`:30). Enforcement happens inside the TDK DLLs: UNVERIFIED.
- OTP/MFA is off: `OtpConfig` is hard-coded to `"0"` in `OtpController.cs`:90. Single sign-on is also switched off.
- `Security.Encrypt = false` (`Global.asax.cs`:40) is commented as password encryption. Stored or compared unencrypted passwords: SUSPECTED.
- Cookies are Secure, HttpOnly and SameSite=Strict. HSTS, nosniff, X-Frame-Options and a CSP with nonces are set in `Web/NSP/Common/Validation/CustomHeader.cs` and `Web/NSP/Web.config`.
- Hangfire dashboards use Basic authentication with values from `appsettings.json`.

| Weakness | Evidence | Status |
|---|---|---|
| The user is saved in the session before the lock check, and the locked branch does not log out | `Web/NSP/Controllers/OtpController.cs`:71-79 | CONFIRMED order; lockout bypass SUSPECTED |
| Login accepts user and password as request parameters and echoes them into page script | `Web/NSP/Controllers/LoginController.cs`:31-36, `Web/NSP/Views/Login/Login.cshtml`:184 | CONFIRMED |
| Missing session user is replaced by a default user object | `Web/NSP/Controllers/Common/BaseController.cs`:24 | CONFIRMED |
| Server-side idle logout never runs: the module is not registered | `Web/NSP/Common/App_Start/AutoLogoutModule.cs` | CONFIRMED |
| Dashboard is mapped a second time without the custom filter | `BatchScheduler/NSPJobDashboard/Program.cs`:40, 50 | SUSPECTED exposure |

## Authorization

- **`IgnoreAuthorization = true`** (`Web/NSP/Global.asax.cs`:31) and there are no `[Authorize]` attributes. No server-side role check is visible (CONFIRMED). Menu visibility appears to be the only role control (SUSPECTED).
- The menu comes from XML, not from Security Center: `Web/NSP/Configurations/Menu-DEV.xml`.
- The per-screen check is a Referer comparison, `CheckValidUrl` in `Web/NSP/Models/Common/FunctionIDRepository.cs`:89. An empty Referer passes, and so does any URL with exactly three slashes. It is not a security control.
- Supplier data is limited by code such as `!UserName.Contains("admin") && Company != "1000"`, repeated per action. Any user name containing "admin" skips the filter (CONFIRMED, for example `Web/NSP/Controllers/ASN/CaseLabelPrintingController.cs`:53).
- When adding an action that returns supplier data, apply the company filter on the server. Do not rely on the menu.

## Input validation and SQL

- **`[SanitizeInput]` does nothing on MVC actions** (CONFIRMED by type): `Web/NSP/Common/Validation/SanitizeInput.cs` extends the Web API filter class. Encode output and validate input explicitly.
- `[ValidateJsonAntiForgeryToken]` and `[ValidateExtraPayload]` are real MVC filters. 16 of 110 `[HttpPost]` actions lack the antiforgery filter, mainly in Report Painter, `LoginPageV2Controller` and `TimelineController`.
- Some state-changing actions are not restricted to POST, for example `DoPosting` (stock inquiry), `Calculate` and `Send` (NQC calculation).
- `Html.Raw` prints messages in `Web/NSP/Views/Shared/_MessagePanel.cshtml`:19, 40. XSS through message content is SUSPECTED.
- Most screens bind SQL parameters. Exceptions:

| Dynamic SQL | Evidence | Status |
|---|---|---|
| NQC save: values concatenated into `EXEC('...')` | `Web/NSP/SQL/NQC/NQCCalculation/SaveEditNQC.sql`:29, 73; `Web/NSP/SQL/NQC/NQCCalculation/SaveEditIPPCS.sql`:29 | CONFIRMED |
| Lookup dropdown: text replaced into stored SQL, then executed | `Web/NSP/SQL/Common/Lookup/Dropdown.sql`:22 | CONFIRMED; exploitability SUSPECTED |
| Report Painter retrieval: filters concatenated | `Web/NSP/SQL/Common/ReportPainterRetrieval/Search.sql`, `Web/NSP/SQL/Common/ReportPainterRetrieval/Count.sql`:61 | CONFIRMED; exploitability SUSPECTED |
| Report Painter simulation: runs user-written SQL; the keyword filter misses `EXEC`, `MERGE` and `SELECT ... INTO` | `Web/NSP/SQL/Common/ReportPainterMaintenance/Simulate.sql` | CONFIRMED by design |
| Batch helpers: concatenated SQL | `Batch/Common/STD/Util/CSTDDBLogUtil.cs`:36, `Batch/Common/STD/Util/CSTDNFSUtil.cs`:533 | CONFIRMED; low exposure SUSPECTED |
| Archiving and purging: table names and conditions from config | `Database/EA021_DB/dbo/Stored Procedures/Sp_CO01_ProcessDbPurging.sql` | CONFIRMED; destructive |

## File handling

| Issue | Evidence | Status |
|---|---|---|
| **High:** GET actions `DownloadExcel` and `Download` read any path given by the caller, return the file, then **delete** it | `Web/NSP/Controllers/Common/FileController.cs`:31, 72, 166 | CONFIRMED |
| The same actions may work without login, because the class is a plain `Controller` | same file, :15 | SUSPECTED |
| File name joined to a folder without normalization | `Web/NSP/Controllers/ASN/CaseLabelPrintingController.cs`:285, 296; `Web/NSP/Controllers/Common/LogMonitoringController.cs`:188 | CONFIRMED |
| Upload type check is only "name contains .XLSX" | `Web/NSP/Controllers/Forecast/ForecastInquiryController.cs`:60-71 | CONFIRMED |

For new code: accept an ID or bare file name, resolve it under a fixed folder, and check that the full path stays inside it.

## Sensitive data and transport

- `customErrors` is `Off` (`Web/NSP/Web.config`:55), and many actions return `ex.Message`, so internal details can reach users (CONFIRMED).
- `Batch/Common/STD/Util/CSTDEmailUtil.cs`:36-37 accepts any TLS certificate for the whole process and disables SMTP SSL (CONFIRMED).
- `Batch/Common/STD/Util/CryptorEngine.cs` uses TripleDES with an MD5-derived, hard-coded key. No caller was found in Batch.
- `Batch/NSPBatch/Util/ftp.cs` probably uses plain FTP (SUSPECTED).
- `TB_M_INTERFACE_FILE` has plain character columns for FTP and database passwords. Whether the values are encrypted is UNVERIFIED.

## Secrets in the repository

Key names only. Validity was **not** tested. "Appears real" = a literal, non-placeholder value.

| File | Key names | Type | Status |
|---|---|---|---|
| `.gitlab-ci.yml` | `TargetConnectionString` | DB connection with password | appears real |
| `Web/NSP/Web.config` | `MfaSecretKey` | application secret | appears real |
| `Web/NSP/Configurations/Database-DEV.config`, `Web/NSP/Configurations/Database-DEVBackup.config`, `Web/NSP/Configurations/Database-Local.config` | `ConnectionString` (4 per file) | DB passwords | appears real |
| `Web/NSP/SKILL-build-run.md`, `Web/NSP/AGENTS.md` (section 4.6) | `$password`, `Login`, inline user/pass | application login | appears real (dev) |
| `Web/NSP/Global.asax.cs` | `Password` in `BypassLogin` | simulated user | inactive, dev only |
| `Web/NSP/Controllers/Common/GlobalConstants.cs` | `SECURITY_SALT_SESSION_ID` | fallback salt | appears real |
| `Batch/Common/Resources/SystemConfig.xml` | `*_password`, `ippcs_pwd_ws` | DB, FTP and web-service passwords | appears real |
| `Batch/BatchHandler/Resources/SystemConfig.xml` | `*_password`, `ippcs_pwd_ws` | same | appears real |
| `Batch/Common/STD/SystemConfig.xml` | `*_password` | DB and FTP passwords | appears real, maybe legacy |
| `Batch/Common/STD/Util/CryptorEngine.cs` | `Key` | encryption key | appears real |
| `Batch/NSPBatch/Program/invoiceverification/InvoiceVerificationMain.cs` | `MyProxyPassword` (comment) | proxy password | unclear |
| `BatchScheduler/NSPJob/appsettings.json` | `ConnectionStrings` (5), `DashboardAuthc.Password` | DB and dashboard passwords | appears real |
| `BatchScheduler/NSPJobDashboard/appsettings.json` | `ConnectionStrings.Default`, `DashboardAuthc.Password` | same | appears real |
| `Talend/workspace/NSP/process/NSP/` (14 `.item` files) | `*_DB_Password` in 13 files, all except `ActualDemandSummarySync`; `PASS` in all 14 | plaintext and Talend-encrypted | DEV appears real; `PASS` unclear |
| `Talend/workspace/NSP/poms/`, `Talend/workspace/.Java/` (11 `DEV.properties`) | `*_DB_Password` | DB passwords | appears real |
| `Talend/workspace/.Java/src/main/java/nsp/mock_job_for_guess_schema_0_1/Mock_job_for_Guess_schema.java` | `password` | DB password in generated code | appears real |
| `Batch/BatchService/BatchService_TemporaryKey.pfx`, `Batch/NSPBatch/NSPBatch_TemporaryKey.pfx`, `Batch/NSPBatch/NSPBatch_1_TemporaryKey.pfx` | private keys | signing certificates | not opened |

One password value is reused in 22 of these files, so rotation must be coordinated. QAS and PRD Talend property files hold empty values.

**Recommendations (not carried out; they need the owner's decision):**

1. Treat every "appears real" entry as compromised and rotate it.
2. Move values to GitLab protected variables or server-side configuration, and commit templates with empty values.
3. Consider cleaning Git history after rotation. History was not scanned.

## Security rules for AI agents

1. Never print, quote, copy or log a secret. Refer to the file and key name only. Redact command output that reads the files above.
2. Never commit a new secret, connection string, host or token, including in tests, seeds and documents.
3. Never use the committed credentials, and never connect to a database, FTP server or service with them.
4. Never connect to production. Never run destructive SQL or purge jobs.
5. Never weaken authentication, cookies, headers, antiforgery or TLS checks. Do not enable `BypassLogin`.
6. Never add dynamic SQL from user input. Bind parameters.
7. Put `[HttpPost]`, `[ValidateJsonAntiForgeryToken]` and, where possible, `[ValidateExtraPayload]` on every new state-changing action.
8. Do not rely on `[SanitizeInput]`, the Referer check or menu visibility.
9. Do not fix an existing weakness silently. Report it and ask: some screens may depend on the behavior.

## Known CVE and legacy risk

SUSPECTED from general knowledge; no scanner was run: Newtonsoft.Json 11.0.1, log4net 2.0.4, SharpZipLib 1.2.0, System.Text.Encodings.Web 4.5.0, BouncyCastle 1.8.x, jQuery below 3.5 (old vendored copies), AngularJS 1.2.x. Unsupported platforms: .NET 6, ASP.NET Core 2.2 packages. See `DEPENDENCIES.md`.

## Unverified

- What the TDK DLLs enforce, and whether plain `Controller` classes are reachable anonymously.
- Whether committed credentials still work, and which environment they belong to.
- Password storage in Security Center.
- Production configuration, HTTPS redirect and proxy setup.
