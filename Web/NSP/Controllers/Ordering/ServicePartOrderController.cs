using iTextSharp.text.pdf;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Helpers;
using NSP.Common.Validation;
using NSP.Commons.Helpers;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.Ordering.ServicePartOrder;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Forms;
using TDKUtility;
using Telerik.Reporting;
using Telerik.Reporting.Processing;
using Toyota.Common.Credential;
using Toyota.Common.Download;
using Toyota.Common.Web.Platform;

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

        public ServicePartOrderController () {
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
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "REMAIN_QTY", ColumnHeader = "Remain Qty" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "PO_DT", ColumnHeader = "Order Date" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "DELIVERY_DT", ColumnHeader = "ETD Date Ori" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "DELIVERY_DT_ACTUAL", ColumnHeader = "Received Complete Date" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "STATUS", ColumnHeader = "Status" });

            dcDetail.Header.StartRow = 2;
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "SEQ_NO", ColumnHeader = "No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "Supplier" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "SUB_SUPP_CD", ColumnHeader = "Sub Supplier" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "PO_NO", ColumnHeader = "Po No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "MANIFEST_NO", ColumnHeader = "Manifest No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "MANIFEST_ITEM", ColumnHeader = "Item No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "PART_NO", ColumnHeader = "Part No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "PART_NAME", ColumnHeader = "Part Name" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "DOCK_CD", ColumnHeader = "Dock" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "ORDER_TYPE", ColumnHeader = "Order Type" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "ORDER_QTY", ColumnHeader = "Order Qty" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "DELIVERY_QTY", ColumnHeader = "Delivery Qty" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "REMAIN_QTY", ColumnHeader = "Remian Qty" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "SUB_MANIFEST_NO", ColumnHeader = "Sub Manifest No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "ASN_NO", ColumnHeader = "ASN No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "CASE_NO", ColumnHeader = "Case No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "PALLETIZE_CD", ColumnHeader = "Palletize Code" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "DELIVERY_DT", ColumnHeader = "Delivery Date" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "RECEIVED_DT", ColumnHeader = "Received Date" });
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
                        param.PO_NO,
                        param.COMPANY_CD,
                        param.STATUS
                    };
                    IWorkbook wb = download.Download("Download/Ordering/ServicePartOrder/ServicePartOrder_Header.xlsx", "Ordering/ServicePartOrder/SearchHeader", true, args);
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
                        param.COMPANY_CD,
                        param.PO_NO

                    };
                    IWorkbook wb = download.Download("Download/Ordering/ServicePartOrder/ServicePartOrder_Detail.xlsx", "Ordering/ServicePartOrder/SearchDetail", true, args);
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

        public async Task<ActionResult> DownloadTxt(string ManifestNo,string poNumber)
        {
            string pathtxt = HostingEnvironment.MapPath("~/Templates");
            string fullPathTxt = Path.Combine(pathtxt, "Download/Ordering/ServicePartOrder/ServicePartOrder.txt");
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

            var data = ServicePartOrderRepository.Instance.Download(ManifestNo);

            if (!data.Any())
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD003E", new object[] { "MANIFEST_NO", "Service Part Order" }));
            }

            if (!System.IO.File.Exists(fullPathTxt))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { fullPathTxt }));
            } 
            
            if (!System.IO.File.Exists(fullPathPdf))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { fullPathPdf }));
            }

            FileStream fs = new FileStream(fullPathTxt, FileMode.Open);

            try
            {
                StreamReader sr = new StreamReader(fs);

                string templateContent = sr.ReadToEnd();
                string newContent = string.Empty;
                var modifiedStream = new MemoryStream();

                var fd = data.First();
                string header = setHeader(
                    fd.SUPPLIER_CODE,
                    fd.SUPPLIER_PLANT_CD,
                    fd.PO_DT.ToString("yyyyMMdd"),
                    data.Count().ToString(),
                    "{supp_cd}{supp_plant_cd}{order_rel_dt}{jml}|{serial}");

                foreach (var item in data)
                {
                    newContent += MappingTemplate(item, templateContent).Replace(Environment.NewLine, "") + Environment.NewLine;
                }

                newContent = header + "\n" + newContent;

                IDictionary<string, object> reportParameters = new Dictionary<string, object>
                {
                    { "MANIFESTNO", ManifestNo },
                    { "PONO", poNumber } 
                };

                ReportSource rpt = ReportUtil.CreateReport(Server.MapPath("~/Report/Kanban.trdp"), "Sp_OD06_GenerateKanbanReport", null, reportParameters);

                ReportProcessor reportProcess = new ReportProcessor();
                RenderingResult result = reportProcess.RenderReport("pdf", rpt, null);

                if (result.DocumentBytes == null) {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "Detail data PO_NO and MANIFEST_NO not found" }));
                }

                using (var writer = new StreamWriter(modifiedStream, Encoding.UTF8, 1024, true))
                {
                    await writer.WriteAsync(newContent);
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

                fs.Close();
                Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                Response.AppendHeader("Content-Disposition", $"attachment; filename={string.Format("ServicePartOrder_{0:yyyyMMddHHmmss}.zip", DateTime.Now)}");
                var zipContentType = "application/zip";
                return new FileStreamResult(zipMemoryStream, zipContentType);
            }
            finally
            {
                fs.Close();
            }
        }

        private string setHeader(string sUPPLIER_CD, string sUPPLIER_PLANT_CD, string rel_date, string jml,string templateContent)
        {
            return templateContent.Replace("{supp_cd}", sUPPLIER_CD)
                .Replace("{supp_plant_cd}", sUPPLIER_PLANT_CD)
                .Replace("{order_rel_dt}", rel_date)
                .Replace("{jml}", jml)
                .Replace("{serial}", new Random().Next(1000000).ToString().PadRight(7, '0'));
        }

        private static string MappingTemplate(ServicePartOrder data, string templateContent)
        {
            templateContent = templateContent.Replace("|", "\t");
            templateContent = templateContent.Replace("{0}", AlignRight(data.MANIFEST_NO, Constant.Length.MANIFEST_NO));
            templateContent = templateContent.Replace("{1}", AlignRight(data.SUB_SUPP_CD, Constant.Length.SUB_SUPP_CD));
            templateContent = templateContent.Replace("{2}", AlignRight(data.SUB_SUPP_PLANT, Constant.Length.SUB_SUPP_PLANT));
            templateContent = templateContent.Replace("{3}", AlignRight(data.SHIPPING_DOCK, Constant.Length.SHIPPING_DOCK));
            templateContent = templateContent.Replace("{4}", AlignRight(data.COMPANY_CD, Constant.Length.COMPANY_CD));
            templateContent = templateContent.Replace("{5}", AlignRight(data.RCV_PLANT_CD, Constant.Length.RCV_PLANT_CD));
            templateContent = templateContent.Replace("{6}", AlignRight(data.DOCK_CD, Constant.Length.DOCK_CD));
            templateContent = templateContent.Replace("{7}", AlignRight(data.PO_NO, Constant.Length.PO_NO));
            templateContent = templateContent.Replace("{8}", AlignRight(data.CAR_FAMILY_CD, Constant.Length.CAR_FAMILY_CD));
            templateContent = templateContent.Replace("{9}", AlignRight(data.RE_EXPORT_CD, Constant.Length.RE_EXPORT_CD));
            templateContent = templateContent.Replace("{10}", AlignRight(data.PART_NO, Constant.Length.PART_NO));
            templateContent = templateContent.Replace("{11}", AlignRight(data.KANBAN_PRINT_ADDRESS, Constant.Length.KANBAN_PRINT_ADDRESS));//data.SHIPPING_DT.HasValue ? AlignCenter(data.SHIPPING_DT.Value.ToString(), Constant.Length.SHIPPING_DT) : AlignCenter(string.Empty, Constant.Length.SHIPPING_DT));
            templateContent = templateContent.Replace("{12}", AlignRight(data.ORDER_TYPE, Constant.Length.ORDER_TYPE));
            templateContent = templateContent.Replace("{13}", data.ORDER_RELEASE_DT.HasValue ? AlignCenter(data.ORDER_RELEASE_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.ORDER_RELEASE_DT) : AlignCenter(string.Empty, Constant.Length.ORDER_RELEASE_DT));
            templateContent = templateContent.Replace("{14}", AlignRight(data.KANBAN_NO, Constant.Length.KANBAN_NO));
            templateContent = templateContent.Replace("{15}", AlignLeft(data.QTY_PER_CONTAINER.ToString(), Constant.Length.QTY_PER_CONTAINER));
            templateContent = templateContent.Replace("{16}", AlignLeft(data.ORDER_QTY.ToString(), Constant.Length.ORDER_QTY));
            templateContent = templateContent.Replace("{17}", AlignLeft(data.ORDER_PLAN_QTY_LOT.ToString(), Constant.Length.ORDER_PLAN_QTY_LOT));
            templateContent = templateContent.Replace("{18}", AlignRight(data.BUILD_OUT_FLAG, Constant.Length.BUILD_OUT_FLAG));
            templateContent = templateContent.Replace("{19}", AlignLeft(data.BUILD_OUT_QTY.ToString(), Constant.Length.BUILD_OUT_QTY));
            templateContent = templateContent.Replace("{20}", AlignRight(data.AICO_CEPT_FLAG, Constant.Length.AICO_CEPT_FLAG));
            templateContent = templateContent.Replace("{21}", AlignRight(data.SUB_SUPP_NAME, Constant.Length.SUB_SUPP_NAME));
            templateContent = templateContent.Replace("{22}", AlignRight(data.PART_NAME, Constant.Length.PART_NAME));
            templateContent = templateContent.Replace("{23}", AlignRight(data.ORDER_MODE, Constant.Length.ORDER_MODE));
            templateContent = templateContent.Replace("{24}", data.SHIPPING_DT.HasValue ? AlignCenter(data.SHIPPING_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.SHIPPING_DT) : AlignCenter(string.Empty, Constant.Length.SHIPPING_DT));
            templateContent = templateContent.Replace("{25}", AlignRight(null, 1));
            templateContent = templateContent.Replace("{26}", AlignRight(data.P_LANE_CD, Constant.Length.P_LANE_CD));
            templateContent = templateContent.Replace("{27}", AlignRight(data.P_LANE_SEQ, Constant.Length.P_LANE_SEQ));
            templateContent = templateContent.Replace("{28}", data.P_LANE_DT.HasValue ? AlignCenter(data.P_LANE_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.P_LANE_DT) : AlignCenter(string.Empty, Constant.Length.P_LANE_DT));
            templateContent = templateContent.Replace("{29}", AlignRight(data.SUB_ROUTE_CD, Constant.Length.SUB_ROUTE_CD));
            templateContent = templateContent.Replace("{30}", AlignRight(data.SUB_ROUTE_SEQ, Constant.Length.SUB_ROUTE_SEQ));
            templateContent = templateContent.Replace("{31}", data.SUB_ROUTE_DT.HasValue ? AlignCenter(data.SUB_ROUTE_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.SUB_ROUTE_DT) : AlignCenter(string.Empty, Constant.Length.SUB_ROUTE_DT));
            templateContent = templateContent.Replace("{32}", AlignRight(data.FST_X_DOC_CD, Constant.Length.FST_X_DOC_CD));
            templateContent = templateContent.Replace("{33}", AlignRight(data.FST_X_PLANT_CD, Constant.Length.FST_X_PLANT_CD));
            templateContent = templateContent.Replace("{34}", AlignRight(data.FST_X_SHIPPING_DOCK_CD, Constant.Length.FST_X_SHIPPING_DOCK_CD));
            templateContent = templateContent.Replace("{35}", data.FST_X_DOCK_ARRIVAL_DT.HasValue ? AlignCenter(data.FST_X_DOCK_ARRIVAL_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.FST_X_DOCK_ARRIVAL_DT) : AlignCenter(string.Empty, Constant.Length.FST_X_DOCK_ARRIVAL_DT));
            templateContent = templateContent.Replace("{36}", data.FST_X_DOCK_DEPART_DT.HasValue ? AlignCenter(data.FST_X_DOCK_DEPART_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.FST_X_DOCK_DEPART_DT) : AlignCenter(string.Empty, Constant.Length.FST_X_DOCK_DEPART_DT));
            templateContent = templateContent.Replace("{37}", AlignRight(data.FST_X_DOCK_ROUTE_GRP_CD, Constant.Length.FST_X_DOCK_ROUTE_GRP_CD));
            templateContent = templateContent.Replace("{38}", AlignRight(data.FST_X_DOCK_SEQ_NO, Constant.Length.FST_X_DOCK_SEQ_NO));
            templateContent = templateContent.Replace("{39}", data.FST_X_ROUTE_DT.HasValue ? AlignCenter(data.FST_X_ROUTE_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.FST_X_ROUTE_DT) : AlignCenter(string.Empty, Constant.Length.FST_X_ROUTE_DT));
            templateContent = templateContent.Replace("{40}", AlignRight(data.SND_X_DOC_CD, Constant.Length.SND_X_DOC_CD));
            templateContent = templateContent.Replace("{41}", AlignRight(data.SND_X_PLANT_CD, Constant.Length.SND_X_PLANT_CD));
            templateContent = templateContent.Replace("{42}", AlignRight(data.SND_X_SHIPPING_DOCK_CD, Constant.Length.SND_X_SHIPPING_DOCK_CD));
            templateContent = templateContent.Replace("{43}", data.SND_X_DOCK_ARRIVAL_DT.HasValue ? AlignCenter(data.SND_X_DOCK_ARRIVAL_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.SND_X_DOCK_ARRIVAL_DT) : AlignCenter(string.Empty, Constant.Length.SND_X_DOCK_ARRIVAL_DT));
            templateContent = templateContent.Replace("{44}", data.SND_X_DOCK_DEPART_DT.HasValue ? AlignCenter(data.SND_X_DOCK_DEPART_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.SND_X_DOCK_DEPART_DT) : AlignCenter(string.Empty, Constant.Length.SND_X_DOCK_DEPART_DT));
            templateContent = templateContent.Replace("{45}", AlignRight(data.SND_X_DOCK_ROUTE_GRP_CD, Constant.Length.SND_X_DOCK_ROUTE_GRP_CD));
            templateContent = templateContent.Replace("{46}", AlignRight(data.SND_X_DOCK_SEQ_NO, Constant.Length.SND_X_DOCK_SEQ_NO));
            templateContent = templateContent.Replace("{47}", AlignRight(data.TRD_X_DOC_CD, Constant.Length.TRD_X_DOC_CD));
            templateContent = templateContent.Replace("{48}", AlignRight(data.TRD_X_PLANT_CD, Constant.Length.TRD_X_PLANT_CD));
            templateContent = templateContent.Replace("{49}", AlignRight(data.TRD_X_SHIPPING_DOCK_CD, Constant.Length.TRD_X_SHIPPING_DOCK_CD));
            templateContent = templateContent.Replace("{50}", data.SND_X_DOCK_ARRIVAL_DT.HasValue ? AlignCenter(data.SND_X_DOCK_ARRIVAL_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.SND_X_DOCK_ARRIVAL_DT) : AlignCenter(string.Empty, Constant.Length.SND_X_DOCK_ARRIVAL_DT));
            templateContent = templateContent.Replace("{51}", data.SND_X_DOCK_DEPART_DT.HasValue ? AlignCenter(data.SND_X_DOCK_DEPART_DT.Value.ToString("yyyy-MM-dd"), Constant.Length.SND_X_DOCK_DEPART_DT) : AlignCenter(string.Empty, Constant.Length.SND_X_DOCK_DEPART_DT));
            templateContent = templateContent.Replace("{52}", AlignRight(null, 1));
            templateContent = templateContent.Replace("{53}", AlignRight(data.TRD_X_DOCK_SEQ_NO, Constant.Length.TRD_X_DOCK_SEQ_NO));
            templateContent = templateContent.Replace("{54}", AlignRight(null, 1));
            templateContent = templateContent.Replace("{55}", AlignRight(data.MANIFEST_PRINT_POINT_CD, Constant.Length.MANIFEST_PRINT_POINT_CD));
            templateContent = templateContent.Replace("{56}", AlignRight(data.MANIFEST_PRINT_DATE_PLANT, Constant.Length.MANIFEST_PRINT_DATE_PLANT));
            templateContent = templateContent.Replace("{57}", AlignRight(data.MANIFEST_PRINT_DATE_LOCAL, Constant.Length.MANIFEST_PRINT_DATE_LOCAL));
            templateContent = templateContent.Replace("{58}", AlignRight(null, 1));
            templateContent = templateContent.Replace("{59}", AlignRight(null, 1));
            templateContent = templateContent.Replace("{60}", AlignRight(null, 1));//AlignRight(data.KANBAN_PRINT_DATE_LOCAL, Constant.Length.KANBAN_PRINT_DATE_LOCAL));
            templateContent = templateContent.Replace("{61}", AlignRight(null, 1));//AlignRight(data.CONVEYANCE_ROUTE, Constant.Length.CONVEYANCE_ROUTE));
            templateContent = templateContent.Replace("{62}", AlignRight(null, 1));//data.FERRY_PORT_ARRIVAL_DT.HasValue ? AlignCenter(data.FERRY_PORT_ARRIVAL_DT.Value.ToString(), Constant.Length.FERRY_PORT_ARRIVAL_DT) : AlignCenter(string.Empty, Constant.Length.FERRY_PORT_ARRIVAL_DT));
            templateContent = templateContent.Replace("{63}", AlignRight(null, 1));//data.FERRY_PORT_DEPART_DT.HasValue ? AlignCenter(data.FERRY_PORT_DEPART_DT.Value.ToString(), Constant.Length.FERRY_PORT_DEPART_DT) : AlignCenter(string.Empty, Constant.Length.FERRY_PORT_DEPART_DT));
            templateContent = templateContent.Replace("{64}", AlignRight(data.BUILD_OUT_FLAG, Constant.Length.BUILD_OUT_FLAG));
            templateContent = templateContent.Replace("{65}", AlignRight(null, 1));//data.PRINT_DT.HasValue ? AlignCenter(data.PRINT_DT.Value.ToString(), Constant.Length.PRINT_DT) : AlignCenter(string.Empty, Constant.Length.PRINT_DT));//AlignRight(data.PRINT_DT, Constant.Length.PRINT_DT));
            templateContent = templateContent.Replace("{66}", AlignRight(data.RECEIVE_FLAG, Constant.Length.RECEIVE_FLAG));
            templateContent = templateContent.Replace("{67}", AlignRight(null, 1));//AlignRight(data.RECEIVE_DT, Constant.Length.RECEIVE_DT));
            templateContent = templateContent.Replace("{68}", AlignRight(data.USAGE_FLAG, Constant.Length.USAGE_FLAG));
            templateContent = templateContent.Replace("{69}", AlignRight(null, 1));//AlignRight(data.USAGE_DT, Constant.Length.USAGE_DT));
            templateContent = templateContent.Replace("{70}", AlignRight(data.DELETION_FLAG, Constant.Length.DELETION_FLAG));
            templateContent = templateContent.Replace("{71}", AlignRight(null, 1)); //AlignRight(data.DELETION_DT, Constant.Length.DELETION_DT));
            templateContent = templateContent.Replace("{72}", AlignRight(data.DROP_STATUS_FLAG, Constant.Length.DROP_STATUS_FLAG));
            templateContent = templateContent.Replace("{73}", AlignRight(null, 1)); //AlignRight(data.DROP_STATUS_DT, Constant.Length.DROP_STATUS_DT));
            templateContent = templateContent.Replace("{74}", AlignRight(data.RECEIVED_QTY, Constant.Length.RECEIVED_QTY));
            templateContent = templateContent.Replace("{75}", AlignRight(null, 1)); //AlignRight(data.SAP_FLAG, Constant.Length.SAP_FLAG));
            templateContent = templateContent.Replace("{76}", AlignRight(null, 1)); //AlignRight(data.SAP_DT, Constant.Length.SAP_DT));
            templateContent = templateContent.Replace("{77}", AlignRight(null, 1)); //AlignRight(data.TOTAL_PAGE, Constant.Length.TOTAL_PAGE));
            templateContent = templateContent.Replace("{78}", AlignRight(data.EKBS_FLAG, Constant.Length.EKBS_FLAG));
            templateContent = templateContent.Replace("{79}", AlignRight(null, 1)); //AlignRight(data.EKBS_DT, Constant.Length.EKBS_DT));
            templateContent = templateContent.Replace("{80}", AlignRight(null, 1)); //AlignRight(data.PAT_DP_FLAG, Constant.Length.PAT_DP_FLAG));
            templateContent = templateContent.Replace("{81}", AlignRight(null, 1)); //AlignRight(data.PAT_PL_FLAG, Constant.Length.PAT_PL_FLAG));
            templateContent = templateContent.Replace("{82}", AlignRight(data.RECEIVE_PLANT_NAME, Constant.Length.RECEIVE_PLANT_NAME));
            templateContent = templateContent.Replace("{83}", AlignRight(data.PACKAGE_TYPE, Constant.Length.PACKAGE_TYPE));
            templateContent = templateContent.Replace("{84}", AlignRight(data.SUPPLIER_INFO1, Constant.Length.SUPPLIER_INFO1));
            templateContent = templateContent.Replace("{85}", AlignRight(data.SUPPLIER_INFO2, Constant.Length.SUPPLIER_INFO2));
            templateContent = templateContent.Replace("{86}", AlignRight(data.SUPPLIER_INFO3, Constant.Length.SUPPLIER_INFO3));
            templateContent = templateContent.Replace("{87}", AlignRight(data.PRINT_CD, Constant.Length.PRINT_CD));
            templateContent = templateContent.Replace("{88}", AlignRight(null, 1)); //AlignRight(data.IMPORTER_INFO1, Constant.Length.IMPORTER_INFO1));
            templateContent = templateContent.Replace("{89}", AlignRight(null, 1)); //AlignRight(data.IMPORTER_INFO2, Constant.Length.IMPORTER_INFO2));
            templateContent = templateContent.Replace("{90}", AlignRight(null, 1)); //AlignRight(data.IMPORTER_INFO3, Constant.Length.IMPORTER_INFO3));
            templateContent = templateContent.Replace("{91}", AlignRight(null, 1)); //AlignRight(data.IMPORTER_INFO4, Constant.Length.IMPORTER_INFO4));
            templateContent = templateContent.Replace("{92}", AlignRight(data.PART_BARCODE, Constant.Length.PART_BARCODE));
            templateContent = templateContent.Replace("{93}", AlignRight(data.MOD_DST_CD, Constant.Length.MOD_DST_CD));
            templateContent = templateContent.Replace("{94}", AlignRight(data.CASE_NO, Constant.Length.CASE_NO));
            templateContent = templateContent.Replace("{95}", AlignRight(null, 1)); //AlignRight(data.PLN_PCK_DT, Constant.Length.PLN_PCK_DT));
            templateContent = templateContent.Replace("{96}", AlignRight(data.BOX_NO, Constant.Length.BOX_NO));
            templateContent = templateContent.Replace("{97}", AlignRight(data.CONT_SNO, Constant.Length.CONT_SNO));
            templateContent = templateContent.Replace("{98}", AlignRight(data.PROCESS_TYPE, Constant.Length.PROCESS_TYPE));
            templateContent = templateContent.Replace("{99}", AlignRight(null, 1)); //AlignRight(data.REMARK, Constant.Length.REMARK));
            templateContent = templateContent.Replace("{100}", AlignRight(data.SUPPLIER_CD, Constant.Length.SUPPLIER_CD));
            templateContent = templateContent.Replace("{101}", AlignRight(data.SUPPLIER_PLANT_CD, Constant.Length.SUPPLIER_PLANT_CD));
            templateContent = templateContent.Replace("{102}", AlignRight(null, 1)); //AlignRight(data.SHIP_TO_PARTY, Constant.Length.SHIP_TO_PARTY));
            templateContent = templateContent.Replace("{103}", AlignRight(null, 1)); //AlignRight(data.ADM_ORDER_TYPE, Constant.Length.ADM_ORDER_TYPE));


            return templateContent;
        }

        private static string AlignRight(string input,int length) {
            if (string.IsNullOrEmpty(input)) 
                return string.Empty;//string.Empty.PadRight(length);

            return input;//input.PadRight(length);
        } 
        
        private static string AlignLeft(string input,int length) {
            if (string.IsNullOrEmpty(input)) 
                return string.Empty;//string.Empty.PadLeft(length);

            return input;//input.PadLeft(length);
        }

        static string AlignCenter(string input, int length)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;//.PadRight(length);

            int padding = length - input.Length;
            int leftPadding = padding / 2;
            int rightPadding = padding - leftPadding;
            return input; // input.PadLeft(input.Length + leftPadding).PadRight(length);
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