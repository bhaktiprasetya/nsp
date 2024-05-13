using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.Master.Timeline;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.ServiceModel.Channels;
using System.Web;
using System.Web.Mvc;
using System.Windows.Forms;
using Telerik.Reporting;
using Telerik.Reporting.Processing;
using Toyota.Common;
using Toyota.Common.Credential;

namespace NSP.Controllers.Master
{
    [RoutePrefix("Master/TimeLine")]
    [Route("{action=index}")]
    public class TimelineController : BaseController
    {
        public const String _baseUri = "/Master/Timeline/";
        public const String _Search = _baseUri + "Search";
        public const String _Clear = _baseUri + "Clear";
        public const String _SaveAdd = _baseUri + "SaveAdd";
        public const String _SaveEdit = _baseUri + "SaveEdit";
        public const String _Save = _baseUri + "Save";
        public const String _Delete = _baseUri + "Delete";

        protected override void Startup()
        {
            Settings.Title = "Service Part Timeline Inquiry";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateAntiForgeryToken]
        [ValidateExtraPayload]        
        public ActionResult Search(TimelineSearch param)
        {
            var rout = ((RoutePrefixAttribute)Attribute.GetCustomAttribute(this.GetType(), typeof(RoutePrefixAttribute))).Prefix;
            bool isValidReferer =  Request.Headers["Referer"].Contains(rout);
            if (!isValidReferer) throw new RefererException();

            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;

                if (!UserName.Contains("admin") && Company != "1000")
                {
                    param.COMPANY_CD = Company;
                }
                int dataType = 0;
                int.TryParse(param.DATA_TYPE, out dataType);


                param.RowStart = ((param.page - 1) * param.pageSize) +1;
                param.RowEnd = param.page * param.pageSize;

                TimelineData Result = TimelineRepository.Instance.Search(param); 

                if (dataType == 0)
                {
                    ViewData["Grid"] = Result.OrderAssignment; 
                    ViewData["Paging"] = new PagingModel(0, param.page, param.pageSize);
                    return PartialView("_TimelineOrderAssignmentGrid");
                }
                else
                {
                    ViewData["Grid"] = Result.Driver;
                    ViewData["Paging"] = new PagingModel(0, param.page, param.pageSize);
                    return PartialView("_TimelineDriverGrid");
                }
            }
            else
            {
                return ShowErrorMessages();
            }
        }

        public ActionResult Clear()
        {
            return View();
        }
    }
}

