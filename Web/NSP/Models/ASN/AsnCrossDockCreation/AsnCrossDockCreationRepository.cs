using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.ASN.AsnCrossDockCreation
{
    public class AsnCrossDockCreationRepository
    {
        private static readonly AsnCrossDockCreationRepository instance = new AsnCrossDockCreationRepository();
        private AsnCrossDockCreationRepository() { }
        public static AsnCrossDockCreationRepository Instance { get { return instance; } }

        public IList<CrossDockFilterOption> GetRits()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.Fetch<CrossDockFilterOption>("ASN/AsnCrossDockCreation/GetRits", new { }); }
            finally { db.Close(); }
        }

        public IList<CrossDockFilterOption> GetSubmitStatuses()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.Fetch<CrossDockFilterOption>("ASN/AsnCrossDockCreation/GetSubmitStatuses", new { }); }
            finally { db.Close(); }
        }

        public IList<CrossDockSelectOption> GetPartOptions(PartOptionSearchRequest request, string companyCode)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<CrossDockSelectOption>("ASN/AsnCrossDockCreation/PartOptions", new
                {
                    DELIVERY_DATE = request.DeliveryDate ?? DateTime.Today,
                    TERM = request.Term ?? string.Empty,
                    PAGE_NO = request.Page < 1 ? 1 : request.Page,
                    COMPANY_CD = companyCode
                });
            }
            finally { db.Close(); }
        }

        public IList<CrossDockRouteRitOption> GetRouteRits(DateTime? deliveryDate, IList<string> caseNos, string companyCode)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<CrossDockRouteRitOption>("ASN/AsnCrossDockCreation/GetRouteRits", new
                {
                    DELIVERY_DATE = deliveryDate,
                    CASE_JSON = JsonConvert.SerializeObject(caseNos ?? new List<string>()),
                    COMPANY_CD = companyCode
                });
            }
            finally { db.Close(); }
        }

        public IList<CrossDockUnit> Search(AsnCrossDockSearch param, string companyCode)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<CrossDockUnit>("ASN/AsnCrossDockCreation/Search", new
                {
                    DELIVERY_DATE = param.DeliveryDate ?? DateTime.Today,
                    ROUTE = param.Route,
                    RIT_JSON = JsonConvert.SerializeObject(param.Rits ?? new List<string>()),
                    PART_NO = param.PartNo,
                    STATUS_JSON = JsonConvert.SerializeObject(param.SubmitStatuses ?? new List<string>()),
                    COMPANY_CD = companyCode,
                    PAGE_NO = param.CurrentPage < 1 ? 1 : param.CurrentPage,
                    PAGE_SIZE = param.RowsPerPage < 1 ? 10 : param.RowsPerPage
                });
            }
            finally { db.Close(); }
        }

        public IList<CrossDockExpandRow> Expand(CrossDockUnitKey key, string companyCode)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<CrossDockExpandRow>("ASN/AsnCrossDockCreation/Expand", new
                {
                    key.ORDER_DT, key.SHIPPING_PART_NO, key.SUPPLIER_CD, key.SUPPLIER_PLANT, COMPANY_CD = companyCode
                });
            }
            finally { db.Close(); }
        }

        public AsnCrossDockResult HoldPart(HoldPartRequest request, string companyCode, string username)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.SingleOrDefault<AsnCrossDockResult>("ASN/AsnCrossDockCreation/HoldPart", new
                {
                    KEY_JSON = JsonConvert.SerializeObject(request.Units ?? new List<CrossDockUnitKey>()),
                    HOLD = request.Hold ? 1 : 0, COMPANY_CD = companyCode, USER_LOGIN = username
                });
            }
            finally { db.Close(); }
        }

        public AsnCrossDockResult HoldCase(HoldCaseRequest request, string companyCode, string username)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.SingleOrDefault<AsnCrossDockResult>("ASN/AsnCrossDockCreation/HoldCase", new
                {
                    KEY_JSON = JsonConvert.SerializeObject(request.Cases ?? new List<CrossDockCaseKey>()),
                    HOLD = request.Hold ? 1 : 0, COMPANY_CD = companyCode, USER_LOGIN = username
                });
            }
            finally { db.Close(); }
        }

        public IList<AsnCrossDockResult> CreateAsnCheck(AsnCrossDockRequest request, string companyCode)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<AsnCrossDockResult>("ASN/AsnCrossDockCreation/CreateAsnCheck", new
                {
                    CASE_JSON = JsonConvert.SerializeObject(request.CaseNos ?? new List<string>()),
                    COMPANY_CD = companyCode
                });
            }
            finally { db.Close(); }
        }

        public IList<AsnCrossDockResult> GenerateCaseLabel(AsnCrossDockRequest request, string companyCode, string username)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<AsnCrossDockResult>("ASN/AsnCrossDockCreation/GenerateCaseLabel", new
                {
                    CASE_JSON = JsonConvert.SerializeObject(request.CaseNos ?? new List<string>()),
                    COMPANY_CD = companyCode, USER_LOGIN = username
                });
            }
            finally { db.Close(); }
        }

        public AsnCrossDockResult SubmitAsn(AsnCrossDockRequest request, string companyCode, string username)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.SingleOrDefault<AsnCrossDockResult>("ASN/AsnCrossDockCreation/SubmitAsn", new
                {
                    CASE_JSON = JsonConvert.SerializeObject(request.CaseNos ?? new List<string>()),
                    DELIVERY_DATE = request.DeliveryDate, ROUTE = request.Route, RIT = request.Rit,
                    COMPANY_CD = companyCode, USER_LOGIN = username
                });
            }
            finally { db.Close(); }
        }

        public IList<AsnCrossDockResult> GetCaseLabelData(AsnCrossDockRequest request, string companyCode)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<AsnCrossDockResult>("ASN/AsnCrossDockCreation/CaseLabelData", new
                {
                    CASE_JSON = JsonConvert.SerializeObject(request.CaseNos ?? new List<string>()),
                    COMPANY_CD = companyCode
                });
            }
            finally { db.Close(); }
        }

        public AsnCrossDockResult ReMap(string username)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.SingleOrDefault<AsnCrossDockResult>("ASN/AsnCrossDockCreation/ReMap", new { USER_LOGIN = username }); }
            finally { db.Close(); }
        }
    }
}
