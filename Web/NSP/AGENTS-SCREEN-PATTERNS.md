Screen Implementation Patterns
> Reference implementations extracted from actual project code.
> Read the relevant pattern \*\*completely\*\* before implementing a new screen.
---
Pattern A — CRUD (Modal and Inline)
> Source: `SystemMasterMaintenance` (Inline) / Standard Modal CRUD (Modal)
> Files: `Controllers/Common/SystemMasterMaintenanceController.cs`,
>        `Models/Common/SystemMasterMaintenance/`
Use for: screens with Search + Add + Edit + Delete.
The server-side code (Model, Repository, Controller, SQL) is identical for both Modal and Inline variations. Only the Razor Views and JavaScript differ.
---
A.1 File Structure
```
/Controllers/{Module}/
  {Screen}Controller.cs

/Models/{Module}/{Screen}/
  {Screen}.cs                 ← model + validation
  {Screen}Repository.cs       ← singleton repository

/Views/{Screen}/
  Index.cshtml                ← full page (search form + grid placeholder)
  Clear.cshtml                ← empty grid state
  \_{Screen}Grid.cshtml        ← partial: search results grid (AJAX target)

/SQL/{Module}/{Screen}/
  Search.sql
  Count.sql
  SaveAdd.sql
  SaveEdit.sql
  Delete.sql
  Download.sql
```
---
A.2 Model
```csharp
// /Models/{Module}/{Screen}/{Screen}.cs
using {App}.Common.Validation;
using {App}.Commons.Models;
using System.ComponentModel;
using Toyota.Common.Download;

namespace {App}.Models.{Module}.{Screen}
{
    public class ScreenName : BaseModel
    {
        public string SEQ\_NO { get; set; }

        \[DisplayName("System Type")]
        \[ConditionalAttribute(new string\[] { "SaveAdd" }, typeof(Mandatory))]
        \[ConditionalAttribute(new string\[] { "SaveEdit" }, typeof(Mandatory))]
        public string FIELD\_ONE { get; set; }

        \[DisplayName("System Code")]
        \[ConditionalAttribute(new string\[] { "SaveAdd" }, typeof(Mandatory))]
        \[ConditionalAttribute(new string\[] { "SaveEdit" }, typeof(Mandatory))]
        public string FIELD\_TWO { get; set; }

        \[DisplayName("System Value")]
        \[ConditionalAttribute(new string\[] { "SaveAdd" }, typeof(Mandatory))]
        \[ConditionalAttribute(new string\[] { "SaveEdit" }, typeof(Mandatory))]
        public string FIELD\_THREE { get; set; }

        public string REMARK { get; set; }

        // Explicit paging (used when JS sends page/pageSize separately)
        public int page { get; set; }
        public int pageSize { get; set; }

        // For Excel export
        public DownloadConfig DownloadConfig { get; set; }
    }
}
```
Rules:
`\[ConditionalAttribute]` action names must exactly match controller method names
Always inherit `BaseModel` — provides `\_\_Token`, `CREATED\_BY`, `CurrentPage`, `RowsPerPage`
Include `DownloadConfig` only when the screen has Excel export
---
A.3 Repository
```csharp
// /Models/{Module}/{Screen}/{Screen}Repository.cs
using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace {App}.Models.{Module}.{Screen}
{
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
                Result = db.Fetch<ScreenName>("{Module}/{Screen}/Search", new
                {
                    param.FIELD\_ONE,
                    param.FIELD\_TWO,
                    RowStart = rowStart,
                    PageSize = pageSize
                });
            }
            finally { db.Close(); }
            return Result;
        }

        public int Count(ScreenName param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("{Module}/{Screen}/Count", new
                {
                    param.FIELD\_ONE,
                    param.FIELD\_TWO
                });
            }
            finally { db.Close(); }
            return result;
        }

        // Returns "SUCCESS" or error message string from stored procedure
        public string SaveAdd(ScreenName obj, string userId)
        {
            string result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                result = db.SingleOrDefault<string>("{Module}/{Screen}/SaveAdd", new
                {
                    obj.FIELD\_ONE,
                    obj.FIELD\_TWO,
                    obj.FIELD\_THREE,
                    obj.REMARK,
                    USER\_ID = userId
                });
            }
            finally { db.Close(); }
            return result;
        }

        public int SaveEdit(ScreenName obj, string userId)
        {
            int result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                result = db.Execute("{Module}/{Screen}/SaveEdit", new
                {
                    obj.FIELD\_ONE,
                    obj.FIELD\_TWO,
                    obj.FIELD\_THREE,
                    obj.REMARK,
                    USER\_ID = userId
                });
            }
            finally { db.Close(); }
            return result;
        }

        // Accepts array — caller iterates and deletes each selected row
        public void Delete(ScreenName\[] objs)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                foreach (ScreenName obj in objs)
                {
                    db.Execute("{Module}/{Screen}/Delete", new
                    {
                        obj.FIELD\_ONE,
                        obj.FIELD\_TWO
                    });
                }
            }
            finally { db.Close(); }
        }
    }
}
```
Rules:
`SaveAdd` → `db.SingleOrDefault<string>()` — SP returns `'SUCCESS'` or error string
`SaveEdit` → `db.Execute()` — returns rows affected
`Delete` accepts `ScreenName\[]` (array of checked rows from grid)
Always `try/finally { db.Close(); }`
---
A.4 Controller
```csharp
// /Controllers/{Module}/{Screen}Controller.cs
using {App}.Common.ExceptionHandler;
using {App}.Common.Validation;
using {App}.Models.{Module}.{Screen};
using {App}.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Download;

namespace {App}.Controllers.{Module}
{
    \[RoutePrefix("{Module}/{Screen}")]
    \[Route("{action=index}")]
    public class ScreenNameController : BaseController
    {
        // URL constants — referenced in JS for AJAX calls
        public const string \_Base      = "/{Module}/{Screen}/";
        public const string \_Search    = \_Base + "Search";
        public const string \_SaveAdd   = \_Base + "SaveAdd";
        public const string \_SaveEdit  = \_Base + "SaveEdit";
        public const string \_Delete    = \_Base + "Delete";
        public const string \_Download  = \_Base + "Download";
        public const string \_Clear     = \_Base + "Clear";

        protected override void Startup()
        {
            Settings.Title = "Screen Display Title";
            bool IsValidReferer = FunctionIDRepository.Instance
                .CheckValidUrl(Request.Headers\["Referer"]);
            if (IsValidReferer == false) throw new RefererException();
        }

        \[HttpPost]
        \[ValidateJsonAntiForgeryToken]
        \[ValidateExtraPayload]
        \[SanitizeInput]
        public ActionResult Search(ScreenName param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                List<ScreenName> data = ScreenNameRepository.Instance
                    .Search(param, (page - 1) \* pageSize, pageSize).ToList();

                ViewData\["Header"] = data;
                ViewData\["Paging"] = new PagingModel(
                    ScreenNameRepository.Instance.Count(param), page, pageSize);
                ViewData\["CommonDate"]     = Constant.FormatDate;
                ViewData\["CommonDateTime"] = Constant.FormatDateTime;

                Session\["Header"] = ViewData\["Header"]; // cache for Download
                Session\["Paging"] = ViewData\["Paging"];

                return PartialView("\_ScreenNameGrid");
            }
            else { throw new RefererException(); }
        }

        public ActionResult Clear() { return View(); }

        \[HttpPost]
        \[ValidateJsonAntiForgeryToken]
        \[ValidateExtraPayload]
        \[SanitizeInput]
        public ActionResult SaveAdd(ScreenName obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string result = ScreenNameRepository.Instance
                        .SaveAdd(obj, GetCurrentUsername());
                    if (result == "SUCCESS")
                        return ShowInfoMessages(MessageRepository.Instance
                            .getTextMessage("MNSPSTD007I", new object\[] { "Saving data" }));
                    else
                        return ShowErrorMessages(result);
                }
                catch (Exception ex)
                {
                    return ShowErrorMessages(MessageRepository.Instance
                        .getTextMessage("MNSPSTD019E", new object\[] { ex.Message }));
                }
            }
            return ShowErrorMessages();
        }

        \[HttpPost]
        \[ValidateJsonAntiForgeryToken]
        \[ValidateExtraPayload]
        \[SanitizeInput]
        public ActionResult SaveEdit(ScreenName obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    ScreenNameRepository.Instance.SaveEdit(obj, GetCurrentUsername());
                    return ShowInfoMessages(MessageRepository.Instance
                        .getTextMessage("MNSPSTD007I", new object\[] { "Saving data" }));
                }
                catch (Exception ex) { return ShowErrorMessages(ex.Message); }
            }
            return ShowErrorMessages();
        }

        // Delete: NO \[ValidateExtraPayload] — model binder deserializes array ScreenName\[]
        // \[ValidateExtraPayload] only works for single object binding, not arrays.
        // Adding it here will cause model binding failure and an empty array.
        \[HttpPost]
        \[ValidateJsonAntiForgeryToken]
        \[SanitizeInput]
        public ActionResult Delete(ScreenName\[] objs)
        {
            try
            {
                ScreenNameRepository.Instance.Delete(objs);
                return ShowInfoMessages(MessageRepository.Instance
                    .getTextMessage("MNSPSTD007I", new object\[] { "Delete data" }));
            }
            catch (Exception ex) { return ShowErrorMessages(ex.Message); }
        }

        // Download — no security attributes needed (GET, not POST)
        // BaseController.Download() handles file streaming.
        // DownloadConfig is populated by tdk.download.js on the client side.
        public ActionResult Download(ScreenName param)
        {
            return Download(param.DownloadConfig, "ScreenName",
                "{Module}/{Screen}/Download", false,
                new { param.FIELD\_ONE, param.FIELD\_TWO });
        }
    }
}
```
Rules:
`Search` → invalid ModelState throws `RefererException` (not `ShowErrorMessages`)
`Delete` → no `\[ValidateExtraPayload]` because MVC array binding (`ScreenName\[]`) is incompatible with the extra-payload validator. Adding it will silently break the delete.
`Session\["Header"]` / `Session\["Paging"]` cached so Download can re-use the last search filters
`SaveAdd` result: `"SUCCESS"` = OK, any other string = error message from SP shown to user
---
A.5 ViewData Keys
Key	Set in	Consumed by
`ViewData\["Header"]`	`Search`	`\_ScreenNameGrid`
`ViewData\["Paging"]`	`Search`	`\_ScreenNameGrid`
`ViewData\["CommonDate"]`	`Search`	`\_ScreenNameGrid` (date formatting)
`ViewData\["CommonDateTime"]`	`Search`	`\_ScreenNameGrid` (datetime formatting)
`Session\["Header"]`	`Search`	`Download` (re-applies last search filters)
`Session\["Paging"]`	`Search`	`Download` (re-applies last search filters)
> `Constant.FormatDate` and `Constant.FormatDateTime` come from `{App}.Common.CommonConstant`.
> Example: `using {App}.Common; // then: Constant.FormatDate = "dd-MM-yyyy"`
---
A.6 Views — Pattern A1 (Modal Popup)

