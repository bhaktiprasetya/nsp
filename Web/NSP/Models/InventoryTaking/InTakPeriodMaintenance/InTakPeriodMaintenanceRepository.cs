using System.Collections.Generic;
using Toyota.Common.Credential;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.InventoryTaking.InTakPeriodMaintenance
{
    public class InTakPeriodMaintenanceRepository
    {
        #region Singleton
        private static readonly InTakPeriodMaintenanceRepository instance = new InTakPeriodMaintenanceRepository();
        static InTakPeriodMaintenanceRepository()
        {

        }
        private InTakPeriodMaintenanceRepository()
        {

        }
        public static InTakPeriodMaintenanceRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<InTakPeriodMaintenance> Search(InTakPeriodMaintenance param, long rowStart, long pageSize)
        {


            IDBContext db = DatabaseManager.Instance.GetContext(/*Constant.DBContextSurrounding*/);
            IList<InTakPeriodMaintenance> Result;

            try
            {
                dynamic args = new
                {
                    param.INTAK_PERIOD,
                    DATE_FROM = param.DATE_FROM_PARAM,
                    DATE_TO = param.DATE_TO_PARAM,
                    RowStart = rowStart,
                    PageSize = pageSize

                };

                Result = db.Fetch<InTakPeriodMaintenance>("InventoryTaking/InTakPeriodMaintenance/Search", args);
            }
            finally
            {
                db.Close();
            }

            return Result;

        }


        public int Count(InTakPeriodMaintenance param)
        {

            IDBContext db = DatabaseManager.Instance.GetContext(/*Constant.DBContextSurrounding*/);
            int result;
            try
            {
                result = db.SingleOrDefault<int>("InventoryTaking/InTakPeriodMaintenance/Count",
                   new
                   {
                       param.INTAK_PERIOD,
                       DATE_FROM = param.DATE_FROM_PARAM,
                       DATE_TO = param.DATE_TO_PARAM,

                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }

        public string SaveAdd(InTakPeriodMaintenance obj, string userid)
        {
            string result;
            IDBContext db = DatabaseManager.Instance.GetContext();

            try
            {
                result = db.SingleOrDefault<string>("InventoryTaking/InTakPeriodMaintenance/SaveAdd",
                       new
                       {
                           obj.INTAK_PERIOD,
                           DATE_FROM = obj.DATE_FROM_CRUD,
                           DATE_TO = obj.DATE_TO_CRUD,
                           USER_ID = userid
                       });
            }
            finally
            {
                db.Close();
            }
            return result;
        }
        public string SaveEdit(InTakPeriodMaintenance obj, string userid)
        {
            string result;
            IDBContext db = DatabaseManager.Instance.GetContext();

            try
            {
                result = db.SingleOrDefault<string>("InventoryTaking/InTakPeriodMaintenance/SaveEdit",
                       new
                       {
                           obj.INTAK_PERIOD,
                           DATE_FROM = obj.DATE_FROM_CRUD,
                           DATE_TO = obj.DATE_TO_CRUD,
                           obj.CHANGED_DT_STR,
                           USER_ID = userid
                       });
            }
            finally
            {
                db.Close();
            }

            return result;
        }

        public string Delete(InTakPeriodMaintenance[] objs)
        {
            string result = "";
            IDBContext db = DatabaseManager.Instance.GetContext();

            try
            {
                foreach (InTakPeriodMaintenance obj in objs)
                {
                    result = db.SingleOrDefault<string>("InventoryTaking/InTakPeriodMaintenance/Delete",
                       new
                       {
                           obj.INTAK_PERIOD,
                           obj.CHANGED_DT_STR,
                       });
                }
            }
            finally
            {
                db.Close();
            }

            return result;
        }
    }
}