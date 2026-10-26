using System;
using System.Collections.Generic;
using System.Linq;

namespace NSP.Models.ReportPainterMaintenance
{
    public class ReportPainterMaintenance
    {
        public string SEQ_NO { get; set; }
        public string REPORT_PAINTER_SYSTEM_ID { get; set; }
        public string REPORT_PAINTER_ID { get; set; }
        public string REPORT_PAINTER_NM { get; set; }
        public string REPORT_PAINTER_SUB_CAT { get; set; }
        public string REPORT_PAINTER_CAT { get; set; }
        public int LIMIT_ROW { get; set; }
        public string TEXT_QUERY { get; set; }
        public string LAST_DOWNLOAD_BY { get; set; }
        public DateTime? LAST_DOWNLOAD_DT { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime CREATED_DT { get; set; }
        public string CHANGED_BY { get; set; }
        public DateTime? CHANGED_DT { get; set; }
        public List<string> UserList { get; set; }
        public DateTime LAST_UPDATE
        {
            get
            {
                return CHANGED_DT ?? CREATED_DT;
            }
        }

        public List<ReportPainterVariable> Param { get; set; }

        public string UserData { get; set; }

        public string UserDataView
        {
            get
            {
                if (UserList == null || !UserList.Any())
                    return "";

                return String.Join(";", UserList);
            }
        }

        public string ParamString { get; set; }
    }

    public class ReportPainterVariable
    {
        public string NO { get; set; }
        public string PARAMETER_NM { get; set; }
        public string VARIABLE_NM { get; set; }
        public string MANDATORY_FLAG { get; set; }
    }
}