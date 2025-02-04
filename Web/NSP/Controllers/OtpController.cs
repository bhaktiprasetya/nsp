//using hrportal.Models;
using NSP.Common.Validation;
using NSP.Commons.Models;
using NSP.Models.Common.LogMonitoring;
using NSP.Models.Common;
using System;
using System.Configuration;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http;
using System.Web.Mvc;
//using hrportal.Models;
//using hrportal.ApiModels;
//using hrportal.ApiRepository;
using Toyota.Common.Credential;
using Toyota.Common.Web.Platform;
using NSP.Common;
using NSP.Common.ExceptionHandler;

namespace hrportal.Controllers
{
    [NSP.Controllers.Common.BaseController.EnableCors]
    [CustomFilter]
    public class OtpController : LoginPageController
    {
        static byte[] entropy = Encoding.Unicode.GetBytes(ConfigurationManager.AppSettings["MfaSecretKey"]);
        private string appId = "NSP";

        public static string EncryptString(String input)
        {
            byte[] encryptedData = ProtectedData.Protect(Encoding.Unicode.GetBytes(input), entropy, DataProtectionScope.LocalMachine);
            return Convert.ToBase64String(encryptedData);
        }

        public static String DecryptString(string encryptedData)
        {
            try
            {
                byte[] decryptedData = ProtectedData.Unprotect(Convert.FromBase64String(encryptedData), entropy, DataProtectionScope.LocalMachine);
                return Encoding.Unicode.GetString(decryptedData);
            }
            catch
            {
                return "";
            }
        }

        public ActionResult Auth(string username, string password)
        {

            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]);
            if (!IsValidReferer)
            {
                throw new RefererException();
            }

            MobileOutputModel output = new MobileOutputModel();

            MvcHtmlString str = AjaxLogin(username, password);
            string mfaPath = ConfigurationManager.AppSettings["MfaUrl"];

            string LockTimeLogin = Constant.LockLogin;
            string MaxLogin = Constant.MaxLoginFalse;
            long ProcessId = LogMonitoringRepository.Instance.GetProcessId();
            int CheckLockLogin = LoginRepository.Instance.CheckLockLogin(ProcessId.ToString(), username, Int32.Parse(MaxLogin), Int32.Parse(LockTimeLogin));
            
            if (CheckLockLogin == 1)
            {
                Response.StatusCode = 403;
                output.message = "Your login process has been locked out for " + LockTimeLogin + "  minutes due to multiple failed login attempts.";
            }
            else {
                if (str.ToString() == "true")
                {
                    string OtpConfig = "0";// SystemMasterRepository.Instance.Search("SETTING", "OTP_ENABLE").SYSTEM_VAL_TXT;

                    var url = new Uri(Request.Url, Url.Content("~"));

                    if (OtpConfig == "1")
                    {
                        User currentUser = Lookup.Get<User>();
                        output.status = true;
                        output.data = new { url = mfaPath + "/mfa/authorize?appId=" + appId + "&Uid=" + username + "&url=" + url + "login/mfacallback" };
                        output.message = "";

                        Session["Encrypt_OtpAuth1"] = EncryptString(username);
                        Session["Encrypt_OtpAuth2"] = EncryptString(password);

                        AjaxLogout();
                    }
                    else
                    {
                        Response.StatusCode = 200;
                        output.status = true;
                        output.data = new { url = "/Home" };
                    }
                }
                else
                {
                    Response.StatusCode = 403;
                    output.message = "Invalid username and password";
                }
            }
            //throw new HttpResponseException(HttpStatusCode.Unauthorized);
            return Json(output, JsonRequestBehavior.DenyGet);
        }

        public ActionResult MfaCallback()
        {
            String encrypted1 = Session["Encrypt_OtpAuth1"].ToString();
            String encrypted2 = Session["Encrypt_OtpAuth2"].ToString();

            MvcHtmlString str = AjaxLogin(DecryptString(encrypted1), DecryptString(encrypted2));
            Session["Encrypt_OtpAuth1"] = null;
            Session["Encrypt_OtpAuth2"] = null;

            if (str.ToString() == "true")
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }

        }
    }
}