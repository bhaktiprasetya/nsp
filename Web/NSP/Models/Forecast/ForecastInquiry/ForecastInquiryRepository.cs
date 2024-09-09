using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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