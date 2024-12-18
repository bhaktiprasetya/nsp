using System.Linq;
using System;
using System.Reflection;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Ganss.Xss;


[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class SanitizeInputAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(HttpActionContext actionContext)
    {
        if (actionContext.ActionArguments != null && actionContext.ActionArguments.Count == 1)
        {
            var requestParam = actionContext.ActionArguments.First();
            var properties = requestParam.Value.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(x => x.CanRead && x.CanWrite && x.PropertyType == typeof(string) && x.GetGetMethod(true).IsPublic && x.GetSetMethod(true).IsPublic);
            var sanitizer = new HtmlSanitizer();
            foreach (var propertyInfo in properties)
            {
                propertyInfo.SetValue(requestParam.Value, sanitizer.Sanitize(propertyInfo.GetValue(requestParam.Value) as string));
            }
        }
    }
}