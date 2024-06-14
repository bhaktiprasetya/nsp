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
        
        public string DATA_TYPE { get; set; } 

        [MaxLength(4, ErrorMessage ="Maximum length")]
        public string ROUTE_CD { get; set; }

        
        [DisplayName("Date")]
        [ConditionalAttribute(new string[] { "Download", "Search" }, typeof(Mandatory))]
        public string DT
        {
            get
            {
                return _dt;
            }
            
            set
            {
                _dt = value;
                if (string.IsNullOrEmpty(value))
                {
                    DATE_FROM = ""; DATE_TO = "";
                    return;
                }
                string[] a = value.Split(new[] { "to" }, StringSplitOptions.None)
                           .Select(v => v.Trim())
                           .ToArray();
                if (a.Length > 0) DATE_FROM = a[0]; else DATE_FROM = null;
                if (a.Length > 1) DATE_TO = a[1]; else DATE_TO = null;                
            }
        } 
        public string IDLIST { get; set; } 
        public string DATE_TO { get; set; }
        public string DATE_FROM { get; set; }       
    }
    
}
