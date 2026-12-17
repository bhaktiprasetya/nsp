using iTextSharp.text;
using iTextSharp.text.pdf;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.ASN.AsnCrossDockCreation;
using NSP.Models.Common;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace NSP.Controllers.ASN
{
    [RoutePrefix("ASN/AsnCrossDockCreation")]
    [Route("{action=Index}")]
    public class AsnCrossDockCreationController : BaseController
    {
        public const string _Base = "/ASN/AsnCrossDockCreation/";
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        protected override void Startup()
        {
            Settings.Title = "ASN Cross Dock Creation";
            if (!FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]))
                throw new RefererException();
        }

        protected override void OnException(ExceptionContext filterContext)
        {
            Logger.Error(filterContext.Exception, "XD10 request failed.");
            filterContext.ExceptionHandled = true;
            if (Request.IsAjaxRequest())
            {
                filterContext.Result = Json(new { ok = false, messageId = "MNSPXD00033E", message = MessageRepository.Instance.getTextMessage("MNSPXD00033E") });
                return;
            }
            filterContext.Result = new HttpStatusCodeResult(500, MessageRepository.Instance.getTextMessage("MNSPXD00033E"));
        }

        [HttpGet, Route("")]
        public ActionResult Index()
        {
            ViewData["Rits"] = AsnCrossDockCreationRepository.Instance.GetRits();
            ViewData["SubmitStatuses"] = AsnCrossDockCreationRepository.Instance.GetSubmitStatuses();
            ViewData["IsTmmin"] = GetCurrentCompany() == "1000";
            ViewData["Today"] = DateTime.Today.ToString("yyyy-MM-dd");
            ViewData["CrossDockMessages"] = MessageRepository.Instance.GetAllMessage()
                .Where(m => m.MSG_ID.StartsWith("MNSPXD") || m.MSG_ID.StartsWith("MNSPSTD"))
                .ToDictionary(m => m.MSG_ID, m => m.MSG_ID + ": " + m.MSG_TEXT);
            return View("AsnCrossDockCreation");
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult Search(AsnCrossDockSearch param)
        {
            if (param == null) param = new AsnCrossDockSearch();
            if (!ModelState.IsValid) return ShowErrorMessages();
            if (!param.DeliveryDate.HasValue) param.DeliveryDate = DateTime.Today;
            var data = AsnCrossDockCreationRepository.Instance.Search(param, GetCurrentCompany()).ToList();
            int count = data.Count == 0 ? 0 : data[0].TotalCount;
            ViewData["Header"] = data;
            ViewData["IsTmmin"] = GetCurrentCompany() == "1000";
            ViewData["Paging"] = new PagingModel(count, param.CurrentPage < 1 ? 1 : param.CurrentPage,
                param.RowsPerPage < 1 ? 10 : param.RowsPerPage, "Units");
            return PartialView("_PartListGrid");
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult PartOptions(PartOptionSearchRequest param)
        {
            if (!ModelState.IsValid) return Json(new { results = new List<CrossDockSelectOption>(), pagination = new { more = false } });
            var options = AsnCrossDockCreationRepository.Instance.GetPartOptions(param, GetCurrentCompany()) ?? new List<CrossDockSelectOption>();
            var more = options.Count > 20;
            return Json(new { results = options.Take(20).ToList(), pagination = new { more } });
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult RouteRits(DeliveryDateRequest param)
        {
            if (!ModelState.IsValid || !param.DeliveryDate.HasValue || param.CaseNos == null || param.CaseNos.Count == 0)
                return Json(new { ok = false, data = new List<CrossDockRouteRitOption>() });
            return Json(new { ok = true, data = AsnCrossDockCreationRepository.Instance.GetRouteRits(param.DeliveryDate, param.CaseNos, GetCurrentCompany()) });
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult Expand(CrossDockUnitKey param)
        {
            if (param == null || !ModelState.IsValid) return ShowErrorMessages();
            var company = GetCurrentCompany();
            var rows = AsnCrossDockCreationRepository.Instance.Expand(param, company);
            if (Request.AcceptTypes == null || !Request.AcceptTypes.Contains("text/html"))
                return Json(new { ok = true, data = rows });

            ViewData["IsTmmin"] = company == "1000";
            return PartialView("_PartListDetail", rows);
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult HoldPart(HoldPartRequest param)
        {
            if (GetCurrentCompany() != "1000") return Json(new { ok = false, messageId = "MNSPXD00008E", message = MessageRepository.Instance.getTextMessage("MNSPXD00008E") });
            if (param.Units == null || param.Units.Count == 0) return Json(new { ok = false, messageId = "MNSPXD00001E", message = MessageRepository.Instance.getTextMessage("MNSPXD00001E") });
            var result = AsnCrossDockCreationRepository.Instance.HoldPart(param, GetCurrentCompany(), GetCurrentUsername());
            return Json(new { ok = result != null && result.OK, messageId = result != null ? result.MessageId : "MNSPXD00010E",
                message = result != null ? result.Message : MessageRepository.Instance.getTextMessage("MNSPXD00010E"), data = result });
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult HoldCase(HoldCaseRequest param)
        {
            if (GetCurrentCompany() != "1000") return Json(new { ok = false, messageId = "MNSPXD00008E", message = MessageRepository.Instance.getTextMessage("MNSPXD00008E") });
            if (param.Cases == null || param.Cases.Count == 0) return Json(new { ok = false, messageId = "MNSPXD00001E", message = MessageRepository.Instance.getTextMessage("MNSPXD00001E") });
            var result = AsnCrossDockCreationRepository.Instance.HoldCase(param, GetCurrentCompany(), GetCurrentUsername());
            return Json(new { ok = result != null && result.OK, messageId = result != null ? result.MessageId : "MNSPXD00010E",
                message = result != null ? result.Message : MessageRepository.Instance.getTextMessage("MNSPXD00010E"), data = result });
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult ReMap()
        {
            if (GetCurrentCompany() != "1000") return Json(new { ok = false, messageId = "MNSPXD00008E", message = MessageRepository.Instance.getTextMessage("MNSPXD00008E") });
            try
            {
                var result = AsnCrossDockCreationRepository.Instance.ReMap(GetCurrentUsername());
                var logs = result != null && result.OK && !string.IsNullOrEmpty(result.LOG_JSON)
                    ? Newtonsoft.Json.JsonConvert.DeserializeObject<List<CrossDockLogMessage>>(result.LOG_JSON)
                    : new List<CrossDockLogMessage>();
                var summary = result != null && result.OK ? new
                {
                    result.PROCESS_ID, result.ORDERS, result.CANCELLED_DELETED, result.DELETED,
                    result.INSERTED, result.WITH_PO, result.WITHOUT_PO, result.MAPPED, result.NEW_LABELS
                } : null;
                return Json(new { ok = result != null && result.OK, messageId = result != null && result.OK ? "MNSPXD00034I" : (result != null && !string.IsNullOrEmpty(result.MessageId) ? result.MessageId : "MNSPXD00035E"),
                    message = result != null && result.OK ? MessageRepository.Instance.getTextMessage("MNSPXD00034I") : (result != null && !string.IsNullOrEmpty(result.ERROR_TEXT) ? result.ERROR_TEXT : MessageRepository.Instance.getTextMessage("MNSPXD00035E")), data = summary, logs });
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "XD09 re-map failed.");
                return Json(new { ok = false, messageId = "MNSPXD00035E", message = MessageRepository.Instance.getTextMessage("MNSPXD00035E") });
            }
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult CreateAsn(AsnCrossDockRequest param)
        {
            if (param.CaseNos == null || param.CaseNos.Count == 0)
                return Json(new { ok = false, messageId = "MNSPXD00001E", message = MessageRepository.Instance.getTextMessage("MNSPXD00001E") });
            var data = AsnCrossDockCreationRepository.Instance.CreateAsnCheck(param, GetCurrentCompany()).ToList();
            if (data.Count == 0 || !data[0].OK)
                return Json(new { ok = false, messageId = data.Count == 0 ? "MNSPXD00003E" : data[0].MessageId,
                    message = data.Count == 0 ? MessageRepository.Instance.getTextMessage("MNSPXD00003E") : data[0].Message, data });
            return Json(new
            {
                ok = true,
                data,
                deliveryDateText = data[0].DELIVERY_DATE.HasValue ? data[0].DELIVERY_DATE.Value.ToString("yyyy-MM-dd") : null,
                route = data[0].ROUTE,
                rit = data[0].RIT
            });
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult GenerateCaseLabel(AsnCrossDockRequest param)
        {
            if (param.CaseNos == null || param.CaseNos.Count == 0)
                return Json(new { ok = false, messageId = "MNSPXD00001E", message = MessageRepository.Instance.getTextMessage("MNSPXD00001E") });
            var rows = AsnCrossDockCreationRepository.Instance.GenerateCaseLabel(param, GetCurrentCompany(), GetCurrentUsername());
            var result = rows.FirstOrDefault();
            return Json(new { ok = result != null && result.OK, messageId = result == null ? "MNSPXD00005E" : result.MessageId,
                message = result == null ? MessageRepository.Instance.getTextMessage("MNSPXD00005E") : result.Message, data = rows });
        }

        [HttpPost, ValidateJsonAntiForgeryToken, ValidateExtraPayload, SanitizeInput]
        public ActionResult SubmitAsn(AsnCrossDockRequest param)
        {
            if (param.CaseNos == null || param.CaseNos.Count == 0)
                return Json(new { ok = false, messageId = "MNSPXD00001E", message = MessageRepository.Instance.getTextMessage("MNSPXD00001E") });
            var result = AsnCrossDockCreationRepository.Instance.SubmitAsn(param, GetCurrentCompany(), GetCurrentUsername());
            return Json(new { ok = result != null && result.OK, messageId = result == null ? "MNSPXD00003E" : result.MessageId,
                message = result == null ? MessageRepository.Instance.getTextMessage("MNSPXD00003E") : result.Message, data = result });
        }

        [HttpGet]
        public ActionResult DownloadCaseLabel(string cases)
        {
            IList<string> caseNos;
            try { caseNos = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(cases ?? "[]"); }
            catch { return new HttpStatusCodeResult(400, MessageRepository.Instance.getTextMessage("MNSPXD00001E")); }
            if (caseNos == null || caseNos.Count == 0) return new HttpStatusCodeResult(400, MessageRepository.Instance.getTextMessage("MNSPXD00001E"));

            var data = AsnCrossDockCreationRepository.Instance.GetCaseLabelData(new AsnCrossDockRequest { CaseNos = caseNos }, GetCurrentCompany());
            if (data == null || data.Count != caseNos.Distinct(StringComparer.OrdinalIgnoreCase).Count())
                return HttpNotFound(MessageRepository.Instance.getTextMessage("MNSPSTD006E"));

            try
            {
                using (var stream = new MemoryStream())
                {
                    var document = new Document(PageSize.A6, 24, 24, 24, 24);
                    var writer = PdfWriter.GetInstance(document, stream);
                    document.Open();
                    var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    var caseFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 25);
                    var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                    for (int index = 0; index < data.Count; index++)
                    {
                        if (index > 0) document.NewPage();
                        var row = data[index];
                        document.Add(new Paragraph("TMMIN - SP EXPORT", titleFont) { Alignment = Element.ALIGN_CENTER });
                        document.Add(new Paragraph(" "));
                        var barcode = new Barcode128 { Code = row.CASE_NO, CodeType = Barcode.CODE128, BarHeight = 55, X = 1.2f, Font = null };
                        var image = barcode.CreateImageWithBarcode(writer.DirectContent, null, null);
                        image.Alignment = Element.ALIGN_CENTER;
                        document.Add(image);
                        document.Add(new Paragraph(row.CASE_NO, caseFont) { Alignment = Element.ALIGN_CENTER });
                        document.Add(new Paragraph("Dock: " + row.DOCK_CD, normalFont) { Alignment = Element.ALIGN_CENTER });
                        document.Add(new Paragraph("Printed: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), normalFont) { Alignment = Element.ALIGN_CENTER });
                    }
                    document.Close();
                    return File(stream.ToArray(), "application/pdf", "CrossDockCaseLabels.pdf");
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "XD10 case label PDF failed.");
                return new HttpStatusCodeResult(500, MessageRepository.Instance.getTextMessage("MNSPXD00033E"));
            }
        }
    }
}
