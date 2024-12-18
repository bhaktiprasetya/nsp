using Ganss.Xss;
using NPOI.SS.UserModel;
using NSP.Common.ExceptionHandler;
using NSP.Common.Helpers;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.TimelineParent.Timeline;
using System;
using System.IO;
using System.Linq;
using System.util;
using System.Web.Hosting;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.TimelineParent
{
    [RoutePrefix("TimelineParent/Timeline")]
    [Route("{action=index}")]
    public class TimelineController : BaseController
    {
        public const string _baseUri = "/TimelineParent/Timeline/";
        public const string _Search = _baseUri + "Search";
        public const string _Upload = _baseUri + "Upload";
        public const string _Template = _baseUri + "Template";
        public const string _Download = _baseUri + "Download";
        public const string _DownloadCheck = _baseUri + "DownloadCheck";

        //_htmlEncoder = htmlEncoder;
        //_javaScriptEncoder = javascriptEncoder;
        //_urlEncoder = urlEncoder;
        protected override void Startup()
        {
            Settings.Title = "Service Part Timeline Inquiry";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (!IsValidReferer)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]

        public ActionResult Search(TimelineSearch param)
        {
            if (!ModelState.IsValid) return ShowErrorMessages();
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            
            if (param.DATA_TYPE.Any(ch => !char.IsLetterOrDigit(ch)))
                return ShowErrorMessages();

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

            int counts = 0;
            if (dataType == 0 && Result.OrderAssignment.Any())
            {
                counts = Result.OrderAssignment[0].RowsCount;
            }
            else if (dataType == 1 && Result.Driver.Any())
            {
                counts = Result.Driver[0].RowsCount;
            }
            else
            {
                counts = 0;
            }

             ViewData["Paging"] = new PagingModel(counts, param.CurrentPage, param.RowsPerPage);
            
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
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Download(TimelineSearch param)
        {
            string[] finama = new string[2] { "OrderAssignment", "Driver" };
            string[] qry = new string[2] { "OrderAssignment", "Driver" }; 
            int dataType = 0;
            int.TryParse(param.DATA_TYPE, out dataType);
            if ((dataType > 1)  || (dataType < 0)) {
                return ShowErrorMessages("Data type not selected properly");
            }
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;
            if (!UserName.Contains("admin") && Company != "1000")
            {
                param.COMPANY_CD = Company;
            }

            DownloadConfig dc = null;
            if (dataType == 0)
            {
                dc = (new TimelineOrderAssignment()).GetType().AsDownloadConfig(2);
            }
            else 
            {
                dc = (new TimelineDriver()).GetType().AsDownloadConfig(2);
            } 
            return               
                this.Download(dc
                , "Download/TimelineParent/Timeline/" + finama[dataType] + ".xlsx"
                , "TimelineParent/Timeline/Get" + qry[dataType]
                , true, new
                {
                    page = param.CurrentPage,                    
                    param.RowsPerPage,                    
                    SUP = string.IsNullOrEmpty(param.SUPPLIER_CD) ? param.COMPANY_CD : param.SUPPLIER_CD,
                    RTE = param.ROUTE_CD ?? "",
                    DFR = param.DATE_FROM ?? "",
                    DTO = param.DATE_TO ?? "",
                    param.IDLIST,
                    param.TL_TYPE
                }); 
        }

        
        private ActionResult Download(DownloadConfig d, string templateFile, string sql, bool removePaging, params object[] args)
        {
            try
            {
                StreamingXlsxDownloadProcessor x = new StreamingXlsxDownloadProcessor(d);
                IWorkbook wb = x.Download(templateFile, sql, removePaging, args);
                string oFn = Path.GetFileNameWithoutExtension(templateFile) + DateTime.Now.ToString("_yyyyMMdd-HHmmss") + ".xlsx";
                using (var exportData = new MemoryStream())
                {
                    wb.Write(exportData);
                    byte[] bytes = exportData.ToArray();
                    wb.Close();
                    Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                    return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", oFn);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message
                     + "\r\n" + ex.StackTrace);
                return ShowErrorMessages(ex.Message);
            }
        }


        [HttpPost]
        public ActionResult Upload(int DATA_TYPE=0)
        {
            string fileName;
            SystemMaster SysMaster = SystemMasterRepository.Instance.Search("COMMON", "UPLOAD_DIR");
            if (SysMaster == null)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E"
                    , "System Master is not found with [COMMON,UPLOAD_DIR]" ));
            }

            if (!Directory.Exists(SysMaster.SYSTEM_VALUE))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E"
                    , SysMaster.SYSTEM_VALUE + " file does not exist"));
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
            try
            {
                file.SaveAs(path);
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E"
                    ,  $"failed saving excel to '{path}' {ex.Message}"));
            }
            var fn = (DATA_TYPE == 0 ? "TM02" : "TM01");
            return RegisterODB(fn, null, null, path);
        }

        public ActionResult Template(string DATA_TYPE="0")
        {
            string[] unm = new string[] { "TM02", "TM01" };
            int dt = 0;
            int.TryParse(DATA_TYPE, out dt);
            string templateName = ".xlsx";
            if (dt >= 0 && dt < unm.Length)
            {
                templateName = string.Concat(unm[dt], (templateName));
            }
            string fullName = Path.Combine(HostingEnvironment.MapPath("~/Templates/Upload/TimelineParent"), templateName);
            if (!System.IO.File.Exists(fullName))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { fullName  }));
            }
            byte[] fileBytes = GetFile(fullName);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, templateName);
        }

        public ActionResult DownloadCheck(TimelineSearch param)
        {
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;
            string[] finama = new string[2] { "TM02D", "TM01D" };
            string[] qry = new string[2] { "OrderAssignment", "Driver" };
            int dataType = 0;
            int.TryParse(param.DATA_TYPE, out dataType);
            if ((dataType > 1) || (dataType < 0))
            {
                return ShowErrorMessages("Data type not selected properly");
            }
            if (!UserName.Contains("admin") && Company != "1000")
            {
                param.COMPANY_CD = Company;
            }
            DownloadConfig dc = null;
            if (dataType == 0)
            {
                dc = (new TimelineOrderAssignment()).GetType().AsDownloadConfig();
            }
            else
            {
                dc = (new TimelineDriver()).GetType().AsDownloadConfig();
            }
            return base.Download(dc
                , finama[dataType] 
                , "TimelineParent/Timeline/get" + qry[dataType]
                , true, new
                {
                    page = param.CurrentPage,
                    param.RowsPerPage,
                    SUP = param.SUPPLIER_CD ?? "",
                    RTE = param.ROUTE_CD ?? "",
                    DFR = param.DATE_FROM ?? "",
                    DTO = param.DATE_TO ?? ""
                });
        }
    }
}

