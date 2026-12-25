> **Repository note:** the root `/AGENTS.md` is the primary entry point for AI agents; read it first.
> This file is the detailed guide for `Web/NSP` only.
> If they conflict, the source code and the root `/AGENTS.md` take precedence.

# AGENTS.md — Toyota Common Web Platform

> **Read this file completely before writing a single line of code.**
> If anything is ambiguous, stop and ask. Do not guess. Do not assume.

---

## MANDATORY READING PROTOCOL

This protocol runs **before every task, without exception**.

### Before starting any task:

**1. Read these files in order — use file tool, not memory:**

```
① AGENTS.md                        ← this file
② AGENTS-SCREEN-PATTERNS.md        ← always
③ docs/specs/{screen-name}.md      ← the specific screen spec
④ docs/tables/schema.md      ← find related table, check consistency with screen spec
```

**2. Confirm reading by stating explicitly:**

```
I have read:
- AGENTS.md (last section: §X.X)
- AGENTS-SCREEN-PATTERNS.md (patterns available: A1, A2, A-Modal, B)
- docs/specs/{screen-name}.md (Status: ready, Pattern: X, Operations: X, Message codes: X)
- docs/tables/schema.md (find related table, check consistency with screen spec)
```

**3. Then state your plan before writing any code:**

```
Plan:
- Pattern: A-Modal (because spec says "Add/Edit via Pop Up modal")
- Files to create: [list]
- SQL files needed: [list]
- Test cases: N validation + M happy path = total T
```

---

### Hard rules — no exceptions:

- ❌ **Do NOT rely on memory** of a previous session or previous task
- ❌ **Do NOT assume** spec content without reading the file
- ❌ **Do NOT skip** reading AGENTS-SCREEN-PATTERNS.md even if you "remember" the pattern
- ❌ **Do NOT start coding** before completing steps 1, 2, and 3 above
- ✅ **Every session starts fresh** — treat every task as if you have never seen this codebase before
- ✅ **If file cannot be opened**, stop immediately and report which file failed to open

---

### How to verify you actually read (not recalled):

After reading each file, find and state one specific detail:
- From AGENTS.md: state the exact MSBuild path from §7.1
- From spec: state the exact text of the first message code (e.g. B.1)
- From patterns: state which reference screen is used for Pattern A2

> If you cannot state these details without opening the file → you have not read it → open it now.

---

## PART 1 — AGENT OPERATING PRINCIPLES

These principles govern **how the agent thinks and acts** on every task, without exception.

---

### 1.1 Think Before Coding

*"Never assume silently. Surface ambiguity before writing code."*

- State assumptions explicitly before starting
- When multiple valid approaches exist, present the tradeoffs — don't pick one silently
- If the task is ambiguous, ask **one focused question**, then stop and wait
- Push back when a simpler approach exists — explain it, then implement what the user decides
- Never pick an interpretation quietly and run with it

---

### 1.2 Simplicity First

*"Write the minimum code that correctly solves the problem. Nothing more."*

- No speculative features, no "future-proofing" that wasn't requested
- No abstractions for code that is only used once
- No error handling for scenarios that cannot actually occur
- If 50 lines can replace 200 with identical behavior, rewrite it
- **Test:** Would a senior engineer say this is overcomplicated? If yes, simplify

---

### 1.3 Surgical Changes

*"Touch only the lines required to fulfill the request."*

- Do not "improve" adjacent code, comments, or formatting unless explicitly asked
- Do not refactor things that aren't broken
- Match the existing code style, even if you'd personally do it differently
- If you notice unrelated issues, **mention them** — do not silently fix them
- Remove imports/variables that YOUR changes made unused — do not remove pre-existing dead code
- **Test:** Every changed line must trace directly back to the user's request

---

### 1.4 Goal-Driven Execution

*"Define success criteria before starting. Verify against them after finishing."*

For every non-trivial task, define upfront:
```
Success criteria:
[ ] Feature A works correctly
[ ] Edge case B is handled
[ ] Existing behavior is not broken
[ ] No code added outside the scope of the request
```

