using System.Web.Mvc;
using System.Linq;

namespace NSP.Common.Validation
{
    public class ValidateRefererRoutePrefixAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var referer = filterContext.HttpContext.Request.Headers["Referer"];
            var routePrefix = ((RoutePrefixAttribute)filterContext.Controller.GetType()
                .GetCustomAttributes(typeof(RoutePrefixAttribute), false).First()).Prefix;

            if (referer == null || referer.IndexOf(routePrefix, 1) < 0)
            {
                filterContext.HttpContext.Response.StatusCode = 403;                 
                filterContext.Result = new HttpStatusCodeResult(403);
            }
        }
    }
}