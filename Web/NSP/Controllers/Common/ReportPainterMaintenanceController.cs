using NSP.Controllers.Common;
using NSP.Models.ReportPainterMaintenance;
using NSP.Models.Common;
using System;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Web.Platform;
//using iText.Forms.Xfdf;
//using iText.Kernel.Geom;
using Newtonsoft.Json;
//using iText.Layout.Element;
using System.Collections.Generic;
//using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using NSP.Models.ReportPainterRetrieval;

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

            var model = new ReportPainterMaintenance();
            model.Param = new List<ReportPainterVariable>();
            model.UserList = new List<string>() { GetCurrentUser().Username };
            ViewData["obj"] = model;
        }

        public ActionResult Edit(string id)
        {
            Settings.Title = "Report Painter Maintenance";
            Settings.Mode = PageMode.Edit;

            ViewData["obj"] = ReportPainterMaintenanceRepository.Instance.Search(id);
            return View("ReportPainterMaintenance");
        }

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

        public ActionResult Simulate(ReportPainterMaintenance obj)
        {
            var errorList = GetError(obj,checkConcurency:false);

            if (errorList.Any())
            {
                return ShowErrorMessages(errorList);
            }
            var error = ReportPainterMaintenanceRepository.Instance.Simulate(obj.TEXT_QUERY, JsonConvert.DeserializeObject<List<ReportPainterVariable>>(obj.ParamString));
            if(!string.IsNullOrEmpty(error))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MVISSTD025E", new object[] { error }));
            }
            return Content("OK");
        }

        private List<string> GetError(ReportPainterMaintenance obj, bool checkConcurency=false)
        {
            //mandatory checking
            List<string> errorList = new List<string>();
            if(string.IsNullOrEmpty(obj.REPORT_PAINTER_CAT))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD010E", new object[] { "Category" }));
            }

            if (string.IsNullOrEmpty(obj.REPORT_PAINTER_SUB_CAT))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD010E", new object[] { "Sub Category" }));
            }

            if (string.IsNullOrEmpty(obj.REPORT_PAINTER_NM))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD010E", new object[] { "Name" }));
            }

            if (obj.LIMIT_ROW <= 0)
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD010E", new object[] { "Limit" }));
            }

            if (string.IsNullOrEmpty(obj.TEXT_QUERY))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD010E", new object[] { "Query" }));
            }

            if (string.IsNullOrEmpty(obj.UserData))
            {
                errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD010E", new object[] { "User" }));
            }
            else
            {
                //duplication check
                string[] users = obj.UserData.Split(';');
                if (users.Length != users.Distinct().Count())
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD027E", new object[] { "User" }));
                }
            }

            var parameterList = JsonConvert.DeserializeObject<List<ReportPainterVariable>>(obj.ParamString);
            if(parameterList.Any())
            {
                if(parameterList.Count != parameterList.Select(x=>x.VARIABLE_NM).Distinct().Count())
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD027E", new object[] { "Variable Name" }));
                }

                if (parameterList.Count != parameterList.Select(x => x.PARAMETER_NM).Distinct().Count())
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD027E", new object[] { "Parameter Name" }));
                }
            }

            var resChar = SystemMasterRepository.Instance.Search("0402", "RESTRICTED_CHAR");
            if(!string.IsNullOrEmpty(obj.TEXT_QUERY) && resChar != null && !string.IsNullOrEmpty(resChar.SYSTEM_VALUE))
            {
                var listWord = resChar.SYSTEM_VALUE.Split(';');
                var valid = true;
                foreach(var w in listWord)
                {
                    if(obj.TEXT_QUERY.Contains(w))
                    {
                        valid = false;
                        break;
                    }
                }

                if(!valid)
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MVIS0401002E", new object[] { resChar.SYSTEM_VALUE }));
                }
            }

            if(checkConcurency && obj.CHANGED_DT.HasValue && !string.IsNullOrEmpty(obj.REPORT_PAINTER_ID))
            {
                try
                {
                    var objInDb = ReportPainterMaintenanceRepository.Instance.Search(obj.REPORT_PAINTER_ID);
                    if (objInDb != null && objInDb.CHANGED_DT.HasValue && objInDb.CHANGED_DT.Value.Subtract(obj.CHANGED_DT.Value).TotalSeconds > 2)
                    {
                        errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD031E", new object[] { }));
                    }
                }
                catch(Exception exc)//already deleted
                {
                    errorList.Add(MessageRepository.Instance.getTextMessage("MVISSTD031E", new object[] { }));
                }
            }

            return errorList;
        }

        public ActionResult Clear()
        {
            return View();
        }

        public ActionResult NewParameter(int index)
        {
            ViewData["IndexTable"] = index;
            return PartialView("_NewParameter");
        }

        public ActionResult ViewUser(string Id, string UserData)
        {
            ViewData["Id"] = Id;
            ViewData["ListUser"] = UserData.Split(';').ToList();
            return PartialView("_ViewUser");
        }
        public ActionResult NewUser(int index)
        {
            ViewData["IndexTable"] = index;
            return PartialView("_NewUser");
        }
    }
}