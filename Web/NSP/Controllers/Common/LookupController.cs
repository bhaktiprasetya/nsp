using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Models.Common;
using NWebsec.Mvc.HttpHeaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Helpers;
using System.Web.Mvc;
using Toyota.Common;
using Toyota.Common.Credential;
using Toyota.Common.Web.Platform;
using static NSP.Controllers.Common.BaseController;

namespace NSP.Controllers.Common
{
    [RoutePrefix("Common/Lookup")]
    [Route("{action=index}")]
    public class LookupController : PageController

    {
        public const String _LookupController = "/Lookup/";
        public const String _Search = _LookupController + "Search";
        public const String _SearchMaterial = _LookupController + "SearchMaterial";
        public const String _SearchMaterialGrid = _LookupController + "SearchMaterialGrid";
        public const String _SearchSupplier = _LookupController + "SearchSupplier";
        public const String _SearchSupplierGrid = _LookupController + "SearchSupplierGrid";

        public ActionResult SearchMaterial(MaterialLookupModel param, int page = 1, int pageSize = 10)
        {
            BindMaterial(param, page, pageSize);
            return PartialView("~/Views/Common/Lookup/_MaterialLookup.cshtml");
        }

        public ActionResult SearchMaterialGrid(MaterialLookupModel param, int page = 1, int pageSize = 10)
        {
            BindMaterial(param, page, pageSize);
            return PartialView("/Views/Common/Lookup/_MaterialLookupGrid.cshtml");
        }

