using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.Master.Timeline;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.ServiceModel.Channels;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Windows.Forms;
using Telerik.Reporting;
using Telerik.Reporting.Processing;
using Toyota.Common;
using Toyota.Common.Credential;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Toyota.Common.Download;

namespace NSP.Controllers.Master
{
    [RoutePrefix("Master/Timeline")]
    [Route("{action=index}")]
    public class TimelineController : BaseController
    {
        public const string _baseUri = "/Master/Timeline/";
        public const string _Search = _baseUri + "Search";
        public const string _Upload = _baseUri + "Upload";
        public const string _Template = _baseUri + "Template";
        public const string _Download = _baseUri + "Download";
        public const string _DownloadCheck = _baseUri + "DownloadCheck";
        public DownloadConfig dcOA
        {
            get
            {
                DownloadConfig r = new DownloadConfig();
                return r;
            }
        }

        public DownloadConfig dcDD
        {
            get
            {
                DownloadConfig r = new DownloadConfig();
                return r;
            }
        }
        protected override void Startup()
        {
            Settings.Title = "Service Part Timeline Inquiry";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateRefererRoutePrefix] 
        public ActionResult Search(TimelineSearch param)
        {
            if (!ModelState.IsValid) return ShowErrorMessages();
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            
            
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;

            if (!UserName.Contains("admin") && Company != "1000")
            {
                param.COMPANY_CD = Company;
            }
            int dataType = 0;
            int.TryParse(param.DATA_TYPE, out dataType);

            TimelineData Result = TimelineRepository.Instance.Search(param);
            ViewData["Paging"] = new PagingModel(
                (Result.OrderAssignment.Any())
                ? Result.OrderAssignment.First().RowsCount
                : (Result.Driver.Any()) 
                  ? Result.Driver.First().RowsCount
                  : 0
                , param.CurrentPage, param.RowsPerPage);
            
            if (dataType == 0)
            {
                ViewData["Grid"] = Result.OrderAssignment; 
                
                return PartialView("_TimelineOrderAssignmentGrid");
            }
            else
            {
                ViewData["Grid"] = Result.Driver;
                return PartialView("_TimelineDriverGrid");
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateRefererRoutePrefix]
        public ActionResult Download(TimelineSearch param)
        {
            byte[] ba = new byte[2] { 0x0d, 0x0a };
            return File(ba, System.Net.Mime.MediaTypeNames.Application.Octet, "test.txt");
        }
        
        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateRefererRoutePrefix]
        public ActionResult Upload(int DATA_TYPE=0)
        {
            string fileName;
            SystemMaster SysMaster = SystemMasterRepository.Instance.Search("COMMON", "UPLOAD_DIR");
            if (SysMaster == null)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E"
                    , new object[] { "System Master is not found with [COMMON,UPLOAD_DIR]" }));
            }

            if (!Directory.Exists(SysMaster.SYSTEM_VALUE))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E"
                    , new object[] { SysMaster.SYSTEM_VALUE + " file does not exist" }));
            }

            string UploadFolder = SysMaster.SYSTEM_VALUE;

            var file = Request.Files[0];

            fileName = Path.GetFileName(file.FileName);
            var ext = Path.GetExtension(fileName).ToLower(); 
            if (string.Compare(ext, ".xlsx", StringComparison.InvariantCultureIgnoreCase) != 0)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPASN005E"));
            }

            var path = Path.Combine(UploadFolder, Path.GetFileNameWithoutExtension(file.FileName) + "_" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + ".xlsx");

            file.SaveAs(path);
            var fn = (DATA_TYPE == 0 ? "TM02" : "TM01");
            return RegisterODB(fn, LookupRepository.Instance.GetFunctionName(fn), fn, path);
        }

        [ValidateRefererRoutePrefix]
        [ValidateJsonAntiForgeryToken]
        public ActionResult Template(string type)
        {
            String templateName = "Submanifest (ASN) Template.xlsx";
            string fullName = Path.Combine(HostingEnvironment.MapPath("~/Templates/Upload/ASN"), templateName);
            if (!System.IO.File.Exists(fullName))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { "[" + fullName + "]" }));

            }
            byte[] fileBytes = GetFile(fullName);
            return File(
                fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, templateName);
        }

        [ValidateRefererRoutePrefix]
        [ValidateJsonAntiForgeryToken]
        public ActionResult DownloadCheck(TimelineSearch param)
        {
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;
            string COMPANY_CD = "";

            if (!UserName.Contains("admin") && Company != "1000")
            {
                COMPANY_CD = Company;
            }

            StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor((int.Parse(param.DATA_TYPE) == 0) ? dcOA: dcDD);
            dynamic args = new
            {
                DATA = param
            };
            IWorkbook wb = download.Download("Download/Master/Timeline/OrderAssignment.xlsx", "Master/Timeline/Downloadcheck", false, param);
            return CreateResponse(wb, string.Format("Timeline_OrderAssignment{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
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

