using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
using System.Reflection;
using System.Text;
using Newtonsoft.Json.Serialization;
using System.Web.Mvc;
using NJsonSchema;

namespace NSP.Common.Validation
{

    public class ValidateExtraPayloadAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var requestBody = filterContext.RequestContext.HttpContext.Request.InputStream;
            requestBody.Position = 0;

            using (var reader = new StreamReader(requestBody, Encoding.UTF8))
            {
                var bodyText = reader.ReadToEnd();

                if (!string.IsNullOrWhiteSpace(bodyText))
                {
                    var serializerSettings = new JsonSerializerSettings
                    {
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    };
                    var model = JsonConvert.DeserializeObject<Dictionary<string, object>>(bodyText, serializerSettings);
                    var actionParameters = filterContext.ActionDescriptor.GetParameters();
                    foreach (var parameter in actionParameters)
                    {
                        var parameterType = parameter.ParameterType;
                        var properties = parameterType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

                        var extraProperties = model.Keys
                            .Where(k => !properties.Any(p => p.Name.Equals(k, StringComparison.OrdinalIgnoreCase)))
                            .ToList();

                        if (extraProperties.Count > 0)
                        {
                            var errorMessage = $"The request contains {extraProperties.Count} extra properties that are not allowed: {string.Join(", ", extraProperties)}.";
                            filterContext.Controller.ViewData.ModelState.AddModelError("", errorMessage);
                        }



                    }
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}

