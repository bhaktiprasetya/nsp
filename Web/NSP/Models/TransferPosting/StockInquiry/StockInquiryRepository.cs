using NSP.Models.ASN.DeliveryNoteASNInquiry;
using NSP.Models.Master.SubSupplierMaintenance;
using NSP.Models.TransferPosting.StockInquiry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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
                string slocCdTo = string.IsNullOrEmpty(param.SLOC_CD_TO) ? param.SLOC_CD_FROM : param.SLOC_CD_TO;
                dynamic args = new
                {
                    param.SLOC_CD_FROM,
                    SLOC_CD_TO = slocCdTo,
                    param.TRANSACTION_DT_fROM,
                    param.TRANSACTION_DT_TO,
                    param.STATUS_SEND_TP,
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
                string slocCdTo = string.IsNullOrEmpty(param.SLOC_CD_TO) ? param.SLOC_CD_FROM : param.SLOC_CD_TO;
                Result = db.SingleOrDefault<int>("TransferPosting/StockInquiry/Count", new
                {
                    param.SLOC_CD_FROM,
                    SLOC_CD_TO = slocCdTo,
                    param.TRANSACTION_DT_fROM,
                    param.TRANSACTION_DT_TO,
                    param.STATUS_SEND_TP
                });
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

    }
}