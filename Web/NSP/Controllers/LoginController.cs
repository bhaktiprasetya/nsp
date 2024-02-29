using hrportal.Controllers;
using System;
using System.Web;
using Toyota.Common.Web.Platform;
using NSP.Common.Models;
using NSP.Models.Common;
using NSP.Models.Common.LogMonitoring;
using NSP.Common;

namespace NSP.Controllers
{
    public class LoginController : OtpController
    {

        protected override void Startup()
        {
            BaseResult urlbase = new BaseResult();

            ViewData["baseurl"] = urlbase.GetBaseUrl();
            base.Startup();
            Settings.Title = "Login";
            string autolog = Request.Params["autologin"];
            string username = Request.Params["username"];
            string password = Request.Params["password"];
            ViewData["autologin"] = autolog;
            ViewData["username"] = username;
            ViewData["password"] = password;



            var myCookie = new HttpCookie("VisionCookies", "VISIONBA190-gZjaHJvbWUyDAgAEEUYORixAxiABDIGCAEQRRhAMgkIAhAjGCcYigUyCggDEAAYsQMYgAQyDQgEEAAYgw");
            SameSiteCookie.SetSameSite(myCookie, SameSiteMode.Strict);

            // Add the cookie to the response
            Response.Cookies.Add(myCookie);
        }

        public string LoginAttempt(string username)
        {
            /*
            string total = "1";
            bool reset = false;
            string LockTimeLogin = SystemMasterRepository.Instance.Search("SETTING", "LOCK_LOGIN").SYSTEM_VAL_TXT;
            string MaxLogin = SystemMasterRepository.Instance.Search("SETTING", "MAX_LOGIN_FALSE").SYSTEM_VAL_TXT;
            if (Request.Cookies["LockTime"] != null)
            {
                var LockTime = new DateTime(Convert.ToInt64(Request.Cookies["LockTime"].Value));
                if (LockTime > DateTime.Now)
                {
                    return "Your login process has been locked out for "+ LockTimeLogin + " minutes due to multiple failed login attempts.";
                }
                else
                {
                    reset = true;
                    Response.Cookies["loginAttempt"].Value = "0";
                }
            }

            if (Request.Cookies["loginAttempt"] != null)
            {
                total = Request.Cookies["loginAttempt"].Value.ToString();
                if (reset)
                {
                    Response.Cookies["LockTime"].Expires = DateTime.Now.AddDays(-1);
                    total = "0";
                }

                Response.Cookies["loginAttempt"].Value = (Int32.Parse(total) + 1).ToString();
            }
            else
            {
                Response.Cookies["loginAttempt"].Value = "1";
            }
            */

            string LockTimeLogin = Constant.LockLogin;
            string MaxLogin = Constant.MaxLoginFalse;
            long ProcessId = LogMonitoringRepository.Instance.GetProcessId();
            int CheckLockLogin = LoginRepository.Instance.CheckLockLogin(ProcessId.ToString(),username, Int32.Parse(MaxLogin), Int32.Parse(LockTimeLogin));
            if (CheckLockLogin==1)
            {
                //Response.Cookies["LockTime"].Value = DateTime.Now.AddMinutes(Int32.Parse(LockTimeLogin)).Ticks.ToString();
                return "Your login process has been locked out for " + LockTimeLogin + "  minutes due to multiple failed login attempts.";
            }
            else
            {
                return "ReLogin";
            }
        }


        public string ReleaseLock(string username)
        {
            string result = "";
            LoginRepository.Instance.ReleaseLockLogin(username);
            return result;
        }

    }
}