> **CRITICAL VIEW STRUCTURE RULE:** The main view (e.g., `Index.cshtml`) MUST contain **all JavaScript** logic in `@section BodyScript`. The main view should minimize HTML by rendering partial views for the Search Panel, Grid Panel, and Add/Edit Popups. Do not place `<script>` tags inside partial views.

```cshtml — full page: search form + grid container + message panel:
```cshtml
@model {App}.Models.{Module}.{Screen}.ScreenName
@{ Layout = "\~/Views/Shared/\_Layout.cshtml"; }

@\* Search form \*@
<div class="card card-primary">
  <div class="card-body">
    @Html.AntiForgeryToken()
    <div class="form-group row">
      <label class="col-sm-2">Field One</label>
      <div class="col-sm-4">
        @Html.TextBoxFor(m => m.FIELD\_ONE, new { @class = "form-control", id = "FIELD\_ONE" })
        @Html.ValidationMessageFor(m => m.FIELD\_ONE)
      </div>
      <label class="col-sm-2">Field Two</label>
      <div class="col-sm-4">
        @Html.TextBoxFor(m => m.FIELD\_TWO, new { @class = "form-control", id = "FIELD\_TWO" })
      </div>
    </div>
    <div class="form-group row">
      <div class="col-sm-12">
        <button type="button" id="btn-search" class="btn btn-primary">Search</button>
        <button type="button" id="btn-add"    class="btn btn-success">Add</button>
        <button type="button" id="btn-delete" class="btn btn-danger">Delete</button>
        <button type="button" id="btn-download" class="btn btn-secondary">Download</button>
      </div>
    </div>
  </div>
