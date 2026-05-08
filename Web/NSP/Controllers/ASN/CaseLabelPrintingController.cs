using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.ASN.CaseLabelPrinting;
using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Telerik.Reporting;
using Telerik.Reporting.Processing;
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
        public ActionResult InitializeSequences(CaseLabelPrintingSearch param)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    User currentUser = Lookup.Get<User>();
                    string UserName = currentUser.Username;
                    string Company = currentUser.Company.Id;

                    // Only admin can initialize sequences
                    if (!UserName.Contains("admin") && Company != "1000")
                    {
                        return ShowErrorMessages("Only administrators can initialize case label sequences.");
                    }

                    // Extract supplier components
                    string supplierCd = param.SUPPLIER_CD.Substring(0, 4);
                    string plantCd = param.SUPPLIER_CD.Substring(5, 1);
                    string dockCd = param.PALLETE_CD.Substring(0, 1);

                    // Initialize sequences
                    var initResult = CaseLabelPrintingRepository.Instance.InitializeSequences(
                        supplierCd, plantCd, dockCd, UserName);

                    if (initResult.ErrorCode != 0)
                    {
                        return ShowErrorMessages(initResult.ErrorMessage);
                    }

                    return Json(new
                    {
                        success = true,
                        message = $"Successfully initialized {initResult.TotalSequences} sequences for {param.SUPPLIER_CD}-{param.PALLETE_CD}"
                    });
                }
                catch (Exception e)
                {
                    return ShowErrorMessages("Error initializing sequences: " + e.Message);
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
        [SanitizeInput]
        public ActionResult Generate(CaseLabelPrintingSearch param)
        {
            if (ModelState.IsValid)
            {
                string lock_reff = "Generate";
                string function_id = "ASN01";
                try
                {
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

                    if (param.QTY == "0")
                    {
                        return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD107E"));
                    }

                    // Validate case label sequence using new validation logic
                    var validationResult = CaseLabelPrintingRepository.Instance.ValidateGenerate(param, UserName);
                    if (validationResult.ErrorCode != 0)
                    {
                        return ShowErrorMessages(validationResult.ErrorMessage);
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

                    // Generate case label data once and store it to ensure PDF and Image are synchronized
                    var caseLabelData = CaseLabelPrintingRepository.Instance.Generate(param, UserName);

                    if (caseLabelData == null || caseLabelData.Count == 0)
                    {
                        return ShowErrorMessages("No case label data generated. Please check the sequence availability.");
                    }

                    // Create report with static data using ObjectDataSource
                    ReportSource rpt = CreateReportWithStaticData(Server.MapPath("~/Report/CaseLabel.trdp"), caseLabelData);

                    ReportProcessor reportProcess = new ReportProcessor();

                    // Generate PDF using static data
                    RenderingResult result = reportProcess.RenderReport("pdf", rpt, null);

                    string outputFile = string.Format("CASELABEL_{0:yyyyMMddHHmmss}", DateTime.Now);
                    FileStream fs = new FileStream(Server.MapPath("~/Report/Download") + @"\" + outputFile + ".pdf", FileMode.Create);
                    fs.Write(result.DocumentBytes, 0, result.DocumentBytes.Length);
                    fs.Flush();
                    fs.Close();

                    // Generate image for displaying using the same static data (synchronized)
                    ImageReportExporter img = new ImageReportExporter(rpt, Server.MapPath("~/Report/Download"), outputFile);
                    img.Generate();
                    int counter = img.Counter();


                    // No need to call UpdateLastSeq anymore as SP_ASN02_GenerateCaseLabel now handles 
                    // marking sequences as used with USED_FLAG = 1 automatically
                    // CaseLabelPrintingRepository.Instance.UpdateLastSeq(param, UserName);

                    ViewData["FileName"] = outputFile;
                    ViewData["ImageFiles"] = img.ImageFiles();

                    LockProcess.Instance.ReleaseLock(function_id, lock_reff);

                    return PartialView("_CaseLabelPrintingGrid");
                }
                catch (Exception e)
                {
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

        private ReportSource CreateReportWithStaticData(string reportPath, IList<CaseLabelPrinting> data)
        {
            var reportPackager = new ReportPackager();
            Telerik.Reporting.Report report = null;

            using (var sourceStream = System.IO.File.OpenRead(reportPath))
            {
                report = (Telerik.Reporting.Report)reportPackager.UnpackageDocument(sourceStream);
            }

            // Create ObjectDataSource with static data
            var objectDataSource = new Telerik.Reporting.ObjectDataSource();
            objectDataSource.DataSource = data;

            // Set the ObjectDataSource as the report's data source
            report.DataSource = objectDataSource;

            var irs = new InstanceReportSource() { ReportDocument = report };
            return irs;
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

        System.IO.Stream CreateStream(string name, string extension, System.Text.Encoding encoding, string mimeType)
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