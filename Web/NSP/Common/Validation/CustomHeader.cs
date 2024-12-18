using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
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
            filterContext.HttpContext.Response.AddHeader("Content-Security-Policy", "default-src 'self'; style-src 'self' 'unsafe-inline'; script-src 'self' 'unsafe-inline' 'unsafe-eval' http://www.w3.org/2000/svg; img-src 'self' data:");
            base.OnActionExecuting(filterContext);
        }

        public void OnException(ExceptionContext filterContext)
        {
            filterContext.HttpContext.Response.StatusCode = 403;
            filterContext.Result = new HttpStatusCodeResult(403);
        }
    }
}