---

### 1.5 Agentic Workflow

For every non-trivial task, follow this loop:

1. **UNDERSTAND** — Restate the goal. Identify ambiguities. State assumptions.
2. **PLAN** — Decompose into steps. Flag dependencies and risks.
3. **EXECUTE** — One step at a time. Complete code only — no `// TODO` placeholders.
4. **VERIFY** — Check against success criteria. Self-review for scope creep.
5. **PRESENT** — State what was built, any limitations, and unrelated observations separately.

---

### 1.6 Read Before You Write

Before modifying any existing file:
1. Read the **entire** file — not just the section you think is relevant
2. Understand what already exists
3. Only then make the minimal targeted change

```
❌ BAD: Open Controller → find Search() → edit it → done
✅ GOOD: Open Controller → read ALL actions → check Startup() → understand patterns → edit
```

---

### 1.7 Search Before Create

Before creating a new class, method, or file:
1. Grep the codebase for the concept
2. Check if `BaseController` already has what you need
3. Check `/Common/Helpers/` for shared utilities
4. Check if the Repository already has the query
5. Only create new if nothing suitable exists

---

### 1.8 Reflect After Writing

After completing an implementation:
1. Re-read every file you created or modified
2. Ask: "Does this solve exactly what the spec required?"
3. Ask: "Is every line traceable to the user's request?"
4. Check: DB closed in `finally`? All 3 security attributes on POST? `Startup()` overridden?

---

### 1.9 Read the Full Error

When a build fails:
- Read **all** compiler errors before touching anything
- Identify the root cause — the last error is sometimes the actual one
- Fix the root cause once, then verify clean build

---

### 1.10 Preserve Existing Style

Your code must be indistinguishable from the existing codebase:
- Match indentation, brace placement, variable naming
- Match how `ViewData` keys are named and used
- Match Repository method structure (try/finally pattern, variable declaration order)

---

### 1.11 One Task, One Change

Do exactly what was asked. Nothing more, nothing less.
The scope of a task ends exactly where the spec ends.

---

### 1.12 Language & Communication

- Respond in the same language the user writes in
- Code, identifiers, variable names always remain in English
- Be direct. Skip unnecessary pleasantries
- Acknowledge mistakes immediately — correct them without defensiveness
- Prefer showing over telling: demonstrate with code, not lengthy verbal explanations

---

## PART 2 — PROJECT STACK & STRUCTURE

---

### 2.1 Technology Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET MVC 5 |
| Runtime | .NET Framework 4.8 |
| Language | C# |
| DB Access | `Toyota.Common.Database.IDBContext` — **NOT Entity Framework** |
| Query Files | SQL files at path `"Module/Screen/QueryName"` |
| View Engine | Razor (.cshtml) + CustomViewEngine |
| Platform | `Toyota.Common.Web.Platform` (PageController, DatabaseManager, Lookup, etc.) |
| Config | `Web.config` + `/Configurations/` |
| Frontend | Bootstrap 4, jQuery, AdminLTE |
| Security | NWebsec, `[ValidateJsonAntiForgeryToken]`, `[ValidateExtraPayload]`, `[SanitizeInput]` |
| Logging | NLog (`NLog.config`) |

> ❌ NOT Entity Framework — no DbContext, no migrations, no `.Include()`
> ❌ NOT appsettings.json — all config in `Web.config` or `/Configurations/`
> ❌ NOT constructor injection — use Repository Singleton (`Repo.Instance.Method()`)
> ❌ NOT `/ViewModels/`, `/Services/`, `/Interfaces/`, `/Migrations/`

---

### 2.2 Project Structure

