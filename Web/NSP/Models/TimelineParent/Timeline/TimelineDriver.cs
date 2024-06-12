using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;
using System;

namespace NSP.Models.TimelineParent.Timeline
{
    public class TimelineDriver : BaseModel
    {
        [Description("Hidden field for UI")]
        public string PK { get; set; } 

        [DisplayName("TL Type")]
        public string TL_TYPE { get; set; }
        [DisplayName("Supplier Code")]
        public string LOGPTCD { get; set; }
        [DisplayName("Plant Cd")]
        public string PLANTCD { get; set; }
        [DisplayName("Route")]
        public string RTEGRPCD { get; set; }
        [DisplayName("Route Date")]
        public DateTime?  RTEDATE { get; set; }
        [DisplayName("Rit")]
        public int RUNSEQ { get; set; }
        [DisplayName("Dock Cd")]
        public string DOCKCD { get; set; }
        [DisplayName("Arrival DTM")]
        public DateTime? ARRVDATETIME { get; set; }
        [DisplayName("Departure DTM")]
        public DateTime? DPTDATETIME { get; set; }
        [DisplayName("LP Code")]
        public string LOGPARTNERCD { get; set; }

        [Description("hidden field for page Count determination")]
        public int RowsCount { get; set; }
    }
}
