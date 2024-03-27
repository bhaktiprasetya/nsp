using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.ASN.DeliveryNoteASNInquiry;
using NSP.Models.Common;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.ASN
{
    [RoutePrefix("ASN/DeliveryNoteASNInquiry")]
    [Route("{action=index}")]
    public class DeliveryNoteASNInquiryController : BaseController
    {

        public const String _ServicePartOrder = "/ASN/DeliveryNoteASNInquiry/";
        public const String _Search = _ServicePartOrder + "Search";
        public const String _Download = _ServicePartOrder + "Download";
        public const String _DownloadCheck = _ServicePartOrder + "DownloadCheck";
        public const String _Clear = _ServicePartOrder + "Clear";
        public const String _GetMessage = _ServicePartOrder + "GetMessage";
        public const string _Delete = _ServicePartOrder + "Delete";
        public const String _SaveAdd = _ServicePartOrder + "SaveAdd";
        public const string _SaveEdit = _ServicePartOrder + "SaveEdit";
        private DownloadConfig dcHeader = new DownloadConfig();
        private DownloadConfig dcDetail = new DownloadConfig();
        protected override void Startup()
        {
            Settings.Title = "Delivery Note/ASN Inquiry";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult Search(DeliveryNoteASNSearch param)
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
                    IList<DeliveryNoteASN> Result = new List<DeliveryNoteASN>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_DeliveryNoteASNInquiryGrid");
                }
                else
                {
                    string[] CreatedDtFtTo = param._CREATED_DT.Split(new[] { "to" }, StringSplitOptions.None)
                           .Select(value => value.Trim())
                           .ToArray();
                    param.CREATED_DT_FR = CreatedDtFtTo[0];
                    param.CREATED_DT_TO = CreatedDtFtTo[1];

                    string[] EtdFrTo = param.ETD.Split(new[] { "to" }, StringSplitOptions.None)
                           .Select(value => value.Trim())
                           .ToArray();
                    param.ETD_FR = EtdFrTo[0];
                    param.ETD_TO = EtdFrTo[1];
                    
                    List<DeliveryNoteASN> data = DeliveryNoteASNInquiryRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = DeliveryNoteASNInquiryRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;
                    //Session["Header"] = ViewData["Header"];
                    //Session["Paging"] = ViewData["Paging"];

                    return PartialView("_DeliveryNoteASNInquiryGrid");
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