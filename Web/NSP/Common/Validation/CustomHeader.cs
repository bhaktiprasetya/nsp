using System.Web.Mvc;

namespace NSP.Common.Validation
{
    public class CustomFilterAttribute : ActionFilterAttribute
    {
        public const string ContentSecurityPolicy =
            "default-src 'self'; base-uri 'self'; frame-src 'self' https://access.toyota.co.id; form-action 'self' https://access.toyota.co.id; frame-ancestors 'self'; object-src 'none'; style-src 'self' 'unsafe-inline'; script-src 'self' 'unsafe-inline' 'unsafe-eval' http://www.w3.org/2000/svg; img-src 'self' data:";

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.IsChildAction)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            var response = filterContext.HttpContext.Response;

            response.Headers.Remove("X-Content-Type-Options");
            response.Headers.Remove("Strict-Transport-Security");
            response.Headers.Remove("X-Xss-Protection");
            response.Headers.Remove("Content-Security-Policy");

            response.AddHeader("X-Content-Type-Options", "nosniff");
            response.AddHeader("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
            response.AddHeader("X-Xss-Protection", "1; mode=block");
            response.AddHeader("Content-Security-Policy", ContentSecurityPolicy);

            base.OnActionExecuting(filterContext);
        }

        public void OnException(ExceptionContext filterContext)
        {
            filterContext.HttpContext.Response.StatusCode = 403;
            filterContext.Result = new HttpStatusCodeResult(403);
        }
    }
}
