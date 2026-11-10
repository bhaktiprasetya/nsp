using System.Web.Mvc;

namespace NSP.Common.Validation
{
    public class CustomFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            filterContext.HttpContext.Response.AddHeader("X-Content-Type-Options", "nosniff");
            filterContext.HttpContext.Response.AddHeader("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
            filterContext.HttpContext.Response.AddHeader("X-Xss-Protection", "1; mode=block");
            base.OnActionExecuting(filterContext);
        }

        public void OnException(ExceptionContext filterContext)
        {
            filterContext.HttpContext.Response.StatusCode = 403;
            filterContext.Result = new HttpStatusCodeResult(403);
        }
    }
}
