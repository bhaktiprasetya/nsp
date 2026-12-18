using hrportal.Controllers;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Models;
using NSP.Commons.Models;
using NSP.Models.Common;
using NSP.Models.Common.LogMonitoring;
using System;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using Toyota.Common.Web.Platform;
using BaseResult = NSP.Models.Common.BaseResult;

namespace NSP.Controllers
{

    [RoutePrefix("Login")]
    [Route("{action=index}")]

    public class LoginController : LoginPageController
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


            string randomAuthToken = Guid.NewGuid().ToString("N");
            Session["Session_Id"] = randomAuthToken;
            HttpCookie antiFixationCookie = new HttpCookie("Session_Id", randomAuthToken);
            Response.Cookies.Add(antiFixationCookie);
            DateTime utcNow = DateTime.UtcNow;

            TimeSpan offset = TimeSpan.FromHours(-7);
            DateTime gmtMinus7 = utcNow.Add(offset);

            string sessionValue = Guid.NewGuid().ToString("N") + gmtMinus7.ToString("yyyyMMddHHmmss");

            var myCookie = new HttpCookie("NSPCookies", sessionValue);

            Response.Cookies.Add(myCookie);

           /* bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]);
            if (!IsValidReferer)
            {
                throw new RefererException();
            }*/
        }
    }
}
