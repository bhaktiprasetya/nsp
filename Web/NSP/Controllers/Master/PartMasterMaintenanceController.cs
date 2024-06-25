using NPOI.POIFS.Crypt.Dsig;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Helpers;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Master.PartMasterMaintenance;
using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.ServiceModel.Channels;
using System.Web;
using System.Web.Mvc;
using System.Windows.Forms;
using Telerik.Reporting;
using Telerik.Reporting.Processing;
using Toyota.Common;
using Toyota.Common.Credential;
using System.Web.Hosting;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using static Org.BouncyCastle.Math.EC.ECCurve;
using iTextSharp.text.pdf.parser;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Toyota.Common.Download;
using NSP.Models.Ordering.ServicePartOrder;
using System.Runtime.Remoting.Contexts;
using NPOI.SS.Formula.Functions;
using NSP.Models.ASN.DeliveryNoteCreation;

namespace NSP.Controllers.Master
{
    [RoutePrefix("Master/PartMasterMaintenance")]
    [Route("{action=index}")]
    public class PartMasterMaintenanceController : BaseController
    {

        public const String _PartMasterMaintenance = "/Master/PartMasterMaintenance/";
        public const String _Search = _PartMasterMaintenance + "Search";
        public const String _SearchUpload = _PartMasterMaintenance + "SearchUpload";
        public const String _Clear = _PartMasterMaintenance + "Clear";
        public const String _SaveAdd = _PartMasterMaintenance + "SaveAdd";
        public const String _SaveEdit = _PartMasterMaintenance + "SaveEdit";
        public const String _SaveEditUpload = _PartMasterMaintenance + "SaveEditUpload";
        public const String _Save = _PartMasterMaintenance + "Save";
        public const String _Delete = _PartMasterMaintenance + "Delete";
        public const String _Generate = _PartMasterMaintenance + "Generate";
        public const String _Download = _PartMasterMaintenance + "Download";
        public const String _DownloadTemplate = _PartMasterMaintenance + "DownloadTemplate";
        public const String _DownloadCheck = _PartMasterMaintenance + "DownloadCheck";
        public const String _Upload = _PartMasterMaintenance + "Upload";
        public const String _Submit = _PartMasterMaintenance + "Submit";
        public const String _DownloadTemplateUpload = _PartMasterMaintenance + "DownloadUploadTemplate";
        public const String _DownloadCheckUpload = _PartMasterMaintenance + "DownloadUploadCheck";


        private DownloadConfig dcSetting = new DownloadConfig();
        private DownloadConfig dcSettingUpload = new DownloadConfig();

        private void Initialize()
        {
            Settings.Title = "Part Master Maintenance";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }
        protected override void Startup()
        {
            Initialize();
        }

        public PartMasterMaintenanceController()
        {
            dcSetting.Header.StartRow = 2;
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "PART_NO", ColumnHeader = "Part No" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "PART_NAME", ColumnHeader = "Part Name" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "COO", ColumnHeader = "COO" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "Supplier Cd" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "GT_SUPPLIER_CD", ColumnHeader = "GT Supplier Cd" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "SUB_SUPPLIER_CD", ColumnHeader = "Sub Supplier Cd" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "RE_EXPORT_CD", ColumnHeader = "Re Export Code" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "CAR_FAMILY_CD", ColumnHeader = "Car Family Code" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "VALID_FROM", ColumnHeader = "Valid From" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "VALID_TO", ColumnHeader = "Valid To" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "PCK_TYPE", ColumnHeader = "Pack Type" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "KANBAN_QTY", ColumnHeader = "Kanban Qty" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "KANBAN_NO", ColumnHeader = "Kanban No" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "LOCATION_GROUP_CD", ColumnHeader = "Lock Code" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "PALLETIZE_CD", ColumnHeader = "Palletize Code" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "DOCK_CD", ColumnHeader = "Dock Code" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "DG_FLAG", ColumnHeader = "DG Flag" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "SYNC_DATE", ColumnHeader = "Sync Date" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "MAINTAIN_STS", ColumnHeader = "Maintain Status" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 20, ColumnDbField = "SEND_TO_IFAST_FLAG", ColumnHeader = "Send To IFAST Flag" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 21, ColumnDbField = "SEND_TO_IFAST_DT", ColumnHeader = "Send To IFAST Date" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 22, ColumnDbField = "SEND_TO_IPPCS_FLAG", ColumnHeader = "Send To IPPCS Flag" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 23, ColumnDbField = "SEND_TO_IPPCS_DT", ColumnHeader = "Send To IPPCS Date" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 24, ColumnDbField = "SEND_TO_SPEX_FLAG", ColumnHeader = "Send To Spex Flag" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 25, ColumnDbField = "SEND_TO_SPEX_DT", ColumnHeader = "Send To Spex Date" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 26, ColumnDbField = "CHANGED_BY", ColumnHeader = "Changed By" });
            dcSetting.Detail.Add(new DetailConfig { ColumnNo = 27, ColumnDbField = "CHANGED_DT", ColumnHeader = "Changed Date" });

