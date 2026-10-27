using NLog;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.NQC.PartDockMappingMaintenance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace NSP.Controllers.NQC
{
    [RoutePrefix("NQC/PartDockMappingMaintenance")]
    public class PartDockMappingMaintenanceController : BaseController
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        protected override void Startup()
        {
            Settings.Title = "Part Dock Mapping Maintenance";
            if (!FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]))
            {
                throw new RefererException();
            }
        }

        [HttpGet]
        [Route("")]
        public ActionResult Screen()
        {
            ViewBag.Title = "Part Dock Mapping Maintenance";
            LoadDropdownOptions();
            return View("~/Views/NQC/PartDockMappingMaintenance/PartDockMappingMaintenance.cshtml");
        }

        [HttpGet]
        [Route("Clear")]
        public ActionResult Clear()
        {
            return Screen();
        }

        [HttpPost]
        [Route("Search")]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Search(PartDockMappingSearch param)
        {
            if (!ModelState.IsValid)
            {
                return ShowErrorMessages();
            }

            if (!IsCompletePair(param.SUPPLIER_CD, param.SUPPLIER_PLANT_CD) ||
                !IsCompletePair(param.RECV_COMP_CD, param.RECV_COMP_PLANT_CD))
            {
                return ShowErrorMessages("Select a complete supplier and receiving company option.");
            }

            int pageSize = PagingModel.RECORD_PER_PAGES.Contains(param.RowsPerPage)
                ? param.RowsPerPage
                : PagingModel.DEFAULT_RECORD_PER_PAGE;
            PartDockMappingSearchResult result;

            try
            {
                long requestedPage = Math.Max(1, param.CurrentPage);
                result = PartDockMappingMaintenanceRepository.Instance.Search(
                    param,
                    ((requestedPage - 1) * pageSize) + 1,
                    requestedPage * pageSize);

                int pageCount = Math.Max(1, (int)Math.Ceiling((double)result.TotalCount / pageSize));
                if (param.CurrentPage < 1 || param.CurrentPage > pageCount)
                {
                    return ShowErrorMessages("Enter a page number within the available range.");
                }

                ViewData["Data"] = result.Rows.ToList();
                ViewData["SearchParam"] = param;
                ViewData["Paging"] = new PagingModel(result.TotalCount, param.CurrentPage, pageSize, "PartDockMapping");
                ViewData["SearchExecuted"] = true;
                ViewData["HasResults"] = result.TotalCount > 0;
                return PartialView("~/Views/NQC/PartDockMappingMaintenance/_PartDockMappingGrid.cshtml");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Part Dock Mapping search failed.");
                Response.TrySkipIisCustomErrors = true;
                return ShowErrorMessages("System error has occurred : {0}");
            }
        }

        [HttpPost]
        [Route("Download")]
        [ValidateAntiForgeryToken]
        [SanitizeInput]
        public ActionResult Download(PartDockMappingDownloadRequest param)
        {
            if (param == null || !param.HasSearched)
            {
                return ShowErrorMessages("No search results are available to download.");
            }

            if (!ModelState.IsValid ||
                !IsCompletePair(param.SUPPLIER_CD, param.SUPPLIER_PLANT_CD) ||
                !IsCompletePair(param.RECV_COMP_CD, param.RECV_COMP_PLANT_CD))
            {
                return ShowErrorMessages("The download request is invalid.");
            }

            IList<PartDockMappingKey> selectedKeys = param.SelectedKeys ?? new List<PartDockMappingKey>();
            if (selectedKeys.Any(key => key == null || string.IsNullOrWhiteSpace(key.PART_NO) ||
                key.PART_NO.Length > 15 || string.IsNullOrWhiteSpace(key.RECV_COMP_PLANT_CD) ||
                key.RECV_COMP_PLANT_CD.Length > 1))
            {
                return ShowErrorMessages("The selected rows are invalid.");
            }

            try
            {
                IList<PartDockMapping> rows = PartDockMappingMaintenanceRepository.Instance.Download(param, selectedKeys);
                if (rows.Count == 0)
                {
                    return ShowErrorMessages("No search results are available to download.");
                }

                var workbook = PartDockMappingWorkbookWriter.Create(rows);
                using (var stream = new System.IO.MemoryStream())
                {
                    workbook.Write(stream);
                    workbook.Close();
                    Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                    return File(stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        string.Format("PartDockMapping_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Part Dock Mapping download failed.");
                Response.TrySkipIisCustomErrors = true;
                return ShowErrorMessages("System error has occurred : {0}");
            }
        }

        private void LoadDropdownOptions()
        {
            try
            {
                ViewData["SupplierOptions"] = PartDockMappingMaintenanceRepository.Instance.GetSupplierOptions();
                ViewData["RecvCompanyOptions"] = PartDockMappingMaintenanceRepository.Instance.GetRecvCompanyOptions();
                ViewData["RecvDockOptions"] = PartDockMappingMaintenanceRepository.Instance.GetRecvDockOptions();
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Part Dock Mapping dropdown options could not be loaded.");
                ViewData["ScreenError"] = "System error has occurred : {0}";
                ViewData["SupplierOptions"] = new List<PartDockMappingOption>();
                ViewData["RecvCompanyOptions"] = new List<PartDockMappingOption>();
                ViewData["RecvDockOptions"] = new List<string>();
            }
        }

        private static bool IsCompletePair(string code, string plantCode)
        {
            return string.IsNullOrEmpty(code) == string.IsNullOrEmpty(plantCode);
        }
    }
}
