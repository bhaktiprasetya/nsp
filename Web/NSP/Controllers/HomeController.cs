using NSP.Common.Validation;
using NSP.Models.Common;
using System.Web.Mvc;
using Toyota.Common.Web.Platform;

namespace NSP.Controllers
{
    [CustomFilter]
    public class HomeController : PageController
    {
        public DatabaseManager databaseManager = DatabaseManager.Instance;
        protected override void Startup()
        {
            FunctionID param = new FunctionID();

            Settings.Title = "Dashboard";
            ViewData["ListFunction"] = null;

        }

        public ActionResult WidgetSettings()
        {
            return PartialView("_WidgetSettings");
        }

        [HttpPost]
        public ActionResult FunctionID()
        {
            return View(new FunctionID());
        }
    }
}
