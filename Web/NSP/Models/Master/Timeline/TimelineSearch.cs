using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NSP.Models.Master.Timeline
{
    public class TimelineSearch : BaseModel
    {
        public string COMPANY_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        
        public string DATA_TYPE { get; set; } 

        [MaxLength(4, ErrorMessage ="Maximum length")]
        public string ROUTE_CD { get; set; }

        [DisplayName("Date From")]
        [ConditionalAttribute(new string[] { "Download", "Search" }, typeof(Mandatory))]
        public string DATE_FROM { get; set; }
        
        [DisplayName("Date To")]
        [ConditionalAttribute(new string[] { "Download", "Search" }, typeof(Mandatory))]
        public string DATE_TO { get; set; }
    }
    
}
