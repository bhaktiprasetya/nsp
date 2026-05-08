using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.Forecast.ForecastInquiry;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.Forecast
{
    [RoutePrefix("Forecast/ForecastInquiry")]
    [Route("{action=index}")]
    public class ForecastInquiryController : BaseController
    {
        public const String _ForecastInquiry = "/Forecast/ForecastInquiry/";
        public const String _Search = _ForecastInquiry + "Search";
        public const String _Download = _ForecastInquiry + "Download";
        public const String _Clear = _ForecastInquiry + "Clear";
        public const String _DownloadCheck = _ForecastInquiry + "DownloadCheck";
        public const string _Upload = _ForecastInquiry + "Upload";
        public const string _DeleteRow = _ForecastInquiry + "DeleteRow";
        public const string _DownloadTemplate = _ForecastInquiry + "DownloadTemplate";

        private DownloadConfig dc = new DownloadConfig();
        protected override void Startup()
        {
            Settings.Title = "Forecast Inquiry";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }
        public ActionResult Upload()
        {
            // var type = Request.
            string fileName;
            SystemMaster SysMaster = SystemMasterRepository.Instance.Search("COMMON", "UPLOAD_DIR");
            if (SysMaster == null)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "System Master is not found with [COMMON,UPLOAD_DIR]" }));
            }

            if (!Directory.Exists(SysMaster.SYSTEM_VALUE))
            {
                // Directory.CreateDirectory(SysMaster.SYSTEM_VALUE);
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { SysMaster.SYSTEM_VALUE + " file does not exist" }));
            }

            string UploadFolder = SysMaster.SYSTEM_VALUE;

            var file = Request.Files[0];

            fileName = Path.GetFileName(file.FileName);
            var newFileName = Path.GetFileNameWithoutExtension(file.FileName) + "_" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            if (fileName.ToString().ToUpper().Contains(".XLSX").Equals(false))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPASN005E"));
            }

            var path = Path.Combine(UploadFolder, newFileName + ".xlsx");

            file.SaveAs(path);

            return RegisterODB("FR03", LookupRepository.Instance.GetFunctionName("FR03"), "ForecastInquiryUpload", path);
        }


        public ActionResult DownloadTemplate(string type)
        {
            String templateName = "ForecastInquiryUpload.xlsx";
            string fullName = Path.Combine(HostingEnvironment.MapPath("~/Templates/Upload/Forecast"), templateName);
            if (!System.IO.File.Exists(fullName))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { "[" + fullName + "]" }));

            }


            byte[] fileBytes = GetFile(fullName);
            return File(
                fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, templateName);

        }

        public ForecastInquiryController()
        {
            dc.Header.StartRow = 2;
            dc.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "D_ID", ColumnHeader = "D_ID" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "VERS", ColumnHeader = "VERS" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "REV_NO", ColumnHeader = "REV_NO" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "COMP_CD", ColumnHeader = "COMP_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "R_PLANT_CD", ColumnHeader = "R_PLANT_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "DOCK_CD", ColumnHeader = "DOCK_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "SUPPLIER_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "S_PLANT_CD", ColumnHeader = "S_PLANT_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "SHIP_CD", ColumnHeader = "SHIP_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "ORD_TYPE", ColumnHeader = "ORD_TYPE" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "PACK_MONTH", ColumnHeader = "PACK_MONTH" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "CAR_CD", ColumnHeader = "CAR_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "REX_CD", ColumnHeader = "REX_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "SRC", ColumnHeader = "SRC" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "PART_NO", ColumnHeader = "PART_NO" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "ORDER_TYPE", ColumnHeader = "ORDER_TYPE" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "ORDER_LOT_SZ", ColumnHeader = "ORDER_LOT_SZ" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "KANBAN_NUMBER", ColumnHeader = "KANBAN_NUMBER" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "N_VOLUME", ColumnHeader = "N_VOLUME" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 20, ColumnDbField = "N_FREQ", ColumnHeader = "N_FREQ" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 21, ColumnDbField = "AICO_CEPT", ColumnHeader = "AICO_CEPT" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 22, ColumnDbField = "N_1_VOLUME", ColumnHeader = "N_1_VOLUME" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 23, ColumnDbField = "N_1_FREQ", ColumnHeader = "N_1_FREQ" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 24, ColumnDbField = "AICO_CEPT1", ColumnHeader = "AICO_CEPT1" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 25, ColumnDbField = "N_2_VOLUME", ColumnHeader = "N_2_VOLUME" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 26, ColumnDbField = "N_2_FREQ", ColumnHeader = "N_2_FREQ" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 27, ColumnDbField = "AICO_CEPT2", ColumnHeader = "AICO_CEPT2" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 28, ColumnDbField = "N_3_VOLUME", ColumnHeader = "N_3_VOLUME" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 29, ColumnDbField = "N_3_FREQ", ColumnHeader = "N_3_FREQ" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 30, ColumnDbField = "AICO_CEPT3", ColumnHeader = "AICO_CEPT3" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 31, ColumnDbField = "N_D01", ColumnHeader = "N_D01" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 32, ColumnDbField = "N_D02", ColumnHeader = "N_D02" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 33, ColumnDbField = "N_D03", ColumnHeader = "N_D03" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 34, ColumnDbField = "N_D04", ColumnHeader = "N_D04" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 35, ColumnDbField = "N_D05", ColumnHeader = "N_D05" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 36, ColumnDbField = "N_D06", ColumnHeader = "N_D06" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 37, ColumnDbField = "N_D07", ColumnHeader = "N_D07" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 38, ColumnDbField = "N_D08", ColumnHeader = "N_D08" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 39, ColumnDbField = "N_D09", ColumnHeader = "N_D09" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 40, ColumnDbField = "N_D10", ColumnHeader = "N_D10" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 41, ColumnDbField = "N_D11", ColumnHeader = "N_D11" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 42, ColumnDbField = "N_D12", ColumnHeader = "N_D12" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 43, ColumnDbField = "N_D13", ColumnHeader = "N_D13" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 44, ColumnDbField = "N_D14", ColumnHeader = "N_D14" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 45, ColumnDbField = "N_D15", ColumnHeader = "N_D15" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 46, ColumnDbField = "N_D16", ColumnHeader = "N_D16" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 47, ColumnDbField = "N_D17", ColumnHeader = "N_D17" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 48, ColumnDbField = "N_D18", ColumnHeader = "N_D18" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 49, ColumnDbField = "N_D19", ColumnHeader = "N_D19" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 50, ColumnDbField = "N_D20", ColumnHeader = "N_D20" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 51, ColumnDbField = "N_D21", ColumnHeader = "N_D21" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 52, ColumnDbField = "N_D22", ColumnHeader = "N_D22" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 53, ColumnDbField = "N_D23", ColumnHeader = "N_D23" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 54, ColumnDbField = "N_D24", ColumnHeader = "N_D24" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 55, ColumnDbField = "N_D25", ColumnHeader = "N_D25" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 56, ColumnDbField = "N_D26", ColumnHeader = "N_D26" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 57, ColumnDbField = "N_D27", ColumnHeader = "N_D27" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 58, ColumnDbField = "N_D28", ColumnHeader = "N_D28" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 59, ColumnDbField = "N_D29", ColumnHeader = "N_D29" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 60, ColumnDbField = "N_D30", ColumnHeader = "N_D30" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 61, ColumnDbField = "N_D31", ColumnHeader = "N_D31" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 62, ColumnDbField = "N_1_D01", ColumnHeader = "N_1_D01" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 63, ColumnDbField = "N_1_D02", ColumnHeader = "N_1_D02" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 64, ColumnDbField = "N_1_D03", ColumnHeader = "N_1_D03" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 65, ColumnDbField = "N_1_D04", ColumnHeader = "N_1_D04" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 66, ColumnDbField = "N_1_D05", ColumnHeader = "N_1_D05" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 67, ColumnDbField = "N_1_D06", ColumnHeader = "N_1_D06" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 68, ColumnDbField = "N_1_D07", ColumnHeader = "N_1_D07" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 69, ColumnDbField = "N_1_D08", ColumnHeader = "N_1_D08" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 70, ColumnDbField = "N_1_D09", ColumnHeader = "N_1_D09" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 71, ColumnDbField = "N_1_D10", ColumnHeader = "N_1_D10" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 72, ColumnDbField = "N_1_D11", ColumnHeader = "N_1_D11" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 73, ColumnDbField = "N_1_D12", ColumnHeader = "N_1_D12" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 74, ColumnDbField = "N_1_D13", ColumnHeader = "N_1_D13" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 75, ColumnDbField = "N_1_D14", ColumnHeader = "N_1_D14" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 76, ColumnDbField = "N_1_D15", ColumnHeader = "N_1_D15" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 77, ColumnDbField = "N_1_D16", ColumnHeader = "N_1_D16" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 78, ColumnDbField = "N_1_D17", ColumnHeader = "N_1_D17" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 79, ColumnDbField = "N_1_D18", ColumnHeader = "N_1_D18" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 80, ColumnDbField = "N_1_D19", ColumnHeader = "N_1_D19" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 81, ColumnDbField = "N_1_D20", ColumnHeader = "N_1_D20" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 82, ColumnDbField = "N_1_D21", ColumnHeader = "N_1_D21" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 83, ColumnDbField = "N_1_D22", ColumnHeader = "N_1_D22" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 84, ColumnDbField = "N_1_D23", ColumnHeader = "N_1_D23" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 85, ColumnDbField = "N_1_D24", ColumnHeader = "N_1_D24" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 86, ColumnDbField = "N_1_D25", ColumnHeader = "N_1_D25" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 87, ColumnDbField = "N_1_D26", ColumnHeader = "N_1_D26" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 88, ColumnDbField = "N_1_D27", ColumnHeader = "N_1_D27" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 89, ColumnDbField = "N_1_D28", ColumnHeader = "N_1_D28" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 90, ColumnDbField = "N_1_D29", ColumnHeader = "N_1_D29" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 91, ColumnDbField = "N_1_D30", ColumnHeader = "N_1_D30" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 92, ColumnDbField = "N_1_D31", ColumnHeader = "N_1_D31" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 93, ColumnDbField = "SYSTEM_DATE", ColumnHeader = "SYSTEM_DATE" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 94, ColumnDbField = "SERIES", ColumnHeader = "SERIES" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 95, ColumnDbField = "LIFE_CYCLE", ColumnHeader = "LIFE_CYCLE" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 96, ColumnDbField = "B_A_SIGN", ColumnHeader = "B_A_SIGN" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 97, ColumnDbField = "B_A_QUANTITY", ColumnHeader = "B_A_QUANTITY" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 98, ColumnDbField = "R_U_PREVIOUS", ColumnHeader = "R_U_PREVIOUS" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 99, ColumnDbField = "R_U_PRESENT", ColumnHeader = "R_U_PRESENT" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 100, ColumnDbField = "SUPPLIER_NAME", ColumnHeader = "SUPPLIER_NAME" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 101, ColumnDbField = "PART_NAME", ColumnHeader = "PART_NAME" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 102, ColumnDbField = "MANUAL_FLAG", ColumnHeader = "MANUAL_FLAG" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 103, ColumnDbField = "SEND_TO_IPPCS_CV", ColumnHeader = "SEND_TO_IPPCS" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 104, ColumnDbField = "DUMMY", ColumnHeader = "DUMMY" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 105, ColumnDbField = "TERM", ColumnHeader = "TERM" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 106, ColumnDbField = "CREATED_BY", ColumnHeader = "CREATED_BY" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 107, ColumnDbField = "CREATED_DT_STR", ColumnHeader = "CREATED_DT" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 108, ColumnDbField = "CHANGED_BY", ColumnHeader = "CHANGED_BY" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 109, ColumnDbField = "CHANGED_DT_STR", ColumnHeader = "CHANGED_DT" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 110, ColumnDbField = "SUB_SUPPLIER_CD", ColumnHeader = "SUB_SUPPLIER_CD" });
            dc.Detail.Add(new DetailConfig { ColumnNo = 111, ColumnDbField = "SUB_SUPPLIER_PLANT_CD", ColumnHeader = "SUB_SUPPLIER_PLANT_CD" });
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Search(ForecastInquirySearch param)
        {
            // Debug: Log request body to see what properties are being sent
            // string requestBody = "";
            // using (var reader = new System.IO.StreamReader(Request.InputStream))
            // {
            //     Request.InputStream.Position = 0;
            //     requestBody = reader.ReadToEnd();
            // }
            // System.IO.File.WriteAllText(@"C:\temp\forecast_request_debug.txt", requestBody);

            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;
                param.COMPANY_CD = Company;

                bool IsvalidSupplier = true;
                if (IsvalidSupplier == false)
                {
                    IList<ForecastInquiry> Result = new List<ForecastInquiry>();
                    ViewData["Data"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_ForecastInquiryGrid");
                }
                else
                {
                    List<ForecastInquiry> data = ForecastInquiryRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Data"] = data;
                    int count = ForecastInquiryRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;

                    return PartialView("_ForecastInquiryGrid");
                }
            }
            else
            {
                return ShowErrorMessages();

            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        public ActionResult DeleteRow(ForecastInquiry[] objs)
        {
            try
            {
                // Validate each item before deletion
                foreach (var obj in objs)
                {
                    // Check if MANUAL_FLAG = 'N'
                    if (obj.MANUAL_FLAG == "N")
                    {
                        return ShowErrorMessages("Data cannot be deleted because it comes from GTOPAS. Only manually uploaded data can be deleted.\r\n ");
                    }

                    // Check if SEND_TO_IPPCS <> 'N'
                    //if (obj.SEND_TO_IPPCS != "N")
                    //{
                    //    return ShowErrorMessages("Data cannot be deleted because it comes from GTOPAS. Only manually uploaded data can be deleted.\r\n ");
                    //}
                    if (obj.MANUAL_FLAG == "Y" && obj.SEND_TO_IPPCS == "Y")
                    {
                        return ShowErrorMessages("Data cannot be deleted because it has already been sent to IPPCS.\r\n ");
                    }
                    //if (obj.MANUAL_FLAG == "Y" && obj.SEND_TO_IPPCS == null)
                    //{
                    //    return ShowErrorMessages("Data cannot be deleted because it has not been sent to IPPCS (Flag is still NULL).\r\n ");
                    //}
                }

                ForecastInquiryRepository.Instance.DeleteRow(objs);
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Delete data" }));
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(ex.Message);
            }
        }

        public ActionResult Clear()
        {
            return View();
        }

        public ActionResult Download(ForecastInquirySearch param)
        {

            try
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;
                param.COMPANY_CD = Company;

                StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dc);
                dynamic args = new
                {
                    param.SUPPLIER_CD,
                    param.DOCK_CD,
                    param.PART_NO,
                    param.MANUAL_FLAG,
                    param.COMPANY_CD
                };
                IWorkbook wb = download.Download("Download/Forecast/ForecastInquiry/ForecastInquiry.xlsx", "Forecast/ForecastInquiry/Search", true, args);
                return CreateResponse(wb, string.Format("ForecastInquiry_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
            }
            catch (Exception ex)
            {

                return ShowErrorMessages(ex.Message);
            }
        }

        public ActionResult DownloadCheck(string Param)
        {
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;
            string COMPANY_CD = "";

            if (!UserName.Contains("admin") && Company != "1000")
            {
                COMPANY_CD = Company;
            }

            StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dc);
            dynamic args = new
            {
                DATA = Param
            };
            IWorkbook wb = download.Download("Download/Forecast/ForecastInquiry/ForecastInquiry.xlsx", "Forecast/ForecastInquiry/SearchCheck", false, args);
            return CreateResponse(wb, string.Format("ForecastInquiry_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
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
    }
}