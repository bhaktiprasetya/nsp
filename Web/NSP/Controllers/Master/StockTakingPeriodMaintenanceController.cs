using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.Master.StockTakingPeriodMaintenance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace NSP.Controllers.Master
{
    [RoutePrefix("Master/StockTakingPeriodMaintenance")]
    [Route("{action=index}")]
    public class StockTakingPeriodMaintenanceController : BaseController
    {
        public const string _StockTakingPeriodMaintenance = "/Master/StockTakingPeriodMaintenance/";
        public const string _Search = _StockTakingPeriodMaintenance + "Search";
        public const string _Clear  = _StockTakingPeriodMaintenance + "Clear";
        public const string _SaveAdd  = _StockTakingPeriodMaintenance + "SaveAdd";
        public const string _SaveEdit = _StockTakingPeriodMaintenance + "SaveEdit";
        public const string _Delete   = _StockTakingPeriodMaintenance + "Delete";

        protected override void Startup()
        {
            Settings.Title = "Stock Taking Period Maintenance";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]);
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Search(StockTakingPeriodMaintenance param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                List<StockTakingPeriodMaintenance> data = StockTakingPeriodMaintenanceRepository.Instance
                    .Search(param, ((page - 1) * pageSize), pageSize).ToList();
                ViewData["Header"] = data;
                int count = StockTakingPeriodMaintenanceRepository.Instance.Count(param);
                ViewData["Paging"] = new PagingModel(count, page, pageSize);
                ViewData["CommonDate"] = Constant.FormatDate;
                ViewData["CommonDateTime"] = Constant.FormatDateTime;
                Session["Header"] = ViewData["Header"];
                Session["Paging"] = ViewData["Paging"];
                return PartialView("_StockTakingPeriodMaintenanceGrid");
            }
            else
            {
                throw new RefererException();
            }
        }

        public ActionResult Clear()
        {
            return View();
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult SaveAdd(StockTakingPeriodMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string result = StockTakingPeriodMaintenanceRepository.Instance.SaveAdd(obj, GetCurrentUsername());
                    if (result == "SUCCESS")
                    {
                        return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));
                    }
                    else
                    {
                        return ShowErrorMessages(result);
                    }
                }
                catch (Exception ex)
                {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
                }
            }
            else
            {
                return ShowErrorMessages();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult SaveEdit(StockTakingPeriodMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string result = StockTakingPeriodMaintenanceRepository.Instance.SaveEdit(obj, GetCurrentUsername());
                    if (result == "SUCCESS")
                    {
                        return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Edit data" }));
                    }
                    else
                    {
                        return ShowErrorMessages(result);
                    }
                }
                catch (Exception ex)
                {
                    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
                }
            }
            else
            {
                return ShowErrorMessages();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [SanitizeInput]
        public ActionResult Delete(StockTakingPeriodMaintenance[] objs)
        {
            try
            {
                string result = StockTakingPeriodMaintenanceRepository.Instance.Delete(objs);
                if (result == "SUCCESS")
                {
                    return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Delete data" }));
                }
                else
                {
                    return ShowErrorMessages(result);
                }
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
            }
        }
    }
}
