using NSP.Common.Validation;
using NSP.Commons.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace NSP.Models.Forecast.ForecastInquiry
{
    public class ForecastInquirySearch : BaseModel
    {
        public string DOCK_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT_CD { get; set; }
        public string PART_NO { get; set; }
        public string COMPANY_CD { get; set; }
    }

    public class ForecastInquiry : BaseModel
    {
        public string SEQ_NO { get; set; }
        public string DOCK_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string S_PLANT_CD { get; set; }
        public string SUB_SUPPLIER_CD { get; set; }
        public string SUB_SUPPLIER_PLANT_CD { get; set; }
        public string PACK_MONTH { get; set; }
        public string CAR_CD { get; set; }
        public string PART_NO { get; set; }
        public string N_VOLUME { get; set; }
        public string N_FREQ { get; set; }
        public string N_1_VOLUME { get; set; }
        public string N_1_FREQ { get; set; }
        public string N_2_VOLUME { get; set; }
        public string N_2_FREQ { get; set; }
        public string N_3_VOLUME { get; set; }
        public string N_3_FREQ { get; set; }
        public string SYSTEM_DATE { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public string PART_NAME { get; set; }
    }
}