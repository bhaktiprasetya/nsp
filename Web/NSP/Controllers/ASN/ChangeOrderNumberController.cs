using NLog;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.ASN.ChangeOrderNumber;
using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web.Mvc;

namespace NSP.Controllers.ASN
{
    [RoutePrefix("ASN/ChangeOrderNumber")]
    [Route("{action=Index}")]
    public class ChangeOrderNumberController : BaseController
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private static readonly ChangeOrderNumberRepository Repository = ChangeOrderNumberRepository.Instance;
        private const string TITLE = "Change Order Number";

        protected override void Startup()
        {
            Settings.Title = TITLE;
            if (!FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]))
                throw new RefererException();
        }

        protected override void OnException(ExceptionContext context)
        {
            Logger.Error(context.Exception, "XD11 request failed.");
            context.ExceptionHandled = true;
            Response.StatusCode = 500;
            Response.TrySkipIisCustomErrors = true;
            context.Result = Request.IsAjaxRequest()
                ? (ActionResult)Json(new { ok = false, messageId = "MNSPXD11012E", message = MessageRepository.Instance.getTextMessage("MNSPXD11012E") })
                : new HttpStatusCodeResult(500);
        }

        [HttpGet, Route("")]
        public new ActionResult Index()
        {
            ViewBag.Title = TITLE;
            ViewData["RequestError"] = MessageRepository.Instance.getTextMessage("MNSPXD11012E");
            ViewData["EmptyMessage"] = MessageRepository.Instance.getTextMessage(ChangeResult.EMPTY_ID);
            ViewData["OriginalStatuses"] = Repository.StatusOptions("XD11_ORIGINAL_STATUS");
            ViewData["ReplacementStatuses"] = Repository.StatusOptions("XD11_REPLACEMENT_STATUS");
            return View("ChangeOrderNumber", Repository.Defaults());
        }

        private bool ValidRange(OrderSearch filter)
        {
            return filter != null && filter.CreatedFrom.HasValue && filter.CreatedTo.HasValue
                && filter.CreatedFrom.Value.Date <= filter.CreatedTo.Value.Date;
        }

        private ActionResult InvalidModel()
        {
            if (ModelState.Values.SelectMany(v => v.Errors).Any(e => e.ErrorMessage.Contains("extra properties that are not allowed")))
                return ShowErrorMessages();
            const string id = "MNSPXD11013E";
            return Json(new { ok = false, messageId = id, message = MessageRepository.Instance.getTextMessage(id) });
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult Search(OrderSearch param)
        {
            if (!ValidRange(param)) return Json(new { ok = false, messageId = ChangeResult.DATE_ID, message = MessageRepository.Instance.getTextMessage(ChangeResult.DATE_ID) });
            if (!ModelState.IsValid) return InvalidModel();
            param.CurrentPage = Math.Max(1, param.CurrentPage);
            if (!PagingModel.RECORD_PER_PAGES.Contains(param.RowsPerPage)) param.RowsPerPage = 10;
            var company = GetCurrentCompany();
            var user = GetCurrentUsername();
            var rows = Repository.Search(param, company);
            foreach (var row in rows) row.IssueToken(company, user);
            ViewData["Header"] = rows;
            ViewData["Paging"] = new PagingModel(rows.Count == 0 ? 0 : rows[0].TotalCount,
                rows.Count == 0 ? 1 : param.CurrentPage, param.RowsPerPage, "Orders");
            return PartialView("_OrderGrid");
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult Expand()
        {
            if (!ModelState.IsValid) return InvalidModel();
            var company = GetCurrentCompany();
            var user = GetCurrentUsername();
            var rows = Repository.Expand(company);
            foreach (var row in rows) row.IssueToken(company, user);
            return PartialView("_Candidates", rows);
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult Change(ChangeRequest param)
        {
            if (!ModelState.IsValid) return InvalidModel();
            var company = GetCurrentCompany();
            var user = GetCurrentUsername();
            string[] picks;
            try
            {
                picks = (param?.Tokens ?? new List<string>()).Select(t => OrderLine.ReadToken(t, company, user))
                    .Distinct(StringComparer.Ordinal).ToArray();
            }
            catch (Exception ex) when (ex is CryptographicException || ex is FormatException || ex is ArgumentException)
            {
                return Json(new { ok = false, code = "M4", messageId = "MNSPXD11004E", message = MessageRepository.Instance.getTextMessage("MNSPXD11004E") });
            }
            var result = Repository.Change(picks, company, user);
            var messageId = result.Message();
            return Json(new { ok = result.Code == "OK", code = result.Code, messageId, message = messageId == null ? null : MessageRepository.Instance.getTextMessage(messageId, result.OrderNo, result.Destination) });
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult Download(OrderSearch param)
        {
            if (!ValidRange(param)) return Json(new { ok = false, messageId = ChangeResult.DATE_ID, message = MessageRepository.Instance.getTextMessage(ChangeResult.DATE_ID) });
            if (!ModelState.IsValid) return InvalidModel();
            var rows = Repository.Search(param, GetCurrentCompany(), true);
            if (param.Selected != null && param.Selected.Count > 0)
            {
                var selected = new HashSet<string>(param.Selected, StringComparer.Ordinal);
                rows = rows.Where(r => selected.Contains(r.Identity())).ToList();
            }
            if (rows.Count == 0) return Json(new { ok = false, messageId = ChangeResult.EMPTY_ID, message = MessageRepository.Instance.getTextMessage(ChangeResult.EMPTY_ID) });
            return File(ChangeOrderNumberExcel.Write(rows),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ChangeOrderNumber.xlsx");
        }
    }
}
