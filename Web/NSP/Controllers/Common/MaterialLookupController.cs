using NSP.Models.Common;
using System;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Web.Platform;

namespace NSP.Controllers.Common
{
    [RoutePrefix("Common/MaterialLookup")]
    [Route("{action=index}")]
    public class MaterialLookupController : PageController
    {
        public const String _LookupController = "/MaterialLookup/";
        public const String _Search = _LookupController + "Search";
        public const String _SearchMaterial = _LookupController + "SearchMaterial";
        public const String _SearchMaterialGrid = _LookupController + "SearchMaterialGrid";

        public ActionResult SearchMaterial(MaterialLookupModel param, int page = 1, int pageSize = 10)
        {
            BindMaterial(param, page, pageSize);
            return PartialView("~/Views/Common/MaterialLookup/_MaterialLookup.cshtml");
            //return PartialView("~/Views/Common/Lookup/_MaterialLookup.cshtml");
        }

        public ActionResult SearchMaterialGrid(MaterialLookupModel param, int page = 1, int pageSize = 10)
        {
            BindMaterial(param, page, pageSize);
            return PartialView("~/Views/Common/MaterialLookup/_MaterialLookupGrid.cshtml");
            //return PartialView("/Views/Common/Lookup/_MaterialLookupGrid.cshtml");
        }

        private void BindMaterial(MaterialLookupModel param, int page = 1, int pageSize = 10)
        {
            ViewData["Material"] = LookupRepository.Instance.SearchMaterial(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();
            ViewData["PagingMaterial"] = new PagingModel(LookupRepository.Instance.CountMaterial(param), page, pageSize, "Material");
            ViewData["LookupModel"] = param;
            //ViewData["FUNC"] = "getMaterialGrid";
        }
    }
}