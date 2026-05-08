using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.TransferPosting.StockInquiry
{
    public class StockInquiryRepository
    {
        #region Singleton
        private static readonly StockInquiryRepository instance = new StockInquiryRepository();
        static StockInquiryRepository()
        {

        }
        private StockInquiryRepository()
        {

        }
        public static StockInquiryRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<StockInquiry> Search(StockInquirySearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<StockInquiry> Result;

            try
            {
                dynamic args = new
                {
                    param.SLOC_CD_FROM,
                    param.SLOC_CD_TO,
                    param.TRANSACTION_DT_fROM,
                    param.TRANSACTION_DT_TO,
                    param.STATUS_SEND_TP,
                    param.IFAST_STS,
                    RowStart = rowStart,
                    RowEnd = rowEnd
                };

                Result = db.Fetch<StockInquiry>("TransferPosting/StockInquiry/Search", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

        public int Count(StockInquirySearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int Result;

            try
            {
                Result = db.SingleOrDefault<int>("TransferPosting/StockInquiry/Count", new
                {
                    param.SLOC_CD_FROM,
                    param.SLOC_CD_TO,
                    param.TRANSACTION_DT_fROM,
                    param.TRANSACTION_DT_TO,
                    param.STATUS_SEND_TP,
                    param.IFAST_STS
                });
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

        public IList<TPMessages> GetTPMessages()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<TPMessages> Result;

            dynamic args = new
            {
            };

            try
            {
                Result = db.Fetch<TPMessages>("TransferPosting/StockInquiry/TPMessages", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

    }
}