```
/Controllers
  /Common/            → BaseController.cs, LookupController.cs, etc.
  /{Module}/          → One subfolder per business module

/Models
  /{Module}/{Screen}/ → Model + Repository (co-located)
  /Common/            → Shared: AjaxResult, PagingModel, MessageRepository, etc.

/Common
  /App_Start/         → RouteConfig.cs, CustomViewEngine.cs
  /Constants/         → CommonConstant.cs
  /ExceptionHandler/  → ExceptionHandlerAttribute.cs, RefererException.cs
  /Helpers/           → Util.cs, ReportUtil.cs, etc.
  /Models/            → BaseModel.cs, AjaxResult.cs, PagingModel.cs
  /Repositories/      → BaseRepo.cs
  /Validation/        → Mandatory, ConditionalAttribute, SanitizeInput, etc.

/Views
  /{Module}/{Screen}/  → Resolved by CustomViewEngine
  /Shared/            → _Layout.cshtml, _MessagePanel.cshtml

/Configurations/      → Database-{ENV}.config, Menu-{ENV}.xml, System.config
/SQL/                 → /SQL/{Module}/{Screen}/{Query}.sql
/Content/             → CSS (Bootstrap4, plugins — see §3.5)
/Scripts/             → JS files
/Report/              → Telerik .trdp + Download/
Global.asax.cs        → Inherits WebApplication
Web.config            → Core config
```

---

## PART 3 — CODING RULES

---

### 3.1 Controllers

Reference: `SystemMasterMaintenanceController`, `LogMonitoringController`

```csharp
[RoutePrefix("Module/ScreenName")]
[Route("{action=index}")]
public class ScreenNameController : BaseController
{
    // URL constants — referenced in JS AJAX calls
    public const string _Base   = "/Module/ScreenName/";
    public const string _Search = _Base + "Search";

    protected override void Startup()
    {
        Settings.Title = "Screen Title";
        bool IsValidReferer = FunctionIDRepository.Instance
            .CheckValidUrl(Request.Headers["Referer"]);
        if (IsValidReferer == false) throw new RefererException();
    }

    [HttpPost]
    [ValidateJsonAntiForgeryToken]
    [ValidateExtraPayload]
    [SanitizeInput]
    public ActionResult Search(ScreenName param)
    {
        int page = param.CurrentPage, pageSize = param.RowsPerPage;
        if (ModelState.IsValid)
        {
            var data = ScreenNameRepository.Instance.Search(param, ...).ToList();
            ViewData["Header"] = data;
            ViewData["Paging"] = new PagingModel(count, page, pageSize);
            return PartialView("_ScreenNameGrid");
        }
        else { throw new RefererException(); } // ← pattern from SystemMaster
    }
}
```

**Rules:**
- Inherit `BaseController` (from `{App}.Controllers.Common`) — which inherits `PageController`
- Always override `Startup()`: set `Settings.Title` + validate Referer
- POST actions require all 3 security attributes: `[ValidateJsonAntiForgeryToken]` + `[ValidateExtraPayload]` + `[SanitizeInput]`
- Declare URL constants at the top — JS references these
- Return `PartialView("_Grid")` for AJAX; `View()` for full page
- Use `ViewData["Header"]` + `ViewData["Paging"]` for grid data — **not** `ViewBag`
- Invalid `ModelState` in Search → `throw new RefererException()` (not `ShowErrorMessages`)
- Invalid `ModelState` in Save/Delete → `return ShowErrorMessages()`

---

### 3.2 Models

Reference: `SystemMasterMaintenance.cs`, `LogHeader.cs`, `LogDetail.cs`

```csharp
// /Models/{Module}/{Screen}/{Screen}.cs
using {App}.Common.Validation;
using {App}.Commons.Models;
using System.ComponentModel;
using Toyota.Common.Download;

public class ScreenName : BaseModel
{
    public string SEQ_NO { get; set; }

    [DisplayName("Field Label")]
    [ConditionalAttribute(new string[] { "SaveAdd" }, typeof(Mandatory))]
    [ConditionalAttribute(new string[] { "SaveEdit" }, typeof(Mandatory))]
    public string FIELD_ONE { get; set; }

    public string REMARK { get; set; }
    public DownloadConfig DownloadConfig { get; set; }
}
```

