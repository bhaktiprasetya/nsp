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

    public class ValidateSpecialCharacter : ActionFilterAttribute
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
                    StringBuilder parameters = new StringBuilder();
                    var param = filterContext.ActionDescriptor.GetParameters();

                    var response = filterContext.HttpContext.Response;

                    response.Write(filterContext.ActionDescriptor.ActionName);
                    response.Write("<br/>");

                    foreach (var parameter in filterContext.ActionParameters)
                    {
                        response.Write(string.Format("{0}: {1}", parameter.Key, parameter.Value));
                    }


                    foreach (var parameter in param)
                    {
 
                        if (filterContext.Controller.ValueProvider.GetValue(parameter.ParameterName) != null)
                        {
                            parameters.AppendFormat("\r\n\t{0}\t\t:{1}", parameter.ParameterName,
                                        filterContext.Controller.ValueProvider.GetValue(parameter.ParameterName).AttemptedValue);

                            string a = "";
                            //if (!String.IsNullOrEmpty(parameters))
                            //{
                            //    string SpecialCharacter = Search("CREATE_INVOICE", "INV_NO_SPECIAL_CHAR_VAL").SYSTEM_VAL_TXT;
                            //    foreach (char c in SpecialCharacter)
                            //    {
                            //        if (ParameterValue.Contains(c.ToString()))
                            //        {
                            //            Parameter = Parameter + "(" + ParameterValue + ")";
                            //            Result = MessageRepository.Instance.getTextMessage("MVISSTD045E", Parameter, c.ToString());
                            //            break;
                            //        }
                            //    }
                            //}
                        }
                    }
                    //var actionParameters = filterContext.ActionDescriptor.GetParameters();
                    //foreach (var parameter in actionParameters)
                    //{
                    //    var parameterType = parameter.ParameterType;
                    //    var properties = parameterType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

                    //    var extraProperties = model.Keys
                    //        .Where(k => !properties.Any(p => p.Name.Equals(k, StringComparison.OrdinalIgnoreCase)))
                    //        .ToList();

                    //    if (extraProperties.Count > 0)
                    //    {
                    //        var errorMessage = $"The request contains {extraProperties.Count} extra properties that are not allowed: {string.Join(", ", extraProperties)}.";
                    //        filterContext.Controller.ViewData.ModelState.AddModelError("", errorMessage);
                    //    }



                    //}
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}