        private void BindMaterial(MaterialLookupModel param, int page = 1, int pageSize = 10)
        {
            ViewData["Material"] = LookupRepository.Instance.SearchMaterial(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();
            ViewData["PagingMaterial"] = new PagingModel(LookupRepository.Instance.CountMaterial(param), page, pageSize, "Material");
            ViewData["LookupModel"] = param;
            //ViewData["FUNC"] = "getMaterialGrid";
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult SearchSupplier(SupplierLookupModel param)
        {
            if (ModelState.IsValid)
            {

                List<string> ErrorMessages = new List<string>();
                string Message = null;
                #region Validation Special Character
                if (param.SUPP_CD != null)
                {
                    if (!param.SUPP_CD.Contains(";"))
                    {
                        Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Supp Cd", param.SUPP_CD.ToString());
                        if (!String.IsNullOrWhiteSpace(Message))
                        {
                            ErrorMessages.Add(Message);
                        }
                    }


                }
                if (param.SelectionType != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Selection Type", param.pageSize.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                /*
                if (param.IdTextReturn != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Id Text Return", param.IdTextReturn.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                */
                if (param.IdUOMReturn != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Id UOM Return", param.IdUOMReturn.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                if (param.page != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("page", param.page.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                if (param.pageSize != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("page Size", param.pageSize.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                #endregion

                #region Validation Int Length
                string MaxIntSystem = Constant.MaxInt;
                if (param.page != null)
                {
                    if (Convert.ToInt64(param.page) > Convert.ToInt64(MaxIntSystem))
                    {
                        Message = MessageRepository.Instance.getTextMessage("MVISSTD025E", "Length more than " + MaxIntSystem);
                        ErrorMessages.Add(Message);
                    }
                }

                if (param.pageSize != null)
                {
                    if (Convert.ToInt64(param.pageSize) > Convert.ToInt64(MaxIntSystem))
                    {
                        Message = MessageRepository.Instance.getTextMessage("MVISSTD025E", "Length more than " + MaxIntSystem);
                        ErrorMessages.Add(Message);
                    }
                }
                #endregion

                if (ErrorMessages.Count() > 0)
                {
                    throw new RefererException();
                }
                else
                {
                    int page = param.page, pageSize = param.pageSize;
                    BindSupplier(param, page, pageSize);
                    return PartialView("~/Views/Common/Lookup/_SupplierLookup.cshtml");
                }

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

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult SearchSupplierGrid(SupplierLookupModel param)
        {
            if (ModelState.IsValid)
            {
                List<string> ErrorMessages = new List<string>();
                string Message = null;
                #region Validation Special Character
                if (param.SUPP_CD != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Supp Cd", param.SUPP_CD.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                if (param.SelectionType != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Selection Type", param.pageSize.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                /*
                if (param.IdTextReturn != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("Id Text Return", param.IdTextReturn.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                */

                if (param.page != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("page", param.page.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                if (param.pageSize != null)
                {
                    Message = SystemMasterRepository.Instance.CheckSpecialCharacter("page Size", param.pageSize.ToString());
                    if (!String.IsNullOrWhiteSpace(Message))
                    {
                        ErrorMessages.Add(Message);
                    }
                }
                #endregion

                #region Validation Int Length
                string MaxIntSystem = Constant.MaxInt;
                if (param.page != null)
                {
                    if (Convert.ToInt64(param.page) > Convert.ToInt64(MaxIntSystem))
                    {
                        Message = MessageRepository.Instance.getTextMessage("MVISSTD025E", "Length more than " + MaxIntSystem);
                        ErrorMessages.Add(Message);
                    }
                }

                if (param.pageSize != null)
                {
                    if (Convert.ToInt64(param.pageSize) > Convert.ToInt64(MaxIntSystem))
                    {
                        Message = MessageRepository.Instance.getTextMessage("MVISSTD025E", "Length more than " + MaxIntSystem);
                        ErrorMessages.Add(Message);
                    }
                }
                #endregion

                if (ErrorMessages.Count() > 0)
                {
                    throw new RefererException();
                }
                else
                {
                    int page = param.page, pageSize = param.pageSize;
                    BindSupplier(param, page, pageSize);
                    return PartialView("/Views/Common/Lookup/_SupplierLookupGrid.cshtml");
                }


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

        private void BindSupplier(SupplierLookupModel param, int page = 1, int pageSize = 10)
        {
            SystemMasterRepository.Instance.Search("SC_COMPANY_CD", "TMMIN");
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username.ToLower();
            string Company = currentUser.Company.Id;
            string SuppCdFilter = "";

            if (!UserName.Contains("vision.admin") && Company != "1000")
            {
                SuppCdFilter = LookupRepository.Instance.GetSupplierSap(Company.ToString());
            }

            ViewData["Supplier"] = LookupRepository.Instance.SearchSupplier(param, SuppCdFilter, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();
            ViewData["PagingSupplier"] = new PagingModel(LookupRepository.Instance.CountSupplier(param, SuppCdFilter), page, pageSize, "Supplier");
            ViewData["LookupModelSupplier"] = param;
        }

        
        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [XContentTypeOptions]
        [SanitizeInput]
        public JsonResult GetDropdown(Dropdown parameter)
        {
            if (ModelState.IsValid)
            {
                string id = parameter.id, param = parameter.param;
                return Json(LookupRepository.Instance.GetDropdown(id, param));
            }
            else
            {
                List<string> ErrorMessages = new List<string>();
                if (!ModelState.IsValid)
                {
                    foreach (ModelState modelState in ViewData.ModelState.Values)
                    {
                        foreach (ModelError error in modelState.Errors)
                        {
                            ErrorMessages.Add(error.ErrorMessage);
                        }
                    }
                }
                Response.StatusCode = 400;
                ViewData["Messages"] = ErrorMessages;
                return Json(ErrorMessages);
            }
        }

        public string CheckReplacemetFlag(string TAX_NO)
        {
            string result = null;
            if (TAX_NO != null)
            {
                result = LookupRepository.Instance.CheckReplacemetFlag(TAX_NO);
            }
            return result;
        }

        public string GetFormatAmount(string Data)
        {
            string result = "";
            string[] DataParam = Data.Split(';');
            string DataLoop = "";
            string SysMasterNumeric = Constant.FormatAmount;
            for (int i = 0; i < DataParam.Count(); i++)
            {
                DataLoop = DataParam[i].ToString();
                if (i == 1 || i == 2)
                {
                    DataLoop = Convert.ToDecimal(DataParam[i]).ToString(SysMasterNumeric);
                }
                result += DataLoop + ";";
            }
            result = result.TrimEnd(';');
            return result;
        }

        public string GetTaxDate(string TaxNo)
        {
            string result = "";
            result = LookupRepository.Instance.GetTaxDate(TaxNo);
            return result;
        }

        public JsonResult GetSupplierName(string suppCd)
        {
            return Json(LookupRepository.Instance.GetSupplierName(suppCd));
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [XContentTypeOptions]
        [SanitizeInput]
        public JsonResult GetSupplierDropdown()
        {
            User currentUser = Lookup.Get<User>();
            string UserName = currentUser.Username.ToLower();
            string Company = currentUser.Company.Id;
            string SuppCdFilter = "";

            if (!UserName.Contains("nsp.admin") && Company != "1000")
            {
                SuppCdFilter = Company;
            }

            return Json(LookupRepository.Instance.GetSupplierDropdown(SuppCdFilter));
        }

    }


}