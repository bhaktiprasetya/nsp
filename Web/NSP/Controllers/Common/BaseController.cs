using NPOI.SS.UserModel;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Models.Common;
using NSP.Models.Common.LogMonitoring;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;
using Toyota.Common.Web.Platform;

namespace NSP.Controllers.Common
{
    [EnableCors]
    [CustomFilter]
    public class BaseController : PageController
    {
        public User GetCurrentUser()
        {
            User currentUser = Lookup.Get<User>();
            if (currentUser == null)
            {
                //Dev
                //throw new InvalidOperationException("Bug: User is null");
                currentUser = new User();
                currentUser.Username = "dev";
            }

            return currentUser;
        }

        public String GetCurrentUsername()
        {
            User currentUser = GetCurrentUser();
            return currentUser.Username;
        }

        public String GetCurrentRegistrationNumber()
        {
            User currentUser = GetCurrentUser();
            return currentUser.RegistrationNumber;
        }

        public String GetCurrentUserFullName()
        {
            User currentUser = GetCurrentUser();
            return currentUser.Name;
        }

        public String GetCurrentCompany()
        {
            User currentUser = GetCurrentUser();
            return currentUser.Company.Id;
        }

        public String GetCurrentRole()
        {
            User currentUser = GetCurrentUser();
            if (currentUser.Roles.Count > 0)
            {
                return currentUser.Roles[0].Id;
            }
            else
            {
                return "";
            }
        }

        public JsonResult ShowErrorMessagesJson()
        {
            List<string> ErrorMessages = new List<string>();
            if (!ModelState.IsValid)
            {
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        ErrorMessages.Add(error.ErrorMessage);
                    }
                }
            }

