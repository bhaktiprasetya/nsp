using NSP.Common.Validation;
using NSP.Commons.Models;
using System;
using System.ComponentModel;

namespace NSP.Models.TimelineParent.Timeline
{
    public class TimelineOrderAssignment : BaseModel
    {
        [Description("Hidden field for UI")]
        public string PK { get; set; }  

        [DisplayName("TL Type")]
        public string TL_TYPE { get; set; }
        [DisplayName("Route")]
        public string RTEGRPCD { get; set; }
        [DisplayName("Rit")]
        public int RUNSEQ { get; set; }
        [DisplayName("Route Date")]
        public DateTime RTEDATE { get; set; }
        [DisplayName("Rcv Dock Cd")] 
        public string RCVCOMPDOCKCD { get; set; }
        [DisplayName("Supp Cd")]
        public string SUPPCD { get; set; }
        [DisplayName("Supp Plant")]
        public string SUPPPLANTCD { get; set; }
        [DisplayName("Supp Dock")]
        public string SUPPDOCKCD { get; set; }
        [DisplayName("Unload Start DTM")] 
        public DateTime DHNDSTRTIME2 { get; set; }
        [DisplayName("Unload End DTM")] 
        public DateTime DHNDENDTIME2 { get; set; }
        [DisplayName("Unload Start Date")]
        public DateTime UNLOADSTRDATE { get; set; }
        [DisplayName("Unload Start Time")]
        public DateTime UNLOADSTRTIME { get; set; }
        [DisplayName("Unload End Date")]
        public DateTime UNLOADENDDATE { get; set; }
        [DisplayName("Unload End Time")]
        public DateTime UNLOADENDTIME { get; set; }
        [DisplayName("DOrdDate")]
        public DateTime DORDDATE { get; set; }
        [DisplayName("OrdDate")]
        public DateTime ORDDATE { get; set; }
        [DisplayName("OrdSeq")]
        public string ORDSEQ { get; set; }
        [DisplayName("Plane")]
        public int PLANE { get; set; }

        [Description("hidden field for page Count determination")]
        public int  RowsCount { get; set; } 
    }
    
}
