using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.ASN.CaseLabelPrinting;
using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Toyota.Common.Credential;

namespace NSP.Controllers.ASN
{
    [RoutePrefix("ASN/CaseLabelPrinting")]
    [Route("{action=index}")]
    public class CaseLabelPrintingController : BaseController
    {

        public const String _CaseLabelPrinting = "/ASN/CaseLabelPrinting/";
        public const String _Search = _CaseLabelPrinting + "Search";
        public const String _Download = _CaseLabelPrinting + "Download";

        protected override void Startup()
        {
            Settings.Title = "Case Label Printing";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult Search(CaseLabelPrintingSearch param)
        {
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

                bool IsvalidSupplier = true; //InvoiceCreationRepository.Instance.ValidateSupplierCd(param.Supplier, SuppCdFilter);
                if (IsvalidSupplier == false)
                {
                    IList<CaseLabelPrinting> Result = new List<CaseLabelPrinting>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_CaseLabelPrintingGrid");
                }
                else
                {


                    List<CaseLabelPrinting> data = CaseLabelPrintingRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = CaseLabelPrintingRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;
                    //Session["Header"] = ViewData["Header"];
                    //Session["Paging"] = ViewData["Paging"];

                    return PartialView("_CaseLabelPrintingGrid");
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