</div>

@\* Message area — populated by ShowErrorMessages() / ShowInfoMessages() \*@
<div id="messageContainer">
    @Html.Partial("\_MessagePanel")
</div>

@\* Grid area — populated by Search AJAX response \*@
<div id="grid-container">
    @Html.Partial("\_ScreenNameGrid")
</div>

@\* Modal form for Add/Edit \*@
<div class="modal fade" id="modal-form" tabindex="-1">
  <div class="modal-dialog">
    <div class="modal-content">
      <div class="modal-header"><h5 class="modal-title">Add / Edit</h5></div>
      <div class="modal-body">
        @Html.TextBoxFor(m => m.FIELD\_ONE, new { @class = "form-control", id = "form-FIELD\_ONE" })
        @Html.TextBoxFor(m => m.FIELD\_TWO, new { @class = "form-control", id = "form-FIELD\_TWO" })
      </div>
      <div class="modal-footer">
        <button type="button" id="btn-save" class="btn btn-primary">Save</button>
      </div>
    </div>
  </div>
</div>

@section BodyScript {
<script>
    var urlSearch   = '@Html.Raw(ScreenNameController.\_Search)';
    var urlSaveAdd  = '@Html.Raw(ScreenNameController.\_SaveAdd)';
    var urlSaveEdit = '@Html.Raw(ScreenNameController.\_SaveEdit)';
    var urlDelete   = '@Html.Raw(ScreenNameController.\_Delete)';
    var urlDownload = '@Html.Raw(ScreenNameController.\_Download)';

    // tdk.crud.js helper — handles Search + Save + Delete + MessagePanel refresh
    // doSearch(url, formId, targetDivId) — posts form, replaces targetDiv with result
    $('#btn-search').click(function () {
        doSearch(urlSearch, 'searchForm', 'grid-container');
    });

    // doSave(url, formId, targetDivId) — posts form, refreshes message + grid
    $('#btn-save').click(function () {
        var url = isEditMode ? urlSaveEdit : urlSaveAdd;
        doSave(url, 'editForm', 'grid-container');
    });

    // doDelete(url, selectedIds) — posts checked rows as array, refreshes grid
    $('#btn-delete').click(function () {
        var selected = getCheckedRows(); // returns array of checked row data
        doDelete(urlDelete, selected, 'grid-container');
    });

    // tdk.download.js — triggers server-side Excel generation
    $('#btn-download').click(function () {
        doDownload(urlDownload, 'searchForm');
    });
</script>
}
```
Key points about message handling:
`ShowErrorMessages()` and `ShowInfoMessages()` return `\_MessagePanel.cshtml` as a partial
The platform injects the message into `#messageContainer` automatically via AJAX response handling
Do NOT manually render messages with `alert()` — always use `ShowErrorMessages` / `ShowInfoMessages`
_ScreenNameGrid.cshtml — AJAX partial, rendered after Search/SaveAdd/SaveEdit/Delete:
```cshtml
@using {App}.Models.Common
@{
    var data   = ViewData\["Header"] as List<{App}.Models.{Module}.{Screen}.ScreenName>;
    var paging = ViewData\["Paging"] as PagingModel;
}
<table>
  <thead>...</thead>
  <tbody>
  @foreach (var row in data) {
    <tr>
      <td>@row.FIELD\_ONE</td>
      <td>@row.FIELD\_TWO</td>
      <td>
        <button onclick="doEdit('@row.FIELD\_ONE')">Edit</button>
        <input type="checkbox" name="selected" value="@row.FIELD\_ONE" />
      </td>
    </tr>
  }
  </tbody>
</table>
@Html.Partial("\~/Views/Shared/\_Paging.cshtml", paging)
```
---
A.7 Views — Pattern A2 (Inline Grid Edit)
Index.cshtml — full page: search form + grid container + message panel:
```cshtml
@model {App}.Models.{Module}.{Screen}.ScreenName
@{ Layout = "\~/Views/Shared/\_Layout.cshtml"; }

@\* Search form (same as A1) \*@
<div class="card card-primary">
  <div class="card-body">
    @Html.AntiForgeryToken()
    <!-- Search fields... -->
    <button type="button" id="btn-search" class="btn btn-primary" onclick="doSearch(1)">Search</button>
    <button type="button" id="btn-clear"  class="btn btn-default" onclick="doClear()">Clear</button>
  </div>
</div>

@\* Message area \*@
<div id="messageContainer">
    @Html.Partial("\_MessagePanel")
</div>

@\* Action buttons above the grid \*@
<div class="row text-right mb-2">
    <div class="col-12">
        <button id="btnAdd" class="btn btn-primary" onclick="doAdd()">Add</button>
        <button id="btnDelete" class="btn btn-danger" onclick="doDelete()" style="display:none;">Delete</button>
        <button id="btnDownload" class="btn btn-warning" onclick="doDownload()">Download</button>
    </div>
</div>

@\* Grid area \*@
<div id="datagrid">
    @Html.Partial("\_ScreenNameGrid")
</div>

@\* Required hidden field for tdk.crud.js state \*@
<input type="hidden" id="form-mode" />

@section BodyScript {
<script>
    $(document).ready(function () {
        $.crud.doInitElement();
        $.crud.doInit();
    });

    function doSearch(page) {
        $.crud.doSearch('@Html.Raw(ScreenNameController.\_Search)', page);
    }

    function doClear() { location.reload(); }

    function doAdd() {
        $("#btnDelete").hide();
        $(".actBtnEditDelete").hide();
        $.crud.doAdd(); // Clones #templaterow from grid and makes inputs visible
    }

    function doEditGrid(obj) {
        // Uncheck all except the one being edited
        $("#tblDetail tbody .isrow .grid-checkbox-body").prop("checked", false);
        $("#" + $(obj).attr("cb")).prop("checked", true);
        
        $(".actBtnSaveCanCel").show();
        $.crud.doEdit(); // Converts display row into input fields
    }

    function doSave() {
        var isAdd = $('#form-mode').val() == 'ADD';
        var url = isAdd ? '@Html.Raw(ScreenNameController.\_SaveAdd)' : '@Html.Raw(ScreenNameController.\_SaveEdit)';
        $.crud.doSaveEdit(url);
    }

    function doCancel() {
        $.crud.doCancel('@Html.Raw(ScreenNameController.\_Search)');
    }

    function doDelete() {
        // Delete reads checked checkboxes from grid
        $.crud.doDelete('@Html.Raw(ScreenNameController.\_Delete)');
    }
</script>
}
```
_ScreenNameGrid.cshtml — Includes a hidden `#templaterow` and action buttons:
```cshtml
@using {App}.Models.Common
@{
    var data   = ViewData\["Header"] as List<{App}.Models.{Module}.{Screen}.ScreenName>;
    var paging = ViewData\["Paging"] as PagingModel;
}

<table id="tblDetail" class="table table-bordered">
  <thead>
    <tr>
      <th class="grid-checkbox-col"><input type="checkbox" id="checkall" onclick="doCheckAll(this)" /></th>
      <th>Action</th>
      <th>Field One</th>
      <th>Field Two</th>
    </tr>
  </thead>
  <tbody>
    @\* HIDDEN TEMPLATE ROW FOR ADD/EDIT \*@
    <tr id="templaterow" style="display:none;" class="form-group">
      <td class="grid-checkbox-col"><input type="checkbox" class="grid-checkbox-body" /></td>
      <td>
          <button id="btnSave" class="btn btn-primary" onclick="doSave()" data-enabled="ADD EDIT">Save</button>
          <button id="btnCancel" class="btn btn-danger" onclick="doCancel()" data-enabled="ADD EDIT">Cancel</button>
      </td>
      <td>
        <input type="text" id="txtFieldOne" data-name="FIELD\_ONE" class="form-control \_add \_edit" 
               data-enabled="ADD" data-mandatory="ADD" />
      </td>
      <td>
        <input type="text" id="txtFieldTwo" data-name="FIELD\_TWO" class="form-control \_add \_edit" 
               data-enabled="ADD EDIT" data-mandatory="ADD EDIT" />
      </td>
    </tr>

    @\* DATA ROWS \*@
    @if (data.Count > 0) {
      int i = 0;
      foreach (var item in data) {
        <tr class="isrow" id="row-@item.FIELD\_ONE">
          <td class="grid-checkbox-col">
            <input type="checkbox" class="grid-checkbox-body" value="@i" id="cb-@i" 
                   data-FIELD\_ONE="@item.FIELD\_ONE" data-FIELD\_TWO="@item.FIELD\_TWO" onclick="doCheck(this)" />
          </td>
          <td>
             <div class="actBtnEditDelete">
                 <button class="btn btn-primary" cb="cb-@i" onclick="doEditGrid(this)">Edit</button>
             </div>
             <div class="actBtnSaveCanCel" style="display:none;">
                 <button class="btn btn-primary" onclick="doSave()" data-enabled="ADD EDIT">Save</button>
                 <button class="btn btn-danger" onclick="doCancel()" data-enabled="ADD EDIT">Cancel</button>
             </div>
          </td>
          <td>@item.FIELD\_ONE</td>
          <td>@item.FIELD\_TWO</td>
        </tr>
        i++;
      }
    }
  </tbody>
</table>
@Html.Partial("\_UIPaging", paging)
```
---
A.8 SQL Files

