using hrportal.Controllers;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Models;
using NSP.Common.Validation;
using NSP.Models.Common;
using NSP.Models.Common.LogMonitoring;
using System;
using System.Web;
using System.Web.Mvc;

namespace NSP.Controllers
{

    [RoutePrefix("Login")]
    [Route("{action=index}")]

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



            var myCookie = new HttpCookie("NSPCookies", "NSPEA021-gZjaHJvbWUyDAgAEEUYORixAxiABDIGCAEQRRhAMgkIAhAjGCcYigUyCggDEAAYsQMYgAQyDQgEEAAYgw");
            SameSiteCookie.SetSameSite(myCookie, SameSiteMode.Strict);

            // Add the cookie to the response
            Response.Cookies.Add(myCookie);

            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]);
            if (!IsValidReferer)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        public String LoginAttempt(string username)
        {
            if (Request.QueryString.Count > 0)
            {
               Response.StatusCode = 400;
               return "Query String not Allowed"; // redirect to /
            }
                string LockTimeLogin = Constant.LockLogin;
                string MaxLogin = Constant.MaxLoginFalse;
                long ProcessId = LogMonitoringRepository.Instance.GetProcessId();
                int CheckLockLogin = LoginRepository.Instance.CheckLockLogin(ProcessId.ToString(), username, Int32.Parse(MaxLogin), Int32.Parse(LockTimeLogin));
                if (CheckLockLogin == 1)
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
