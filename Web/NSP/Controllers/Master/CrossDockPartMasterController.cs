using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.Master.CrossDockPartMaster;
using NSP.Models.Common.LogMonitoring;
using NLog;
using System;
using System.Globalization;
using System.Linq;
using System.Data.SqlClient;
using System.Web.Mvc;
using System.IO;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace NSP.Controllers.Master
{
    [RoutePrefix("Master/CrossDockPartMaster")]
    public class CrossDockPartMasterController : BaseController
    {
        public const string _Base = "/Master/CrossDockPartMaster/";
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        protected override void Startup()
        {
            Settings.Title = "Cross Dock Part Master";
            if (!FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]))
                throw new RefererException();
        }

        [Route("")]
        public ActionResult Main()
        {
            ViewBag.Title = "Cross Dock Part Master";
            ViewData["NoDataMessage"] = MessageRepository.Instance.getTextMessage("MNSPXD01009I");
            ViewData["CurrentPeriod"] = DateTime.Now.ToString("yyyyMM");
            string systemMonth = CrossDockPartMasterRepository.Instance.GetSystemMonth();
            ViewData["DADTargetPeriod"] = DateTime.ParseExact(systemMonth + "01", "yyyyMMdd", CultureInfo.InvariantCulture).AddMonths(1).ToString("yyyyMM");
            var model = CrossDockPartMasterRepository.Instance.GetInitialData();
            return View("CrossDockPartMaster", model);
        }

        [HttpPost, Route("CalcDAD"), ValidateJsonAntiForgeryToken]
        public ActionResult CalcDAD()
        {
            string systemMonth;
            string targetPeriod;
            try
            {
                systemMonth = CrossDockPartMasterRepository.Instance.GetSystemMonth();
                targetPeriod = DateTime.ParseExact(systemMonth + "01", "yyyyMMdd", CultureInfo.InvariantCulture)
                    .AddMonths(1).ToString("yyyyMM");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "DAD calculation period could not be resolved.");
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01004E"));
            }

            if (CrossDockPartMasterRepository.Instance.IsDADCalculationRunning())
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01026E", targetPeriod));

            const string functionId = "XD05";
            const string batchId = "CrossDockPartMasterDADCalculation";
            const string queueBatchId = "CrossDockPartMasterUpload";
            const string functionName = "Cross Dock Part Master DAD Calculation";
            string userId = GetCurrentUsername();
            int processId = 0;
            try
            {
                processId = LogMonitoringRepository.Instance.StartLog(functionId, "XD", userId);

                string queueMessage = MessageRepository.Instance.getTextMessage("MNSPSTD001I", new object[] { "Submitting to Batch Queue" });
                LogMonitoringRepository.Instance.WriteLog(processId.ToString(), userId, "MNSPSTD001I", queueMessage, "Batch Queue Registration");
                ODBRepository.Instance.RegisterQueue(batchId, queueBatchId, userId, processId.ToString(), systemMonth, GetCurrentCompany());

                var acceptedMessages = MessageRepository.Instance.GetMessage("MNSPXD01021I");
                var acceptedMessage = acceptedMessages.ToArray()[0];
                string processIdLink = "<a href=\"#\" class=\"alert-link\" data-csp-click=\"csp-run-message-action\" data-csp-action=\"$.crud.doOpenLogDetail('{1}','#logdetail-container')\">{1}</a>";
                string acceptedMessageTemplate = acceptedMessage.MSG_ID + ": " + acceptedMessage.MSG_TEXT.Replace("{1}", processIdLink);
                return ShowInfoMessages(String.Format(CultureInfo.InvariantCulture, acceptedMessageTemplate, targetPeriod, processId));
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "DAD calculation could not be queued.");
                if (processId > 0)
                {
                    try
                    {
                        string errorMessage = MessageRepository.Instance.getTextMessage("MNSPXD01025E", new object[] { targetPeriod, processId });
                        LogMonitoringRepository.Instance.WriteLog(processId.ToString(), userId, "MNSPXD01025E", errorMessage, "DAD queue registration");
                        LogMonitoringRepository.Instance.FinishLog(processId.ToString(), userId, functionName, "1");
                    }
                    catch (Exception logException)
                    {
                        Logger.Error(logException, "DAD queue failure could not be finalized in the process log.");
                    }
                }
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01004E"));
            }
        }

        [HttpPost, Route("SearchParts"), ValidateJsonAntiForgeryToken, ValidateExtraPayload]
        public ActionResult SearchParts(CrossDockPartSearch param)
        {
            param = param ?? new CrossDockPartSearch();
            if (string.IsNullOrWhiteSpace(param.PERIOD))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01013E", "Period"));
            if (param.page < 1) param.page = 1;
            if (param.pageSize < 1 || param.pageSize > 100) param.pageSize = 10;
            var data = CrossDockPartMasterRepository.Instance.SearchParts(param);
            ViewData["Paging"] = new PagingModel(CrossDockPartMasterRepository.Instance.CountParts(param), param.page, param.pageSize, "Parts");
            ViewData["FUNC"] = "doSearch";
            ViewData["NoDataMessage"] = MessageRepository.Instance.getTextMessage("MNSPXD01009I");
            ViewData["CurrentPeriod"] = DateTime.Now.ToString("yyyyMM");
            return PartialView("_CrossDockPartGrid", data);
        }

        [HttpPost, Route("PartHistory"), ValidateJsonAntiForgeryToken, ValidateExtraPayload]
        public ActionResult PartHistory(CrossDockPartHistorySearch param)
        {
            if (param == null || string.IsNullOrWhiteSpace(param.PART_NO))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01013E", "PART_NO"));
            if (string.IsNullOrWhiteSpace(param.PERIOD))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01013E", "PERIOD"));
            try
            {
                var history = CrossDockPartMasterRepository.Instance.GetPartHistory(param.PART_NO, param.PERIOD);
                ViewData["PartNo"] = param.PART_NO;
                ViewData["Period"] = param.PERIOD;
                ViewData["NoDataMessage"] = MessageRepository.Instance.getTextMessage("MNSPXD01009I");
                return PartialView("_CrossDockPartHistory", history);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Cross Dock part history could not be loaded.");
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01004E"));
            }
        }

        [HttpPost, Route("SearchDestinations"), ValidateJsonAntiForgeryToken, ValidateExtraPayload]
        public ActionResult SearchDestinations(CrossDockDestinationSearch param)
        {
            param = param ?? new CrossDockDestinationSearch();
            if (string.IsNullOrWhiteSpace(param.PERIOD))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01013E", "Period"));
            if (param.page < 1) param.page = 1;
            if (param.pageSize < 1 || param.pageSize > 100) param.pageSize = 10;
            var data = CrossDockPartMasterRepository.Instance.SearchDestinations(param);
            ViewData["Paging"] = new PagingModel(CrossDockPartMasterRepository.Instance.CountDestinations(param), param.page, param.pageSize, "Destinations");
            ViewData["FUNC"] = "doSearch";
            ViewData["DestinationOptions"] = CrossDockPartMasterRepository.Instance.GetDestinationOptions();
            ViewData["OrderTypes"] = CrossDockPartMasterRepository.Instance.GetOrderTypes();
            ViewData["NoDataMessage"] = MessageRepository.Instance.getTextMessage("MNSPXD01009I");
            ViewData["CurrentPeriod"] = DateTime.Now.ToString("yyyyMM");
            return PartialView("_CrossDockDestinationGrid", data);
        }

        [HttpPost, Route("SearchAddPartOptions"), ValidateJsonAntiForgeryToken]
        public ActionResult SearchAddPartOptions(string search)
        {
            var options = CrossDockPartMasterRepository.Instance.SearchAddPartOptions(search ?? string.Empty);
            return Json(options);
        }

        [HttpPost, Route("SearchPartFilterOptions"), ValidateJsonAntiForgeryToken]
        public ActionResult SearchPartFilterOptions(string term, int page = 1)
        {
            var options = CrossDockPartMasterRepository.Instance.SearchPartFilterOptions(term, page).ToList();
            var more = options.Count > 20;
            if (more) options = options.Take(20).ToList();
            return Json(new
            {
                results = options.Select(option => new { id = option.VALUE, text = option.VALUE + " - " + option.DESCRIPTION }),
                pagination = new { more = more }
            });
        }

        [HttpPost, Route("SavePart"), ValidateJsonAntiForgeryToken, ValidateExtraPayload]
        public ActionResult SavePart(CrossDockPart part, bool edit = false)
        {
            if (part == null)
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01003E"));
            if (string.IsNullOrWhiteSpace(part.PART_STATUS))
                return ShowErrorMessages("Part Status is required.");
            if (string.IsNullOrWhiteSpace(part.PART_NO))
                return ShowErrorMessages("Part No is required.");
            if (string.IsNullOrWhiteSpace(part.PART_NAME))
                return ShowErrorMessages("Part Name is required.");
            if (string.IsNullOrWhiteSpace(part.PERIOD))
                return ShowErrorMessages("Period is required.");
            if (edit && !string.Equals(part.PERIOD, DateTime.Now.ToString("yyyyMM"), StringComparison.Ordinal))
                return ShowErrorMessages("Only current-period data can be edited.");
            if (!part.MIN_MAD.HasValue)
                return ShowErrorMessages("Min MAD is required.");
            if (!part.PCS_CASE.HasValue)
                return ShowErrorMessages("PCS/Case is required.");
            if (!part.MAX_CASE_DAY.HasValue)
                return ShowErrorMessages("Max Case/Day is required.");
            if (!IsPeriod(part.PERIOD) || part.MIN_MAD.Value < 0 || part.PCS_CASE.Value < 0 || part.MAX_CASE_DAY.Value < 0)
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01003E"));
            if (!edit && CrossDockPartMasterRepository.Instance.PartCandidateExists(part.PART_NO, part.PERIOD))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01010E"));

            try
            {
                CrossDockPartMasterRepository.Instance.SavePart(part, GetCurrentUsername(), edit);
                return ShowInfoMessages(edit
                    ? MessageRepository.Instance.getTextMessage("MNSPXD01019I", part.PART_NO)
                    : MessageRepository.Instance.getTextMessage("MNSPXD01018I", part.PART_NO));
            }
            catch (Exception ex)
            {
                var sqlException = ex as SqlException;
                if (sqlException != null && (sqlException.Number == 2627 || sqlException.Number == 2601))
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01010E"));
                if (sqlException != null && sqlException.Number == 51002)
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01007E"));
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01004E"));
            }
        }

        [HttpPost, Route("SaveDestination"), ValidateJsonAntiForgeryToken, ValidateExtraPayload]
        public ActionResult SaveDestination(CrossDockDestination row)
        {
            if (row == null)
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01003E"));
            if (string.IsNullOrWhiteSpace(row.PART_NO))
                return ShowErrorMessages("Part No is required.");
            if (string.IsNullOrWhiteSpace(row.DEST_CODE))
                return ShowErrorMessages("Destination Code is required.");
            if (string.IsNullOrWhiteSpace(row.PERIOD))
                return ShowErrorMessages("Period is required.");
            if (!string.Equals(row.PERIOD, DateTime.Now.ToString("yyyyMM"), StringComparison.Ordinal))
                return ShowErrorMessages("Destination data can only be changed for the current period.");
            if (string.IsNullOrWhiteSpace(row.ORDER_TYPE))
                return ShowErrorMessages("Order Type is required.");
            if (!row.CASE_DAY.HasValue)
                return ShowErrorMessages("Case / Day is required.");
            if (!IsPeriod(row.PERIOD) || row.CASE_DAY.Value < 0)
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01003E"));
            try
            {
                CrossDockPartMasterRepository.Instance.SaveDestination(row, GetCurrentUsername());
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage(
                    row.IS_EDIT ? "MNSPXD01016I" : "MNSPXD01015I", row.PART_NO, row.DEST_CODE, row.PERIOD));
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Cross Dock destination save failed.");
                var sqlException = ex.GetBaseException() as SqlException;
                if (sqlException != null && (sqlException.Number == 2627 || sqlException.Number == 2601 || sqlException.Number == 51001))
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01006E"));
                if (sqlException != null && sqlException.Number == 51002)
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01014E"));
                if (sqlException != null && sqlException.Number == 51003)
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01008E"));
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01004E"));
            }
        }

        [HttpPost, Route("DeleteDestination"), ValidateJsonAntiForgeryToken]
        public ActionResult DeleteDestination(CrossDockDestination row)
        {
            if (row == null || !string.Equals(row.PERIOD, DateTime.Now.ToString("yyyyMM"), StringComparison.Ordinal))
                return ShowErrorMessages("Destination data can only be changed for the current period.");
            try
            {
                CrossDockPartMasterRepository.Instance.DeleteDestination(row, GetCurrentUsername());
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPXD01017I", row.PART_NO, row.DEST_CODE, row.PERIOD));
            }
            catch (Exception ex)
            {
                var sqlException = ex as SqlException;
                if (sqlException != null && sqlException.Number == 51003)
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01008E"));
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01004E"));
            }
        }

        [HttpPost, Route("DownloadDestinations"), ValidateAntiForgeryToken]
        public ActionResult DownloadDestinations(CrossDockDestinationSearch param)
        {
            param = param ?? new CrossDockDestinationSearch();
            if (string.IsNullOrWhiteSpace(param.PERIOD))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01013E", "Period"));
            if (CrossDockPartMasterRepository.Instance.CountDestinations(param) == 0)
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01011E"));

            try
            {
                var rows = CrossDockPartMasterRepository.Instance.DownloadDestinations(param);
                if (rows == null || rows.Count == 0)
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01011E"));

                var headers = new[] { "PART NO", "DEST CODE", "DESTINATION NAME", "ORDER TYPE", "PERIOD", "CASE/DAY", "PCS/DAY", "PERCENTAGE", "CREATED BY", "CREATED DATE", "CHANGED BY", "CHANGED DATE" };
                IWorkbook workbook = new XSSFWorkbook();
                ISheet sheet = workbook.CreateSheet("Cross Dock Destination");
                IRow header = sheet.CreateRow(0);
                for (int i = 0; i < headers.Length; i++) header.CreateCell(i).SetCellValue(headers[i]);
                for (int i = 0; i < rows.Count; i++)
                {
                    var item = rows[i];
                    IRow excelRow = sheet.CreateRow(i + 1);
                    object[] values = { item.PART_NO, item.DEST_CODE, item.DESTINATION_NAME_ENG, item.ORDER_TYPE, item.PERIOD,
                        item.CASE_DAY, item.PCS_DAY, item.PERCENTAGE, item.CREATED_BY, item.CREATED_DT, item.CHANGED_BY, item.CHANGED_DT };
                    for (int column = 0; column < values.Length; column++)
                    {
                        var value = values[column];
                        if (value == null) continue;
                        if (value is decimal) excelRow.CreateCell(column).SetCellValue((double)(decimal)value);
                        else if (value is DateTime) excelRow.CreateCell(column).SetCellValue(((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss"));
                        else excelRow.CreateCell(column).SetCellValue(Convert.ToString(value));
                    }
                }
                using (var stream = new MemoryStream())
                {
                    workbook.Write(stream);
                    Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportCustomerCrossDockMaster_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
                }
            }
            catch (Exception)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01004E"));
            }
        }

        [HttpPost, Route("DownloadParts"), ValidateAntiForgeryToken]
        public ActionResult DownloadParts(CrossDockPartSearch param)
        {
            param = param ?? new CrossDockPartSearch();
            if (string.IsNullOrWhiteSpace(param.PERIOD))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01013E", "Period"));
            if (CrossDockPartMasterRepository.Instance.CountParts(param) == 0)
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01011E"));

            try
            {
                var rows = CrossDockPartMasterRepository.Instance.DownloadParts(param);
                if (rows == null || rows.Count == 0)
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01011E"));

                var headers = new[] { "PART NO", "PART NAME", "PERIOD", "MIN MAD (PCS)", "PCS/Case", "Max Case/Day", "Total PCS/Day", "Part Status", "Created By", "Created Date", "Changed By", "Changed Date" };
                IWorkbook workbook = new XSSFWorkbook();
                ISheet sheet = workbook.CreateSheet("Cross Dock Kanban Part");
                IRow header = sheet.CreateRow(0);
                for (int i = 0; i < headers.Length; i++) header.CreateCell(i).SetCellValue(headers[i]);
                for (int i = 0; i < rows.Count; i++)
                {
                    var item = rows[i];
                    IRow excelRow = sheet.CreateRow(i + 1);
                    object[] values = { item.PART_NO, item.PART_NAME, item.PERIOD, item.MIN_MAD, item.PCS_CASE, item.MAX_CASE_DAY,
                        item.TOTAL_PCS_DAY, item.PART_STATUS, item.CREATED_BY, item.CREATED_DT, item.CHANGED_BY, item.CHANGED_DT };
                    for (int column = 0; column < values.Length; column++)
                    {
                        var value = values[column];
                        if (value == null) continue;
                        if (value is decimal) excelRow.CreateCell(column).SetCellValue((double)(decimal)value);
                        else if (value is DateTime) excelRow.CreateCell(column).SetCellValue(((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss"));
                        else excelRow.CreateCell(column).SetCellValue(Convert.ToString(value));
                    }
                }
                using (var stream = new MemoryStream())
                {
                    workbook.Write(stream);
                    Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CrossDockKanbanPartMaster_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Cross Dock Kanban Part download failed.");
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPXD01004E"));
            }
        }

        [HttpPost, Route("UploadPartFile"), ValidateAntiForgeryToken]
        public ActionResult UploadPartFile()
        {
            if (Request.Files.Count == 0 || Request.Files[0] == null || Request.Files[0].ContentLength == 0)
                return ShowErrorMessages("Please select an upload file.");

            SystemMaster uploadDir = SystemMasterRepository.Instance.Search("COMMON", "UPLOAD_DIR");
            if (uploadDir == null)
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "System Master is not found with [COMMON,UPLOAD_DIR]" }));
            if (!Directory.Exists(uploadDir.SYSTEM_VALUE))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { uploadDir.SYSTEM_VALUE + " file does not exist" }));

            var file = Request.Files[0];
            var originalName = Path.GetFileName(file.FileName);
            var extension = Path.GetExtension(originalName);
            var safeName = Path.GetFileNameWithoutExtension(originalName);
            var path = Path.Combine(uploadDir.SYSTEM_VALUE, safeName + "_" + Guid.NewGuid().ToString("N") + extension);

            try
            {
                file.SaveAs(path);
                // REVIEW LATER: Confirm XD02 is registered in TB_M_FUNCTION and mapped to this batch in each deployment.
                var functionName = LookupRepository.Instance.GetFunctionName("XD02") ?? "Cross Dock Part Master Upload";
                return RegisterCrossDockPartUpload("XD02", functionName, "CrossDockPartMasterUpload", path);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Cross Dock Part Master upload could not be queued.");
                try
                {
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }
                catch (Exception cleanupException)
                {
                    Logger.Error(cleanupException, "Cross Dock Part Master upload file cleanup failed.");
                }
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { ex.Message }));
            }
        }

        [HttpPost, Route("UploadDestinationFile"), ValidateAntiForgeryToken]
        public ActionResult UploadDestinationFile()
        {
            if (Request.Files.Count == 0 || Request.Files[0] == null || Request.Files[0].ContentLength == 0)
                return ShowErrorMessages("Please select an upload file.");

            SystemMaster uploadDir = SystemMasterRepository.Instance.Search("COMMON", "UPLOAD_DIR");
            if (uploadDir == null)
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "System Master is not found with [COMMON,UPLOAD_DIR]" }));
            if (!Directory.Exists(uploadDir.SYSTEM_VALUE))
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { uploadDir.SYSTEM_VALUE + " file does not exist" }));

            var file = Request.Files[0];
            var originalName = Path.GetFileName(file.FileName);
            var extension = Path.GetExtension(originalName);
            var safeName = Path.GetFileNameWithoutExtension(originalName);
            var path = Path.Combine(uploadDir.SYSTEM_VALUE, safeName + "_" + Guid.NewGuid().ToString("N") + extension);

            try
            {
                file.SaveAs(path);
                var functionName = LookupRepository.Instance.GetFunctionName("XD03") ?? "Cross Dock Part Destination Mapping Upload";
                return RegisterCrossDockPartUpload("XD03", functionName, "CrossDockPartDestinationMappingUpload", path);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Cross Dock Part Destination Mapping upload could not be queued.");
                try
                {
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }
                catch (Exception cleanupException)
                {
                    Logger.Error(cleanupException, "Cross Dock Part Destination Mapping upload file cleanup failed.");
                }
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { ex.Message }));
            }
        }

        private ActionResult RegisterCrossDockPartUpload(string functionId, string functionName, string batchId, string filePath)
        {
            object originalControllerName = ControllerContext.RouteData.Values["controller"];
            try
            {
                // The shared ODB queue query stores the controller value as BATCH_ID.
                ControllerContext.RouteData.Values["controller"] = batchId;
                return RegisterODB(functionId, functionName, batchId, filePath);
            }
            finally
            {
                ControllerContext.RouteData.Values["controller"] = originalControllerName;
            }
        }

        [HttpGet, Route("DownloadPartUploadTemplate")]
        public ActionResult DownloadPartUploadTemplate()
        {
            var headers = new[] { "Part No", "PERIOD (YYYYMM)", "MIN MAD", "PCS/Case", "MAX Case/Day", "Part Status" };
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Template Upload");
            IRow header = sheet.CreateRow(0);
            var headerStyle = workbook.CreateCellStyle();
            var headerFont = workbook.CreateFont();
            headerFont.IsBold = true;
            headerStyle.SetFont(headerFont);
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = header.CreateCell(i);
                cell.SetCellValue(headers[i]);
                cell.CellStyle = headerStyle;
            }

            var textStyle = workbook.CreateCellStyle();
            textStyle.DataFormat = workbook.CreateDataFormat().GetFormat("@");
            sheet.SetDefaultColumnStyle(0, textStyle);
            sheet.SetDefaultColumnStyle(1, textStyle);
            for (int i = 0; i < headers.Length; i++) sheet.SetColumnWidth(i, 18 * 256);

            // Keep the template legend aligned with the XDOCK_PART_STATUS system-code mapping.
            IRow legendTitle = sheet.GetRow(0);
            var legendTitleStyle = workbook.CreateCellStyle();
            legendTitleStyle.FillForegroundColor = IndexedColors.Yellow.Index;
            legendTitleStyle.FillPattern = FillPattern.SolidForeground;
            var legendTitleFont = workbook.CreateFont();
            legendTitleFont.Color = IndexedColors.Red.Index;
            legendTitleStyle.SetFont(legendTitleFont);
            var legendTitleCell = legendTitle.CreateCell(10);
            legendTitleCell.SetCellValue("Legend:");
            legendTitleCell.CellStyle = legendTitleStyle;
            sheet.CreateRow(1).CreateCell(10).SetCellValue("Part Status");
            sheet.GetRow(1).CreateCell(11).SetCellValue("0: Candidate");
            sheet.CreateRow(2).CreateCell(11).SetCellValue("1: Active");
            sheet.CreateRow(3).CreateCell(11).SetCellValue("2: Inactive");
            sheet.SetColumnWidth(10, 18 * 256);
            sheet.SetColumnWidth(11, 24 * 256);

            using (var stream = new MemoryStream())
            {
                workbook.Write(stream);
                workbook.Close();
                Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Cross Dock Part Master.xlsx");
            }
        }

        [HttpGet, Route("DownloadDestinationUploadTemplate")]
        public ActionResult DownloadDestinationUploadTemplate()
        {
            var headers = new[] { "PART NO", "DEST CODE", "CASE/DAY", "PERIOD (YYYYMM)", "ORDER_TYPE" };
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Template Upload");
            IRow header = sheet.CreateRow(0);
            for (int i = 0; i < headers.Length; i++) header.CreateCell(i).SetCellValue(headers[i]);

            var textStyle = workbook.CreateCellStyle();
            textStyle.DataFormat = workbook.CreateDataFormat().GetFormat("@");
            for (int i = 0; i < headers.Length; i++)
            {
                sheet.SetDefaultColumnStyle(i, textStyle);
                sheet.SetColumnWidth(i, 18 * 256);
            }

            using (var stream = new MemoryStream())
            {
                workbook.Write(stream);
                workbook.Close();
                Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Cross Dock Part Destination Mapping.xlsx");
            }
        }

        private static bool IsPeriod(string period)
        {
            int year, month;
            return !string.IsNullOrWhiteSpace(period) && period.Length == 6 &&
                int.TryParse(period.Substring(0, 4), out year) && year > 0 &&
                int.TryParse(period.Substring(4, 2), out month) && month >= 1 && month <= 12;
        }
    }
}