            Response.TrySkipIisCustomErrors = true;
            Response.StatusCode = 400;
            ViewData["Messages"] = ErrorMessages;
            return Json(ErrorMessages);
        }

        public ActionResult RegisterODB(string FunctionId, string FunctionName, string BatchName, string parameter)
        {
            string ModuleId = FunctionId.Substring(0, 2);
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            int processId = LogMonitoringRepository.Instance.StartLog(FunctionId, ModuleId, GetCurrentUsername());
            if (string.IsNullOrEmpty(FunctionName) && string.IsNullOrEmpty(BatchName))
            {
                controllerName = FunctionId;
            }
            string messageText = MessageRepository.Instance.getTextMessage("MNSPSTD001I", new object[] { "Submitting to Batch Queue" });
            LogMonitoringRepository.Instance.WriteLog(processId.ToString(), GetCurrentUsername(), "MNSPSTD001I", messageText, "Batch Queue Registration");
            ODBRepository.Instance.RegisterQueue(BatchName == null ? FunctionId : BatchName, controllerName, GetCurrentUsername(), processId.ToString(), parameter, GetCurrentCompany());
            messageText = MessageRepository.Instance.getTextMessage("MNSPSTD001I", new object[] { "Submitting to Batch Queue" });
            LogMonitoringRepository.Instance.WriteLog(processId.ToString(), GetCurrentUsername(), "MNSPSTD001I", messageText + " Waiting for Batch Execution.", "Batch Queue Registration");

            var messages = MessageRepository.Instance.GetMessage("MNSPSTD008I");
            var message = messages.ToArray()[0];
            messageText = message.MSG_ID + ": " + message.MSG_TEXT.Replace("{1}", "<a href=\"#\" class=\"alert-link\" data-csp-click=\"csp-run-message-action\" data-csp-action=\"$.crud.doOpenLogDetail('{1}','#logdetail-container')\">{1}</a>");

            messageText = String.Format(messageText, new object[] { FunctionName, processId });
            return ShowInfoMessages(messageText);
        }


        public ActionResult RegisterODBInvoice(string FunctionId, string FunctionName, string BatchName, string parameter, int processId)
        {
            string ModuleId = FunctionId.Substring(0, 2);
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            //LogMonitoringRepository.Instance.StartLog(FunctionId, ModuleId, GetCurrentUsername());
            string messageText = MessageRepository.Instance.getTextMessage("MNSPSTD001I", new object[] { "Submitting to Batch Queue" });
            LogMonitoringRepository.Instance.WriteLog(processId.ToString(), GetCurrentUsername(), "MNSPSTD001I", messageText, "Batch Queue Registration");
            ODBRepository.Instance.RegisterQueue(BatchName == null ? FunctionId : BatchName, BatchName, GetCurrentUsername(), processId.ToString(), parameter, GetCurrentCompany());
            messageText = MessageRepository.Instance.getTextMessage("MNSPSTD001I", new object[] { "Submitting to Batch Queue" });
            LogMonitoringRepository.Instance.WriteLog(processId.ToString(), GetCurrentUsername(), "MNSPSTD001I", messageText + " Waiting for Batch Execution.", "Batch Queue Registration");


            var messages = MessageRepository.Instance.GetMessage("MNSPSTD024I");
            var message = messages.ToArray()[0];
            messageText = message.MSG_ID + ": " + message.MSG_TEXT.Replace("{1}", "<a href=\"#\" class=\"alert-link\" data-csp-click=\"csp-run-message-action\" data-csp-action=\"$.crud.doOpenLogDetail('{1}','#logdetail-container')\">{1}</a>");

            messageText = String.Format(messageText, new object[] { FunctionName, processId });
            return ShowInfoMessages(messageText);
        }

        public void RegisterODBWithoutLog(string FunctionId, string FunctionName, string BatchName, string parameter, int processId)
        {
            string ModuleId = FunctionId.Substring(0, 2);
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            //int processId = LogMonitoringRepository.Instance.StartLog(FunctionId, ModuleId, GetCurrentUsername());

            string messageText = MessageRepository.Instance.getTextMessage("MNSPSTD001I", new object[] { "Submitting to Batch Queue" });
            LogMonitoringRepository.Instance.WriteLog(processId.ToString(), GetCurrentUsername(), "MNSPSTD001I", messageText, "Batch Queue Registration");
            ODBRepository.Instance.RegisterQueue(BatchName == null ? FunctionId : BatchName, BatchName, GetCurrentUsername(), processId.ToString(), parameter, GetCurrentCompany());
            messageText = MessageRepository.Instance.getTextMessage("MNSPSTD001I", new object[] { "Submitting to Batch Queue" });
            LogMonitoringRepository.Instance.WriteLog(processId.ToString(), GetCurrentUsername(), "MNSPSTD001I", messageText + " Waiting for Batch Execution.", "Batch Queue Registration");
        }

        public ActionResult GetLogMessage(string FunctionId, string FunctionName, int processId)
        {
            string messageText = "";

            var messages = MessageRepository.Instance.GetMessage("MNSPSTD008I");
            var message = messages.ToArray()[0];
            messageText = message.MSG_ID + ": " + message.MSG_TEXT.Replace("{1}", "<a href=\"#\" class=\"alert-link\" data-csp-click=\"csp-run-message-action\" data-csp-action=\"$.crud.doOpenLogDetail('{1}','#logdetail-container')\">{1}</a>");

            messageText = String.Format(messageText, new object[] { FunctionName, processId });
            return ShowInfoMessages(messageText);
        }



        public ActionResult ShowInfoMessages(string messages)
        {
            List<string> ErrorMessages = new List<string>();

            ErrorMessages.Add(messages);
            ViewData["Messages"] = ErrorMessages;
            return PartialView("~/Views/Shared/_MessagePanel.cshtml");
        }

        public ActionResult ShowInfoMessages(string[] messages)
        {

            ViewData["Messages"] = messages;
            return PartialView("~/Views/Shared/_MessagePanel.cshtml");
        }

        public ActionResult ShowInfoMessages(List<string> messages)
        {
            List<string> Messages = new List<string>();
            foreach (string message in messages)
            {
                Messages.Add(message);
            }

            ViewData["Messages"] = Messages;
            return PartialView("~/Views/Shared/_MessagePanel.cshtml");
        }

        public ActionResult ShowErrorMessagesRelease(List<string> param)
        {
            List<string> ErrorMessages = new List<string>();
            foreach (string error in param)
            {
                ErrorMessages.Add(error);
            }

            Response.StatusCode = 400;
            ViewData["Messages"] = ErrorMessages;
            return PartialView("~/Views/Shared/_MessagePanel.cshtml");
        }


        public ActionResult ShowErrorMessages()
        {
            List<string> ErrorMessages = new List<string>();
            if (!ModelState.IsValid)
            {
                bool propertyNotExists = false;
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        ErrorMessages.Add(error.ErrorMessage);
                        if (error.ErrorMessage.Contains("extra properties that are not allowed"))
                        {
                            propertyNotExists = true;
                        }
                    }
                }
                if (propertyNotExists)
                {
                    throw new RefererException();
                }
            }
            Response.StatusCode = 400;
            ViewData["Messages"] = ErrorMessages;
            return PartialView("~/Views/Shared/_MessagePanel.cshtml");
        }
        public ActionResult ShowErrorMessages(string messages)
        {
            List<string> ErrorMessages = new List<string>();
            Response.StatusCode = 400;
            ErrorMessages.Add(messages);
            ViewData["Messages"] = ErrorMessages;
            return PartialView("~/Views/Shared/_MessagePanel.cshtml");
        }

        public ActionResult ShowErrorMessages(List<string> messages)
        {
            Response.StatusCode = 400;
            ViewData["Messages"] = messages;
            return PartialView("~/Views/Shared/_MessagePanel.cshtml");
        }

        public ActionResult ShowErrorMessagesMM()
        {
            List<string> ErrorMessages = new List<string>();
            if (!ModelState.IsValid)
            {
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        string message = error.ErrorMessage;
                        if (message.Contains("MCSTSTD004E"))
                        {
                            message = message.Replace("MCSTSTD004E", "MMMSTD005E");
                        }
                        ErrorMessages.Add(message);
                    }
                }
            }
            Response.StatusCode = 400;
            ViewData["Messages"] = ErrorMessages;
            return PartialView("~/Views/Shared/_MessagePanelMM.cshtml");
        }

        protected ActionResult Download(DownloadConfig downloadConfig, String downloadFileName, string sqlFiles, bool removePaging, params object[] args)
        {
            try
            {
                //XlsxDownloadProcessor download = new XlsxDownloadProcessor(downloadConfig);
                StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(downloadConfig);
                IWorkbook wb = download.Download(sqlFiles, removePaging, args);
                using (var exportData = new MemoryStream())
                {
                    wb.Write(exportData);
                    string saveAsFileName = downloadFileName + string.Format("_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now);
                    byte[] bytes = exportData.ToArray();
                    wb.Close();
                    Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
                    return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        saveAsFileName);
                }
            }
            catch (Exception e)
            {
                return ShowErrorMessages(e.Message);
            }
        }
        /*public  UserNameDescription GetCurrentUserNameDescription(this PageController controller, string noReg)
        {
            Toyota.Common.Database.IDBContext db = DatabaseManager.Instance.GetContext();
            IEnumerable<UserNameDescription> result = db.Fetch<UserNameDescription>("Common/GetUserNameDescription", new { NO_REG = noReg });
            db.Close();
            return result.Any() ? result.FirstOrDefault() : new UserNameDescription();
        }*/


        protected void SendDataAsAttachment(string fileName, byte[] data)
        {
            Response.Clear();
            //Response.ContentType = result.MimeType;
            Response.Cache.SetCacheability(HttpCacheability.Private);
            Response.Expires = -1;
            Response.Buffer = true;

            Response.ContentType = "application/octet-stream";
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Response.ContentType = "application/vnd.ms-excel";

            Response.AddHeader("Content-Length", Convert.ToString(data.Length));

            Response.AddHeader("Content-Disposition", string.Format("{0};FileName=\"{1}\"", "attachment", fileName));
            Response.AddHeader("Set-Cookie", "fileDownload=true; path=/");

            Response.BinaryWrite(data);
            Response.End();
        }

        protected byte[] GetFile(string s)
        {
            System.IO.FileStream fs = System.IO.File.OpenRead(s);
            byte[] data = new byte[fs.Length];
            int br = fs.Read(data, 0, data.Length);
            if (br != fs.Length)
                throw new System.IO.IOException(s);
            return data;
        }


        [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
        public class ValidateJsonAntiForgeryTokenAttribute : FilterAttribute, IAuthorizationFilter
        {
            public void OnAuthorization(AuthorizationContext filterContext)
            {

                if (filterContext == null)
                {
                    throw new ArgumentNullException("filterContext");
                }

                var httpContext = filterContext.HttpContext;
                var cookie = httpContext.Request.Cookies[AntiForgeryConfig.CookieName];
                var token = httpContext.Request.Headers["__RequestVerificationToken"];
                /*if (token == null)
                {
                    token = httpContext.Request.Params["__RequestVerificationToken"];
                }*/
                try
                {
                    AntiForgery.Validate(cookie != null ? cookie.Value : null, token);
                }
                catch (Exception e)
                {
                    AntiForgery.Validate(cookie != null ? cookie.Value : null, "");

                }


            }
        }

        [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method,
                AllowMultiple = true, Inherited = true)]
        public class EnableCorsAttribute : FilterAttribute, IActionFilter
        {
            private const string IncomingOriginHeader = "Origin";
            private const string OutgoingOriginHeader = "Access-Control-Allow-Origin";
            private const string OutgoingMethodsHeader = "Access-Control-Allow-Methods";
            private const string OutgoingAgeHeader = "Access-Control-Max-Age";

            public void OnActionExecuted(ActionExecutedContext filterContext)
            {
                // Do nothing
            }

            public void OnActionExecuting(ActionExecutingContext filterContext)
            {
                var isLocal = filterContext.HttpContext.Request.IsLocal;
                var originHeader =
                     filterContext.HttpContext.Request.Headers.Get(IncomingOriginHeader);
                var response = filterContext.HttpContext.Response;

                if (!String.IsNullOrWhiteSpace(originHeader)
                    && (isLocal || IsAllowedOrigin(originHeader)))
                {
                    response.AddHeader(OutgoingOriginHeader, originHeader);
                    response.AddHeader(OutgoingMethodsHeader, "*");
                    response.AddHeader(OutgoingAgeHeader, "3600");
                }
            }

            protected bool IsAllowedOrigin(string origin)
            {
                string listAllowedOrigin = "https://va14.toyota.co.id/, https://nsp-dev.toyota.co.id/";
                return (origin.Contains(listAllowedOrigin));
            }
        }



    }
}
