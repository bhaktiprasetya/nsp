using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Routing;
using System.Web.Security;
using Toyota.Common;
using Toyota.Common.Credential;

namespace NSP.Common.App_Start
{

    public class AutoLogoutModule : IHttpModule
    {
        private const int IdleTimeoutSecond = 1800;
        private HttpApplication _context;
        private HttpContext context;
        public void Init(HttpApplication context)
        {
            _context = context;
            _context.PreRequestHandlerExecute += OnPreRequestHandlerExecute;
        }

        public void Dispose()
        {
            if (_context != null)
            {
                try
                {
                    _context.PreRequestHandlerExecute -= OnPreRequestHandlerExecute;
                    _context = null;
                }
                catch
                {

                }
            }
        }

        private void OnPreRequestHandlerExecute(object sender, EventArgs e)
        {
            context = HttpContext.Current;

            if (!ShouldCheckSession())
                return;

            try
            {
                CheckAndHandleSessionTimeout();
            }
            catch
            {
                // Silent exception handling
            }
        }

        private bool ShouldCheckSession()
        {
            var currentRouteData = RouteTable.Routes.GetRouteData(new HttpContextWrapper(context));
            if (currentRouteData == null)
                return false;

            var currentController = currentRouteData.Values["controller"]?.ToString();
            return currentController != "Login" && currentController != "LoginValidate";
        }

        private void CheckAndHandleSessionTimeout()
        {
            if (context == null)
                return;

            if (context.Session == null)
                return;

            var lookup = context.Session["__tdk_Lookup__"] as ILookup;
            if (lookup == null)
                return;

            var currentUser = lookup.Get<User>();
            if (currentUser == null)
                return;

            HandleUserSession();
        }

        private void HandleUserSession()
        {
            DateTime lastActiveTime = (DateTime)(context.Session?["LastActiveTime"] ?? DateTime.Now);
            TimeSpan idleTime = DateTime.Now - lastActiveTime;

            if (idleTime.TotalSeconds > IdleTimeoutSecond)
            {
                LogoutUser();
            }
            else
            {
                UpdateLastActiveTime();
            }
        }

        private void LogoutUser()
        {
            FormsAuthentication.SignOut();
            context.Session?.Abandon();
            context.Response.Redirect("~/Login/Logout");
        }

        private void UpdateLastActiveTime()
        {
            if (context.Session?["LastActiveTime"] != null)
            {
                context.Session["LastActiveTime"] = DateTime.Now;
            }
        }
    }
}