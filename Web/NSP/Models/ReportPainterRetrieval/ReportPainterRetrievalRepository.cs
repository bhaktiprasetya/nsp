using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.ReportPainterRetrieval
{
    public class ReportPainterRetrievalRepository
    {
        #region Singleton
        private static readonly ReportPainterRetrievalRepository instance = new ReportPainterRetrievalRepository();
        static ReportPainterRetrievalRepository()
        {

        }
        private ReportPainterRetrievalRepository()
        {

        }
        public static ReportPainterRetrievalRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion


        public IList<ReportPainterRetrieval> Search(ReportPainterRetrieval param, long rowStart, long rowEnd, List<string> filter)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<ReportPainterRetrieval> Result;
            try
            {
                dynamic args = new
                {
                    param.REPORT_PAINTER_SYSTEM_ID,
                    param.REPORT_PAINTER_CAT,
                    param.REPORT_PAINTER_SUB_CAT,
                    param.REPORT_PAINTER_ID,
                    param.REPORT_PAINTER_NM,
                    param.USER_ID,
                    RowStart = rowStart,
                    RowEnd = rowEnd,
                    Filter1 = filter.Count > 0 ? filter[0] : "",
                    Filter2 = filter.Count > 1 ? filter[1] : "",
                    Filter3 = filter.Count > 2 ? filter[2] : "",
                    Filter4 = filter.Count > 3 ? filter[3] : "",
                    Filter5 = filter.Count > 4 ? filter[4] : "",
                    Filter6 = filter.Count > 5 ? filter[5] : "",
                    Filter7 = filter.Count > 6 ? filter[6] : "",
                    Filter8 = filter.Count > 7 ? filter[7] : "",
                    Filter9 = filter.Count > 8 ? filter[8] : "",
                    Filter10 = filter.Count > 9 ? filter[9] : ""
                };

                Result = db.Fetch<ReportPainterRetrieval>("Common/ReportPainterRetrieval/Search", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }
        public int Count(ReportPainterRetrieval param, List<string> filter)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();

            int result;
            try
            {
                result = db.SingleOrDefault<int>("Common/ReportPainterRetrieval/Count",
                   new
                   {
                       param.REPORT_PAINTER_SYSTEM_ID,
                       param.REPORT_PAINTER_CAT,
                       param.REPORT_PAINTER_SUB_CAT,
                       param.REPORT_PAINTER_ID,
                       param.REPORT_PAINTER_NM,
                       Filter1 = filter.Count > 0 ? filter[0] : "",
                       Filter2 = filter.Count > 1 ? filter[1] : "",
                       Filter3 = filter.Count > 2 ? filter[2] : "",
                       Filter4 = filter.Count > 3 ? filter[3] : "",
                       Filter5 = filter.Count > 4 ? filter[4] : "",
                       Filter6 = filter.Count > 5 ? filter[5] : "",
                       Filter7 = filter.Count > 6 ? filter[6] : "",
                       Filter8 = filter.Count > 7 ? filter[7] : "",
                       Filter9 = filter.Count > 8 ? filter[8] : "",
                       Filter10 = filter.Count > 9 ? filter[9] : ""
                   });
            }
            finally
            {
                db.Close();
            }

            return result;
        }

        public void Delete(string REPORT_PAINTER_ID)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute("Common/ReportPainterRetrieval/Delete",
                   new
                   {
                       REPORT_PAINTER_ID = REPORT_PAINTER_ID
                   });
            }
            finally
            {
                db.Close();
            }

        }
    }
}