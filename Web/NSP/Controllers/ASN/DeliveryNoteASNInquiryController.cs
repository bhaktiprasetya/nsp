using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Helpers;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.ASN.DeliveryNoteASNInquiry;
using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web.Mvc;
using Telerik.Reporting;
using Telerik.Reporting.Processing;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.ASN
{
    [RoutePrefix("ASN/DeliveryNoteASNInquiry")]
    [Route("{action=index}")]
    public class DeliveryNoteASNInquiryController : BaseController
    {

        public const String _DeliveryNoteASNInquiry = "/ASN/DeliveryNoteASNInquiry/";
        public const String _Search = _DeliveryNoteASNInquiry + "Search";
        public const String _Download = _DeliveryNoteASNInquiry + "Download";
        public const String _DownloadCheck = _DeliveryNoteASNInquiry + "DownloadCheck";
        public const String _Clear = _DeliveryNoteASNInquiry + "Clear";
        public const String _GetMessage = _DeliveryNoteASNInquiry + "GetMessage";
        public const string _Delete = _DeliveryNoteASNInquiry + "Delete";
        public const String _SaveAdd = _DeliveryNoteASNInquiry + "SaveAdd";
        public const string _SaveEdit = _DeliveryNoteASNInquiry + "SaveEdit";
        public const String _Generate = _DeliveryNoteASNInquiry + "Generate";
        private DownloadConfig dcHeader = new DownloadConfig();
        private DownloadConfig dcDetail = new DownloadConfig();
        protected override void Startup()
        {
            Settings.Title = "ASN Inquiry";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        public DeliveryNoteASNInquiryController()
        {
            dcHeader.Header.StartRow = 2;
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "SEQ_NO", ColumnHeader = "No" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "Supp Cd" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "SUB_SUPP_CD", ColumnHeader = "Sub Supp Cd" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "SUPPLIER_NAME", ColumnHeader = "Supplier Name" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "DOCK_CD", ColumnHeader = "Dock Code" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "ASN_NO", ColumnHeader = "ASN No" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "SUB_MANIFEST_NO", ColumnHeader = "Sub Manifest No" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "ROUTE_RATE", ColumnHeader = "Route-Ritt" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "CASE_DELIVERED", ColumnHeader = "Case Delivered" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "ITEM_DELIVERED", ColumnHeader = "Item Delivered" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "QTY_DELIVERED", ColumnHeader = "Qty Delivered" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "CASE_RECEIVED", ColumnHeader = "Case Received" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "ITEM_RECEIVED", ColumnHeader = "Item Received" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "QTY_RECEIVED", ColumnHeader = "Qty Received" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "SUPP_REFF_1", ColumnHeader = "Reff 1" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "SUPP_REFF_2", ColumnHeader = "Reff 2" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "DELIVERY_DT_ADJUST", ColumnHeader = "Delivery Date (ADJ)" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "COMPLETE_DT", ColumnHeader = "Complete Date" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "STATUS", ColumnHeader = "Status" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 20, ColumnDbField = "SEND_ASN_DT", ColumnHeader = "Send ASN Date" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 21, ColumnDbField = "SEND_ASN_FLAG", ColumnHeader = "Send ASN Flag" });
            dcHeader.Detail.Add(new DetailConfig { ColumnNo = 22, ColumnDbField = "_CREATED_DT", ColumnHeader = "Created Date" });

            dcDetail.Header.StartRow = 2;
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "SEQ_NO", ColumnHeader = "No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "ASN_NO", ColumnHeader = "ASN No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "CASE_NO", ColumnHeader = "Case No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "PO_NO", ColumnHeader = "PO No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "MANIFEST_NO", ColumnHeader = "Manifest No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "SUB_MANIFEST_NO", ColumnHeader = "Sub Manifest No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "ORDER_TYPE", ColumnHeader = "Order Type" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "Supp Cd" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "SUB_SUPP_CD", ColumnHeader = "Sub Supp Cd" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "DOCK_CD", ColumnHeader = "Dock Code" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "ROUTE_RATE", ColumnHeader = "Route Rit" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "MANIFEST_ITEM", ColumnHeader = "Manifest Item No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "PART_NO", ColumnHeader = "Part No" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "DELIVERY_QTY", ColumnHeader = "Delivery Qty" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "PO_DT", ColumnHeader = "Order Date" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "DELIVERY_DT_ORI", ColumnHeader = "ETD Date (ORI)" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "DELIVERY_DT_ADJUST", ColumnHeader = "ETD Date (ADJ)" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "DELIVERY_DT_ACTUAL", ColumnHeader = "Received Date" });
            dcDetail.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "_CREATED_DT", ColumnHeader = "Created Date" });


        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Search(DeliveryNoteASNSearch param)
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


                string IsETDInRange = DeliveryNoteASNInquiryRepository.Instance.IsETDInRange(param);

                if (!string.IsNullOrEmpty(IsETDInRange))
                {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { IsETDInRange }));
                }

                string IsReceiveDateInRange = DeliveryNoteASNInquiryRepository.Instance.IsReceiveDateInRange(param);

                if (!string.IsNullOrEmpty(IsReceiveDateInRange))
                {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { IsReceiveDateInRange }));
                }

                string IsCompleteDateInRange = DeliveryNoteASNInquiryRepository.Instance.IsCompleteDateInRange(param);

                if (!string.IsNullOrEmpty(IsCompleteDateInRange))
                {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { IsCompleteDateInRange }));
                }


                bool IsvalidSupplier = true; //InvoiceCreationRepository.Instance.ValidateSupplierCd(param.Supplier, SuppCdFilter);
                if (IsvalidSupplier == false)
                {
                    IList<DeliveryNoteASN> Result = new List<DeliveryNoteASN>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_DeliveryNoteASNInquiryGrid");
                }
                else
                {
                    List<DeliveryNoteASN> data = DeliveryNoteASNInquiryRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = DeliveryNoteASNInquiryRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;
                    //Session["Header"] = ViewData["Header"];
                    //Session["Paging"] = ViewData["Paging"];

                    return PartialView("_DeliveryNoteASNInquiryGrid");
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

        public ActionResult Download(DeliveryNoteASNSearch param)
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
                        param.DOCK_CD,
                        param.ASN_NO,
                        param.ETD_FR,
                        param.ETD_TO,
                        param.COMPLETE_DT_FR,
                        param.COMPLETE_DT_TO,
                        param.CREATED_DT_FR,
                        param.CREATED_DT_TO,
                        param.SEND_DT_FR,
                        param.SEND_DT_TO,
                        param.STATUS,
                        param.SEND_ASN_FLAG,
                        param.COMPANY_CD,
                        param.ROUTE_RATE,
                        param.REF_NO,
                        param.SUB_MANIFEST_NO_H
                    };
                    IWorkbook wb = download.Download("Download/ASN/DeliveryNoteASNInquiry/DeliveryNoteASNInquiry_Header.xlsx", "ASN/DeliveryNoteASNInquiry/SearchHeaderDownload", true, args);
                    return CreateResponse(wb, string.Format("DeliveryNoteASNInquiry_Header_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
                }
                else
                {
                    StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcDetail);
                    dynamic args = new
                    {
                        param.SUPPLIER_CD,
                        param.DOCK_CD,
                        param.ASN_NO,
                        param.ETD_FR,
                        param.ETD_TO,
                        param.RECEIVE_DT_FR,
                        param.RECEIVE_DT_TO,
                        param.CREATED_DT_FR,
                        param.CREATED_DT_TO,
                        param.SEND_DT_FR,
                        param.SEND_DT_TO,
                        param.REF_NO,
                        param.SUB_MANIFEST_NO,
                        param.COMPANY_CD,
                        param.ROUTE_RATE,
                        param.CASE_NO

                    };
                    IWorkbook wb = download.Download("Download/ASN/DeliveryNoteASNInquiry/DeliveryNoteASNInquiry_Detail.xlsx", "ASN/DeliveryNoteASNInquiry/SearchDetailDownload", true, args);
                    return CreateResponse(wb, string.Format("DeliveryNoteASNInquiry_Detail_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));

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
                IWorkbook wb = download.Download("Download/ASN/DeliveryNoteASNInquiry/DeliveryNoteASNInquiry_Header.xlsx", "ASN/DeliveryNoteASNInquiry/SearchHeaderCheck", false, args);
                return CreateResponse(wb, string.Format("DeliveryNoteASNInquiry_Header_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
            }
            else
            {
                StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcDetail);
                dynamic args = new
                {
                    DATA = Param
                };
                IWorkbook wb = download.Download("Download/ASN/DeliveryNoteASNInquiry/DeliveryNoteASNInquiry_Detail.xlsx", "ASN/DeliveryNoteASNInquiry/SearchDetailCheck", false, args);
                return CreateResponse(wb, string.Format("DeliveryNoteASNInquiry_Detail_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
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

        public ActionResult Generate(string ASN_NO, string MANIFEST_NO, string SUB_MANIFEST_NO)
        {
            if (ModelState.IsValid)
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;

                List<DeliveryNoteASN> data = DeliveryNoteASNInquiryRepository.Instance.GetSubManifestNoByASNO(SUB_MANIFEST_NO).ToList();

                List<DeliveryNoteASN> caseLabelData = DeliveryNoteASNInquiryRepository.Instance.GetCaseNo(SUB_MANIFEST_NO).ToList();

                List<RenderingResult> listResult2 = new List<RenderingResult>();
                List<RenderingResult> listResult3 = new List<RenderingResult>();
                List<RenderingResult> listResult4 = new List<RenderingResult>();
                foreach (DeliveryNoteASN dts in data)
                {
                    IDictionary<string, object> reportParameters2 = new Dictionary<string, object>
                    {
                        { "ASNNO", ASN_NO },
                        { "MANIFESTNO", MANIFEST_NO },
                        { "SUBMANIFESTNO", dts.SUB_MANIFEST_NO },
                        { "USERID", UserName }
                    };


                    ReportSource rpt2 = ReportUtil.CreateReport(Server.MapPath("~/Report/SupplierManifest.trdp"), "Sp_ASN08_GenerateSupplierManifest", null, reportParameters2);
                    ReportProcessor reportProcess2 = new ReportProcessor();
                    RenderingResult result2 = reportProcess2.RenderReport("pdf", rpt2, null);
                    listResult2.Add(result2);
                }

                foreach (DeliveryNoteASN dts in data)
                {
                    IDictionary<string, object> reportParameters2 = new Dictionary<string, object>
                    {
                        { "ASNNO", ASN_NO },
                        { "MANIFESTNO", MANIFEST_NO },
                        { "SUBMANIFESTNO", dts.SUB_MANIFEST_NO },
                        { "USERID", UserName }
                    };


                    ReportSource rpt3 = ReportUtil.CreateReport(Server.MapPath("~/Report/SupplierManifestNoBorder.trdp"), "Sp_ASN08_GenerateSupplierManifest", null, reportParameters2);
                    ReportProcessor reportProcess3 = new ReportProcessor();
                    RenderingResult result3 = reportProcess3.RenderReport("pdf", rpt3, null);
                    listResult3.Add(result3);
                }

                foreach (DeliveryNoteASN dts in caseLabelData)
                {
                    IDictionary<string, object> reportParameters4 = new Dictionary<string, object>
                    {
                        { "SUBMANIFESTNO", dts.SUB_MANIFEST_NO },
                        { "USERID", UserName }
                    };


                    ReportSource rpt4 = ReportUtil.CreateReport(Server.MapPath("~/Report/CaseLabelZip.trdp"), "Sp_ASN08_GenerateCaseLabelZIP", null, reportParameters4);
                    ReportProcessor reportProcess4 = new ReportProcessor();
                    RenderingResult result4 = reportProcess4.RenderReport("pdf", rpt4, null);
                    listResult4.Add(result4);
                }

                //listResult2.OrderBy();
                IDictionary<string, object> reportParameters = new Dictionary<string, object>
                {
                    { "ASNNO", ASN_NO },
                    { "USERID", UserName }
                };

                ReportSource rpt = ReportUtil.CreateReport(Server.MapPath("~/Report/DeliveryNote.trdp"), "Sp_ASN07_GenerateDeliveryNote", null, reportParameters);
                ReportProcessor reportProcess = new ReportProcessor();
                RenderingResult result = reportProcess.RenderReport("pdf", rpt, null);


                var zipMemoryStream = new MemoryStream();
                using (var archive = new ZipArchive(zipMemoryStream, ZipArchiveMode.Create, true))
                {
                    var entry = archive.CreateEntry(string.Format(ASN_NO + ".pdf"));
                    using (Stream entryStream = entry.Open())
                    {
                        entryStream.Write(result.DocumentBytes, 0, result.DocumentBytes.Length);
                    }

                    int i = 0;
                    foreach (RenderingResult res in listResult2)
                    {
                        var entry2 = archive.CreateEntry(string.Format(data[i].SUB_MANIFEST_NO + ".pdf"));
                        using (Stream entryStream = entry2.Open())
                        {
                            entryStream.Write(res.DocumentBytes, 0, res.DocumentBytes.Length);
                        }
                        i++;
                    }

                    i = 0;
                    foreach (RenderingResult res in listResult3)
                    {
                        var entry3 = archive.CreateEntry(string.Format("PrePrinted_" + data[i].SUB_MANIFEST_NO + ".pdf"));
                        using (Stream entryStream = entry3.Open())
                        {
                            entryStream.Write(res.DocumentBytes, 0, res.DocumentBytes.Length);
                        }
                        i++;
                    }

                    i = 0;
                    foreach (RenderingResult res in listResult4)
                    {
                        var entry4 = archive.CreateEntry(string.Format("CASELABEL_" + caseLabelData[i].ASN_NO + ".pdf"));
                        using (Stream entryStream = entry4.Open())
                        {
                            entryStream.Write(res.DocumentBytes, 0, res.DocumentBytes.Length);
                        }
                        i++;
                    }
                }

                zipMemoryStream.Seek(0, SeekOrigin.Begin);

                Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                Response.AppendHeader("Content-Disposition", $"attachment; filename={string.Format("DeliveryNote_{0:yyyyMMddHHmmss}.zip", DateTime.Now)}");
                var zipContentType = "application/zip";
                return new FileStreamResult(zipMemoryStream, zipContentType);
            }
            else
            {
                return ShowErrorMessages();
            }
        }

    }
}