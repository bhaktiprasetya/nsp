using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Models.Common;
using NSP.Models.Common.SystemMasterMaintenance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Download;

namespace NSP.Controllers.Common
{
    [RoutePrefix("Common/SystemMasterMaintenance")]
    [Route("{action=index}")]
    public class SystemMasterMaintenanceController : BaseController
    {
        public const String _SystemMasterMaintenance = "/Common/SystemMasterMaintenance/";
        public const String _Search = _SystemMasterMaintenance + "Search";
        public const String _Download = _SystemMasterMaintenance + "Download";
        public const String _Clear = _SystemMasterMaintenance + "Clear";
        public const String _GetMessage = _SystemMasterMaintenance + "GetMessage";
        public const string _Delete = _SystemMasterMaintenance + "Delete";
        public const String _SaveAdd = _SystemMasterMaintenance + "SaveAdd";
        public const string _SaveEdit = _SystemMasterMaintenance + "SaveEdit";
        protected override void Startup()
        {
            Settings.Title = "System Master Maintenance";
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
        public ActionResult Search(SystemMasterMaintenance param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                List<string> ErrorMessages = new List<string>();
                string Message = "";


                List<SystemMasterMaintenance> data = SystemMasterMaintenanceRepository.Instance.Search(param, ((page - 1) * pageSize), pageSize).ToList();
                ViewData["Header"] = data;
                int count = SystemMasterMaintenanceRepository.Instance.Count(param);
                ViewData["Paging"] = new PagingModel(count, page, pageSize);

                ViewData["CommonDate"] = Constant.FormatDate;
                ViewData["CommonDateTime"] = Constant.FormatDateTime;


                Session["Header"] = ViewData["Header"];
                Session["Paging"] = ViewData["Paging"];

                return PartialView("_SystemMasterMaintenanceGrid");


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
        public ActionResult SaveAdd(SystemMasterMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    obj.SYSTEM_TYPE = obj.SYSTEM_TYPE.Trim();
                    obj.SYSTEM_CD = obj.SYSTEM_CD.Trim();


                    string result = SystemMasterMaintenanceRepository.Instance.SaveAdd(obj, GetCurrentUsername());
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
        public ActionResult SaveEdit(SystemMasterMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    SystemMasterMaintenanceRepository.Instance.SaveEdit(obj, GetCurrentUsername());
                    return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));

                }
                catch (Exception ex)
                {
                    return ShowErrorMessages(ex.Message);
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
        public ActionResult Delete(SystemMasterMaintenance[] objs)
        {
            try
            {
                SystemMasterMaintenanceRepository.Instance.Delete(objs);
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Delete data" }));
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(ex.Message);
            }
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Download(SystemMasterMaintenance param)
        {
            DownloadConfig downloadConfig = param.DownloadConfig;



            dynamic args = new
            {
                param.SYSTEM_CD,
                param.SYSTEM_TYPE
            };
            return Download(downloadConfig, "SystemMaster", "Common/SystemMasterMaintenance/Download", false, args);
        }

    }
}