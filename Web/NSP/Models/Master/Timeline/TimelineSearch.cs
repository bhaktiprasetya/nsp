using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;

namespace NSP.Models.Master.Timeline
{
    public class TimelineSearch : BaseModel
    {
        public string COMPANY_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string DATA_TYPE { get; set; } 
        public string ROUTE_CD { get; set; }
        public string DATE_FROM { get; set; }
        public string DATE_TO { get; set; }

        public int RowStart { get; set; } 
        public int RowEnd { get; set; } 
        public int page { get; set; } 
        public int pageSize { get; set; } 
    }
    
}
