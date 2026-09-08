using System;

namespace NSP.Models.ReportPainterRetrieval
{
    public class ReportPainterRetrieval
    {
        public string SEQ_NO { get; set; }
        public string REPORT_PAINTER_SYSTEM_ID { get; set; }
        public string REPORT_PAINTER_ID { get; set; }
        public string REPORT_PAINTER_NM { get; set; }
        public string REPORT_PAINTER_SUB_CAT { get; set; }
        public string REPORT_PAINTER_CAT { get; set; }
        public bool CANEDIT { get; set; }
        public int LIMIT_ROW { get; set; }
        public string LAST_DOWNLOAD_BY { get; set; }
        public DateTime? LAST_DOWNLOAD_DT { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime? CREATED_DT { get; set; }
        public string CHANGED_BY { get; set; }
        public DateTime? CHANGED_DT { get; set; }
        public string USER_ID { get; set; }
        public int CNT { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
        public int countFilter { get; set; }
        public string dataFilter { get; set; }
        public string undefined { get; set; }
        public DateTime LAST_UPDATE
        {
            get
            {
                return CHANGED_DT ?? CREATED_DT ?? DateTime.MinValue;
            }
        }
    }
}