using NLog;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;

namespace NSP.Common.ExceptionHandler
{
    public class ExceptionHandlerAttribute : HandleErrorAttribute
    {
        private readonly Type _exceptionType = typeof(Exception);
        private readonly Type _RefererexceptionType = typeof(RefererException);
        public readonly Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        public override void OnException(ExceptionContext filterContext)
        {

            if (filterContext == null) throw new ArgumentNullException("filterContext");

            if (filterContext.IsChildAction) return;

            if (filterContext.ExceptionHandled /*|| !filterContext.HttpContext.IsCustomErrorEnabled*/) return;

            Exception exception = filterContext.Exception;
            Logger.Error(exception, "error");

            if (new HttpException(null, exception).GetHttpCode() != 500) return;

            if (!_exceptionType.IsInstanceOfType(exception)) return;



            var controller = filterContext.Controller as Controller;
            var controllerName = (string)filterContext.RouteData.Values["controller"];
            var actionName = (string)filterContext.RouteData.Values["action"];

            var model = new HandleErrorInfo(filterContext.Exception, controllerName, actionName);

            ViewResultBase result;
            filterContext.HttpContext.Response.Clear();

            if (_RefererexceptionType.IsInstanceOfType(exception))
            {
                result = new PartialViewResult { ViewName = "~/Views/Shared/Error.cshtml" };
                result.ViewData = new ViewDataDictionary<HandleErrorInfo>(model);
                result.ViewData["ErrorCode"] = "400";
                filterContext.HttpContext.Response.StatusCode = 400;
                filterContext.Result = result;

                filterContext.ExceptionHandled = true;
                return;
            }

            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {

                result = new PartialViewResult { ViewName = "~/Views/Shared/_MessagePanel.cshtml" };
                List<string> ErrorMessages = new List<string>();

                ErrorMessages.Add(exception.Message);
                var viewData = controller.ViewData;
                viewData["Messages"] = ErrorMessages;
                var data = new ViewDataDictionary<HandleErrorInfo>(model);
                data["Messages"] = ErrorMessages;
                data["ErrorCode"] = "500";
                result.ViewData = data;
                result.TempData = filterContext.Controller.TempData;
                filterContext.HttpContext.Response.StatusCode = 400;
                filterContext.Result = result;

                filterContext.ExceptionHandled = true;

            }
            else
            {
                // Do not resolve the controller name as a view here. Strongly typed page
                // views can have a different model from HandleErrorInfo and mask the original error.
                result = new ViewResult { ViewName = "~/Views/Shared/Error.cshtml" };
                List<string> ErrorMessages = new List<string>();

                ErrorMessages.Add(exception.Message);
                var viewData = controller.ViewData;
                viewData["Messages"] = ErrorMessages;
                var data = new ViewDataDictionary<HandleErrorInfo>(model);
                data["Messages"] = ErrorMessages;
                data["ErrorCode"] = "500";
                result.ViewData = data;

                result.TempData = filterContext.Controller.TempData;
                filterContext.HttpContext.Response.StatusCode = 500;
                filterContext.Result = result;

                filterContext.ExceptionHandled = true;
            }



            //filterContext.HttpContext.Response.Clear();


            //filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
        }

    }
}
