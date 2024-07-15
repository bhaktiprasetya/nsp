using NSP.Models.ASN.DeliveryNoteASNInquiry;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Toyota.Common.Credential;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.ASN.CaseLabelPrinting
{
    public class CaseLabelPrintingRepository
    {
        #region Singleton
        private static readonly CaseLabelPrintingRepository instance = new CaseLabelPrintingRepository();
        static CaseLabelPrintingRepository()
        {

        }
        private CaseLabelPrintingRepository()
        {

        }
        public static CaseLabelPrintingRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<CaseLabelPrinting> Search(CaseLabelPrintingSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<CaseLabelPrinting> Result;
            try
            {
                return new List<CaseLabelPrinting>();
            }
            finally
            {
                db.Close();
            }

        }

        public IList<CaseLabelPrinting> Generate(CaseLabelPrintingSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<CaseLabelPrinting> Result;
            try
            {
                Result = db.Fetch<CaseLabelPrinting>("ASN/CaseLabelPrinting/Generate", new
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


        public int Count(CaseLabelPrintingSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                
                    result = 0;
                
            }
            finally
            {
                db.Close();
            }
            return result;
        }

        public void UpdateLastSeq(CaseLabelPrintingSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute("ASN/CaseLabelPrinting/UpdateSeq", new
                {
                    param.SUPPLIER_CD,
                    param.QTY,
                    USER_ID = UserId,
                    DOCK_CD = param.PALLETE_CD
                });
            }
            finally
            {
                db.Close();
            }

          

        }
    }
}