//using iText.Forms.Xfdf;
//using iText.Kernel.Geom;
using Newtonsoft.Json;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.ReportPainterMaintenance;
//using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using NSP.Models.ReportPainterRetrieval;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Web.Platform;

namespace NSP.Controllers
{
    [RoutePrefix("Common/ReportPainterMaintenance")]
    [Route("{action=index}")]
    public class ReportPainterMaintenanceController : BaseController
    {
        public const String _ReportPainterMaintenance = "/Common/ReportPainterMaintenance/";
        public const String _Search = _ReportPainterMaintenance + "Search";
        public const String _SaveForm = _ReportPainterMaintenance + "SaveForm";
        public const String _Clear = _ReportPainterMaintenance + "Clear";
        public const String _Simulate = _ReportPainterMaintenance + "Simulate";
        public const String _NewParameter = _ReportPainterMaintenance + "NewParameter";
        public const String _ViewUser = _ReportPainterMaintenance + "ViewUser";
        public const String _NewUser = _ReportPainterMaintenance + "NewUser";
        protected override void Startup()
        {
            Settings.Title = "Report Painter Maintenance";
            Settings.Mode = PageMode.Create;

            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }

            var model = new ReportPainterMaintenance();
            model.Param = new List<ReportPainterVariable>();
            model.UserList = new List<string>() { GetCurrentUser().Username };
            ViewData["obj"] = model;
        }

        [HttpGet]
        //[ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        //[SanitizeInput]
        public ActionResult Edit(string id)
        {
            Settings.Title = "Report Painter Maintenance";
            Settings.Mode = PageMode.Edit;

            ViewData["obj"] = ReportPainterMaintenanceRepository.Instance.Search(id);
            return View("ReportPainterMaintenance");
        }


        [HttpPost]
        //[ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        //[SanitizeInput]
        public ActionResult SaveForm(ReportPainterMaintenance obj)
        {
            var errorList = GetError(obj,checkConcurency:true);

            if(errorList.Any())
            {
                return ShowErrorMessages(errorList);
            }
            obj.CREATED_BY = GetCurrentUser().Username;
            if(string.IsNullOrEmpty(obj.REPORT_PAINTER_ID)) //addmode
            {
                obj.REPORT_PAINTER_ID = ReportPainterMaintenanceRepository.Instance.AddHeader(obj);
            }
            else
            {
                ReportPainterMaintenanceRepository.Instance.UpdateHeader(obj);
            }
            ReportPainterMaintenanceRepository.Instance.SyncUser(obj.REPORT_PAINTER_ID, obj.UserData, obj.CREATED_BY);
            ReportPainterMaintenanceRepository.Instance.SyncDetail(obj.REPORT_PAINTER_ID, JsonConvert.DeserializeObject<List<ReportPainterVariable>>(obj.ParamString), obj.CREATED_BY);

            return Content(obj.REPORT_PAINTER_ID);
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Simulate(ReportPainterMaintenance obj)
        {
            var errorList = GetError(obj,checkConcurency:false);

            if (errorList.Any())
            {
                return ShowErrorMessages(errorList);
            }
            var error = ReportPainterMaintenanceRepository.Instance.Simulate(obj.TEXT_QUERY, obj.REPORT_PAINTER_SYSTEM_ID ,JsonConvert.DeserializeObject<List<ReportPainterVariable>>(obj.ParamString));
            if(!string.IsNullOrEmpty(error))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSMF011E", new object[] { error }));
            }
            return Content("OK");
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        private List<string> GetError(ReportPainterMaintenance obj, bool checkConcurency=false)
        {
            //mandatory checking
            List<string> errorList = new List<string>();
            if(string.IsNullOrEmpty(obj.REPORT_PAINTER_CAT))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSTD010E", new object[] { "Category" }));
            }

            if (string.IsNullOrEmpty(obj.REPORT_PAINTER_SUB_CAT))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSTD010E", new object[] { "Sub Category" }));
            }

            if (string.IsNullOrEmpty(obj.REPORT_PAINTER_NM))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSTD010E", new object[] { "Name" }));
            }

            if (obj.LIMIT_ROW <= 0)
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSTD010E", new object[] { "Limit" }));
            }

            if (string.IsNullOrEmpty(obj.TEXT_QUERY))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSTD010E", new object[] { "Query" }));
            }

            if (string.IsNullOrEmpty(obj.UserData))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSTD010E", new object[] { "User" }));
            }
            else
            {
                //duplication check
                string[] users = obj.UserData.Split(';');
                if (users.Length != users.Distinct().Count())
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSMF011E", new object[] { "User" }));
                }
            }

            var parameterList = JsonConvert.DeserializeObject<List<ReportPainterVariable>>(obj.ParamString);
            if(parameterList.Any())
            {
                if(parameterList.Count != parameterList.Select(x=>x.VARIABLE_NM).Distinct().Count())
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSMF011E", new object[] { "Variable Name" }));
                }

                if (parameterList.Count != parameterList.Select(x => x.PARAMETER_NM).Distinct().Count())
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSMF011E", new object[] { "Parameter Name" }));
                }
            }

            if (!SqlValidator.IsValidSelectQuery(obj.TEXT_QUERY))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSMF011E", new object[] { "Invalid query: Only SELECT statements are allowed. Forbidden keywords detected (INSERT, UPDATE, DELETE, DROP, ALTER, TRUNCATE, *)." }));
            }

            //var resChar = SystemMasterRepository.Instance.Search("0402", "RESTRICTED_CHAR");
            //if(!string.IsNullOrEmpty(obj.TEXT_QUERY) && resChar != null && !string.IsNullOrEmpty(resChar.SYSTEM_VALUE))
            //{
            //    var listWord = resChar.SYSTEM_VALUE.Split(';');
            //    var valid = true;
            //    foreach(var w in listWord)
            //    {
            //        if(obj.TEXT_QUERY.Contains(w))
            //        {
            //            valid = false;
            //            break;
            //        }
            //    }

            //    if(!valid)
            //    {
            //        errorList.Add(MessageRepository.Instance.getTextMessage("MNSP0401002E", new object[] { resChar.SYSTEM_VALUE }));
            //    }
            //}

            if (checkConcurency && obj.CHANGED_DT.HasValue && !string.IsNullOrEmpty(obj.REPORT_PAINTER_ID))
            {
                try
                {
                    var objInDb = ReportPainterMaintenanceRepository.Instance.Search(obj.REPORT_PAINTER_ID);
                    if (objInDb != null && objInDb.CHANGED_DT.HasValue && objInDb.CHANGED_DT.Value.Subtract(obj.CHANGED_DT.Value).TotalSeconds > 2)
                    {
                        errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSMF011E", new object[] {"Concurency Occured"}));
                    }
                }
                catch(Exception exc)//already deleted
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MNSPSMF011E", new object[] {exc.Message}));
                }
            }

            return errorList;
        }

        public ActionResult Clear()
        {
            return View();
        }

        [HttpPost]
        //[ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult NewParameter(int index)
        {
            ViewData["IndexTable"] = index;
            return PartialView("_NewParameter");
        }

        [HttpPost]
        //[ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult ViewUser(string Id, string UserData)
        {
            ViewData["Id"] = Id;
            ViewData["ListUser"] = UserData.Split(';').ToList();
            return PartialView("_ViewUser");
        }

        [HttpPost]
        //[ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult NewUser(int index)
        {
            ViewData["IndexTable"] = index;
            return PartialView("_NewUser");
        }
    }
}