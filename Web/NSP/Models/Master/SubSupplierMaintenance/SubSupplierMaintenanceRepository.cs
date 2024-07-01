using NSP.Models.ASN.DeliveryNoteASNInquiry;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Toyota.Common.Credential;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Master.SubSupplierMaintenance
{
    public class SubSupplierMaintenanceRepository
    {
        #region Singleton
        private static readonly SubSupplierMaintenanceRepository instance = new SubSupplierMaintenanceRepository();
        static SubSupplierMaintenanceRepository()
        {

        }
        private SubSupplierMaintenanceRepository()
        {

        }
        public static SubSupplierMaintenanceRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<SubSupplierMaintenance> Search(SubSupplierMaintenanceSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<SubSupplierMaintenance> Result;
            try
            {
                dynamic args = new
                {
                    RowStart = rowStart,
                    RowEnd = rowEnd,
                    SUB_SUPPLIER_CD = param.SUB_SUPPLIER_CD
                };

                Result = db.Fetch<SubSupplierMaintenance>("Master/SubSupplierMaintenance/Search", args);

                //return new List<SubSupplierMaintenance>();
            }
            finally
            {
                db.Close();
            }
            return Result;

        }

        public void Delete(SubSupplierMaintenance[] objs)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();

            try
            {
                foreach (SubSupplierMaintenance obj in objs)
                {
                    dynamic args = new
                    {
                        obj.SUB_SUPPLIER_CD,
                        obj.SUPPLIER_CD
                    };

                    db.Execute("Master/SubSupplierMaintenance/Delete", args);
                }
            }
            finally
            {
                db.Close();
            }
        }

        public IList<SubSupplierMaintenance> Generate(SubSupplierMaintenanceSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<SubSupplierMaintenance> Result;
            try
            {
                Result = db.Fetch<SubSupplierMaintenance>("ASN/SubSupplierMaintenance/Generate", new
                {
                    param.SUPPLIER_CD,
                    param.COMPANY_CD,
                    param.QTY,
                    param.PALLETE_CD,
                    UserId
                });
            }
            finally
            {
                db.Close();
            }

            return Result;

        }

        public int Count(SubSupplierMaintenanceSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int Result;
            try
            {
                Result = db.SingleOrDefault<int>("Master/SubSupplierMaintenance/SubSupplierCount", new
                {
                    param.SUB_SUPPLIER_CD
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public void UpdateLastSeq(SubSupplierMaintenanceSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute("Master/SubSupplierMaintenance/UpdateSeq", new
                {
                    param.SUPPLIER_CD,
                    param.QTY,
                    USER_ID = UserId
                });
            }
            finally
            {
                db.Close();
            }

        }

        public string SaveAdd(SubSupplierMaintenance obj, string userid)
        {
            string result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD;
            string SUPPLIER_CD = obj.SUPPLIER_CD;

            if (!string.IsNullOrEmpty(obj.SUB_SUPPLIER_CD))
            {
                SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Trim();
            }
            if (!string.IsNullOrEmpty(obj.SUPPLIER_CD))
            {
                SUPPLIER_CD = obj.SUPPLIER_CD.Trim();
            }
            try
            {
                result = db.SingleOrDefault<string>("Master/SubSupplierMaintenance/SaveAdd",
                       new
                       {
                           SUB_SUPPLIER_CD,
                           SUPPLIER_CD,
                           obj.SUPPLIER_PLANT_CD,
                           obj.SUPPLIER_NAME,
                           USER_ID = userid
                       });
            }
            finally
            {
                db.Close();
            }
            return result;
        }

        public int SaveEdit(SubSupplierMaintenance obj, string userid)
        {
            int result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD;
            string SUPPLIER_CD = obj.SUPPLIER_CD;

            if (!string.IsNullOrEmpty(obj.SUB_SUPPLIER_CD))
            {
                SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Trim();
            }
            if (!string.IsNullOrEmpty(obj.SUPPLIER_CD))
            {
                SUPPLIER_CD = obj.SUPPLIER_CD.Trim();
            }
            try
            {
                dynamic args = new
                {
                    SUB_SUPPLIER_CD,
                    SUPPLIER_CD,
                    obj.SUPPLIER_PLANT_CD,
                    obj.SUPPLIER_NAME,
                    USER_ID = userid
                };
                result = db.Execute("Master/SubSupplierMaintenance/SaveEdit", args);
            }
            finally
            {
                db.Close();
            }
            return result;
        }
    }
}