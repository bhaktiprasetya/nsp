using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.TransferPosting.StockInquiry;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.TransferPosting
{
    [RoutePrefix("TransferPosting/StockInquiry")]
    //[Route("{action=index}")]
    public class StockInquiryController : BaseController
    {
        // GET: StockInquiry
        public const String _StockInquiry = "/TransferPosting/StockInquiry/";
        public const String _Search = _StockInquiry + "Search";
        public const String _Download = _StockInquiry + "Download";
        public const String _GetMessage = _StockInquiry + "GetMessage";
        public const String _GetStatusLog = _StockInquiry + "GetStatusLog";
        public const String _DoPosting = _StockInquiry + "DoPosting";
        public const String _GetTPMessages = _StockInquiry + "GetTPMessages";

        private DownloadConfig dcHeader = new DownloadConfig();

        protected override void Startup()
        {
            Settings.Title = "Stock Inquiry";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [Route("")]
        [Route("Index")]
        public ActionResult Index()
        {
            ViewBag.Title = "Stock Inquiry";
            ViewBag.SystemConfig = IsAuthorizedFeature();
            return View("StockInquiry");
        }

        public bool IsAuthorizedFeature()
        {
            User currentUser = Lookup.Get<User>();
            string Company = currentUser.Company.Id;
            SystemMaster SysMaster = SystemMasterRepository.Instance.Search("AUTH", "TRANSFER_POSTING");
            if (SysMaster is null) return false;

            if (SysMaster.SYSTEM_VALUE.Contains(Company))
                return true;
            else
                return false;
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [Route("Search")]
        public ActionResult Search(StockInquirySearch param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;

            if (ModelState.IsValid)
            {
                List<StockInquiry> data = StockInquiryRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                ViewData["Header"] = data;
                int count = StockInquiryRepository.Instance.Count(param);
                ViewData["Paging"] = new PagingModel(count, page, pageSize);

                ViewData["CommonDate"] = Constant.FormatDate;
                ViewData["CommonDateTime"] = Constant.FormatDateTime;

                return PartialView("_StockInquiryGrid");
            }
            else
            {
                return ShowErrorMessages();
            }
        }

        [Route("Clear")]
        public ActionResult Clear()
        {
            return View();
        }

        [Route("Download")]
        public ActionResult Download(StockInquirySearch param)
        {
            try
            {
                StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcHeader);
                dynamic args = new
                {
                    param.SLOC_CD_FROM,
                    param.SLOC_CD_TO,
                    param.TRANSACTION_DT_fROM,
                    param.TRANSACTION_DT_TO,
                    param.STATUS_SEND_TP,
                    param.IFAST_STS
                };
                IWorkbook wb = download.Download("Download/TransferPosting/StockInquiry/StockInquiry.xlsx", "TransferPosting/StockInquiry/Search", true, args);

                return CreateResponse(wb, string.Format("StockInquiry_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(ex.Message);
            }
        }

        public StockInquiryController()
        {
            dcHeader.Header.StartRow = 2;
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "TRANSACTION_DT", ColumnHeader = "Transaction Date" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "ADJ_TRANSACTION_DATE", ColumnHeader = "Adjusted Transaction Date" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "MAT_NO", ColumnHeader = "Mat No" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "PROD_PURPOSE_CD", ColumnHeader = "Prod Purpose CD" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "SOURCE_TYPE", ColumnHeader = "Source Type" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "PLANT_CD", ColumnHeader = "Plant CD" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "SLOC_CD", ColumnHeader = "Sloc CD" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "DTN_MAT_NO", ColumnHeader = "DTN Mat No" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "DTN_PROD_PURPOSE_CD", ColumnHeader = "DTN Prod Purpose CD" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "DTN_SOURCE_TYPE", ColumnHeader = "DTN Source Type" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "DTN_PLANT_CD", ColumnHeader = "DTN Plant CD" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "DTN_SLOC_CD", ColumnHeader = "DTN Sloc CD" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "POSTING_QUANTITY", ColumnHeader = "Posting Qty" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "STATUS_SEND_TP", ColumnHeader = "Status" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "IFAST_STS", ColumnHeader = "IFAST Status" });
        }

        [Route("DoPosting")]
        public ActionResult DoPosting()
        {
            return RegisterODB("TPS02", LookupRepository.Instance.GetFunctionName("TPS02"), "StockInquiry", "");
        }

        private ActionResult CreateResponse(IWorkbook wb, string output)
        {
            using (var exportData = new MemoryStream())
            {
                wb.Write(exportData);
                byte[] bytes = exportData.ToArray();
                wb.Close();
                Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", output);
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [Route("GetTPMessages")]
        public ActionResult GetTPMessages()
        {
            try
            {
                return Json(StockInquiryRepository.Instance.GetTPMessages().ToList());
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(ex.Message);
            }
        }

    }
}