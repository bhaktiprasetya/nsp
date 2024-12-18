using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Models.Common;
using NSP.Models.Common.LogMonitoring;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel.Syndication;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using TDKUtility;
using Toyota.Common.Credential;
using Toyota.Common.Download;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace NSP.Controllers.Common
{
    [RoutePrefix("Common/LogMonitoring")]
    [Route("{action=index}")]
    public class LogMonitoringController : BaseController
    {
        // GET: LogMonitoring
        public const String _LogMonitoring = "/Common/LogMonitoring/";
        public const String _Search = _LogMonitoring + "Search";
        public const String _SearchDetail = _LogMonitoring + "SearchDetail";
        public const String _DownloadDetail = _LogMonitoring + "DownloadDetail";
        public const String _DownloadHeader = _LogMonitoring + "DownloadHeader";
        public const String _OpenDetail = _LogMonitoring + "OpenDetail";
        public const String _Clear = _LogMonitoring + "Clear";
        public const String _DownloadReport = _LogMonitoring + "DownloadReport";
        public const String _GetMessage = _LogMonitoring + "GetMessage";
        public const String _GetStatusLog = _LogMonitoring + "GetStatusLog";
        private DownloadConfig dcHeader = new DownloadConfig();
        private DownloadConfig dcDetail = new DownloadConfig();

        protected override void Startup()
        {
            Settings.Title = "Log Monitoring";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }

        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Search(LogHeader param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                List<string> ErrorMessages = new List<string>();
                #region Validation Special Character
                string Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Date From", param.logDateFrom);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Date To", param.logDateTo);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Module ID", param.moduleId);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("User ID", param.userId);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Function ID", param.functionId);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Process ID", param.processId);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Process Status", param.processSts);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                #endregion

                #region Validation Int Length
                string MaxIntSystem = Constant.MaxInt;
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
                    User user = GetCurrentUser();
                    string SuppCd = user.Company.Id;
                    string TMMIN_CODE = Constant.TmminCode;

                    //if (SuppCd != TMMIN_CODE)
                    //{
                    //    param.userId = user.Username;
                    //}

                    List<LogHeader> data = LogMonitoringRepository.Instance.SearchLogHeader(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();
                    int count = (data != null && data.Count > 0) ? data[0].CNT : 0;
                    ViewData["Header"] = data;
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);
                    //ViewData["Paging"] = new PagingModel(LogMonitoringRepository.Instance.CountLogHeader(param), page, pageSize);

                    ViewData["CommonDateTime"] = Constant.FormatDateTime;

                    return PartialView("_LogMonitoringGrid");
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

        public LogMonitoringController()
        {
            dcDetail.Header.StartRow = 2;
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "SEQ_NO", ColumnHeader = "Seq. No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "ERR_DT", ColumnHeader = "Message Date Time<" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "LOC", ColumnHeader = "Location" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "MSG_TYPE", ColumnHeader = "Message Type" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "MSG_ID", ColumnHeader = "Message ID" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "MSG_TEXT", ColumnHeader = "Message Detail" });
        }

        public ActionResult Clear()
        {
            //return PartialView("_LogMonitoringGrid");
            return View();
        }


        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult OpenDetail(LogHeader param)
        {
            if (ModelState.IsValid)
            {
                int page = param.CurrentPage, pageSize = param.RowsPerPage;
                List<string> ErrorMessages = new List<string>();
                #region Validation Special Character
                string Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Process Id", param.processId);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                #endregion

                #region Validation Int Length
                string MaxIntSystem = Constant.MaxInt;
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

                    string type = param.type;
                    LogHeader header = LogMonitoringRepository.Instance.SearchLogHeaderSingle(param, 1, 1, type).FirstOrDefault();
                    ViewData["DetailHeader"] = header;

                    LogDetail detail = new LogDetail();
                    detail.processId = param.processId;
                    ViewData["processId"] = param.processId;

                    List<LogDetail> data = LogMonitoringRepository.Instance.SearchLogDetail(detail, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();
                    int count = (data != null && data.Count > 0) ? data[0].CNT : 0;
                    ViewData["Detail"] = data;
                    ViewData["PagingDetail"] = new PagingModel(count, page, pageSize, "LogDetail");

                    ViewData["CommonDateTime"] = Constant.FormatDateTime;
                    return PartialView("_LogMonitoringDetailSearch");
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

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult SearchDetail(LogDetail param)
        {
            if (ModelState.IsValid)
            {
                int page = param.page, pageSize = param.pageSize;
                List<string> ErrorMessages = new List<string>();
                #region Validation Special Character
                string Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Process Id", param.processId);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Message Type", param.msgType);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                #endregion

                #region Validation Int Length
                string MaxIntSystem = Constant.MaxInt;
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
                    List<LogDetail> data = LogMonitoringRepository.Instance.SearchLogDetail(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();
                    int count = (data != null && data.Count > 0) ? data[0].CNT : 0;
                    ViewData["Detail"] = data;
                    ViewData["PagingDetail"] = new PagingModel(count, page, pageSize, "LogDetail");
                    //ViewData["PagingDetail"] = new PagingModel(LogMonitoringRepository.Instance.CountLogDetail(param), page, pageSize, "LogDetail");
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;
                    return PartialView("_LogMonitoringDetailGrid");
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

        public ActionResult DownloadDetail(LogDetail param)
        {
            DownloadConfig downloadConfig = param.DownloadConfig;

            dynamic args = new
            {
                param.processId,
                param.msgType

            };
            StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcDetail);

            IWorkbook wb = download.Download("Download/LogMonitoring/LogDetail_template.xlsx", "Common/LogMonitoring/SearchDownload", true, args);
            return CreateResponse(wb, string.Format("LogDetail_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
            //return Download(downloadConfig, "LogDetail_" + param.processId, "Common/LogMonitoring/SearchDownload", true, args);
        }

        public ActionResult DownloadHeader(LogHeader param)
        {
            DownloadConfig downloadConfig = param.DownloadConfig;

            dynamic args = new
            {
                param.logDateFrom,
                param.logDateTo,
                param.processId,
                param.moduleId,
                param.functionId,
                param.userId,
                param.processSts,
                Type = ""
            };
            return Download(downloadConfig, "LogHeader" + param.processId, "Common/LogMonitoring/DownloadHeader", true, args);
        }

        private ActionResult CreateResponse(IWorkbook wb, string output)
        {
            using (var exportData = new MemoryStream())
            {
                wb.Write(exportData);
                //string saveAsFileName = string.Format("ServicePartOrder_Header_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now);
                byte[] bytes = exportData.ToArray();
                wb.Close();
                Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", output);
            }
        }

        public ActionResult DownloadReport(string ModulNm, string FileName)
        {
            string FolderPath = "";
            if (ModulNm.ToLower() == "reportpainter")
            {
                FolderPath = SystemMasterRepository.Instance.Search("ICS020803", "REPORT_GENERATED_FILE").SYSTEM_VALUE;
            }
            string fullName = Path.Combine(FolderPath, FileName);
            if (!System.IO.File.Exists(fullName))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MMM010301002E", new object[] { FileName }));

            }

            byte[] fileBytes = GetFile(fullName);
            return File(
                fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileName);
        }
        byte[] GetFile(string s)
        {
            System.IO.FileStream fs = System.IO.File.OpenRead(s);
            byte[] data = new byte[fs.Length];
            int br = fs.Read(data, 0, data.Length);
            if (br != fs.Length)
                throw new System.IO.IOException(s);
            return data;
        }

        public ActionResult GetMessage(string type, string messageId, string messageParam1, string messageParam2, string messageParam3, string messageParam4, string messageParam5)
        {

            string message = MessageRepository.Instance.getTextMessage(messageId, new object[] { messageParam1, messageParam2, messageParam3, messageParam4, messageParam5 });

            if (type == "I")
            {
                return ShowInfoMessages(message);
            }
            else
            {
                return ShowErrorMessages(message);
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public JsonResult GetStatusLog(LogHeader param)
        {
            if (ModelState.IsValid)
            {
                int page = param.CurrentPage, pageSize = param.RowsPerPage;
                List<string> ErrorMessages = new List<string>();
                #region Validation Special Character
                string Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Process Id", param.processId);
                if (!String.IsNullOrWhiteSpace(Message))
                {
                    ErrorMessages.Add(Message);
                }
                #endregion

                if (ErrorMessages.Count() > 0)
                {
                    throw new RefererException();
                }
                else
                {
                    string ProcessSts = "";
                    ProcessSts = LogMonitoringRepository.Instance.GetStatusLog(param);
                    return Json(ProcessSts);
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
    }
}