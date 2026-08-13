//using Toyota.Common.Web.Platform
using NPOI.SS.Formula.Functions;
using NSP.Common;
using NSP.Controllers.Common;
using System;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using Toyota.Common;
using Toyota.Common.Configuration;
using Toyota.Common.Credential;
using Toyota.Common.Web.Platform;

//namespace Toyota.Common.Web.Platform;

public class LoginPageV2Controller : PageController
{
    [HttpPost]
    public MvcHtmlString AjaxLogin(string username, string password)
    {
        base.Lookup.Clear();
        if (ApplicationSettings.Instance.Security.UseCustomAuthenticationRule)
        {
            IAuthenticationRule authenticationRule = ProviderRegistry.Instance.Get<IAuthenticationRule>();
            if (!authenticationRule.IsNull())
            {
                bool flag = authenticationRule.Authenticate(base.Request, base.Session);
                return new MvcHtmlString(Convert.ToString(flag).ToLower());
            }
        }

        if (ApplicationSettings.Instance.Security.SimulateAuthenticatedSession && !ApplicationSettings.Instance.Security.SimulatedAuthenticatedUser.IsNull())
        {
            User simulatedAuthenticatedUser = ApplicationSettings.Instance.Security.SimulatedAuthenticatedUser;
            string username2 = simulatedAuthenticatedUser.Username;
            string password2 = simulatedAuthenticatedUser.Password;
            if (!string.IsNullOrEmpty(username2) && !string.IsNullOrEmpty(password2) && username2.Equals(username) && password2.Equals(password))
            {
                _SaveAuthenticatedUser(simulatedAuthenticatedUser);
                return new MvcHtmlString("true");
            }
        }

        IUserProvider userProvider = ProviderRegistry.Instance.Get<IUserProvider>();
        if (userProvider != null)
        {
            userProvider.IsSimulateDatabase = ApplicationSettings.Instance.Security.SimulateAuthenticatedSession;
            userProvider.IsPasswordEncrypted = ApplicationSettings.Instance.Security.Encrypt;
            User user = userProvider.IsUserAuthentic(username, password);
            string text = "";
            text = userProvider.getSystemConfigVal("System", "BaseUrl");
            if (user != null)
            {
                // ====================================================================
                // FIX FOR VAPT: SECONDARY COOKIE (Anti-Session Fixation)
                // ====================================================================

                if (Request.Cookies["Session_Id"] != null)
                {
                    var oldCookie = new HttpCookie("Session_Id");
                    oldCookie.Expires = DateTime.Now.AddDays(-1); // Expire immediately
                    Response.Cookies.Add(oldCookie);
                }

                string randomAuthToken = Guid.NewGuid().ToString("N");
                base.Session["Session_Id"] = randomAuthToken;
                HttpCookie antiFixationCookie = new HttpCookie("Session_Id", randomAuthToken);
                base.Response.Cookies.Add(antiFixationCookie);

                _SaveAuthenticatedUser(user);
                if (ApplicationSettings.Instance.Security.EnableSingleSignOn)
                {
                    ISingleSignOnClient singleSignOnClient = EssentialProviders.Instance.SingleSignOnClient;
                    ISingleSignOnProvider singleSignOnProvider = EssentialProviders.Instance.SingleSignOnProvider;
                    string text2 = singleSignOnProvider.isLogin(user.Username, base.Request.UserHostName, base.Request.UserHostAddress, base.Request.Browser.Browser, base.Request.Browser.Version, base.Request.Browser.IsMobileDevice);
                    if (!string.IsNullOrEmpty(text2))
                    {
                        singleSignOnProvider.Logout(text2);
                    }

                    text2 = singleSignOnProvider.Login(user.Username, password, base.Request.UserHostName, base.Request.UserHostAddress, base.Request.Browser.Browser, base.Request.Browser.Version, base.Request.Browser.IsMobileDevice);
                    if (string.IsNullOrEmpty(text2))
                    {
                        base.Lookup.Remove<User>();
                        return new MvcHtmlString("false");
                    }

                    if (text2 == "MaximumLoginReached")
                    {
                        return new MvcHtmlString("MaximumLoginReached");
                    }

                    string value = HttpServerUtility.UrlTokenEncode(Encoding.UTF8.GetBytes(text2));
                    HttpCookie httpCookie = base.Request.Cookies[GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID];
                    if (httpCookie.IsNull())
                    {
                        httpCookie = new HttpCookie(GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID, value);
                    }
                    else
                    {
                        httpCookie.Value = value;
                    }

                    httpCookie.Expires = DateTime.Now.AddMinutes(user.SessionTimeout * 2);
                    httpCookie.Domain = text;
                    base.Response.Cookies.Add(httpCookie);
                    SSOSessionStorage.Instance.Save(text2, base.Lookup);
                    SSOSessionLookupListener.RemoveExistingInstance(base.Lookup);
                    base.Lookup.AddEventListener(new SSOSessionLookupListener(text2));
                }

                return new MvcHtmlString("true");
            }
        }

        return new MvcHtmlString("false");
    }

    [HttpPost]
    public ActionResult Login(string username, string password)
    {
        MvcHtmlString mvcHtmlString = AjaxLogin(username, password);
        string text = mvcHtmlString.ToHtmlString();
        if (text.Equals("true"))
        {
            return Redirect(base.Descriptor.BaseUrl + "/" + ApplicationSettings.Instance.Runtime.HomeController);
        }

        if (text.StartsWith("confirm"))
        {
            string[] array = text.Split(':');
            return Redirect(base.Descriptor.BaseUrl + "/" + ApplicationSettings.Instance.Security.SSOLoginConfirmationController + "?user=" + array[1]);
        }

        return Redirect(base.Descriptor.BaseUrl + "/" + ApplicationSettings.Instance.Security.LoginController);
    }

