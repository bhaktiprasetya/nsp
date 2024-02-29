using System;
using System.Web.Http;
using System.Web.Mvc;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;

namespace NSP.Controllers.Common
{
    public class ErrorHandlerController : BaseController
    {

        public const String _ErrorHandler = "/ErrorHandler/";
        public const String _ErrorPage = _ErrorHandler + "ErrorPage";

        [System.Web.Http.HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult ErrorPage()
        {
            try
            {
                if (ModelState.IsValid)
                {
                    return View("~/Views/Shared/Error.cshtml");
                }
                else
                {
                    throw new RefererException();
                }
            }
            catch (Exception ex )
            {
                string Message = ex.Message;

                throw new RefererException();
            }
            
        }
    }
}