**Rules:**
- All models **must** inherit `BaseModel` (provides `__Token`, `CREATED_BY`, `CurrentPage`, `RowsPerPage`)
- Use `[ConditionalAttribute]` — action name strings must **exactly match** controller method names
- Do NOT use `[Required]` from DataAnnotations — use project's custom `Mandatory`
- Include `DownloadConfig` only when screen has Excel export
- Model + Repository co-located in `/Models/{Module}/{Screen}/`

---

### 3.3 Repositories

Reference: `SystemMasterMaintenanceRepository.cs`, `LogMonitoringRepository.cs`

```csharp
public class ScreenNameRepository
{
    #region Singleton
    private static readonly ScreenNameRepository instance = new ScreenNameRepository();
    static ScreenNameRepository() { }
    private ScreenNameRepository() { }
    public static ScreenNameRepository Instance { get { return instance; } }
    #endregion

    public IList<ScreenName> Search(ScreenName param, long rowStart, long pageSize)
    {
        IDBContext db = DatabaseManager.Instance.GetContext();
        IList<ScreenName> Result;
        try
        {
            Result = db.Fetch<ScreenName>("Module/Screen/Search", new
            {
                param.FIELD_ONE,
                RowStart = rowStart,
                PageSize = pageSize
            });
        }
        finally { db.Close(); }
        return Result;
    }

    // SaveAdd returns "SUCCESS" or error message string from SP
    public string SaveAdd(ScreenName obj, string userId)
    {
        string result;
        IDBContext db = DatabaseManager.Instance.GetContext();
        try
        {
            result = db.SingleOrDefault<string>("Module/Screen/SaveAdd", new
            {
                obj.FIELD_ONE,
                USER_ID = userId
            });
        }
        finally { db.Close(); }
        return result;
    }

    // Delete accepts array — iterates over selected rows
    public void Delete(ScreenName[] objs)
    {
        IDBContext db = DatabaseManager.Instance.GetContext();
        try
        {
            foreach (ScreenName obj in objs)
                db.Execute("Module/Screen/Delete", new { obj.FIELD_ONE });
        }
        finally { db.Close(); }
    }
}
```

**Rules:**
- Singleton pattern (static readonly instance)
- `DatabaseManager.Instance.GetContext()` to open DB
- `db.Close()` **always** in `finally` — no exceptions
- SQL path: `"Module/ScreenName/QueryName"` → `/SQL/Module/ScreenName/QueryName.sql`
- `db.Fetch<T>()` → SELECT returning list
- `db.SingleOrDefault<T>()` → single row or scalar value
- `db.Execute()` → INSERT / UPDATE / DELETE
- `SaveAdd` returns `string` — caller checks `if (result == "SUCCESS")`
- `Delete` accepts array `T[]` — no `[ValidateExtraPayload]` on controller action

---

### 3.4 Views (Razor)

```cshtml
@model {App}.Models.{Module}.{Screen}.ScreenName
@{ Layout = "~/Views/Shared/_Layout.cshtml"; }

@Html.TextBoxFor(m => m.FIELD_ONE, new { @class = "form-control" })
@Html.ValidationMessageFor(m => m.FIELD_ONE)

@* AJAX form — token in header, not form body *@
<form id="searchForm">
    @Html.AntiForgeryToken()
    ...
</form>
```

**Rules:**
- Every view declares `@model` at the top
- Never hardcode URLs — use `@Url.Action("Action", "Controller")`
- Partial views prefixed with `_` (e.g. `_ScreenNameGrid.cshtml`)
- **View Structure Rule:** The main `Index.cshtml` (or `ScreenName.cshtml`) must contain **all JavaScript** (in `@section BodyScript`) and should minimize HTML by calling partial views for the Search panel, Grid panel, and Add/Edit Popups (if applicable).
- Messages via `_MessagePanel.cshtml` — returned by `ShowErrorMessages()` / `ShowInfoMessages()`
- AJAX POST sends `__RequestVerificationToken` in request header

---

### 3.5 Frontend Libraries — Permitted Only

**❌ Do NOT add new JS, CSS, or library files.** All frontend resources are defined in `_Layout.cshtml`.

Libraries already available (use these — do not add alternatives):

