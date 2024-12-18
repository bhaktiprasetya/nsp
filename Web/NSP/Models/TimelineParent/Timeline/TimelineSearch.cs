using NSP.Common.Validation;
using NSP.Commons.Models;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NSP.Models.TimelineParent.Timeline
{
    public class TimelineSearch : BaseModel
    {
        private string _dt = "";

        public string COMPANY_CD { get; set; }
        public string SUPPLIER_CD { get; set; }

        [DisplayName("Data Type")]
        [Mandatory]
        public string DATA_TYPE { get; set; } 

        [MaxLength(4, ErrorMessage ="Maximum length")]
        public string ROUTE_CD { get; set; }

        
        [DisplayName("Date")]
        [ConditionalAttribute(new string[] { "Download", "Search" }, typeof(Mandatory))]
        public string DATE_TO { get; set; }
        public string DATE_FROM { get; set; }
        public string IDLIST { get; set; }     
        public string TL_TYPE { get; set; }     
    }
    
}
