using NPOI.POIFS.Crypt.Dsig;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Helpers;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.ASN.CaseLabelPrinting;
using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.ServiceModel.Channels;
using System.Web;
using System.Web.Mvc;
using System.Windows.Forms;
using Telerik.Reporting;
using Telerik.Reporting.Processing;
using Toyota.Common;
using Toyota.Common.Credential;

namespace NSP.Controllers.ASN
{
    [RoutePrefix("ASN/CaseLabelPrinting")]
    [Route("{action=index}")]
    public class CaseLabelPrintingController : BaseController
    {

        public const String _CaseLabelPrinting = "/ASN/CaseLabelPrinting/";
        public const String _Search = _CaseLabelPrinting + "Search";
        public const String _Generate = _CaseLabelPrinting + "Generate";
        public const String _Download = _CaseLabelPrinting + "Download";

        protected override void Startup()
        {
            Settings.Title = "Case Label Printing";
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
        public ActionResult Search(CaseLabelPrintingSearch param)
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
                    IList<CaseLabelPrinting> Result = new List<CaseLabelPrinting>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_CaseLabelPrintingGrid");
                }
                else
                {


                    List<CaseLabelPrinting> data = CaseLabelPrintingRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = CaseLabelPrintingRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;

                    return PartialView("_CaseLabelPrintingGrid");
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
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Generate(CaseLabelPrintingSearch param)
        {
            if (ModelState.IsValid)
            {
                string lock_reff = "Generate";
                string function_id = "ASN01";
                try {
                    User currentUser = Lookup.Get<User>();
                    string UserName = currentUser.Username;
                    string Company = currentUser.Company.Id;
                    string username = currentUser.Username;

                    if (!UserName.Contains("admin") && Company != "1000")
                    {
                        param.COMPANY_CD = Company;
                        if (param.SUPPLIER_CD.Substring(0, 4) != param.COMPANY_CD)
                        {
                            return ShowErrorMessages("Invalid Supplier Code");
                        }
                    }

                    if (param.QTY == "0") {
                        return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD107E"));
                    }

                    List<SystemMaster> sysQty = SystemMasterRepository.Instance.SearchSystemTypeAndCode("CASE_LABEL", "MAX_PRINT").ToList();
                    if (sysQty.Count > 0)
                    {
                        string qty = sysQty[0].SYSTEM_VALUE;
                        if (qty != null && int.Parse(param.QTY) > int.Parse(qty))
                        {

                            return ShowErrorMessages("Quantity must be less than or equal to " + qty);
                        }
                    }

                    IDictionary<string, object> reportParameters = new Dictionary<string, object>
                    {
                        { "SUPPLIERCD", param.SUPPLIER_CD },
                        { "DOCKCD", param.PALLETE_CD },
                        { "QTY", param.QTY },
                        { "USERID", UserName }
                    };

                    /*Telerik.Reporting.ReportParameterCollection reportParameters = new Telerik.Reporting.ReportParameterCollection
                    {
                        { "SUPPLIERCD", ReportParameterType.String, param.SUPPLIER_CD },
                        { "DOCKCD", ReportParameterType.String, param.PALLETE_CD },
                        { "QTY", ReportParameterType.Integer, param.QTY },
                        { "USERID", ReportParameterType.String, UserName }
                    };*/
                    /*Telerik.Reporting.SqlDataSourceParameterCollection parameters = new Telerik.Reporting.SqlDataSourceParameterCollection
                {
                    { "@SUPPLIER_CD", System.Data.DbType.AnsiString, param.SUPPLIER_CD },
                    { "@DOCK_CD", System.Data.DbType.AnsiString, param.PALLETE_CD },
                    { "@QTY", System.Data.DbType.Int32, param.QTY },
                    { "@USER_ID", System.Data.DbType.AnsiString, UserName }
                };*/

                    var messages = MessageRepository.Instance.GetMessage("MNSPSTD101E");
                    var message = messages.ToArray()[0];

                    string res = LockProcess.Instance.CheckLock(function_id, lock_reff);
                    if (res == "Failed")
                        return ShowErrorMessages(message.MSG_ID + ": " + message.MSG_TEXT);
                    else if (res == "Success")
                    {
                        res = LockProcess.Instance.RegisterLock(function_id, username, lock_reff);
                        if (res == "Failed")
                            return ShowErrorMessages(message.MSG_ID + ": " + message.MSG_TEXT);
                    }

                    ReportSource rpt = ReportUtil.CreateReport(Server.MapPath("~/Report/CaseLabel.trdp"), "SP_ASN02_GenerateCaseLabel", null, reportParameters);



                    ReportProcessor reportProcess = new ReportProcessor();
                    RenderingResult result = reportProcess.RenderReport("pdf", rpt, null);

                    string outputFile = string.Format("CASELABEL_{0:yyyyMMddHHmmss}", DateTime.Now);
                    FileStream fs = new FileStream(Server.MapPath("~/Report/Download") + @"\" + outputFile + ".pdf", FileMode.Create);
                    fs.Write(result.DocumentBytes, 0, result.DocumentBytes.Length);
                    fs.Flush();
                    fs.Close();


                    //Generate image for displaying


                    /* var deviceInfo = new System.Collections.Hashtable();
                     deviceInfo["OutputFormat"] = "JPEG";
                     RenderingResult resultImage = reportProcess.RenderReport("IMAGE", rpt, deviceInfo);
                    // FileStream fsImage = new FileStream(Server.MapPath("~/Report/Download") + @"\" + outputFile + ".jpeg", FileMode.Create);
                     string base64Image = Convert.ToBase64String(resultImage.DocumentBytes);
                   //  fsImage.Write(resultImage.DocumentBytes, 0, resultImage.DocumentBytes.Length);

                   //  fsImage.Flush();
                   //  fsImage.Close();*/

                    ImageReportExporter img = new ImageReportExporter(rpt, Server.MapPath("~/Report/Download"), outputFile);
                    img.Generate();
                    int counter = img.Counter();


                    CaseLabelPrintingRepository.Instance.UpdateLastSeq(param, UserName);

                    ViewData["FileName"] = outputFile;
                    ViewData["ImageFiles"] = img.ImageFiles();

                    LockProcess.Instance.ReleaseLock(function_id, lock_reff);

                    return PartialView("_CaseLabelPrintingGrid");
                }
                catch(Exception e){
                    LockProcess.Instance.ReleaseLock(function_id, lock_reff);

                    //ErrorMessage = e.Message;
                    Console.WriteLine(
                        e.Message);
                    throw e;
                }
            }
            else
            {
                return ShowErrorMessages();
            }
        }

        public ActionResult Image(string fileName)
        {
            string baseFolder = Server.MapPath("~/Report/Download");
            var path = Path.Combine(baseFolder, fileName);
            byte[] imageByteData = System.IO.File.ReadAllBytes(path);
            System.IO.File.Delete(path);
            //return File(imageByteData, "image/jpeg");
            return File(imageByteData, MimeMapping.GetMimeMapping(fileName), fileName);
            //return File(imageByteData, System.Net.Mime.MediaTypeNames.Application.Octet, fileName + ".jpeg");

        }
        public ActionResult Download(string fileName)
        {
            string baseFolder = Server.MapPath("~/Report/Download");
            fileName = fileName + ".pdf";
            var path = Path.Combine(baseFolder, fileName);
            //byte[] imageByteData = System.IO.File.ReadAllBytes(path);
            return File(path, MimeMapping.GetMimeMapping(fileName), fileName);
        }

        

    }

    public class ImageReportExporter
    {
        List<System.IO.Stream> streams = new List<System.IO.Stream>();
        List<string> filenames = new List<string>();
        private ReportSource rpt;
        private string destFolder;
        private string outputFile;
        private int counter = 1;
        public ImageReportExporter(ReportSource rpt, string destFolder, string outputFile)
        {
            this.rpt = rpt;
            this.destFolder = destFolder;
            this.outputFile = outputFile;
        }

        public bool Generate()
        {
            string documentName = "";
            ReportProcessor reportProcess = new ReportProcessor();
            var deviceInfo = new System.Collections.Hashtable();
            deviceInfo["OutputFormat"] = "JPEG";
            var result = reportProcess.RenderReport("IMAGE", rpt, deviceInfo, this.CreateStream, out documentName);

            this.CloseStreams();

            return result;
        }

        public int Counter()
        {
            return counter;
        }

        public List<string> ImageFiles()
        {
            return filenames;
        }
        private void CloseStreams()
        {
            foreach (System.IO.Stream stream in streams)
            {
                stream.Close();
            }
            streams.Clear();
        }

        System.IO.Stream CreateStream( string name, string extension, System.Text.Encoding encoding, string mimeType)
        {
            string filename = outputFile + "_" + counter.ToString("D2") + ".jpeg";
            string filePath = System.IO.Path.Combine(this.destFolder, filename);

            System.IO.FileStream fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            streams.Add(fs);
            filenames.Add(filename);
            this.counter++;
            return fs;
        }
    }
}