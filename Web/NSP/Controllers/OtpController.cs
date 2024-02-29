using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
//using hrportal.Models;
//using hrportal.ApiModels;
//using hrportal.ApiRepository;
using Toyota.Common.Credential;
using System.Web.Security;
using Toyota.Common.Web.Platform;
using System.Security.Cryptography;
using System.Security;
using System.Text;
using System.Configuration;
//using hrportal.Models;
using NSP.Models.Common;
using NSP.Commons.Models;

namespace hrportal.Controllers
{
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
        public JsonResult Auth(string username, string password)
        {
            MobileOutputModel output = new MobileOutputModel();

            MvcHtmlString str = AjaxLogin(username, password);
            string mfaPath = ConfigurationManager.AppSettings["MfaUrl"];

            if (str.ToString() == "true")
            {
                string OtpConfig = "0";// SystemMasterRepository.Instance.Search("SETTING", "OTP_ENABLE").SYSTEM_VAL_TXT;

                var url = new Uri(Request.Url, Url.Content("~"));

                if(OtpConfig == "1")
                {
                    User currentUser = Lookup.Get<User>();
                    output.status = true;
                    output.data = new { url = mfaPath + "/mfa/authorize?appId="+ appId + "&Uid=" + username + "&url=" + url + "login/mfacallback" };
                    output.message = "";

                    Session["Encrypt_OtpAuth1"] = EncryptString(username);
                    Session["Encrypt_OtpAuth2"] = EncryptString(password);

                    AjaxLogout();
                }
                else
                {
                    output.status = true;
                    output.data = new { url = "/Home" };
                }
            }
            else
            {
                output.message = "Invalid username and password";
            }

            return Json(output, JsonRequestBehavior.AllowGet);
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