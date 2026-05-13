using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.InventoryTaking.InTakPeriodMaintenance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Download;

namespace NSP.Controllers.InventoryTaking
{
    [RoutePrefix("InventoryTaking/InTakPeriodMaintenance")]
    [Route("{action=index}")]
    public class InTakPeriodMaintenanceController : BaseController
    {
        public const String _InTakPeriodMaintenance = "/InventoryTaking/InTakPeriodMaintenance/";
        public const String _Search = _InTakPeriodMaintenance + "Search";
        public const String _Clear = _InTakPeriodMaintenance + "Clear";
        public const String _GetMessage = _InTakPeriodMaintenance + "GetMessage";
        public const string _Delete = _InTakPeriodMaintenance + "Delete";
        public const String _SaveAdd = _InTakPeriodMaintenance + "SaveAdd";
        public const string _SaveEdit = _InTakPeriodMaintenance + "SaveEdit";

        protected override void Startup()
        {
            Settings.Title = "Intak Period Maintenance";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Search(InTakPeriodMaintenance param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                List<string> ErrorMessages = new List<string>();
                

                List<InTakPeriodMaintenance> data = InTakPeriodMaintenanceRepository.Instance.Search(param, ((page - 1) * pageSize), pageSize).ToList();
                ViewData["Header"] = data;
                int count = InTakPeriodMaintenanceRepository.Instance.Count(param);
                ViewData["Paging"] = new PagingModel(count, page, pageSize);

                ViewData["CommonDate"] = Constant.FormatDate;
                ViewData["CommonDateTime"] = Constant.FormatDateTime;

                Session["Header"] = ViewData["Header"];
                Session["Paging"] = ViewData["Paging"];

                return PartialView("_InTakPeriodMaintenanceGrid");


            }
            else
            {
                List<string> ErrorMessages = new List<string>();
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        ErrorMessages.Add(error.ErrorMessage);
                    }
                }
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
        public ActionResult SaveAdd(InTakPeriodMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string result = InTakPeriodMaintenanceRepository.Instance.SaveAdd(obj, GetCurrentUsername());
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
        public ActionResult SaveEdit(InTakPeriodMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string result = InTakPeriodMaintenanceRepository.Instance.SaveEdit(obj, GetCurrentUsername());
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
        public ActionResult Delete(InTakPeriodMaintenance[] objs)
        {
            try
            {
                string result = InTakPeriodMaintenanceRepository.Instance.Delete(objs);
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