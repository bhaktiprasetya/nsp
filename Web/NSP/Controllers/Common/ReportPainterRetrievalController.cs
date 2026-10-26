using NSP.Controllers.Common;
using NSP.Models.ReportPainterRetrieval;
using NSP.Models.Common;
using System;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Download;
using Toyota.Common;
using Newtonsoft.Json;
using System.Collections.Generic;
using NSP.Models.ReportPainterMaintenance;
using NSP.Models.Common.LogMonitoring;
using Toyota.Common.Credential;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;

namespace NSP.Controllers
{
    [RoutePrefix("Common/ReportPainterRetrieval")]
    [Route("{action=index}")]
    public class ReportPainterRetrievalController : BaseController
    {
        public const String _ReportPainterRetrieval = "/Common/ReportPainterRetrieval/";
        public const String _Search = _ReportPainterRetrieval + "Search";
        public const String _Download = _ReportPainterRetrieval + "Download";
        public const String _Clear = _ReportPainterRetrieval + "Clear";
        public const String _Delete = _ReportPainterRetrieval + "Delete";
        public const String _ShowParameter = _ReportPainterRetrieval + "ShowParameter";
        public const String _RunBatch = _ReportPainterRetrieval + "RunBatch";
        public const String _FilterGrid = _ReportPainterRetrieval + "FilterGrid";
        public const String _OpenDetail = _ReportPainterRetrieval + "OpenDetail";

        protected override void Startup()
        {
            Settings.Title = "Report Painter Retrieval";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }

            GetDropdownFilter();
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        private void GetDropdownFilter()
        {
            List<String> DropdownFilter = SystemMasterRepository.Instance.SearchSystemCode("OPR_FILTER");
            List<string> DropdownList = new List<string>();
            if (DropdownFilter.Count > 0)
            {
                foreach (var item in DropdownFilter)
                {
                    DropdownList.Add(item);
                }

            }
            ViewData["DropdownFilter"] = DropdownList;
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult Search(ReportPainterRetrieval param)
        {
            int page = param.page, pageSize = param.pageSize, countFilter = param.countFilter;
            string dataFilter = param.dataFilter;

            if (ModelState.IsValid)
            {
                List<string> ErrorMessages = new List<string>();
                #region Validation Special Character
                string Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Category", param.REPORT_PAINTER_CAT);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Sub Category", param.REPORT_PAINTER_SUB_CAT);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Report ID", param.REPORT_PAINTER_ID);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("System ID", param.REPORT_PAINTER_SYSTEM_ID);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Report Name", param.REPORT_PAINTER_NM);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                        ErrorMessages.Add(Message);
                }

                #endregion

                #region Validation Int Length
                 string MaxIntSystem = SystemMasterRepository.Instance.Search("SETTING", "MAX_INT").SYSTEM_VALUE;
                 if (Convert.ToInt64(page) > Convert.ToInt64(MaxIntSystem))
                 {
                        Message = MessageRepository.Instance.getTextMessage("MVISSTD025E", "Length more than " + MaxIntSystem);
                        ErrorMessages.Add(Message);
                 }
                 if (Convert.ToInt64(pageSize) > Convert.ToInt64(MaxIntSystem))
                 {
                        Message = MessageRepository.Instance.getTextMessage("MVISSTD025E", "Length more than " + MaxIntSystem);
                        ErrorMessages.Add(Message);
                 }
                #endregion

