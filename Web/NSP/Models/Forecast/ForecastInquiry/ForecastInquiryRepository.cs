using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Forecast.ForecastInquiry
{
    public class ForecastInquiryRepository
    {
        #region Singleton
        private static readonly ForecastInquiryRepository instance = new ForecastInquiryRepository();
        static ForecastInquiryRepository()
        {

        }
        private ForecastInquiryRepository()
        {

        }
        public static ForecastInquiryRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<ForecastInquiry> Search(ForecastInquirySearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<ForecastInquiry> Result;
            try
            {
                dynamic args = new
                {
                    param.SUPPLIER_CD,
                    param.DOCK_CD,
                    param.PART_NO,
                    param.COMPANY_CD,
                    param.MANUAL_FLAG,
                    RowStart = rowStart,
                    RowEnd = rowEnd

                };

                Result = db.Fetch<ForecastInquiry>("Forecast/ForecastInquiry/Search", args);
            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public void DeleteRow(ForecastInquiry[] objs)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                foreach (ForecastInquiry obj in objs)
                {
                    dynamic args = new
                    {
                        //obj.SUPPLIER_CD,
                        //obj.SUPPLIER_PLANT,
                        //obj.SUB_SUPP_CD,
                        //obj.SUB_SUPP_PLANT,
                        obj.PART_NO,
                        obj.PACK_MONTH,
                        obj.SEND_TO_IPPCS,
                        obj.MANUAL_FLAG
                        //obj.,
                        //obj.PART_NO,
                        //obj.CASE_NO,
                        //obj.ROUTE,
                        //obj.RIT,
                        //obj.SEQ_NO,
                        //obj.COMPANY_CD
                        //obj.DELIVERY_DT
                    };

                    db.Execute("Forecast/ForecastInquiry/ForeDeleteRow", args);
                }
            }
            finally
            {
                db.Close();
            }
        }

        public int Count(ForecastInquirySearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Forecast/ForecastInquiry/Count",
                new
                {
                    param.SUPPLIER_CD,
                    param.MANUAL_FLAG,
                    param.DOCK_CD,
                    param.PART_NO,
                    param.COMPANY_CD,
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