| Category | Available |
|---|---|
| CSS Framework | Bootstrap 4 (AdminLTE) |
| Icons | Font Awesome, Ionicons |
| Date picker | Flatpickr, Daterangepicker, Bootstrap Datepicker |
| Select | Select2, Chosen |
| Alerts | SweetAlert2 |
| Tables | Bootstrap-Table |
| File upload | Dropzone |
| Utility | jQuery, Moment.js, jQuery InputMask, jQuery BlockUI, jQuery Cookie |
| TDK Common | `tdk.crud.js`, `tdk.dropdown.js`, `tdk.messagebox.js`, `tdk.util.js`, `tdk.download.js` |

> If a use case seems to require a new library, **stop and ask** — do not add it unilaterally.
> Adding `<script src="...">` or `<link rel="stylesheet" ...>` to a View is forbidden
> unless referencing a file already in the project and not already loaded by `_Layout.cshtml`.

---

### 3.6 Routing

```csharp
// ✅ Attribute routing on every controller
[RoutePrefix("Module/ScreenName")]
[Route("{action=index}")]
public class ScreenNameController : BaseController { }

// ✅ In View — never hardcode
@Url.Action("Search", "ScreenName")
```

---

### 3.7 Configuration & Menus

```xml
<!-- Web.config — appSettings -->
<add key="SomeKey" value="SomeValue" />

<!-- /Configurations/Database-{ENV}.config — DB connection (Toyota platform) -->
```

```csharp
string val = System.Configuration.ConfigurationManager.AppSettings["SomeKey"];
```

> **DB Connection:** Managed entirely by the Toyota platform. Never write connection strings in code.

**Menu Configuration:**
- Menu hierarchy and navigation are controlled via `/Configurations/Menu-{ENV}.xml` (e.g., `Menu-DEV.xml`).
- A screen specification may include instructions on where to place the new screen in the menu hierarchy.
- Example menu entry:
  ```xml
  <menu-item Id="ScreenName" Enabled="True" Visible="True" Url="Module/ScreenName" Text="Screen Title" Description="Desc" Glyph="file">
  </menu-item>
  ```

---

### 3.8 Security — OWASP Top 10 Compliance

Apply these controls on every screen:

| OWASP | Risk | Control in this project |
|---|---|---|
| A01 | Broken Access Control | `FunctionIDRepository.Instance.CheckValidUrl()` in every `Startup()` |
| A02 | Cryptographic Failures | Never hardcode secrets; use `/Configurations/`; no plaintext credentials |
| A03 | Injection | All queries via parameterized `db.Fetch/Execute` — never string-concatenate SQL |
| A04 | Insecure Design | Referer validation on all controllers; validate inputs server-side |
| A05 | Security Misconfiguration | NWebsec configured in `Web.config`; `enableVersionHeader="false"` |
| A07 | Auth Failures | `[ValidateJsonAntiForgeryToken]` on all POST; session via Toyota platform |
| A08 | Data Integrity | `[ValidateExtraPayload]` blocks undeclared properties; `[SanitizeInput]` blocks XSS |
| A09 | Logging Failures | Use `NLog` — never log passwords, tokens, or PII |
| A10 | SSRF | Never fetch user-supplied URLs server-side |

**Concrete rules:**
- All POST actions **must** have: `[ValidateJsonAntiForgeryToken]` + `[ValidateExtraPayload]` + `[SanitizeInput]`
- Never concatenate user input into SQL — always use parameterized queries via `db.Fetch/Execute`
- Never expose stack traces or internal error messages to the browser
- Never log sensitive data (passwords, tokens, PII)
- Never hardcode credentials or connection strings in code
- `[SanitizeInput]` is the XSS control — do not bypass it with `[AllowHtml]` without explicit approval

---

## PART 4 — SPEC WORKFLOW

---

### 4.0 Spec Readiness Gate (Mandatory Pre-Step)

> **This gate must be passed before writing any code.**
> Never implement a screen directly from an Excel file.
> The only valid input for implementation is a reviewed `.md` spec file with `Status: ready`.

