using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Helpers;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.Ordering.ServicePartOrder;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Hosting;
using System.Web.Mvc;
using Telerik.Reporting;
using Telerik.Reporting.Processing;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.Ordering
{
    [RoutePrefix("Ordering/ServicePartOrder")]
    [Route("{action=index}")]
    public class ServicePartOrderController : BaseController
    {

        public const String _ServicePartOrder = "/Ordering/ServicePartOrder/";
        public const String _Search = _ServicePartOrder + "Search";
        public const String _Download = _ServicePartOrder + "Download";
        public const String _DownloadTxt = _ServicePartOrder + "DownloadTxt";
        public const String _DownloadCheck = _ServicePartOrder + "DownloadCheck";
        public const String _Clear = _ServicePartOrder + "Clear";
        public const String _GetMessage = _ServicePartOrder + "GetMessage";
        public const string _Delete = _ServicePartOrder + "Delete";
        public const String _SaveAdd = _ServicePartOrder + "SaveAdd";
        public const string _SaveEdit = _ServicePartOrder + "SaveEdit";

        private DownloadConfig dcHeader = new DownloadConfig();
        private DownloadConfig dcDetail = new DownloadConfig();
        protected override void Startup()
        {
            Settings.Title = "Service Part Order Inquiry";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        public ServicePartOrderController()
        {
            dcHeader.Header.StartRow = 2;
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "SEQ_NO", ColumnHeader = "No" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "Supplier Code" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "SUB_SUPP_CD", ColumnHeader = "Sub Supplier Code" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "SUPPLIER_NAME", ColumnHeader = "Supplier Name" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "PO_NO", ColumnHeader = "PO No" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "MANIFEST_NO", ColumnHeader = "Manifest No" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "DOCK_CD", ColumnHeader = "Dock Code" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "ORDER_TYPE", ColumnHeader = "Order Type" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "ORDER_QTY", ColumnHeader = "Order Qty" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "DELIVERY_QTY", ColumnHeader = "Delivery Qty" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "RECEIVED_QTY", ColumnHeader = "Received Qty" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "CANCEL_QTY", ColumnHeader = "Cancel Qty" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "REMAIN_QTY", ColumnHeader = "Remain Qty" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "PO_DT", ColumnHeader = "Order Date" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "DELIVERY_DT", ColumnHeader = "ETD Date Ori" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "RECEIVED_DT", ColumnHeader = "Received Complete Date" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "STATUS", ColumnHeader = "Status" });

            dcDetail.Header.StartRow = 2;
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "SEQ_NO", ColumnHeader = "No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "Supplier" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "SUB_SUPP_CD", ColumnHeader = "Sub Supplier" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "PO_NO", ColumnHeader = "Po No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "MANIFEST_NO", ColumnHeader = "Manifest No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "MANIFEST_ITEM", ColumnHeader = "Manifest Item No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "PART_NO", ColumnHeader = "Part No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "PART_NAME", ColumnHeader = "Part Name" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "DOCK_CD", ColumnHeader = "Dock" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "ORDER_TYPE", ColumnHeader = "Order Type" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "PO_DT", ColumnHeader = "Order Date" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "DELIVERY_DT", ColumnHeader = "ETD (Ori)" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "ORDER_QTY", ColumnHeader = "Order Qty" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "CANCEL_QTY", ColumnHeader = "Cancel Qty" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "REMAIN_QTY", ColumnHeader = "Remain Qty" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "SUB_MANIFEST_NO", ColumnHeader = "Sub Manifest No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "ASN_NO", ColumnHeader = "ASN No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "CASE_NO", ColumnHeader = "Case No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "DELIVERY_QTY", ColumnHeader = "Delivery Qty" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 20, ColumnDbField = "PALLETIZE_CD", ColumnHeader = "Palletize Code" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 21, ColumnDbField = "DELIVERY_DT_ACTUAL", ColumnHeader = "Received Date" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 22, ColumnDbField = "CANCEL_DT", ColumnHeader = "Cancel Date" });
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult Search(ServicePartOrderSearch param)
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

                string IsOrderDateInRange = ServicePartOrderRepository.Instance.IsOrderDateInRange(param);

                if (!string.IsNullOrEmpty(IsOrderDateInRange))
                {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { IsOrderDateInRange }));
                }

                string IsReceiveDateInRange = ServicePartOrderRepository.Instance.IsReceiveDateInRange(param);

                if (!string.IsNullOrEmpty(IsReceiveDateInRange))
                {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { IsReceiveDateInRange }));
                }


                bool IsvalidSupplier = true; //InvoiceCreationRepository.Instance.ValidateSupplierCd(param.Supplier, SuppCdFilter);
                if (IsvalidSupplier == false)
                {
                    IList<ServicePartOrder> Result = new List<ServicePartOrder>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_ServicePartOrderGrid");
                }
                else
                {
                    //List<ServicePartOrder> data = ServicePartOrderRepository.Instance.Search(param, ((page - 1) * pageSize), pageSize).ToList();
                    List<ServicePartOrder> data = ServicePartOrderRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = ServicePartOrderRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;
                    //Session["Header"] = ViewData["Header"];
                    //Session["Paging"] = ViewData["Paging"];

                    return PartialView("_ServicePartOrderGrid");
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

        public ActionResult Download(ServicePartOrderSearch param)
        {

            try
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;
                if (!UserName.Contains("admin") && Company != "1000")
                {
                    param.COMPANY_CD = Company;
                }
                if (param.SearchType == "H")
                {
                    StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcHeader);
                    dynamic args = new
                    {
                        param.SUPPLIER_CD,
                        param.SUB_SUPPLIER_CD,
                        param.DOCK_CD,
                        param.ORDER_TYPE,
                        param.MANIFEST_NO,
                        param.ORDER_DT_FR,
                        param.ORDER_DT_TO,
                        param.RECEIVED_DT_FR,
                        param.RECEIVED_DT_TO,
                        param.PO_NO,
                        param.COMPANY_CD,
                        param.STATUS,
                        param.REMAIN_ORDER
                    };
                    IWorkbook wb = download.Download("Download/Ordering/ServicePartOrder/ServicePartOrder_Header.xlsx", "Ordering/ServicePartOrder/SearchHeaderDownload", true, args);
                    return CreateResponse(wb, string.Format("ServicePartOrder_Header_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
                }
                else
                {
                    StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcDetail);
                    dynamic args = new
                    {
                        param.SUPPLIER_CD,
                        param.SUB_SUPPLIER_CD,
                        param.DOCK_CD,
                        param.ORDER_TYPE,
                        param.MANIFEST_NO,
                        param.PART_NO,
                        param.ORDER_DT_FR,
                        param.ORDER_DT_TO,
                        param.RECEIVED_DT_FR,
                        param.RECEIVED_DT_TO,
                        param.COMPANY_CD,
                        param.PO_NO,
                        param.REMAIN_ORDER

                    };
                    IWorkbook wb = download.Download("Download/Ordering/ServicePartOrder/ServicePartOrder_Detail.xlsx", "Ordering/ServicePartOrder/SearchDetailDownload", true, args);
                    return CreateResponse(wb, string.Format("ServicePartOrder_Detail_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));

                }
            }
            catch (Exception ex)
            {

                return ShowErrorMessages(ex.Message);
            }
        }

        public ActionResult DownloadCheck(string Param, string SearchType)
        {
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;
            string COMPANY_CD = "";

            if (!UserName.Contains("admin") && Company != "1000")
            {
                COMPANY_CD = Company;
            }

            if (SearchType == "H")
            {
                StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcHeader);
                dynamic args = new
                {
                    DATA = Param
                };
                IWorkbook wb = download.Download("Download/Ordering/ServicePartOrder/ServicePartOrder_Header.xlsx", "Ordering/ServicePartOrder/SearchHeaderCheck", false, args);
                return CreateResponse(wb, string.Format("ServicePartOrder_Header_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
            }
            else
            {
                StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcDetail);
                dynamic args = new
                {
                    DATA = Param
                };
                IWorkbook wb = download.Download("Download/Ordering/ServicePartOrder/ServicePartOrder_Detail.xlsx", "Ordering/ServicePartOrder/SearchDetailCheck", false, args);
                return CreateResponse(wb, string.Format("ServicePartOrder_Detail_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
            }
        }

        public async Task<ActionResult> DownloadTxt(string ManifestNo, string poNumber, string PoDate, string SuppCd, string SuppPlantCd)
        {
            string pathtxt = HostingEnvironment.MapPath("~/Templates");
            string pathpdf = HostingEnvironment.MapPath("~/Report");
            string fullPathPdf = Path.Combine(pathpdf, "Kanban.trdp");

            if (string.IsNullOrEmpty(ManifestNo))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD002E", new object[] { "MANIFEST_NO" }));
            }

            if (string.IsNullOrEmpty(ManifestNo))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD002E", new object[] { "PO_NO" }));
            }

            PoDate = DateTime.Parse(PoDate).ToString("yyyyMMdd");
            var rows = ServicePartOrderRepository.Instance.DownloadSPEXDailyOrderRAWData(ManifestNo, PoDate, SuppCd.Split('-')[0], SuppCd.Split('-')[1]);

            if (!rows.Any())
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD003E", new object[] { "MANIFEST_NO", "Service Part Order" }));
            }

            if (!System.IO.File.Exists(fullPathPdf))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { fullPathPdf }));
            }

            try
            {
                var modifiedStream = new MemoryStream();

                string tab = "";
                StringBuilder str = new StringBuilder();

                string[] columns;
                foreach (SPEXDailyOrderRAWData r in rows)
                {
                    tab = "";
                    columns = r.DATA.Split('|');
                    for (int j = 0; j < columns.Length; j++)
                    {
                        str.Append(tab + (columns[j] == null ? "" : columns[j].ToString().TrimEnd()));

                        if (r.LVL > 1)
                        {
                            tab = "\t";
                        }
                        else
                        {
                            tab = "|";
                        }
                    }

                    str.AppendLine();
                }

                IDictionary<string, object> reportParameters = new Dictionary<string, object>
                {
                    { "MANIFESTNO", ManifestNo },
                    { "PONO", poNumber }
                };

                ReportSource rpt = ReportUtil.CreateReport(Server.MapPath("~/Report/Kanban.trdp"), "Sp_OD06_GenerateKanbanReport", null, reportParameters);

                ReportProcessor reportProcess = new ReportProcessor();
                RenderingResult result = reportProcess.RenderReport("pdf", rpt, null);

                if (result.DocumentBytes == null)
                {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "Detail data PO_NO and MANIFEST_NO not found" }));
                }

                using (var writer = new StreamWriter(modifiedStream, Encoding.UTF8, 1024, true))
                {
                    await writer.WriteAsync(str.ToString());
                    await writer.FlushAsync();
                    modifiedStream.Seek(0, SeekOrigin.Begin);
                }

                var zipMemoryStream = new MemoryStream();
                using (var archive = new ZipArchive(zipMemoryStream, ZipArchiveMode.Create, true))
                {
                    var entry = archive.CreateEntry(string.Format("ServicePartOrder_{0:yyyyMMddHHmmss}.txt", DateTime.Now));
                    using (var entryStream = entry.Open())
                    {
                        await modifiedStream.CopyToAsync(entryStream);
                    }

                    var entry2 = archive.CreateEntry(string.Format("KanbanReport_{0:yyyyMMddHHmmss}.pdf", DateTime.Now));
                    using (Stream entryStream = entry2.Open())
                    {
                        entryStream.Write(result.DocumentBytes, 0, result.DocumentBytes.Length);
                    }
                }

                zipMemoryStream.Seek(0, SeekOrigin.Begin);

                Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                Response.AppendHeader("Content-Disposition", $"attachment; filename={string.Format("ServicePartOrder_{0}.zip", ManifestNo)}");
                var zipContentType = "application/zip";
                return new FileStreamResult(zipMemoryStream, zipContentType);
            }
            finally
            {

            }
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
    }
}