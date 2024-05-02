using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.ASN.DeliveryNoteCreation;
using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.ASN
{
    [RoutePrefix("ASN/DeliveryNoteCreation")]
    [Route("{action=index}")]
    public class DeliveryNoteCreationController : BaseController
    {
        // GET: DeliveryNoteCreation
        public const String _DeliveryNoteASNCreation = "/ASN/DeliveryNoteCreation/";
        public const String _DownloadTemplate = _DeliveryNoteASNCreation + "DownloadTemplate";
        public const String _AddNewManifest = _DeliveryNoteASNCreation + "AddNewManifest";
        public const String _SearchSubmanifest = _DeliveryNoteASNCreation + "SearchSubmanifest";
        public const String _SearchASN = _DeliveryNoteASNCreation + "SearchASN";
        public const String _SubmitSubmanifest = _DeliveryNoteASNCreation + "SubmitSubmanifest";
        public const String _GetCaseNoGrid = _DeliveryNoteASNCreation + "GetCaseNoGridDropdown";
        public const String _DeleteRow = _DeliveryNoteASNCreation + "DeleteRow";
        public const String _DeleteAllRow = _DeliveryNoteASNCreation + "DeleteAllRow";
        public const String _GetRitGridDropdown = _DeliveryNoteASNCreation + "GetRitGridDropdown";
        public const String _SaveEditASN = _DeliveryNoteASNCreation + "SaveEditASN";
        public const String _SubmitASN = _DeliveryNoteASNCreation + "SubmitASN";
        
        private void Initialize()
        {
            Settings.Title = "Delivery Note/ASN Creation";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (!IsValidReferer)
            {
                throw new RefererException();
            }
        }

        // Original Startup method
        protected override void Startup()
        {
            Initialize();
        }       
        public ActionResult DownloadTemplate()
        {
            try
            {
                string fileName = "UploadASNCreation.xlsx";
                string filePath = AppDomain.CurrentDomain.BaseDirectory + "Templates/Upload/ASN/" + fileName;
                byte[] fileData = System.IO.File.ReadAllBytes(filePath);
                string contentType = MimeMapping.GetMimeMapping(filePath);
                var cd = new System.Net.Mime.ContentDisposition { FileName = fileName, Inline = true };

                Response.AppendHeader("Content-Disposition", cd.ToString());
                return File(fileData, contentType);
            }
            catch (Exception ex)
            {

                return ShowErrorMessages(ex.Message);
            }
        }

        //[HttpPost]
        //[ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        //public ActionResult SearchASN(DeliveryNoteCreation param)
        //{
        //    int page = param.CurrentPage, pageSize = param.RowsPerPage;
        //    //if (ModelState.IsValid)
        //    //{

        //    User currentUser = Lookup.Get<User>();
        //    string UserName = currentUser.Username;
        //    string Company = currentUser.Company.Id;


        //    if (!UserName.Contains("admin") && Company != "1000")
        //    {
        //        param.COMPANY_CD = Company;
        //    }

        //    bool IsvalidSupplier = true; //InvoiceCreationRepository.Instance.ValidateSupplierCd(param.Supplier, SuppCdFilter);
        //    if (IsvalidSupplier == false)
        //    {
        //        IList<DeliveryNoteCreationSubmanifest> Result = new List<DeliveryNoteCreationSubmanifest>();
        //        ViewData["Header"] = Result;
        //        ViewData["Paging"] = new PagingModel(0, page, pageSize);
        //        return PartialView("_DeliveryNoteCreationSubmanifestGrid");
        //    }
        //    else
        //    {
        //        //List<ServicePartOrder> data = ServicePartOrderRepository.Instance.Search(param, ((page - 1) * pageSize), pageSize).ToList();
        //        List<DeliveryNoteCreationSubmanifest> data = DeliveryNoteCreationRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

        //        ViewData["Header"] = data;
        //        int count = DeliveryNoteCreationRepository.Instance.Count(param);
        //        ViewData["Paging"] = new PagingModel(count, page, pageSize);

        //        ViewData["CommonDate"] = Constant.FormatDate;
        //        ViewData["CommonDateTime"] = Constant.FormatDateTime;
        //        //Session["Header"] = ViewData["Header"];
        //        //Session["Paging"] = ViewData["Paging"];

        //        return PartialView("_DeliveryNoteCreationSubmanifestGrid");
        //    }
        //}

        //[HttpPost]
        //[ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        //public ActionResult SearchSubmanifest(DeliveryNoteCreationSubmanifestSearch param)
        //{
        //    int page = param.CurrentPage, pageSize = param.RowsPerPage;
        //    //if (ModelState.IsValid)
        //    //{

        //    User currentUser = Lookup.Get<User>();
        //    string UserName = currentUser.Username;
        //    string Company = currentUser.Company.Id;


        //    //if (!UserName.Contains("admin") && Company != "1000")
        //    //{
        //    //    param.COMPANY_CD = Company;
        //    //}

        //    bool IsvalidSupplier = true; //InvoiceCreationRepository.Instance.ValidateSupplierCd(param.Supplier, SuppCdFilter);
        //    if (IsvalidSupplier == false)
        //    {
        //        IList<DeliveryNoteCreationSubmanifest> Result = new List<DeliveryNoteCreationSubmanifest>();
        //        ViewData["Header"] = Result;
        //        ViewData["Paging"] = new PagingModel(0, page, pageSize);
        //        return PartialView("_DeliveryNoteCreationSubmanifestGrid");
        //    }
        //    else
        //    {
        //        //List<ServicePartOrder> data = ServicePartOrderRepository.Instance.Search(param, ((page - 1) * pageSize), pageSize).ToList();
        //        List<DeliveryNoteCreationSubmanifest> data = DeliveryNoteCreationRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

        //        ViewData["Header"] = data;
        //        int count = DeliveryNoteCreationRepository.Instance.Count(param);
        //        ViewData["Paging"] = new PagingModel(count, page, pageSize);

        //        ViewData["CommonDate"] = Constant.FormatDate;
        //        ViewData["CommonDateTime"] = Constant.FormatDateTime;
        //        //Session["Header"] = ViewData["Header"];
        //        //Session["Paging"] = ViewData["Paging"];

        //        return PartialView("_DeliveryNoteCreationSubmanifestGrid");
        //    }
        //}


        public ActionResult AddNewManifest()
        {
            Initialize();
            Settings.Title = "Delivery Note/ASN Creation/Add Submanifest";
            return View("DeliveryNoteCreationSubmanifest");
        }

        public ActionResult CancelNewManifest()
        {
            Initialize();
            Settings.Title = "Delivery Note/ASN Creation";
            return View("DeliveryNoteCreation");
        }

        #region ASN
        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SearchASN(DeliveryNoteCreation param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            //if (ModelState.IsValid)
            //{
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
                IList<DeliveryNoteCreation> Result = new List<DeliveryNoteCreation>();
                ViewData["Header"] = Result;
                ViewData["Paging"] = new PagingModel(0, page, pageSize);
                //return PartialView("_DeliveryNoteCreationSubmanifestGrid");
                return View("_DeliveryNoteCreationGrid");
            }
            else
            {
                //List<ServicePartOrder> data = ServicePartOrderRepository.Instance.Search(param, ((page - 1) * pageSize), pageSize).ToList();
                List<DeliveryNoteCreation> data = DeliveryNoteCreationRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                ViewData["Header"] = data;
                int count = DeliveryNoteCreationRepository.Instance.Count(param);
                ViewData["Paging"] = new PagingModel(count, page, pageSize);

                ViewData["CommonDate"] = Constant.FormatDate;
                ViewData["CommonDateTime"] = Constant.FormatDateTime;
                //Session["Header"] = ViewData["Header"];
                //Session["Paging"] = ViewData["Paging"];

                return View("_DeliveryNoteCreationGrid");
            }
            //}
            //else
            //{
            //    return ShowErrorMessages();

            //}
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SubmitASN(DeliveryNoteCreation param)
        {

            //if (ModelState.IsValid)
            //{
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;


            if (!UserName.Contains("admin") && Company != "1000")
            {
                param.COMPANY_CD = Company;
            }
           
            string result = DeliveryNoteCreationRepository.Instance.SubmitASN(param, UserName);
            if (result == "SUCCESS")
            {
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));
            }
            else
            {
                return ShowErrorMessages(result);
            }
            //}
            //else
            //{
            //    return ShowErrorMessages();

            //}
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SaveEditASN(DeliveryNoteCreation obj)
        {

            //if (ModelState.IsValid)
            //{
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;


            //if (!UserName.Contains("admin") && Company != "1000")
            //{
            //    param.COMPANY_CD = Company;
            //}

            string result = DeliveryNoteCreationRepository.Instance.SaveAdd(obj, UserName);
            //string result = "SUCCESS";
            if (result == "SUCCESS")
            {
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));
            }
            else
            {
                return ShowErrorMessages(result);
            }
            //}
            //else
            //{
            //    return ShowErrorMessages();

            //}
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        public ActionResult DeleteRow(DeliveryNoteCreation[] objs)
        {
            try
            {
                DeliveryNoteCreationRepository.Instance.DeleteRow(objs);
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Delete data" }));
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(ex.Message);
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        public ActionResult DeleteAllRow(DeliveryNoteCreation[] objs)
        {
            try
            {
                DeliveryNoteCreationRepository.Instance.DeleteAllRow(objs);
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Delete data" }));
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(ex.Message);
            }
        }
        #endregion ASN

        #region submanifest
        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SearchSubmanifest(DeliveryNoteCreationSubmanifestSearch param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;


                //if (!UserName.Contains("admin") && Company != "1000")
                //{
                //    param.COMPANY_CD = Company;
                //}

                bool IsvalidSupplier = true; //InvoiceCreationRepository.Instance.ValidateSupplierCd(param.Supplier, SuppCdFilter);
                if (IsvalidSupplier == false)
                {
                    IList<DeliveryNoteCreationSubmanifest> Result = new List<DeliveryNoteCreationSubmanifest>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    //return PartialView("_DeliveryNoteCreationSubmanifestGrid");
                    return View("_DeliveryNoteCreationSubmanifestGrid");
                }
                else
                {
                    //List<ServicePartOrder> data = ServicePartOrderRepository.Instance.Search(param, ((page - 1) * pageSize), pageSize).ToList();
                    List<DeliveryNoteCreationSubmanifest> data = DeliveryNoteCreationRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = DeliveryNoteCreationRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;
                    //Session["Header"] = ViewData["Header"];
                    //Session["Paging"] = ViewData["Paging"];

                    return View("_DeliveryNoteCreationSubmanifestGrid");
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
        public ActionResult SubmitSubmanifest(List<DeliveryNoteCreation> checkedData)
        {

            //if (ModelState.IsValid)
            //{
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;


            //if (!UserName.Contains("admin") && Company != "1000")
            //{
            //    param.COMPANY_CD = Company;
            //}

            string result = DeliveryNoteCreationRepository.Instance.SubmitSubmanifest(checkedData, UserName);
            if (result == "SUCCESS")
            {
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));
            }
            else
            {
                return ShowErrorMessages(result);
            }
            //}
            //else
            //{
            //    return ShowErrorMessages();

            //}
        }
        #endregion submanifest

        #region Custom DropDown / Grid DropDown
        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public JsonResult GetCaseNoGridDropdown()
        {

            return Json(DeliveryNoteCreationRepository.Instance.GetCaseNoGridDropdown(""));
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public JsonResult GetRitGridDropdown(string DELIVERY_DT, string ROUTE)
        {

            return Json(DeliveryNoteCreationRepository.Instance.GetCaseRitDropdown(DELIVERY_DT, ROUTE));
        }
        #endregion
    }
}