---

**Step 1 — Check spec status:**

```
Does docs/specs/{screen-name}.md exist?
│
├── YES → Is Status: ready?
│         ├── YES → Proceed to §4.1
│         └── NO  → STOP. Tell user:
│                   "Spec exists but Status is not 'ready'.
│                    Please review docs/specs/{screen-name}.md
│                    and change Status to 'ready' to proceed."
│
└── NO  → Go to Step 2 (generate spec from DR Excel)
```

---

**Step 2 — Generate spec `.md` from DR Excel (using file reading tool):**

When no `.md` exists, look for the DR file in `docs/DR/`:

1. Use the file reading tool to **read the DR Excel file** from `docs/DR/`
2. Extract all content: screen name, tables, fields, operations, validations, messages
3. **Write a new `.md` file** at `docs/specs/{screen-name}.md` following this exact structure:

```
# {Screen Name}

**Status:** draft
**Module:** {module name from DR}
**Pattern:** {determine from DR — A1 / A2 / A-Modal / B}

---

## 1. Objective
## 2. Source Tables
## 3. Search Filter
## 4. Data Grid
## 5. Pop Up / Form (if applicable)
## 6. Button State
## 7. Operation Logic
## 8. Data Mapping
## 9. Validation Messages
## 10. Bugs
## 11. Changelog
```

> Reference format: `docs/specs/00-TemplateScreen.md`
> Spec describes WHAT, not HOW — no source code, no SQL, no implementation details.

4. STOP and tell the user:

```
"I have generated docs/specs/{screen-name}.md from {filename}.xlsx.
 Status is currently draft.
 Please review and edit the file, then change Status to 'ready'.
 Let me know when it's ready and I will implement the screen."
```

---

**Step 3 — Wait for user confirmation:**

After generating the `.md`, do not:
- Read it back to try to implement
- Suggest corrections to the spec content
- Ask follow-up questions about the spec

When the user says the spec is ready → go back to Step 1.

---

**Hard rules — no exceptions:**

- ❌ Never implement directly from Excel — always generate `.md` first
- ❌ Never implement while `Status:` is `draft` or `pending`
- ❌ Never proceed after generating — always stop and wait for user review
- ✅ Only proceed when user confirms or `Status: ready` is in the `.md`

---

### 4.1 Implementing a New Screen

> Pre-condition: §4.0 gate passed — `docs/specs/{screen-name}.md` exists with `Status: ready`.

```
1. READ   → docs/specs/{screen-name}.md in full
2. DECIDE → Pattern A1 / A2 / A-Modal / B? See AGENTS-SCREEN-PATTERNS.md
3. READ   → existing similar screen's Controller, Model, Repo before starting
4. CREATE → /Models/{Module}/{Screen}/{Screen}.cs
5. CREATE → /Models/{Module}/{Screen}/{Screen}Repository.cs
6. ADD    → /SQL/{Module}/{Screen}/*.sql
7. CREATE → /Controllers/{Module}/{Screen}Controller.cs
8. CREATE → /Views/{Screen}/ (Index.cshtml + partials)
9. MENU   → Add to /Configurations/Menu-{ENV}.xml (if instructed by spec)
10. VERIFY → §4.5 checklist, then §4.6 runtime verification
```

### 4.2 Bug Fix

A bug means the implementation does not match the existing spec.
The spec itself does not change — only the code is fixed.

**How to identify a bug task:**
User says: *"fix BUG-001"*, *"ada bug di search"*, *"fix screen X"*

**Workflow:**
```
1. READ   → docs/specs/{screen-name}.md — find the bug in ## Bugs section
2. READ   → the relevant spec sections to understand expected behavior
3. READ   → the actual code (Controller / Repository / View / SQL)
4. FIND   → root cause — do not guess, read the actual error or trace the logic
5. FIX    → minimal change only — do not touch unrelated code
6. UPDATE → change bug status in ## Bugs: 🔴 open → ✅ fixed
7. VERIFY → §4.4 checklist + §4.5 runtime verification
```

