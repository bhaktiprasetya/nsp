using NSP.Models.ASN.DeliveryNoteASNInquiry;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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
    }
}