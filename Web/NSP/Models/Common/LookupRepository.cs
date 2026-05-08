using System.Collections.Generic;
using System.Linq;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;


namespace NSP.Models.Common
{
    public class LookupRepository
    {
        #region Singleton
        private static readonly LookupRepository instance = new LookupRepository();
        static LookupRepository()
        {

        }
        private LookupRepository()
        {

        }
        public static LookupRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion


        public IList<ComboboxModel> GetDropdown(string id, string param)
        {

            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                DROPDOWN_ID = id,
                param = param
            };
            IList<ComboboxModel> result = db.Fetch<ComboboxModel>("Common/Lookup/Dropdown", args);
            db.Close();
            return result.ToList();
        }

        public IList<ComboboxModel> GetSupplierDropdown(string SupplierCd)
        {

            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                SUPPLIER_CD = SupplierCd
            };
            IList<ComboboxModel> result = db.Fetch<ComboboxModel>("Common/Lookup/GetSupplierDropdown", args);
            db.Close();
            return result.ToList();
        }

        // Add new function for manual flag dropdown 30/06/2025
        public IList<ComboboxModel> GetManualFlagDropdown(string ManualFlag)
        {

            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                MANUAL_FLAG = ManualFlag
            };
            IList<ComboboxModel> result = db.Fetch<ComboboxModel>("Common/Lookup/GetManualFlagDropdown", args);
            db.Close();
            return result.ToList();
        }


        public IList<ComboboxModel> GetSubSystems()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            var result = db.Query<ComboboxModel>("Common/Lookup/SubSystem");
            db.Close();
            return result.ToList();
        }


        public IList<Material> SearchMaterial(MaterialLookupModel param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                PARAM = param.PART_NO,
                RowStart = rowStart,
                RowEnd = rowEnd
            };

            IList<Material> Result = db.Fetch<Material>("Common/Lookup/Material", args);
            db.Close();
            return Result;
        }


        public int CountMaterial(MaterialLookupModel param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result = db.SingleOrDefault<int>("Common/Lookup/MaterialCount",
                new
                {
                    PARAM = param.PART_NO
                });
            db.Close();

            return result;
        }


        public IList<Supplier> SearchSupplier(SupplierLookupModel param, string SuppCdFilter, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                PARAM = param.SUPP_CD,
                PARAM_FILTER = SuppCdFilter,
                RowStart = rowStart,
                RowEnd = rowEnd
            };

            IList<Supplier> Result = db.Fetch<Supplier>("Common/Lookup/Supplier", args);
            db.Close();
            return Result;
        }

        public int CountSupplier(SupplierLookupModel param, string SuppCdFilter)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result = db.SingleOrDefault<int>("Common/Lookup/SupplierCount",
                new
                {
                    PARAM = param.SUPP_CD,
                    PARAM_FILTER = SuppCdFilter,
                });
            db.Close();

            return result;
        }


        public string GetTaxDate(string TaxNo)
        {
            IDBContext db = DatabaseManager.Instance.GetContext("EFAKTUR");
            string result = db.SingleOrDefault<string>("Common/Lookup/GetTaxDate",
                new
                {
                    TAX_NO = TaxNo
                }); ;
            db.Close();

            return result;
        }



        public string GetFunctionName(string FunctionId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            db.SetExecutionMode(DBContextExecutionMode.Direct);
            db.BeginTransaction();
            string functionName = db.SingleOrDefault<string>("SELECT FUNCTION_NM from TB_M_FUNCTION WHERE FUNCTION_ID = @FUNC_ID", new
            {
                FUNC_ID = FunctionId
            });
            db.CommitTransaction();
            db.Close();

            return functionName;
        }

        public string GetSupplierSap(string SuppCd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string result = db.SingleOrDefault<string>("Common/Lookup/GetSupplierSap",
                new
                {
                    PARAM = SuppCd
                }); ;
            db.Close();

            return result;
        }


        public IList<Supplier> GetListSupplierBySap(string SuppCdSap)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                SUPP_CD_SAP = SuppCdSap
            };

            IList<Supplier> Result = db.Fetch<Supplier>("Common/Lookup/GetListSupplierBySap", args);
            db.Close();
            return Result;
        }


        public string CheckReplacemetFlag(string TAX_NO)
        {
            IDBContext db = DatabaseManager.Instance.GetContext("EFAKTUR");
            string result = db.SingleOrDefault<string>("Common/Lookup/CheckReplacemetFlag",
                new
                {
                    TAX_NO = TAX_NO
                }); ;
            db.Close();

            return result;
        }

        public string GetSupplierName(string SuppCd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string result = db.SingleOrDefault<string>("Common/Lookup/GetSupplierName",
                new
                {
                    PARAM = SuppCd
                }); ;
            db.Close();

            return result;
        }

    }
}