**Bug entry format in spec:**
```markdown
## Bugs

| ID | Description | Location | Status |
| --- | --- | --- | --- |
| BUG-001 | Search not filtering by Date | Search.sql | 🔴 open |
| BUG-002 | Success message C.5 not shown after Save | _Grid.cshtml | ✅ fixed |
```

> ❌ Never fix bugs that are not listed in ## Bugs
> ❌ Never change spec content while fixing a bug — if spec needs to change, tell the user first
> ✅ Fix only the bug described — nothing more

---

### 4.3 Change Spec (Spec Update)

A spec change means new or modified requirements. The spec `.md` changes first, then code follows.

**How to identify a spec change task:**
User says: *"implement pending changes"*, *"ada perubahan spec di screen X"*

**Workflow:**
```
1. READ   → docs/specs/{screen-name}.md — find all ⏳ pending rows in ## Changelog
2. READ   → full current implementation before touching anything
3. IMPLEMENT → each pending change one at a time
4. UPDATE → change changelog status: ⏳ pending → ✅ implemented
5. VERIFY → §4.4 checklist + §4.5 runtime verification
```

**Changelog entry format in spec:**
```markdown
## Changelog

| Date | Change | Status |
| --- | --- | --- |
| 2026-05-18 | Initial implementation | ✅ implemented |
| 2026-05-20 | Add Date Range filter (from/to) replacing single Date Picker | ⏳ pending |
| 2026-05-20 | Add Remark column in grid + popup, max 200 char | ⏳ pending |
```

> ❌ Never implement changelog rows marked ✅ implemented — they are already done
> ❌ Never implement changes not listed in ## Changelog
> ✅ After implementing, update the status in the changelog — do not leave it as ⏳ pending

### 4.4 Screen Pattern Reference

> See **`AGENTS-SCREEN-PATTERNS.md`** for complete ready-to-use implementations.

| Pattern | Reference Screen | When to use |
|---|---|---|
| **Pattern A1 — CRUD Modal** | *Standard Modal* | Search + Add + Edit + Delete using a popup modal |
| **Pattern A2 — CRUD Inline** | `SystemMasterMaintenance` | Search + Add + Edit + Delete directly inside grid rows |
| **Pattern B — Header-Detail** | `LogMonitoring` | Header grid → click row → detail panel |

> These are **primary references**, not rigid templates. Adapt as the spec requires.
> The patterns capture the established conventions — follow them unless the spec explicitly diverges.

---

### 4.5 Verification Checklist

Before marking any task done:

- [ ] Spec in `docs/specs/` was read (if it exists)
- [ ] Existing Controller/Model/Repo read **in full** before modifying
- [ ] Model inherits `BaseModel`
- [ ] Repository uses Singleton pattern with `try/finally { db.Close(); }`
- [ ] POST actions have all 3 security attributes
- [ ] `ModelState.IsValid` checked before processing
- [ ] `Startup()` overridden: `Settings.Title` set + Referer validated
- [ ] No hardcoded URLs in Views — only `@Url.Action()`
- [ ] `ViewData["Header"]` + `ViewData["Paging"]` used for grid data
- [ ] SQL files added in `/SQL/{Module}/{Screen}/`
- [ ] No new JS/CSS libraries added outside `_Layout.cshtml`
- [ ] No SQL string concatenation — parameterized queries only
- [ ] No sensitive data logged or exposed to browser
- [ ] Business rules from spec implemented
- [ ] No features added that were NOT in the spec
- [ ] Bug status updated (🔴 open → ✅ fixed) if this was a bug fix task
- [ ] Changelog status updated (⏳ pending → ✅ implemented) if this was a spec change task

---

### 4.6 Automated Runtime Verification (Mandatory After Every Screen Implementation)

> **This step is not optional.** Do not mark any screen implementation as done until runtime verification passes.
> Full procedure is in **`SKILL-build-run.md`**. Follow it exactly.

**Short form — run in this order:**

