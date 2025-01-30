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
using System.Web.Hosting;
using System.Web.Mvc;
using System.Web.Routing;
using Toyota.Common;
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
        public const string _Upload = _DeliveryNoteASNCreation + "Upload";
        public const string _DownloadTemplate = _DeliveryNoteASNCreation + "DownloadTemplate";
        private void Initialize()
        {
            Settings.Title = "ASN Creation";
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
        public ActionResult Upload()
        {
            // var type = Request.
            string fileName;
            SystemMaster SysMaster = SystemMasterRepository.Instance.Search("COMMON", "UPLOAD_DIR");
            if (SysMaster == null)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "System Master is not found with [COMMON,UPLOAD_DIR]" }));
            }

            if (!Directory.Exists(SysMaster.SYSTEM_VALUE))
            {
                // Directory.CreateDirectory(SysMaster.SYSTEM_VALUE);
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { SysMaster.SYSTEM_VALUE + " file does not exist" }));
            }

            string UploadFolder = SysMaster.SYSTEM_VALUE;

            var file = Request.Files[0];

            fileName = Path.GetFileName(file.FileName);
            var newFileName = Path.GetFileNameWithoutExtension(file.FileName) + "_" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            if (fileName.ToString().ToUpper().Contains(".XLSX").Equals(false))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPASN005E"));
            }

            var path = Path.Combine(UploadFolder, newFileName + ".xlsx");

            file.SaveAs(path);

            return RegisterODB("ASN04", LookupRepository.Instance.GetFunctionName("ASN04"), "SubManifestUpload", path);
        }

        public ActionResult DownloadTemplate(string type)
        {
            String templateName = "Submanifest (ASN) Template.xlsx";
            string fullName = Path.Combine(HostingEnvironment.MapPath("~/Templates/Upload/ASN"), templateName);
            if (!System.IO.File.Exists(fullName))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { "[" + fullName + "]" }));

            }


            byte[] fileBytes = GetFile(fullName);
            return File(
                fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, templateName);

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
            Settings.Title = "ASN Creation/Add Submanifest";
            return View("DeliveryNoteCreationSubmanifest");
        }

        public ActionResult NewManifest()
        {
            Initialize();
            Settings.Title = "ASN Creation";
            return View("DeliveryNoteCreation");
            //return RedirectToAction("SearchASN");
        }

        #region ASN
        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult SearchASN(DeliveryNoteCreation param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;
                param.CREATED_BY = UserName;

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
                else if (param.IS_TOTAL_ASN)
                {
                    return Json(DeliveryNoteCreationRepository.Instance.SearchTotalASN(param).ToList());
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
        public ActionResult SubmitASN(DeliveryNoteCreation param)
        {
            string lock_reff = "SubmitASN";
            string function_id = "ASN03";
            string res = "";
            try
            {
                if (ModelState.IsValid)
                {
                    User currentUser = Lookup.Get<User>();
                    string UserName = currentUser.Username;
                    string Company = currentUser.Company.Id;

                    param.COMPANY_CD = Company;

                    //if (!UserName.Contains("admin") && Company != "1000")
                    //{
                    //    param.COMPANY_CD = Company;
                    //}

                    var messages = MessageRepository.Instance.GetMessage("MNSPSTD101E");
                    var message = messages.ToArray()[0];

                    res = LockProcess.Instance.CheckLock(function_id, lock_reff);
                    if (res == "Failed")
                        return ShowErrorMessages(message.MSG_ID + ": "+ message.MSG_TEXT);
                    else if (res == "Success")
                    {
                        res = LockProcess.Instance.RegisterLock(function_id, UserName, lock_reff);
                        if (res == "Failed")
                            //return ShowErrorMessages("MNSPSTD101E: The process cannot be started, there is currently a transaction in active ");
                            return ShowErrorMessages(message.MSG_ID + ": " + message.MSG_TEXT);
                    }

                    string result = DeliveryNoteCreationRepository.Instance.SubmitASN(param, UserName);

                    res = LockProcess.Instance.ReleaseLock(function_id, lock_reff);
                    if (result == "SUCCESS")
                    {

                        return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Submit data" }));
                    }
                    else
                    {
                        return ShowErrorMessages(result);
                    }
                }
                else
                {
                    return ShowErrorMessages();

                }
            }
            catch (Exception e)
            {
                LockProcess.Instance.ReleaseLock(function_id, lock_reff);
                Console.WriteLine(
                    e.Message);
                throw e;
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        //[ValidateExtraPayload]
        //[SanitizeInput]
        public ActionResult SaveEditASN(DeliveryNoteCreation obj)
        {

            //if (ModelState.IsValid)
            //{
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;


            if (!UserName.Contains("admin") && Company != "1000")
            {
                obj.COMPANY_CD = Company;
            }

            if (obj.DELIVERY_QTY == 0)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD103E"));
            }

            //if (obj.DELIVERY_DT.Date < DateTime.Now.Date)
            //{
            //    return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD104E"));
            //}

            if (string.IsNullOrEmpty(obj.CASE_NO))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD113E"));
            }

            bool IsCaseNoExist = DeliveryNoteCreationRepository.Instance.IsCaseNoExists(obj);
            if (!IsCaseNoExist)
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD110E"));
            }

            bool IsCaseNoActive = DeliveryNoteCreationRepository.Instance.IsCaseNoActive(obj);

            if (IsCaseNoActive) { 
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD105E"));
            }

            string IsPalletizeExist = DeliveryNoteCreationRepository.Instance.IsPalletizeExists(obj, UserName);
            if (string.IsNullOrEmpty(IsPalletizeExist))
            {
                return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD112E"));
            }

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
        [SanitizeInput]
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
        [SanitizeInput]
        public ActionResult DeleteAllRow(DeliveryNoteCreation[] objs)
        {
            try
            {
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string company = currentUser.Company.Id;
                DeliveryNoteCreationRepository.Instance.DeleteAllRow(objs, UserName, company);
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013I", new object[] { "Data Successfully Removed" }));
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
        [SanitizeInput]
        public ActionResult SearchSubmanifest(DeliveryNoteCreationSubmanifestSearch param)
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
        [SanitizeInput]
        public ActionResult SubmitSubmanifest(List<DeliveryNoteCreation> checkedData)
        {

                //if (ModelState.IsValid)
                //{
                User currentUser = Lookup.Get<User>();
                string UserName = currentUser.Username;
                string Company = currentUser.Company.Id;
                string lock_reff = "SubmitSubmanifest";
                string function_id = "ASN03";


            //if (!UserName.Contains("admin") && Company != "1000")
            //{
            //    checkedData.COMPANY_CD = Company;
            //}
            var messages = MessageRepository.Instance.GetMessage("MNSPSTD101E");
            var message = messages.ToArray()[0];

            string res = LockProcess.Instance.CheckLock(function_id, lock_reff);
            if (res == "Failed")
                return ShowErrorMessages(message.MSG_ID + ": " + message.MSG_TEXT);
            else if (res == "Success")
            {
                res = LockProcess.Instance.RegisterLock(function_id, UserName, lock_reff);
                if (res == "Failed")
                    return ShowErrorMessages(message.MSG_ID + ": " + message.MSG_TEXT);
            }

            string result = DeliveryNoteCreationRepository.Instance.SubmitSubmanifest(checkedData, UserName);
            
            res = LockProcess.Instance.ReleaseLock(function_id, lock_reff);
            if (res == "Failed")
                return ShowErrorMessages(message.MSG_ID + ": " + message.MSG_TEXT);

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
        [SanitizeInput]
        public JsonResult GetCaseNoGridDropdown()
        {

            return Json(DeliveryNoteCreationRepository.Instance.GetCaseNoGridDropdown(""));
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public JsonResult GetRitGridDropdown(string DELIVERY_DT, string ROUTE, string DOCK_CD)
        {
            User currentUser = Lookup.Get<User>();
            //string UserName = currentUser.Username;
            string Company = currentUser.Company.Id;
            if (Company == "1000") Company = null;

            return Json(DeliveryNoteCreationRepository.Instance.GetCaseRitDropdown(DELIVERY_DT, ROUTE, Company, DOCK_CD));
        }
        #endregion
    }
}
