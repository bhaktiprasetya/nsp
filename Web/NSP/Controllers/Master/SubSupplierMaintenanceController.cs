using NPOI.POIFS.Crypt.Dsig;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Helpers;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Master.SubSupplierMaintenance;
using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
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
    [RoutePrefix("Master/SubSupplierMaintenance")]
    [Route("{action=index}")]
    public class SubSupplierMaintenanceController : BaseController
    {

        public const String _SubSupplierMaintenance = "/Master/SubSupplierMaintenance/";
        public const String _Search = _SubSupplierMaintenance + "Search";
        public const String _Clear = _SubSupplierMaintenance + "Clear";
        public const String _SaveAdd = _SubSupplierMaintenance + "SaveAdd";
        public const String _SaveEdit = _SubSupplierMaintenance + "SaveEdit";
        public const String _Save = _SubSupplierMaintenance + "Save";
        public const String _Delete = _SubSupplierMaintenance + "Delete";
        //unused
        public const String _Generate = _SubSupplierMaintenance + "Generate";
        public const String _Download = _SubSupplierMaintenance + "Download";

        protected override void Startup()
        {
            Settings.Title = "Sub Supplier Maintenance";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult Search(SubSupplierMaintenanceSearch param)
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
                    IList<SubSupplierMaintenance> Result = new List<SubSupplierMaintenance>();
                    ViewData["Header"] = Result;
                    ViewData["Paging"] = new PagingModel(0, page, pageSize);
                    return PartialView("_SubSupplierMaintenanceGrid");
                }
                else
                {

                    List<SubSupplierMaintenance> data = SubSupplierMaintenanceRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

                    ViewData["Header"] = data;
                    int count = SubSupplierMaintenanceRepository.Instance.Count(param);
                    ViewData["Paging"] = new PagingModel(count, page, pageSize);

                    ViewData["CommonDate"] = Constant.FormatDate;
                    ViewData["CommonDateTime"] = Constant.FormatDateTime;

                    return PartialView("_SubSupplierMaintenanceGrid");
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

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        public ActionResult Delete(SubSupplierMaintenance[] objs)
        {
            try
            {
                SubSupplierMaintenanceRepository.Instance.Delete(objs);
                return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Delete data" }));
            }
            catch (Exception ex)
            {
                return ShowErrorMessages(ex.Message);
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        public ActionResult SaveAdd(SubSupplierMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    obj.SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Trim().ToUpper();
                    obj.SUPPLIER_NAME = obj.SUPPLIER_NAME.ToUpper();
                    obj.SUPPLIER_CD = obj.SUPPLIER_CD.ToUpper();
                    obj.SUPPLIER_PLANT_CD = obj.SUPPLIER_PLANT_CD.ToUpper();

                    string result = SubSupplierMaintenanceRepository.Instance.SaveAdd(obj, GetCurrentUsername());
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
        public ActionResult SaveEdit(SubSupplierMaintenance obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    obj.SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Trim().ToUpper();
                    obj.SUPPLIER_NAME = obj.SUPPLIER_NAME.ToUpper();
                    obj.SUPPLIER_CD = obj.SUPPLIER_CD.ToUpper();
                    obj.SUPPLIER_PLANT_CD = obj.SUPPLIER_PLANT_CD.ToUpper();

                    int result = SubSupplierMaintenanceRepository.Instance.SaveEdit(obj, GetCurrentUsername());
                    return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));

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




    }

    
}