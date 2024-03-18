using NSP.Common;
using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common.SystemMasterMaintenance
{
    public class SystemMasterMaintenanceRepository
    {
        #region Singleton
        private static readonly SystemMasterMaintenanceRepository instance = new SystemMasterMaintenanceRepository();
        static SystemMasterMaintenanceRepository()
        {

        }
        private SystemMasterMaintenanceRepository()
        {

        }
        public static SystemMasterMaintenanceRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<SystemMasterMaintenance> Search(SystemMasterMaintenance param, long rowStart, long pageSize)
        {


            IDBContext db = DatabaseManager.Instance.GetContext(/*Constant.DBContextSurrounding*/);
            IList<SystemMasterMaintenance> Result;

            try
            {
                dynamic args = new
                {
                    param.SYSTEM_CD,
                    param.SYSTEM_TYPE,
                    RowStart = rowStart,
                    PageSize = pageSize

                };

                Result = db.Fetch<SystemMasterMaintenance>("Common/SystemMasterMaintenance/Search", args);
            }
            finally
            {
                db.Close();
            }

            return Result;

        }


        public int Count(SystemMasterMaintenance param)
        {

            IDBContext db = DatabaseManager.Instance.GetContext(/*Constant.DBContextSurrounding*/);
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Common/SystemMasterMaintenance/Count",
                   new
                   {
                       param.SYSTEM_CD,
                       param.SYSTEM_TYPE,

                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }

        public string SaveAdd(SystemMasterMaintenance obj, string userid)
        {
            string result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string SYSTEM_VALUE = obj.SYSTEM_VALUE;
            string REMARK = obj.REMARK;
            if (!string.IsNullOrEmpty(obj.SYSTEM_VALUE))
            {
                SYSTEM_VALUE = obj.SYSTEM_VALUE.Trim();
            }
            if (!string.IsNullOrEmpty(obj.REMARK))
            {
                REMARK = obj.REMARK.Trim();
            }
            try
            {
                result = db.SingleOrDefault<string>("Common/SystemMasterMaintenance/SaveAdd",
                       new
                       {
                           obj.SYSTEM_TYPE,
                           obj.SYSTEM_CD,
                           SYSTEM_VALUE,
                           REMARK,
                           USER_ID = userid
                       });
            }
            finally
            {
                db.Close();
            }
            return result;
        }
        public int SaveEdit(SystemMasterMaintenance obj, string userid)
        {
            int result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string SYSTEM_VALUE = obj.SYSTEM_VALUE;
            string REMARK = obj.REMARK;
            if (!string.IsNullOrEmpty(obj.SYSTEM_VALUE))
            {
                SYSTEM_VALUE = obj.SYSTEM_VALUE.Trim();
            }
            if (!string.IsNullOrEmpty(obj.REMARK))
            {
                REMARK = obj.REMARK.Trim();
            }
            try
            {
                dynamic args = new
                {
                    obj.SYSTEM_TYPE,
                    obj.SYSTEM_CD,
                    SYSTEM_VALUE,
                    REMARK,
                    USER_ID = userid
                };

                result = db.Execute("Common/SystemMasterMaintenance/SaveEdit", args);
            }
            finally
            {
                db.Close();
            }

            return result;
        }

        public void Delete(SystemMasterMaintenance[] objs)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();

            try
            {
                foreach (SystemMasterMaintenance obj in objs)
                {
                    dynamic args = new
                    {
                        obj.SYSTEM_CD,
                        obj.SYSTEM_TYPE
                    };

                    db.Execute("Common/SystemMasterMaintenance/Delete", args);
                }
            }
            finally
            {
                db.Close();
            }
        }
    }
}