    public MvcHtmlString AjaxLogout()
    {
        if (!ApplicationSettings.Instance.Security.EnableAuthentication || ApplicationSettings.Instance.Security.SimulateAuthenticatedSession)
        {
            return new MvcHtmlString("false");
        }

        User obj = base.Lookup.Get<User>();
        bool flag = !obj.IsNull();
        if (flag && ApplicationSettings.Instance.Security.EnableSingleSignOn)
        {
            string text = null;
            HttpCookie httpCookie = null;
            if (base.Request.Cookies.AllKeys.Contains(GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID))
            {
                httpCookie = base.Request.Cookies[GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID];
                text = Encoding.UTF8.GetString(HttpServerUtility.UrlTokenDecode(httpCookie.Value));
                if (!string.IsNullOrEmpty(text))
                {
                    EssentialProviders.Instance.SingleSignOnProvider.Logout(text);
                    httpCookie.Value = null;
                    httpCookie.Expires = DateTime.Now.AddDays(-1.0);
                    base.Response.Cookies.Add(httpCookie);
                    SSOSessionStorage.Instance.Delete(text);
                }
                else
                {
                    flag = false;
                }
            }
        }

        if (flag)
        {
            base.Lookup.Remove<User>();
            base.Session.Remove("_tdkAuthorizedApplicationMenu");
        }

        return new MvcHtmlString(flag ? "true" : "false");
    }

    public ActionResult Logout()
    {
        if (!ApplicationSettings.Instance.Security.EnableAuthentication || ApplicationSettings.Instance.Security.SimulateAuthenticatedSession)
        {
            return null;
        }

        MvcHtmlString mvcHtmlString = AjaxLogout();
        if (mvcHtmlString.ToHtmlString().Equals("false"))
        {
            return Redirect(base.Descriptor.BaseUrl + "/" + ApplicationSettings.Instance.Runtime.HomeController);
        }

        return Redirect(base.Descriptor.BaseUrl + "/" + ApplicationSettings.Instance.Security.LoginController);
    }

    [HttpPost]
    public MvcHtmlString IsLocked()
    {
        SecuritySettings security = ApplicationSettings.Instance.Security;
        if (security.EnableAuthentication && security.EnableSingleSignOn)
        {
            string text = null;
            if (base.Request.Cookies.AllKeys.Contains(GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID))
            {
                HttpCookie httpCookie = base.Request.Cookies[GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID];
                text = Encoding.UTF8.GetString(HttpServerUtility.UrlTokenDecode(httpCookie.Value));
            }

            if (!string.IsNullOrEmpty(text))
            {
                bool flag = EssentialProviders.Instance.SingleSignOnClient.IsLocked(text);
                return Convert.ToString(flag).ToLower().ToHtmlString();
            }
        }

        return "false".ToHtmlString();
    }

    [HttpPost]
    public MvcHtmlString Lock()
    {
        SecuritySettings security = ApplicationSettings.Instance.Security;
        if (security.EnableAuthentication && security.EnableSingleSignOn)
        {
            string text = null;
            if (base.Request.Cookies.AllKeys.Contains(GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID))
            {
                HttpCookie httpCookie = base.Request.Cookies[GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID];
                text = Encoding.UTF8.GetString(HttpServerUtility.UrlTokenDecode(httpCookie.Value));
            }

            if (!string.IsNullOrEmpty(text))
            {
                bool flag = EssentialProviders.Instance.SingleSignOnClient.Lock(text);
                return Convert.ToString(flag).ToLower().ToHtmlString();
            }
        }

        return "false".ToHtmlString();
    }

    [HttpPost]
    public MvcHtmlString Unlock(string password)
    {
        User user = base.Lookup.Get<User>();
        if (user.IsNull() || !user.Password.Equals(password))
        {
            return "false".ToHtmlString();
        }

        SecuritySettings security = ApplicationSettings.Instance.Security;
        if (security.EnableAuthentication && security.EnableSingleSignOn)
        {
            string text = null;
            if (base.Request.Cookies.AllKeys.Contains(GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID))
            {
                HttpCookie httpCookie = base.Request.Cookies[GlobalConstants.Instance.SECURITY_COOKIE_SESSIONID];
                text = Encoding.UTF8.GetString(HttpServerUtility.UrlTokenDecode(httpCookie.Value));
            }

            if (!string.IsNullOrEmpty(text))
            {
                bool flag = EssentialProviders.Instance.SingleSignOnClient.Unlock(text);
                return Convert.ToString(flag).ToLower().ToHtmlString();
            }
        }

        return "false".ToHtmlString();
    }

    protected override void Startup()
    {
        if (string.IsNullOrEmpty(base.Settings.Title))
        {
            base.Settings.Title = "Please Login";
        }
    }

    private void _SaveAuthenticatedUser(User user)
    {
        //if (base.Lookup == null)
        //{
        //    base.Session["__tdk_Lookup__"] = new Lookup();
        //}
        base.Lookup.Add(user);
        base.Session.Timeout = user.SessionTimeout;
        if (ApplicationSettings.Instance.Security.EnableSingleSignOn)
        {
            base.Session.Timeout = 10;
        }
    }
}