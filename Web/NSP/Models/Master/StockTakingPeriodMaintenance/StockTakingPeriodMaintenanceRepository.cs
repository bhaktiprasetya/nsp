using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Master.StockTakingPeriodMaintenance
{
    public class StockTakingPeriodMaintenanceRepository
    {
        #region Singleton
        private static readonly StockTakingPeriodMaintenanceRepository instance = new StockTakingPeriodMaintenanceRepository();
        static StockTakingPeriodMaintenanceRepository() { }
        private StockTakingPeriodMaintenanceRepository() { }
        public static StockTakingPeriodMaintenanceRepository Instance { get { return instance; } }
        #endregion

        public IList<StockTakingPeriodMaintenance> Search(StockTakingPeriodMaintenance param, long rowStart, long pageSize)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<StockTakingPeriodMaintenance> Result;
            try
            {
                Result = db.Fetch<StockTakingPeriodMaintenance>("Master/StockTakingPeriodMaintenance/Search", new
                {
                    param.INTAK_PERIOD,
                    DATE_PARAM = param.DATE_PARAM,
                    RowStart = rowStart,
                    PageSize = pageSize
                });
            }
            finally { db.Close(); }
            return Result;
        }

        public int Count(StockTakingPeriodMaintenance param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Master/StockTakingPeriodMaintenance/Count", new
                {
                    param.INTAK_PERIOD,
                    DATE_PARAM = param.DATE_PARAM
                });
            }
            finally { db.Close(); }
            return result;
        }

        public string SaveAdd(StockTakingPeriodMaintenance obj, string userId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute("Master/StockTakingPeriodMaintenance/SaveAdd", new
                {
                    obj.INTAK_PERIOD,
                    DATE_FROM = obj.DATE_FROM_CRUD,
                    DATE_TO   = obj.DATE_TO_CRUD,
                    USER_ID   = userId
                });
            }
            finally { db.Close(); }
            return "SUCCESS";
        }

        public string SaveEdit(StockTakingPeriodMaintenance obj, string userId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute("Master/StockTakingPeriodMaintenance/SaveEdit", new
                {
                    obj.INTAK_PERIOD,
                    DATE_FROM = obj.DATE_FROM_CRUD,
                    DATE_TO   = obj.DATE_TO_CRUD,
                    USER_ID   = userId
                });
            }
            finally { db.Close(); }
            return "SUCCESS";
        }

        public string Delete(StockTakingPeriodMaintenance[] objs)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                foreach (StockTakingPeriodMaintenance obj in objs)
                {
                    int detailCount = db.SingleOrDefault<int>("Master/StockTakingPeriodMaintenance/CheckDetail", new
                    {
                        obj.INTAK_PERIOD
                    });
                    if (detailCount > 0)
                    {
                        return "Cannot delete data, because data already have transaction";
                    }
                    db.Execute("Master/StockTakingPeriodMaintenance/Delete", new
                    {
                        obj.INTAK_PERIOD
                    });
                }
            }
            finally { db.Close(); }
            return "SUCCESS";
        }
    }
}