            dcSettingUpload.Header.StartRow = 2;
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "PART_NO", ColumnHeader = "Part No" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "PART_NAME", ColumnHeader = "Part Name" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "COO", ColumnHeader = "COO" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "Supplier Cd" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "SUPPLIER_PLANT_CD", ColumnHeader = "Supplier Plant" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "SUB_SUPPLIER_CD", ColumnHeader = "Sub Supplier Cd" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "SUB_SUPPLIER_PLANT_CD", ColumnHeader = "Sub Supplier Plant Code" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "KANBAN_QTY", ColumnHeader = "Kanban Qty" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "KANBAN_NO", ColumnHeader = "Kanban No" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "LOCATION_GROUP_CD", ColumnHeader = "Lock Code" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "PALLETIZE_CD", ColumnHeader = "Palletize Code" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "DOCK_CD", ColumnHeader = "Dock Code" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "PCK_TYPE", ColumnHeader = "Pack Type" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "DG_FLAG", ColumnHeader = "DG Flag" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "SYNC_DATE", ColumnHeader = "Sync Date" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "VALID_FROM", ColumnHeader = "Valid From" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "VALID_TO", ColumnHeader = "Valid To" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "CHANGED_DT", ColumnHeader = "Changed Date" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "MAINTAIN_STS", ColumnHeader = "Maintain Status" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 20, ColumnDbField = "CHANGED_BY", ColumnHeader = "Changed By" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 21, ColumnDbField = "SEND_TO_IFAST_FLAG", ColumnHeader = "Send To IFAST Flag" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 22, ColumnDbField = "SEND_TO_IFAST_DT", ColumnHeader = "Send To IFAST Date" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 23, ColumnDbField = "SEND_TO_IPPCS_FLAG", ColumnHeader = "Send To IPPCS Flag" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 24, ColumnDbField = "SEND_TO_IPPCS_DT", ColumnHeader = "Send To IPPCS Date" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 25, ColumnDbField = "SEND_TO_SPEX_FLAG", ColumnHeader = "Send To Spex Flag" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 26, ColumnDbField = "SEND_TO_SPEX_DT", ColumnHeader = "Send To Spex Date" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 27, ColumnDbField = "RE_EXPORT_CD", ColumnHeader = "Re Export Code" });
            dcSettingUpload.Detail.Add(new DetailConfig { ColumnNo = 28, ColumnDbField = "CAR_FAMILY_CD", ColumnHeader = "Car Family Code" });
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult Search(PartMasterMaintenanceSearch param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;

            if (ModelState.IsValid)
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;


                if (!UserName.Contains("admin") && Company != "1000")
                {
                    param.COMPANY_CD = Company;
                }

                bool IsvalidSupplier = true; //InvoiceCreationRepository.Instance.ValidateSupplierCd(param.Supplier, SuppCdFilter);
                if (IsvalidSupplier == false)
                {
                    IList<PartMasterMaintenance> Result = new List<PartMasterMaintenance>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_PartMasterMaintenanceGrid");
                }
                else
                {
                    if (param.VALID_FROM != null)
                    {
                        string[] ValidDtFrTo = param.VALID_FROM.Split(new[] { "to" }, StringSplitOptions.None)
                       .Select(value => value.Trim())
                       .ToArray();
                        param.VALID_FROM_FR = ValidDtFrTo[0];
                        param.VALID_FROM_TO = ValidDtFrTo[1];
                    }

                    if (param._CHANGED_DT != null)
                    {
                        string[] CreatedDtFtTo = param._CHANGED_DT.Split(new[] { "to" }, StringSplitOptions.None)
                      .Select(value => value.Trim())
                      .ToArray();
                        param.CHANGED_DT_FR = CreatedDtFtTo[0];
                        param.CHANGED_DT_TO = CreatedDtFtTo[1];
                    }
                    if (!string.IsNullOrEmpty(param.SYNC_DATE))
                    {
                        string[] SyncDtFtTo = param.SYNC_DATE.Split(new[] { "to" }, StringSplitOptions.None)
                      .Select(value => value.Trim())
                      .ToArray();
                        param.START_SYNC_DT = SyncDtFtTo[0];
                        param.END_SYNC_DT = SyncDtFtTo[1];
                    }
                    if (!string.IsNullOrEmpty(param.SEND_DATE))
                    {
                        string[] dateRange = param.SEND_DATE.Split(new[] { "to" }, StringSplitOptions.None)
                       .Select(value => value.Trim())
                       .ToArray();
                        param.START_SEND_TO_IFAST_DT = dateRange[0];
                        param.END_SEND_TO_IFAST_DT = dateRange[1];
                        param.START_SEND_TO_IPPCS_DT = dateRange[0];
                        param.END_SEND_TO_IPPCS_DT = dateRange[1];
                        param.START_SEND_TO_SPEX_DT = dateRange[0];
                        param.END_SEND_TO_SPEX_DT = dateRange[1];
                    }
                    System.Diagnostics.Debug.WriteLine("START_SEND_TO_SPEX_DT: " + param.START_SEND_TO_SPEX_DT);
                    System.Diagnostics.Debug.WriteLine("END_SEND_TO_SPEX_DT: " + param.END_SEND_TO_SPEX_DT);
                    System.Diagnostics.Debug.WriteLine("START_SEND_TO_IFAST_DT: " + param.START_SEND_TO_IFAST_DT);
                    System.Diagnostics.Debug.WriteLine("END_SEND_TO_IFAST_DT: " + param.END_SEND_TO_IFAST_DT);
                    System.Diagnostics.Debug.WriteLine("START_SEND_TO_IPPCS_DT: " + param.START_SEND_TO_IPPCS_DT);
                    System.Diagnostics.Debug.WriteLine("END_SEND_TO_IPPCS_DT: " + param.END_SEND_TO_IPPCS_DT);

                    List<PartMasterMaintenance> data = PartMasterMaintenanceRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = PartMasterMaintenanceRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;

                    return PartialView("_PartMasterMaintenanceGrid");
                }
            }
            else
            {
                return ShowErrorMessages();

            }
        }

        public ActionResult Clear()
        {
            return View();
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        public ActionResult Delete(PartMasterMaintenance[] objs)
        {
            try
            {
                PartMasterMaintenanceRepository.Instance.Delete(objs);
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Delete data" }));
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(ex.Message);
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SaveAdd(PartMasterMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    obj.SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Trim();


                    string result = PartMasterMaintenanceRepository.Instance.SaveAdd(obj, GetCurrentUsername());
                    if (result == "SUCCESS")
                    {
                        return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));
                    }
                    else
                    {
                        return ShowErrorMessages(result);
                    }

                }
                catch (Exception ex)
                {

                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
                }

            }
            else
            {
                return ShowErrorMessages();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SaveEdit(PartMasterMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    obj.SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Trim();
                    obj.SUPPLIER_CD = obj.SUPPLIER_CD.Trim();
                    obj.PART_NO = obj.PART_NO.Trim();
                    obj.DOCK_CD = obj.DOCK_CD.Trim();


                    int result = PartMasterMaintenanceRepository.Instance.SaveEdit(obj, GetCurrentUsername());
                    return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));

                }
                catch (Exception ex)
                {

                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
                }

            }
            else
            {
                return ShowErrorMessages();
            }
        }

        public ActionResult DownloadTemplate(string type)
        {
            String templateName = "Part Master Maintenance Template.xlsx";
            string fullName = System.IO.Path.Combine(HostingEnvironment.MapPath("~/Templates/Upload/Master"), templateName);
            if (!System.IO.File.Exists(fullName))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { "[" + fullName + "]" }));

            }


            byte[] fileBytes = GetFile(fullName);
            return File(
            fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, templateName);
        }

        public ActionResult Download(PartMasterMaintenanceSearch param)
        {

            try
            {
                dynamic args = GetParam(param);

                StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcSetting);
                IWorkbook wb = download.Download("Download/Master/PartMasterMaintenance/PartMasterMaintenanceDownload_Template.xlsx", "Master/PartMasterMaintenance/Search", true, args);
                return CreateResponse(wb, string.Format("PartMasterMaintenanceDownload_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
            }
            catch (Exception ex)
            {

                return ShowErrorMessages(ex.Message);
            }
        }

        private dynamic GetParam(PartMasterMaintenanceSearch param)
        {
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;
            if (!UserName.Contains("admin") && Company != "1000")
            {
                param.COMPANY_CD = Company;
            }
            string GT_SUPPLIER_CD = "";
            string GT_SUPPLIER_PLANT_CD = "";
            string SUPPLIER_CD = "";
            string SUPPLIER_PLANT_CD = "";
            string SUB_SUPPLIER_CD = ""; // Default to null
            string SUB_SUPPLIER_PLANT_CD = ""; // Default to null

            if (param.GT_SUPPLIER_CD != null && param.GT_SUPPLIER_CD != "")
            {
                GT_SUPPLIER_CD = param.GT_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                GT_SUPPLIER_PLANT_CD = param.GT_SUPPLIER_CD.Substring(5).Replace("-", "");
            }

            if (param.SUPPLIER_CD != null && param.SUPPLIER_CD != "")
            {
                SUPPLIER_CD = param.SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                SUPPLIER_PLANT_CD = param.SUPPLIER_CD.Substring(5).Replace("-", "");
            }

            if (param.SUB_SUPPLIER_CD != null && param.SUB_SUPPLIER_CD != "")
            {
                SUB_SUPPLIER_CD = param.SUB_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                SUB_SUPPLIER_PLANT_CD = param.SUB_SUPPLIER_CD.Substring(5).Replace("-", "");
            }

            if (param.VALID_FROM != null)
            {
                string[] ValidDtFrTo = param.VALID_FROM.Split(new[] { "to" }, StringSplitOptions.None)
               .Select(value => value.Trim())
               .ToArray();
                param.VALID_FROM_FR = ValidDtFrTo[0];
                param.VALID_FROM_TO = ValidDtFrTo[1];
            }

            if (param._CHANGED_DT != null)
            {
                string[] CreatedDtFtTo = param._CHANGED_DT.Split(new[] { "to" }, StringSplitOptions.None)
              .Select(value => value.Trim())
              .ToArray();
                param.CHANGED_DT_FR = CreatedDtFtTo[0];
                param.CHANGED_DT_TO = CreatedDtFtTo[1];
            }
            if (!string.IsNullOrEmpty(param.SYNC_DATE))
            {
                string[] SyncDtFtTo = param.SYNC_DATE.Split(new[] { "to" }, StringSplitOptions.None)
              .Select(value => value.Trim())
              .ToArray();
                param.START_SYNC_DT = SyncDtFtTo[0];
                param.END_SYNC_DT = SyncDtFtTo[1];
            }
            if (!string.IsNullOrEmpty(param.SEND_DATE))
            {
                string[] dateRange = param.SEND_DATE.Split(new[] { "to" }, StringSplitOptions.None)
               .Select(value => value.Trim())
               .ToArray();
                param.START_SEND_TO_SPEX_DT = dateRange[0];
                param.END_SEND_TO_SPEX_DT = dateRange[1];
                param.START_SEND_TO_IFAST_DT = dateRange[0];
                param.END_SEND_TO_IFAST_DT = dateRange[1];
                param.START_SEND_TO_IPPCS_DT = dateRange[0];
                param.END_SEND_TO_IPPCS_DT = dateRange[1];
            }
            dynamic args = new
            {
                CHANGED_DT_FR = param.CHANGED_DT_FR,
                CHANGED_DT_TO = param.CHANGED_DT_TO,
                VALID_DT_FROM = param.VALID_FROM_FR,
                VALID_DT_TO = param.VALID_FROM_TO,
                PALLETIZE_CD = param.PALLETIZE_CD,
                MAINTAIN_STS = param.MAINTAIN_STS,
                LOCATION_GRP_CD = "%" + param.LOCATION_GROUP_CD + "%",
                PART_NAME = "%" + param.PART_NAME + "%",
                PART_NO = "%" + param.PART_NO + "%",
                SUPPLIER_CD = SUPPLIER_CD,
                SUPPLIER_PLANT_CD = SUPPLIER_PLANT_CD,
                SUB_SUPPLIER_CD = SUB_SUPPLIER_CD,
                SUB_SUPPLIER_PLANT_CD = SUB_SUPPLIER_PLANT_CD,
                GT_SUPPLIER_CD = GT_SUPPLIER_CD,
                GT_SUPPLIER_PLANT_CD = GT_SUPPLIER_PLANT_CD,
                CHANGED_BY = "%" + param.CHANGE_BY + "%",
                SEND_DT = param.SEND_DATE,
                param.START_SEND_TO_IPPCS_DT,
                param.END_SEND_TO_IPPCS_DT,
                param.START_SEND_TO_IFAST_DT,
                param.END_SEND_TO_IFAST_DT,
                param.START_SEND_TO_SPEX_DT,
                param.END_SEND_TO_SPEX_DT,
                param.START_SYNC_DT, // New start date parameter
                param.END_SYNC_DT // New end date parameter
            };
            return args;
        }

        public ActionResult DownloadUploadTemplate(PartMasterMaintenanceSearch param)
        {

            try
            {
                dynamic args = GetParam(param);

                StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcSettingUpload);
                IWorkbook wb = download.Download("Download/Master/PartMasterMaintenance/PartMasterMaintenanceDownloadUpload_Template.xlsx", "Master/PartMasterMaintenance/SearchNewUpload", true, args);
                return CreateResponse(wb, string.Format("PartMasterMaintenanceTemplate_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
            }
            catch (Exception ex)
            {

                return ShowErrorMessages(ex.Message);
            }
        }

        public ActionResult DownloadCheck(string Param, string SearchType)
        {
            StreamingXlsxDownloadProcessor download;
            dynamic args;
            GetDownloadCheckParam(Param, out args);

            download = new StreamingXlsxDownloadProcessor(dcSetting);

            IWorkbook wb = download.Download("Download/Master/PartMasterMaintenance/PartMasterMaintenanceDownload_Template.xlsx", "Master/PartMasterMaintenance/SearchCheck", false, args);
            return CreateResponse(wb, string.Format("PartMasterMaintenance_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));

        }

        public ActionResult DownloadUploadCheck(string Param, string SearchType)
        {
            StreamingXlsxDownloadProcessor download;
            dynamic args;
            GetDownloadCheckParam(Param, out args);

            download = new StreamingXlsxDownloadProcessor(dcSettingUpload);

            IWorkbook wb = download.Download("Download/Master/PartMasterMaintenance/PartMasterMaintenanceDownloadUpload_Template.xlsx", "Master/PartMasterMaintenance/SearchNewUploadCheck", false, args);
            return CreateResponse(wb, string.Format("PartMasterMaintenance_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));

        }

        private void GetDownloadCheckParam(string Param, out dynamic args)
        {
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;
            string COMPANY_CD = "";

            if (!UserName.Contains("admin") && Company != "1000")
            {
                COMPANY_CD = Company;
            }


            args = new
            {
                DATA = Param
            };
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

            fileName = System.IO.Path.GetFileName(file.FileName);
            var newFileName = System.IO.Path.GetFileNameWithoutExtension(file.FileName) + "_" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            if (fileName.ToString().ToUpper().Contains(".XLSX").Equals(false))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPASN005E"));
            }

            var path = System.IO.Path.Combine(UploadFolder, newFileName + ".xlsx");

            file.SaveAs(path);

            return RegisterODB("MD03", LookupRepository.Instance.GetFunctionName("MD03"), "PartMasterMaintenanceUpload", path);
        }


        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult Submit()
        {

            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;


            //if (!UserName.Contains("admin") && Company != "1000")
            //{
            //    param.COMPANY_CD = Company;
            //}

            string result = PartMasterMaintenanceRepository.Instance.Submit(null, UserName);
            if (result == "SUCCESS")
            {
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Submit data" }));
            }
            else
            {
                return ShowErrorMessages(result);
            }
        }

        public ActionResult UploadData()
        {
            Initialize();
            Settings.Title = "Part Master Maintenance/Upload";
            return View("PartMasterMaintenanceUpload");
        }

        public ActionResult CancelUploadData()
        {
            Initialize();
            Settings.Title = "Part Master Maintenance";
            return View("PartMasterMaintenance");
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SearchUpload(PartMasterMaintenanceSearch param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;

            if (ModelState.IsValid)
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;


                if (!UserName.Contains("admin") && Company != "1000")
                {
                    param.COMPANY_CD = Company;
                }

                bool IsvalidSupplier = true; //InvoiceCreationRepository.Instance.ValidateSupplierCd(param.Supplier, SuppCdFilter);
                if (IsvalidSupplier == false)
                {
                    IList<PartMasterMaintenance> Result = new List<PartMasterMaintenance>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_PartMasterMaintenanceGrid");
                }
                else
                {
                    List<PartMasterMaintenanceUpload> data = PartMasterMaintenanceRepository.Instance.SearchUpload(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = PartMasterMaintenanceRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;

                    return PartialView("_PartMasterMaintenanceUploadGrid");
                }
            }
            else
            {
                return ShowErrorMessages();

            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SaveEditUpload(PartMasterMaintenanceUpload obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    obj.SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Trim();
                    obj.SUPPLIER_CD = obj.SUPPLIER_CD.Trim();
                    obj.PART_NO = obj.PART_NO.Trim();
                    obj.DOCK_CD = obj.DOCK_CD.Trim();


                    int result = PartMasterMaintenanceRepository.Instance.SaveEditUpload(obj, GetCurrentUsername());
                    return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));

                }
                catch (Exception ex)
                {

                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
                }

            }
            else
            {
                return ShowErrorMessages();
            }
        }
    }

    
}