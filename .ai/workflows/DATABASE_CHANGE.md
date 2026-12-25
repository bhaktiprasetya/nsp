# Workflow: Database Change

## When to use
Adding or changing a table, column, procedure, view, function, sequence, seed or migration under `Database`.
Also use it when a change to a Web, batch or job SQL file needs a schema or procedure change.

## 1. Required context
- Read: `AGENTS.md`, `.ai/DATABASE.md` (affected objects), the SQL part of `.ai/CODING_STANDARDS.md`, and the affected area of `.ai/BUSINESS_RULES.md`.
- Add `.ai/DATA_FLOW.md` when the object is used by a batch, a scheduled job or Talend, and check `.ai/KNOWN_ISSUES.md` for that object.
- Skip: Web screen guides, `.ai/DEPENDENCIES.md`, `.ai/PROJECT_OVERVIEW.md`.

| Object | Location |
|---|---|
| Main database project | `Database/EA021_DB/EA021_DB.sqlproj` |
| Tables, functions, views, sequences | `Database/EA021_DB/dbo/Tables`, `Database/EA021_DB/dbo/Functions`, `Database/EA021_DB/dbo/Views`, `Database/EA021_DB/dbo/Sequences` |
| Procedures | Folder `Stored Procedures` in `Database/EA021_DB/dbo` |
| Queue database | `Database/EA021_ODB/EA021_ODB.sqlproj`; its procedure folder is named `Store Procedures` |
| Migrations | `Database/EA021_DB/Migrations` |
| Seeds and manual data scripts | `Database/EA021_DB` (files named `Seed_*`), `Database/EA021_DB/dbo/Data`, `Database/EA021_ODB/dbo/Data` |
| Test fixtures | `Database/EA021_DB/TestData` |
| Security Center menu and function scripts | `Database/GLOBAL_SC` (loose scripts, no project) |

## 2. Investigation steps
1. Open the current definition. Check for duplicates and unregistered copies: some objects exist in two files, and others are not in the `.sqlproj`.
2. Find all users with `rg`, which reads the UTF-16 SQL files that plain grep misses:
   `rg -n "<OBJECT>" Database Web/NSP/SQL Web/NSP/Models Web/NSP/Controllers Batch BatchScheduler Talend/workspace/NSP/process`
3. Also consider users that a search cannot show: `.trdp` reports, SQL text stored in `TB_M_SYSTEM` and `TB_M_REPORT_PAINTER_H`, and partner systems.
4. For a column, check every `INSERT` without a column list, `SELECT *`, bulk copy mapping, DTO and Talend schema.
5. Note current parameters, result columns, return codes, transaction and lock behavior.
6. If the object has no DDL in the repository, stop and ask for the deployed definition. Do not reconstruct it by guessing.

## 3. Implementation rules
**Hard limits**
- Never connect to a production database. Use a dev database only when the user provides and authorizes one.
- No destructive operations: no `DROP`, `TRUNCATE`, mass `DELETE`, type narrowing or data-losing rename. If one is required, write it as a separate script for human review and do not run it.
- No automatic deployment. A push to `master` that touches `Database/EA021_DB` triggers CI build **and publish**, so never push without permission.
- Never copy the connection string from `.gitlab-ci.yml`.

**Project and naming**
- Edit the object file in the project and add new files as `Build` items in the right `.sqlproj`. Unregistered objects are not published.
- Project files use `CREATE`, not `ALTER` or `CREATE OR ALTER`. Add no `USE [database]`; deployed names differ by environment.
- Prefixes: `TB_M_` master, `TB_R_` transaction, `TB_T_` temporary or upload, `TB_S_` outbound staging, `TB_H_` history, `TB_L_` log. Procedures: `SP_<FunctionId>_<ACTION>`.
- Keep existing names, including typos. Keep file encoding.

**Procedures**
- Copy the newer pattern, for example `SP_XD10_SUBMIT_ASN` or `SP_XD11_CHANGE`: `SET NOCOUNT ON`, `SET XACT_ABORT ON`, TRY/CATCH, one transaction, rollback in CATCH when a transaction is open.
- Serialize competing writers with `sys.sp_getapplock` as those procedures do, and check its return value.
- After the rollback, return an error row (as XD10 does) or `THROW` (as XD11 does); match the caller. Batch procedures rethrow and write to `TB_R_LOG_D`.
- Do not wrap a legacy procedure in a new transaction as a side change. It alters locking, so ask first.
- Parameterize dynamic SQL with `sp_executesql` and use `QUOTENAME` for object names. Give every variable a length. Stay within SQL Server 2016 syntax.

**Compatibility and migration**
- Prefer additive changes: a new nullable column or one with a named default; a new optional parameter at the end, with a default.
- Do not reorder, rename or retype result columns. Web, Dapper and iBATIS map them by name.
- Web, batch, scheduler and database deploy separately. The new schema must work with old code, and the script must state the order.
- For existing data, add an idempotent script in `Database/EA021_DB/Migrations`, guarded with `COL_LENGTH`, `OBJECT_ID` or `NOT EXISTS`. Include a verification query and rollback notes.
- Avoid one-step `NOT NULL` additions on populated tables: add, backfill, then constrain.

**Pre and post deploy**
- No pre-deploy script exists. Each project has one PostDeploy item: `Database/EA021_DB/Seed_CrossDockPartMasterMessages.sql` and `Database/EA021_ODB/dbo/Data/Seed_CrossDockPartMasterUploadBatch.sql`.
- PostDeploy runs on every publish, so its content must be rerunnable. Add to it only when seeding on every environment is intended; include other files with `:r`.
- Messages, functions, system parameters and batches (`TB_M_MESSAGE`, `TB_M_FUNCTION`, `TB_M_SYSTEM`, `TB_M_BATCH`) need insert-if-missing seeds. Do not put developer-local paths in them.
- `EA021_ODB` and `GLOBAL_SC` have no CI job. State the manual step.

## 4. Validation steps
Without the toolchain:
- `git diff` shows only the intended objects; each new file appears once in the `.sqlproj`, and the XML is well formed (`xmllint --noout`).
- Read the script for balanced `BEGIN`/`END`, `GO` placement, parameter names, lengths and null handling.
- Recheck every user from section 2 against the new parameters and columns.
- Confirm that migration and seed scripts are safe to run twice.

Needs Windows, SSDT or a dev database (`.ai/BUILD_AND_TEST.md`):
- Build the `.sqlproj`; generate and read the publish script for drops or table rebuilds before any publish.
- Run the procedure on an isolated dev database: success, business error, and rollback case.
- For XD11, `Database/EA021_DB/TestData/Test_XD11.ps1` uses a disposable LocalDB database. It is the only automated DB test.

Report each as EXECUTED or NOT EXECUTED. Do not call a script "tested" after reading it.

## 5. Completion criteria
- [ ] Object in the correct project and registered in the `.sqlproj`
- [ ] All users listed, with compatibility stated for each
- [ ] Transaction, error handling and locking follow the newer pattern
- [ ] Migration and seed are idempotent; deployment order and rollback notes given
- [ ] No destructive statement run; no production access; no secret or environment name added
- [ ] Validation reported as EXECUTED or NOT EXECUTED
- [ ] `.ai/DATABASE.md` updated, plus `.ai/CODE_MAP.md`, `.ai/BUSINESS_RULES.md` or `.ai/DATA_FLOW.md` if affected; `.ai/CHANGELOG.md` for significant changes
- [ ] Nothing committed, pushed or deployed without explicit permission
