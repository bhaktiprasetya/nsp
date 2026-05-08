using NSP.Commons.Models;

namespace NSP.Models.Forecast.ForecastInquiry
{
    public class ForecastInquirySearch : BaseModel
    {
        public string DOCK_CD { get; set; }
        public string MANUAL_FLAG { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT_CD { get; set; }
        public string PART_NO { get; set; }
        public string COMPANY_CD { get; set; }

        // Additional properties that might be sent by CRUD framework
        public int page { get; set; }
        public int pageSize { get; set; }
        public string dataSort { get; set; }
        public string dataFilter { get; set; }
        public string TypeKey { get; set; }
        public string Sort { get; set; }
        public string file { get; set; }  // Add this property to handle file input from frontend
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
        public string MANUAL_FLAG { get; set; }
        public string SEND_TO_IPPCS { get; set; }
    }
}