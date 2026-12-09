using NSP.Common.App_Start;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using System;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Toyota.Common.Credential;
using Toyota.Common.Web.Platform;

namespace NSP
{
    public class MvcApplication : WebApplication
    {

        private Timer timer;
        public MvcApplication()
        {
            #region old setting App
            ApplicationSettings.Instance.Name = "New Service Part System";
            ApplicationSettings.Instance.Alias = "NSP";
            ApplicationSettings.Instance.OwnerName = "Toyota Motor Manufacturing Indonesia";
            ApplicationSettings.Instance.OwnerAlias = "TMMIN";
            ApplicationSettings.Instance.OwnerEmail = "tdk@toyota.co.id";
            //ApplicationSettings.Instance.Security.UnauthorizedController = "NotAuthorize"; //redirect controller if user login not allowed permission (controller must be exists in app)
            ApplicationSettings.Instance.Runtime.HomeController = "Home"; //default controller after login (controller must be exists in app)
            ApplicationSettings.Instance.Menu.Enabled = true; // option setting enable/disable all menu

            ApplicationSettings.Instance.Security.EnableAuthentication = true; // option setting authentication app  
            ApplicationSettings.Instance.Security.IgnoreAuthorization = true; // option setting ignore or restrict controller
            //ApplicationSettings.Instance.Security.EnableSingleSignOn = false; // option setting using SSO service or not
            #endregion


            #region new setting app
            ApplicationSettings.Instance.DefaultDbSc = "SecurityCenter";    // default connfig key for DB SC
            ApplicationSettings.Instance.Menu.SecurityCenter = false;        // option setting data menu (true=get menu from sc, false =get data menu from xml)
            ApplicationSettings.Instance.Security.EnableTracking = false;    // option setting tracking (DB : SC , Table : TB_T_COUNTER)
            ApplicationSettings.Instance.Security.Encrypt = false;           // Option setting encryption password/ not
            #endregion

            BypassLogin(false);
            #region simulation user
            //ApplicationSettings.Instance.Security.SimulateAuthenticatedSession = false;

            #endregion
        }

        private void BypassLogin(bool isBypass)
        {
            if (isBypass)
            {
                ApplicationSettings.Instance.Security.IgnoreAuthorization = true;
                ApplicationSettings.Instance.Security.SimulateAuthenticatedSession = true;
                ApplicationSettings.Instance.Security.SimulatedAuthenticatedUser = new User()
                {
                    Username = "dummy",
                    Password = "toyota",
                    FirstName = "Anonymous",
                    LastName = "User",
                    RegistrationNumber = "123456789"
                };

                ApplicationSettings.Instance.Security.SimulatedAuthenticatedUser.Company = new Toyota.Common.CompanyInfo()
                {
                    Id = "1000"
                };



            }
            else
            {
                ApplicationSettings.Instance.Security.IgnoreAuthorization = true;
                ApplicationSettings.Instance.Security.SimulateAuthenticatedSession = false;
                ApplicationSettings.Instance.Security.EnableSingleSignOn = false;
            }
        }

        protected new void Application_Start()
        {
            base.Application_Start();

        }

        protected void Application_BeginRequest()
        {
            // Apply a baseline policy to every response, including static files and
            // requests that do not pass through an MVC action filter.
            HttpContext.Current.Response.Headers.Remove("Content-Security-Policy");
            HttpContext.Current.Response.AddHeader("Content-Security-Policy",
                "default-src 'self'; base-uri 'self'; frame-src 'self' https://access.toyota.co.id; form-action 'self'; frame-ancestors 'self'; object-src 'none'; script-src 'self'; style-src 'self'; img-src 'self' data:");
        }
        protected override void Startup()
        {
            ProviderRegistry.Instance.Register<IUserProvider>(typeof(DbUserProvider), DatabaseManager.Instance, ApplicationSettings.Instance.DefaultDbSc);
            ProviderRegistry.Instance.Register<ISingleSignOnProvider>(typeof(SingleSignOnProvider), ProviderRegistry.Instance.Get<IUserProvider>(), DatabaseManager.Instance, "SSO");

            // Execute database update scripts from Update TB folder
            //try
            //{
            //    NSP.Common.Helpers.DatabaseUpdateExecutor.Instance.ExecuteUpdateScripts();
            //}
            //catch (Exception ex)
            //{
            //    System.Diagnostics.Debug.WriteLine($"Error executing database update scripts: {ex.Message}");
            //    // Don't fail application startup if database scripts fail
            //    // Log the error and continue
            //}
            GlobalFilters.Filters.Add(new AntiSessionFixationAttribute());
            GlobalFilters.Filters.Add(new ExceptionHandlerAttribute());
            GlobalFilters.Filters.Add(new CustomFilterAttribute());
            ViewEngines.Engines.Insert(0, new CustomViewEngine());
            MessageListWriter.write();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            ModelValidatorProviders.Providers.Add(new CustomModelValidatorProvider());
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            if (HttpContext.Current.Error != null)
            {
                if (HttpContext.Current.Error.ToString().Contains("potentially dangerous"))
                {
                    var contextReqWeb = ((System.Web.HttpApplication)sender).Request;

                    string urlScheme = contextReqWeb.Url.Scheme;
                    string host = HttpContext.Current.Request.Url.Authority;
                    string action = HttpContext.Current.Request.Url.PathAndQuery;
                    action = action.Replace("/" + urlScheme + "://" + host, "").Replace("/" + urlScheme + ":/" + host, "").Replace(urlScheme + "://" + host, "").Replace(urlScheme + ":/" + host, "");

                    var redirectUrl = urlScheme + "://" + host + action; //System.Web.HttpUtility.UrlEncode(action);

                    Response.Redirect(redirectUrl);
                }
            }
        }

    }
}
