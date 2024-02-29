using System.Web.Mvc;
using System.Web.Routing;
using System;
using System.Web;
using System.Web.Security;
using Toyota.Common.Credential;
using Toyota.Common;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Net;

namespace NSP.Common.App_Start
{

    public class AutoLogoutModule : IHttpModule
    {
        private const int IdleTimeoutSecond = 1800;
        private HttpApplication _context;
        private Timer timer; // Timer for running the process
        private HttpContext context;
        public void Init(HttpApplication context)
        {
            _context = context;
            _context.PreRequestHandlerExecute += OnPreRequestHandlerExecute;
        }

        public void Dispose()
        {
            if(_context != null)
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

        private CancellationTokenSource cancellationTokenSource;
        private Task backgroundTask;

        private void OnPreRequestHandlerExecute(object sender, EventArgs e)
        {
            context = HttpContext.Current;
            cancellationTokenSource = new CancellationTokenSource();

            var currentRouteData = RouteTable.Routes.GetRouteData(new HttpContextWrapper(context));
            if (currentRouteData == null)
                return;

            var currentController = currentRouteData.Values["controller"].ToString();

            if(!(currentController == "Login" || currentController == "LoginValidate"))
            {

                try
                {
                    if (context != null)
                    {
                        if (context.Session != null)
                        {
                            ILookup Lookup = (ILookup)context.Session["__tdk_Lookup__"];
                            if (Lookup != null)
                            {

                                User currentUser = Lookup.Get<User>();
                                if (currentUser != null)
                                {
                                    DateTime LastActiveTime = (DateTime)(context.Session?["LastActiveTime"] ?? DateTime.Now);

                                    TimeSpan idleTime = DateTime.Now - LastActiveTime;

                                    if (idleTime.TotalSeconds > IdleTimeoutSecond)
                                    {
                                        FormsAuthentication.SignOut();
                                        context.Session?.Abandon();
                                        context.Response.Redirect("~/Login/Logout");
                                    }
                                    else
                                    {
                                        if (context.Session["LastActiveTime"] != null)
                                        {
                                            context.Session["LastActiveTime"] = DateTime.Now;
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
                catch
                {

                }
            }

        }
    }
}