                if (ErrorMessages.Count() > 0)
                {
                    throw new RefererException();
                }
                else
                {
                    Session.Remove("Header");

                    User currentUser = Lookup.Get<User>();
                    param.USER_ID = Convert.ToString(currentUser.Username);

                    List<string> filter = SortFilterRepository.Instance.GetFilter(dataFilter, countFilter);
                    List<ReportPainterRetrieval> data = ReportPainterRetrievalRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize), filter).ToList();
                    ViewData["Header"] = data;
                    int count = (data != null && data.Count > 0) ? data[0].CNT : 0;
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);
                    //ViewData["Paging"] = new PagingModel(ReportPainterRetrievalRepository.Instance.Count(param, filter), page, pageSize);
                    Session["Header"] = ViewData["Header"];
                    Session["Paging"] = ViewData["Paging"];
                    SystemMaster SysMasterDateTime = SystemMasterRepository.Instance.Search("SETTING", "FORMAT_DATETIME");
                    ViewData["CommonDateTime"] = SysMasterDateTime.SYSTEM_VALUE;
                    return PartialView("_ReportPainterRetrievalGrid");
                }

            }
            else
            {
                List<string> ErrorMessages = new List<string>();
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        ErrorMessages.Add(error.ErrorMessage);
                    }
                }
                throw new RefererException();
            }

           
        }

        public ActionResult Clear()
        {
            return View();
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult Download(ReportPainterRetrieval param)
        {
            //DownloadConfig downloadConfig = param.DownloadConfig;
            DownloadConfig downloadConfig = new DownloadConfig();

            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnHeader = "NO", ColumnDbField = "SEQ_NO" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnHeader = "SYSTEM_ID", ColumnDbField = "REPORT_SYSTEM_ID" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnHeader = "REPORT_ID", ColumnDbField = "REPORT_PAINTER_ID" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnHeader = "REPORT_NM", ColumnDbField = "REPORT_PAINTER_NM" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnHeader = "CAT", ColumnDbField = "REPORT_PAINTER_CAT" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnHeader = "SUB_CAT", ColumnDbField = "REPORT_PAINTER_SUB_CAT" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnHeader = "LAST_DOWNLOAD_BY", ColumnDbField = "LAST_DOWNLOAD_BY" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnHeader = "LAST_DOWNLOAD_DT", ColumnDbField = "LAST_DOWNLOAD_DT" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 30, ColumnHeader = "CREATED_BY", ColumnDbField = "CREATED_BY" });
            downloadConfig.Detail.Add(new DetailConfig { ColumnNo = 31, ColumnHeader = "CREATED_DT", ColumnDbField = "CREATED_DT_STR" });

            dynamic args = new
            {
            };
            return Download(downloadConfig, "ReportPainterRetrieval", "Common/ReportPainterRetrieval/Search", true, args);

        }

        [HttpPost]
        //[ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        public ActionResult Delete(string id, DateTime? updateDt)
        {
            try
            {
                if (updateDt.HasValue)
                {
                    var objInDb = ReportPainterMaintenanceRepository.Instance.Search(id);
                    if (objInDb != null && objInDb.CHANGED_DT.HasValue && objInDb.CHANGED_DT.Value.Subtract(updateDt.Value).TotalSeconds > 2)
                    {
                        return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MVISSTD033E", new object[] { }));
                    }
                }
                ReportPainterRetrievalRepository.Instance.Delete(id);
                return Content("OK");
            }
            catch(Exception exc)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MVISSTD033E", new object[] { }));
            }
        }

        [HttpPost]
        //[ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        public ActionResult ShowParameter(string id)
        {
            ViewData["obj"] = ReportPainterMaintenanceRepository.Instance.Search(id);
            return PartialView("_ShowParameter");
        }

        [HttpPost]
        //[ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        public ActionResult RunBatch(string Id, string Parameter)
        {
            int processId = LogMonitoringRepository.Instance.StartLog("0403", "04", GetCurrentUsername());
            return RegisterODBInvoice("0403", "Report Painter Batch", "ReportPainter",Id+"#"+Parameter, processId);
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult FilterGrid(ReportPainterRetrieval param, string TypeKey, string Sort = null)
        {
            try
            {
                ViewData["Header"] = Session["Header"];
                IList<ReportPainterRetrieval> FilterData = (IList<ReportPainterRetrieval>)ViewData["Header"];

                if (!string.IsNullOrEmpty(param.REPORT_PAINTER_SYSTEM_ID))
                {
                    FilterData = FilterData.Where(x => !string.IsNullOrEmpty(x.REPORT_PAINTER_SYSTEM_ID)).Where(x => x.REPORT_PAINTER_SYSTEM_ID.IndexOf(param.REPORT_PAINTER_SYSTEM_ID, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                if (!string.IsNullOrEmpty(param.REPORT_PAINTER_ID))
                {
                    FilterData = FilterData.Where(x=>!string.IsNullOrEmpty(x.REPORT_PAINTER_ID)).Where(x=>x.REPORT_PAINTER_ID.IndexOf(param.REPORT_PAINTER_ID, StringComparison.OrdinalIgnoreCase) >=0 ).ToList();
                }

                if (!string.IsNullOrEmpty(param.REPORT_PAINTER_NM))
                {
                    FilterData = FilterData.Where(x => !string.IsNullOrEmpty(x.REPORT_PAINTER_NM)).Where(x => x.REPORT_PAINTER_NM.IndexOf(param.REPORT_PAINTER_NM, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                if (!string.IsNullOrEmpty(param.REPORT_PAINTER_CAT))
                {
                    FilterData = FilterData.Where(x => !string.IsNullOrEmpty(x.REPORT_PAINTER_CAT)).Where(x => x.REPORT_PAINTER_CAT.IndexOf(param.REPORT_PAINTER_CAT, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                if (!string.IsNullOrEmpty(param.REPORT_PAINTER_SUB_CAT))
                {
                    FilterData = FilterData.Where(x => !string.IsNullOrEmpty(x.REPORT_PAINTER_SUB_CAT)).Where(x => x.REPORT_PAINTER_SUB_CAT.IndexOf(param.REPORT_PAINTER_SUB_CAT, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                if (!string.IsNullOrEmpty(param.LAST_DOWNLOAD_BY))
                {
                    FilterData = FilterData.Where(x => !string.IsNullOrEmpty(x.LAST_DOWNLOAD_BY)).Where(x => x.LAST_DOWNLOAD_BY.IndexOf(param.LAST_DOWNLOAD_BY, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                if (!string.IsNullOrEmpty(param.CREATED_BY))
                {
                    FilterData = FilterData.Where(x => !string.IsNullOrEmpty(x.CREATED_BY)).Where(x => x.CREATED_BY.IndexOf(param.CREATED_BY, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                if (!string.IsNullOrEmpty(param.CHANGED_BY))
                {
                    FilterData = FilterData.Where(x => !string.IsNullOrEmpty(x.CHANGED_BY)).Where(x => x.CHANGED_BY.IndexOf(param.CHANGED_BY, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                int CountData = FilterData.Count;
                ViewData["Header"] = FilterData;
                ViewData["Paging"] = new PagingModel(CountData, 1, 100);
                ViewData["FilterObject"] = param;
                return PartialView("_ReportPainterRetrievalGrid");
            }
            catch (Exception exc)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MVISSTD025E", new object[] { exc.Message.ToString() }));
            }
        }

        [HttpPost]
        //[ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        public ActionResult OpenDetail(LogHeader param, int page = 1, int pageSize = 10)
        {
            LogHeader header = LogMonitoringRepository.Instance.SearchLogHeader(param, 1, 1).FirstOrDefault();
            ViewData["DetailHeader"] = header;

            LogDetail detail = new LogDetail();
            detail.processId = param.processId;
            ViewData["Detail"] = LogMonitoringRepository.Instance.SearchLogDetail(detail, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();
            ViewData["PagingDetail"] = new PagingModel(LogMonitoringRepository.Instance.CountLogDetail(detail), page, pageSize, "LogDetail");
            return PartialView("_LogMonitoring");
        }
    }
}