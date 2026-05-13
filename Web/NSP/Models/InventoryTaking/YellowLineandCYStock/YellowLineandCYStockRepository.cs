using System.Collections.Generic;
using Toyota.Common.Credential;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.InventoryTaking.YellowLineandCYStock
{
    public class YellowLineandCYStockRepository
    {
        #region Singleton
        private static readonly YellowLineandCYStockRepository instance = new YellowLineandCYStockRepository();
        static YellowLineandCYStockRepository()
        {

        }
        private YellowLineandCYStockRepository()
        {

        }
        public static YellowLineandCYStockRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<YellowLineandCYStock> Search(YellowLineandCYStock param, long rowStart, long pageSize)
        {


            IDBContext db = DatabaseManager.Instance.GetContext(/*Constant.DBContextSurrounding*/);
            IList<YellowLineandCYStock> Result;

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

                Result = db.Fetch<YellowLineandCYStock>("InventoryTaking/YellowLineandCYStock/Search", args);
            }
            finally
            {
                db.Close();
            }

            return Result;

        }


        public int Count(YellowLineandCYStock param)
        {

            IDBContext db = DatabaseManager.Instance.GetContext(/*Constant.DBContextSurrounding*/);
            int result;
            try
            {
                result = db.SingleOrDefault<int>("InventoryTaking/YellowLineandCYStock/Count",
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

        public IList<YellowLineandCYStockDetail> SearchDetail(YellowLineandCYStock param, long rowStart, long pageSize)
        {


            IDBContext db = DatabaseManager.Instance.GetContext(/*Constant.DBContextSurrounding*/);
            IList<YellowLineandCYStockDetail> Result;

            try
            {
                dynamic args = new
                {
                    param.INTAK_PERIOD,
                    RowStart = rowStart,
                    PageSize = pageSize

                };

                Result = db.Fetch<YellowLineandCYStockDetail>("InventoryTaking/YellowLineandCYStock/SearchDetail", args);
            }
            finally
            {
                db.Close();
            }

            return Result;

        }


        public int CountDetail(YellowLineandCYStock param)
        {

            IDBContext db = DatabaseManager.Instance.GetContext(/*Constant.DBContextSurrounding*/);
            int result;
            try
            {
                result = db.SingleOrDefault<int>("InventoryTaking/YellowLineandCYStock/CountDetail",
                   new
                   {
                       param.INTAK_PERIOD,

                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }

    }
}