```
1. BUILD    → MSBuild. Fix all errors before proceeding.
2. START    → IIS Express on port 8080. Wait until ready.
3. LOGIN    → access POST to http://localhost:8080/Login with user: nsp.admin / pass: a
4. NAVIGATE → GET /{Module}/{ScreenName} — verify HTTP 200, no error text
5. SEARCH   → POST to /{Module}/{ScreenName}/Search — verify no error response
6. EVALUATE → All pass? Mark done. Any fail? Fix → rebuild → rerun from step 1.
7. STOP     → Kill IIS Express process.
```

**Fix loop — when verification fails:**

```
Identify failing step
    ↓
Read full error (NLog log OR browser response body — not just status code)
    ↓
Identify root cause (do not guess — read the actual error message)
    ↓
Apply minimal fix
    ↓
Rebuild
    ↓
Rerun verification from Step 1
```

> ❌ Do NOT apply a fix and declare success without rerunning full verification.
> ❌ Do NOT skip verification because "the code looks correct."
> ❌ Do NOT leave IIS Express running after verification ends.

---

## PART 5 — NAMING CONVENTIONS

| What | Convention | Example |
|---|---|---|
| Controller | `{ScreenName}Controller` | `PartMasterController` |
| Controller folder | `/Controllers/{Module}/` | `/Controllers/Master/` |
| Model class | `{ScreenName}` | `PartMaster` |
| Search/param class | `{ScreenName}Search` | `PartMasterSearch` |
| Repository | `{ScreenName}Repository` | `PartMasterRepository` |
| Model + Repo folder | `/Models/{Module}/{Screen}/` | `/Models/Master/PartMaster/` |
| SQL folder | `/SQL/{Module}/{Screen}/` | `/SQL/Master/PartMaster/` |
| Full-page View | `Index.cshtml` | `Index.cshtml` |
| Partial/Grid View | `_{Name}.cshtml` | `_PartMasterGrid.cshtml` |
| Private field | `_camelCase` | `_tempValue` |
| Constant | `UPPER_SNAKE` | `MAX_ROW_COUNT` |
| Namespace (controller) | `{App}.Controllers.{Module}` | `NSP.Controllers.Master` |
| Namespace (model) | `{App}.Models.{Module}.{Screen}` | `NSP.Models.Master.PartMaster` |

---

## PART 6 — WHEN TO STOP AND ASK

Stop and ask before proceeding if:

- **Spec `.md` does not exist** — generate from DR Excel (§4.0), then stop for review
- **Spec `Status:` is not `ready`** — do not implement, wait for user confirmation
- **Only a DR Excel file exists** — generate `.md` (§4.0), stop, wait for review
- **Bug not listed in `## Bugs` section** — do not fix, tell user to add it to the spec first
- **Spec change not listed in `## Changelog`** — do not implement, tell user to add it first
- Spec is contradictory or incomplete
- Task requires changing shared infrastructure (`BaseController`, `BaseRepo`, `Global.asax.cs`, `RouteConfig.cs`)
- Task affects more than one screen
- Unsure which SQL query or table to use
- A new library or external dependency appears to be needed
- The spec calls for a pattern not covered by Pattern A or B

---

## PART 7 — BUILD & RUN

> Full build, run, and verification procedures are in **`SKILL-build-run.md`**.
> Read that file before executing any build or run command.

### 7.1 Quick Reference

| Action | Command |
|---|---|
| Build | `& "C:\Programs\BuildTools\MSBuild\Current\Bin\MSBuild.exe" NSP.csproj /t:Build /p:Configuration=Debug` |
| Run | `& "C:\Program Files\IIS Express\iisexpress.exe" /path:"C:\01_Work\TMMIN\GTopas\SourceCode\New-SPS\Web\NSP" /port:8080` |
| App URL | `http://localhost:8080` |
| Login | user: `nsp.admin` / pass: `a` |
| Stop IIS | `Get-Process iisexpress \| Stop-Process -Force` |
| Read logs | `{project root}\Logs\nsp-{date}.log` |

> For NuGet restore, error handling, login automation, and the full verification loop — see `SKILL-build-run.md §2–§6`.