Search.sql — paged SELECT (use OFFSET/FETCH, NOT ROW_NUMBER()):
```sql
SELECT FIELD\_ONE, FIELD\_TWO, FIELD\_THREE, REMARK
FROM   TB\_M\_SCREEN
WHERE  DEL\_FLAG = 0
  AND  (@FIELD\_ONE IS NULL OR FIELD\_ONE LIKE '%' + @FIELD\_ONE + '%')
  AND  (@FIELD\_TWO IS NULL OR FIELD\_TWO = @FIELD\_TWO)
ORDER BY SEQ\_NO
OFFSET @RowStart ROWS FETCH NEXT @PageSize ROWS ONLY
```
Count.sql — must mirror the same WHERE clause as Search.sql:
```sql
SELECT COUNT(\*)
FROM   TB\_M\_SCREEN
WHERE  DEL\_FLAG = 0
  AND  (@FIELD\_ONE IS NULL OR FIELD\_ONE LIKE '%' + @FIELD\_ONE + '%')
  AND  (@FIELD\_TWO IS NULL OR FIELD\_TWO = @FIELD\_TWO)
```
SaveAdd.sql — INSERT, SP returns `'SUCCESS'` or error message string:
```sql
IF EXISTS (
    SELECT 1 FROM TB\_M\_SCREEN
    WHERE FIELD\_ONE = @FIELD\_ONE AND FIELD\_TWO = @FIELD\_TWO AND DEL\_FLAG = 0
)
    SELECT 'Data already exists'
ELSE BEGIN
    INSERT INTO TB\_M\_SCREEN (FIELD\_ONE, FIELD\_TWO, FIELD\_THREE, REMARK, CREATED\_BY, CREATED\_DT)
    VALUES (@FIELD\_ONE, @FIELD\_TWO, @FIELD\_THREE, @REMARK, @USER\_ID, GETDATE())
    SELECT 'SUCCESS'
END
```
SaveEdit.sql — UPDATE by PK:
```sql
UPDATE TB\_M\_SCREEN
SET    FIELD\_THREE = @FIELD\_THREE,
       REMARK      = @REMARK,
       CHANGED\_BY  = @USER\_ID,
       CHANGED\_DT  = GETDATE()
WHERE  FIELD\_ONE = @FIELD\_ONE
  AND  FIELD\_TWO = @FIELD\_TWO
```
Delete.sql — soft delete (default):
```sql
UPDATE TB\_M\_SCREEN
SET    DEL\_FLAG   = 1,
       CHANGED\_BY = @USER\_ID,
       CHANGED\_DT = GETDATE()
WHERE  FIELD\_ONE = @FIELD\_ONE
  AND  FIELD\_TWO = @FIELD\_TWO
```
Download.sql — same as Search.sql but WITHOUT OFFSET/FETCH (returns all rows):
```sql
SELECT FIELD\_ONE, FIELD\_TWO, FIELD\_THREE, REMARK
FROM   TB\_M\_SCREEN
WHERE  DEL\_FLAG = 0
  AND  (@FIELD\_ONE IS NULL OR FIELD\_ONE LIKE '%' + @FIELD\_ONE + '%')
  AND  (@FIELD\_TWO IS NULL OR FIELD\_TWO = @FIELD\_TWO)
ORDER BY SEQ\_NO
```
---
A.9 — Which Modal Variant to Use
	A.6 — Client-side Modal	A.10 — Server-loaded Modal
Modal form location	Embedded in `Index.cshtml`	Separate `\_ScreenNamePopUp.cshtml` partial
Form pre-fill (Edit)	JS reads `data-\*` attributes from grid row	Server fetches row via `OpenEdit` action
Read-only key field	JS sets `readonly` attribute	Razor renders `<p>` label (no input)
Extra controller actions	None	`OpenAdd` (GET), `OpenEdit` (POST)
Extra repository method	None	`GetByKey`
Extra SQL file	None	`GetByKey.sql`
When to use	All Edit fields editable, data already in grid	Edit mode hides/locks a key field, OR data needed from server not in grid
> \*\*Decision rule:\*\* if the spec says a field is \*\*read-only in Edit mode\*\* or the popup needs data not shown in the grid → use A.10. Otherwise use A.6.
---
A.10 — Server-loaded Modal (AJAX Popup)
Use when: key field is read-only in Edit mode, or popup needs server data not available in the grid row.
Additional file:
```
/Views/{Screen}/
  \_{Screen}PopUp.cshtml    ← modal form content, shared for Add and Edit
/SQL/{Module}/{Screen}/
  GetByKey.sql             ← fetch single row to pre-fill Edit popup
```
Additional URL constants (add to controller alongside existing constants):
```csharp
public const string \_OpenAdd  = \_Base + "OpenAdd";
public const string \_OpenEdit = \_Base + "OpenEdit";
```
Additional controller actions (add to existing Pattern A controller):
```csharp
// Returns empty popup form — no data access, GET only
\[HttpGet]
public ActionResult OpenAdd()
{
    return PartialView("\_ScreenNamePopUp", new ScreenName());
}

// Returns popup pre-filled with selected row data
\[HttpPost]
\[ValidateJsonAntiForgeryToken]
\[ValidateExtraPayload]
\[SanitizeInput]
public ActionResult OpenEdit(ScreenName param)
{
    if (!ModelState.IsValid) throw new RefererException();
    ScreenName data = ScreenNameRepository.Instance.GetByKey(param.FIELD\_ONE);
    return PartialView("\_ScreenNamePopUp", data);
}
```
Rules:
`OpenAdd` is GET — no security attributes (returns empty form, no DB access)
`OpenEdit` is POST with all 3 security attributes — sends key field, reads DB
`SaveAdd` and `SaveEdit` are identical to Pattern A — no changes needed
Additional repository method (add to existing repository):
```csharp
public ScreenName GetByKey(string keyField)
{
    IDBContext db = DatabaseManager.Instance.GetContext();
    ScreenName result;
    try
    {
        result = db.SingleOrDefault<ScreenName>("{Module}/{Screen}/GetByKey",
            new { FIELD\_ONE = keyField });
    }
    finally { db.Close(); }
    return result;
}
```
_ScreenNamePopUp.cshtml — shared for Add and Edit, detects mode from key field:
```cshtml
@model {App}.Models.{Module}.{Screen}.ScreenName
@{
    bool isEditMode = Model.FIELD\_ONE != null;
}
<div class="modal-header">
    <h5 class="modal-title">@(isEditMode ? "Edit" : "Add") Screen Title</h5>
    <button type="button" class="close" data-dismiss="modal">\&times;</button>
</div>
<div class="modal-body">
    @Html.AntiForgeryToken()

    @\* Key field: Textbox in Add, read-only Label in Edit \*@
    <div class="form-group row">
        <label class="col-sm-3">Field One</label>
        <div class="col-sm-9">
            @if (isEditMode)
            {
                <p class="form-control-static">@Model.FIELD\_ONE</p>
                @Html.HiddenFor(m => m.FIELD\_ONE)
            }
            else
            {
                @Html.TextBoxFor(m => m.FIELD\_ONE, new { @class = "form-control", maxlength = "50" })
                @Html.ValidationMessageFor(m => m.FIELD\_ONE)
            }
        </div>
    </div>

    <div class="form-group row">
        <label class="col-sm-3">Field Two</label>
        <div class="col-sm-9">
            @Html.TextBoxFor(m => m.FIELD\_TWO, new { @class = "form-control" })
            @Html.ValidationMessageFor(m => m.FIELD\_TWO)
        </div>
    </div>
</div>
<div class="modal-footer">
    <button type="button" id="btn-popup-save"
            data-url="@(isEditMode ? ScreenNameController.\_SaveEdit : ScreenNameController.\_SaveAdd)"
            class="btn btn-primary">Save</button>
    <button type="button" class="btn btn-default" data-dismiss="modal">Cancel</button>
</div>
```
Rules:
Mode detected by `Model.FIELD\_ONE != null` — key field null = Add, populated = Edit
Edit mode key field: `<p class="form-control-static">` for display + `@Html.HiddenFor` to preserve value in POST
`data-url` on Save button switches between `\_SaveAdd` / `\_SaveEdit` — JS reads this attribute
`@Html.AntiForgeryToken()` inside popup body — required for SaveAdd/SaveEdit POST
Index.cshtml additions — modal container div + JS (add alongside existing markup):
```cshtml
@\* Empty modal shell — content loaded by doOpenAdd() / doOpenEdit() \*@
<div class="modal fade" id="modal-popup" tabindex="-1">
    <div class="modal-dialog">
        <div id="modal-popup-content" class="modal-content">
            @\* Loaded dynamically via AJAX \*@
        </div>
    </div>
</div>

@section BodyScript {
<script>
    var urlOpenAdd  = '@Html.Raw(ScreenNameController.\_OpenAdd)';
    var urlOpenEdit = '@Html.Raw(ScreenNameController.\_OpenEdit)';
    var token       = $('\[name=\_\_RequestVerificationToken]').val();

    // \[Add] button — open empty popup
    $('#btn-add').click(function () {
        $.get(urlOpenAdd, function (html) {
            $('#modal-popup-content').html(html);
            $('#modal-popup').modal('show');
        });
    });

    // \[Edit] button — validate selection, load pre-filled popup
    $('#btn-edit').click(function () {
        var checked = $('.chk-row:checked');
        if (checked.length === 0) { showError('One record must be selected'); return; }
        if (checked.length > 1)   { showError('Only one record can be selected for edit'); return; }

        $.post(urlOpenEdit,
            { FIELD\_ONE: checked.first().val(), \_\_RequestVerificationToken: token },
            function (html) {
                $('#modal-popup-content').html(html);
                $('#modal-popup').modal('show');
            }
        );
    });

    // Save button inside popup — reads target URL from data-url attribute
    $(document).on('click', '#btn-popup-save', function () {
        var url  = $(this).data('url');
        var data = $('#modal-popup-content :input').serialize();
        $.post(url, data, function (result) {
            handleAjaxResult(result, function () {
                $('#modal-popup').modal('hide');
                doSearch(1); // refresh grid
            });
        });
    });

    // Button state — driven by checkbox count
    $(document).on('change', '.chk-row', function () {
        var count = $('.chk-row:checked').length;
        $('#btn-edit').prop('disabled',   count !== 1);
        $('#btn-delete').prop('disabled', count === 0);
    });
</script>
}
```
_ScreenNameGrid.cshtml — checkbox per row, no inline edit (replaces per-row Edit button):
```cshtml
<table id="tblResult" class="table table-bordered">
  <thead>
    <tr>
      <th><input type="checkbox" id="chk-all" /></th>
      <th>Field One</th>
      <th>Field Two</th>
    </tr>
  </thead>
  <tbody>
  @foreach (var row in data) {
    <tr>
      <td><input type="checkbox" class="chk-row" value="@row.FIELD\_ONE" /></td>
      <td>@row.FIELD\_ONE</td>
      <td>@row.FIELD\_TWO</td>
    </tr>
  }
  </tbody>
</table>
@Html.Partial("\~/Views/Shared/\_Paging.cshtml", paging)
```
> No per-row Edit button. Edit is triggered from the toolbar `\[Edit]` button after selecting a checkbox.
GetByKey.sql:
```sql
SELECT FIELD\_ONE, FIELD\_TWO, FIELD\_THREE, REMARK
FROM   TB\_M\_SCREEN
WHERE  FIELD\_ONE = @FIELD\_ONE
  AND  DEL\_FLAG  = 0
```
---
---
Pattern B — Header-Detail Screen
> Source: `LogMonitoring`
> Files: `Controllers/Common/LogMonitoringController.cs`,
>        `Models/Common/LogMonitoring/`
Use for: screens where selecting a header row opens a detail panel/grid.
---
B.1 File Structure
```
/Controllers/{Module}/
  {Screen}Controller.cs

/Models/{Module}/{Screen}/
  {Screen}Header.cs            ← header model (search filters + result fields)
  {Screen}Detail.cs            ← detail model (child records)
  {Screen}Repository.cs        ← singleton repository

/Views/{Screen}/
  Index.cshtml                 ← full page
  Clear.cshtml
  \_{Screen}Grid.cshtml             ← header search results (AJAX target)
  \_{Screen}DetailSearch.cshtml     ← full detail panel (header info + detail grid)
  \_{Screen}DetailGrid.cshtml       ← detail grid rows only (AJAX target for detail paging)

/SQL/{Module}/{Screen}/
  SearchHeader.sql
  SearchHeaderSingle.sql
  SearchDetail.sql
  DownloadHeader.sql
  DownloadDetail.sql
```
---
B.2 Models
```csharp
// {Screen}Header.cs — parent row model
public class ScreenHeader : BaseModel
{
    // Search filter fields
    public string DATE\_FROM    { get; set; }
    public string DATE\_TO      { get; set; }
    public string FILTER\_FIELD { get; set; }
    public string STATUS       { get; set; }

    // Result fields from SQL
    public string HEADER\_ID    { get; set; }
    public string USER\_ID      { get; set; }
    public int    CNT          { get; set; }  // total count embedded per row

    // For OpenDetail trigger
    public string type         { get; set; }
    public int    page         { get; set; }
    public int    pageSize     { get; set; }

    public DownloadConfig DownloadConfig { get; set; }
}

// {Screen}Detail.cs — child row model (may not inherit BaseModel)
public class ScreenDetail
{
    public string HEADER\_ID    { get; set; }
    public string DETAIL\_FIELD { get; set; }
    public string MSG\_TYPE     { get; set; }
    public int    CNT          { get; set; }  // total count embedded per row

    public int    page         { get; set; }
    public int    pageSize     { get; set; }

    public DownloadConfig DownloadConfig { get; set; }
}
```
Rules:
`CNT` embedded in every result row → avoids a separate COUNT query
Detail model typically does NOT inherit `BaseModel` (no CSRF token needed for detail paging)
Header and Detail are separate `.cs` files in the same folder
---
B.3 Repository
```csharp
public class ScreenNameRepository
{
    #region Singleton
    private static readonly ScreenNameRepository instance = new ScreenNameRepository();
    static ScreenNameRepository() { }
    private ScreenNameRepository() { }
    public static ScreenNameRepository Instance { get { return instance; } }
    #endregion

    public IList<ScreenHeader> SearchHeader(ScreenHeader param, long rowStart, long rowEnd)
    {
        IDBContext db = DatabaseManager.Instance.GetContext();
        IList<ScreenHeader> Result;
        try
        {
            Result = db.Fetch<ScreenHeader>("{Module}/{Screen}/SearchHeader", new
            {
                param.DATE\_FROM,
                param.DATE\_TO,
                param.FILTER\_FIELD,
                param.STATUS,
                RowStart = rowStart,
                RowEnd   = rowEnd
            });
        }
        finally { db.Close(); }
        return Result;
    }

    // Fetches single header row — for detail panel title display
    public IList<ScreenHeader> SearchHeaderSingle(ScreenHeader param, long rowStart, long rowEnd)
    {
        IDBContext db = DatabaseManager.Instance.GetContext();
        IList<ScreenHeader> Result;
        try
        {
            Result = db.Fetch<ScreenHeader>("{Module}/{Screen}/SearchHeaderSingle", new
            {
                param.HEADER\_ID,
                RowStart = rowStart,
                RowEnd   = rowEnd
            });
        }
        finally { db.Close(); }
        return Result;
    }

    public IList<ScreenDetail> SearchDetail(ScreenDetail param, long rowStart, long rowEnd)
    {
        IDBContext db = DatabaseManager.Instance.GetContext();
        IList<ScreenDetail> Result;
        try
        {
            Result = db.Fetch<ScreenDetail>("{Module}/{Screen}/SearchDetail", new
            {
                param.HEADER\_ID,
                param.MSG\_TYPE,
                RowStart = rowStart,
                RowEnd   = rowEnd
            });
        }
        finally { db.Close(); }
        return Result;
    }
}
```
---
B.4 Controller
```csharp
\[RoutePrefix("{Module}/{Screen}")]
\[Route("{action=index}")]
public class ScreenNameController : BaseController
{
    public const string \_Base          = "/{Module}/{Screen}/";
    public const string \_Search        = \_Base + "Search";
    public const string \_OpenDetail    = \_Base + "OpenDetail";
    public const string \_SearchDetail  = \_Base + "SearchDetail";
    public const string \_DownloadHeader = \_Base + "DownloadHeader";
    public const string \_DownloadDetail = \_Base + "DownloadDetail";

    protected override void Startup()
    {
        Settings.Title = "Screen Title";
        bool IsValidReferer = FunctionIDRepository.Instance
            .CheckValidUrl(Request.Headers\["Referer"]);
        if (IsValidReferer == false) throw new RefererException();
    }

    \[HttpPost]
    \[ValidateJsonAntiForgeryToken]
    \[ValidateExtraPayload]
    \[SanitizeInput]
    public ActionResult Search(ScreenHeader param)
    {
        int page = param.CurrentPage, pageSize = param.RowsPerPage;
        if (!ModelState.IsValid) throw new RefererException();

        List<ScreenHeader> data = ScreenNameRepository.Instance
            .SearchHeader(param, ((page - 1) \* pageSize) + 1, page \* pageSize).ToList();

        // Count is embedded in CNT column — no separate query
        int count = (data != null \&\& data.Count > 0) ? data\[0].CNT : 0;

        ViewData\["Header"]        = data;
        ViewData\["Paging"]        = new PagingModel(count, page, pageSize);
        // Constant = {App}.Common.CommonConstant (static class with FormatDate, FormatDateTime, etc.)
        ViewData\["CommonDateTime"] = Constant.FormatDateTime;
        return PartialView("\_ScreenNameGrid");
    }

    // Triggered when user clicks a row in the header grid
    \[HttpPost]
    \[ValidateJsonAntiForgeryToken]
    \[ValidateExtraPayload]
    \[SanitizeInput]
    public ActionResult OpenDetail(ScreenHeader param)
    {
        int page = param.CurrentPage, pageSize = param.RowsPerPage;
        if (!ModelState.IsValid) throw new RefererException();

        // Single header row for detail panel title
        ScreenHeader header = ScreenNameRepository.Instance
            .SearchHeaderSingle(param, 1, 1).FirstOrDefault(); // 3 params only — matches B.3 signature
        ViewData\["DetailHeader"] = header;

        // First page of detail rows
        ScreenDetail detail = new ScreenDetail { HEADER\_ID = param.HEADER\_ID };
        List<ScreenDetail> data = ScreenNameRepository.Instance
            .SearchDetail(detail, ((page - 1) \* pageSize) + 1, page \* pageSize).ToList();
        int count = (data != null \&\& data.Count > 0) ? data\[0].CNT : 0;

        ViewData\["Detail"]        = data;
        ViewData\["PagingDetail"]  = new PagingModel(count, page, pageSize, "DetailGrid");
        ViewData\["CommonDateTime"] = Constant.FormatDateTime;

        // Returns FULL detail panel (header summary + grid)
        return PartialView("\_ScreenNameDetailSearch");
    }

    // Called when paging/filtering within the detail panel
    \[HttpPost]
    \[ValidateJsonAntiForgeryToken]
    \[ValidateExtraPayload]
    \[SanitizeInput]
    public ActionResult SearchDetail(ScreenDetail param)
    {
        int page = param.page, pageSize = param.pageSize;
        if (!ModelState.IsValid) throw new RefererException();

        List<ScreenDetail> data = ScreenNameRepository.Instance
            .SearchDetail(param, ((page - 1) \* pageSize) + 1, page \* pageSize).ToList();
        int count = (data != null \&\& data.Count > 0) ? data\[0].CNT : 0;

        ViewData\["Detail"]        = data;
        ViewData\["PagingDetail"]  = new PagingModel(count, page, pageSize, "DetailGrid");
        ViewData\["CommonDateTime"] = Constant.FormatDateTime;

        // Returns ONLY the grid rows (not the full panel)
        return PartialView("\_ScreenNameDetailGrid");
    }

    public ActionResult Clear() { return View(); }
}
```
---
B.5 ViewData Keys
Key	Set in	Consumed by
`ViewData\["Header"]`	`Search`	`\_ScreenNameGrid`
`ViewData\["Paging"]`	`Search`	`\_ScreenNameGrid`
`ViewData\["DetailHeader"]`	`OpenDetail`	`\_ScreenNameDetailSearch`
`ViewData\["Detail"]`	`OpenDetail`, `SearchDetail`	`\_ScreenNameDetailSearch`, `\_ScreenNameDetailGrid`
`ViewData\["PagingDetail"]`	`OpenDetail`, `SearchDetail`	`\_ScreenNameDetailSearch`, `\_ScreenNameDetailGrid`
---
B.6 Views
_ScreenNameGrid.cshtml — header grid, AJAX target of `Search`:
```cshtml
@{
    var data   = ViewData\["Header"] as List<ScreenHeader>;
    var paging = ViewData\["Paging"] as PagingModel;
}
<table>
  <tbody>
  @foreach (var row in data) {
    <tr>
      <td>@row.HEADER\_ID</td>
      <td>@row.STATUS</td>
      <td>
        <button onclick="doOpenDetail('@row.HEADER\_ID')">Detail</button>
      </td>
    </tr>
  }
  </tbody>
</table>
@Html.Partial("\~/Views/Shared/\_Paging.cshtml", paging)
```
_ScreenNameDetailSearch.cshtml — full detail panel, AJAX target of `OpenDetail`:
```cshtml
@{
    var header = ViewData\["DetailHeader"] as ScreenHeader;
    var data   = ViewData\["Detail"] as List<ScreenDetail>;
    var paging = ViewData\["PagingDetail"] as PagingModel;
}
<div class="detail-header">
    Header ID: @header.HEADER\_ID — Status: @header.STATUS
</div>
<div id="detail-grid-container">
    @Html.Partial("\_ScreenNameDetailGrid")
</div>
```
_ScreenNameDetailGrid.cshtml — grid rows only, AJAX target of `SearchDetail` (paging):
```cshtml
@{
    var data   = ViewData\["Detail"] as List<ScreenDetail>;
    var paging = ViewData\["PagingDetail"] as PagingModel;
}
<table>
  <tbody>
  @foreach (var row in data) {
    <tr>
      <td>@row.DETAIL\_FIELD</td>
      <td>@row.MSG\_TYPE</td>
    </tr>
  }
  </tbody>
</table>
@Html.Partial("\~/Views/Shared/\_Paging.cshtml", paging)
```
---
B.7 SQL Files
SearchHeader.sql — CNT must be in every row:
```sql
SELECT HEADER\_ID, STATUS, USER\_ID,
       COUNT(\*) OVER() AS CNT
FROM   TB\_T\_HEADER
WHERE  (@DATE\_FROM IS NULL OR LOG\_DT >= @DATE\_FROM)
  AND  (@DATE\_TO   IS NULL OR LOG\_DT <= @DATE\_TO)
ORDER BY HEADER\_ID DESC
OFFSET @RowStart - 1 ROWS FETCH NEXT (@RowEnd - @RowStart + 1) ROWS ONLY
```
SearchHeaderSingle.sql — returns 1 row by HEADER_ID.
SearchDetail.sql — CNT must be in every row:
```sql
SELECT HEADER\_ID, DETAIL\_FIELD, MSG\_TYPE,
       COUNT(\*) OVER() AS CNT
FROM   TB\_T\_DETAIL
WHERE  HEADER\_ID = @HEADER\_ID
  AND  (@MSG\_TYPE IS NULL OR MSG\_TYPE = @MSG\_TYPE)
ORDER BY SEQ\_NO
OFFSET @RowStart - 1 ROWS FETCH NEXT (@RowEnd - @RowStart + 1) ROWS ONLY
```