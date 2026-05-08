using NSP.Commons.Models;

namespace NSP.Models.TransferPosting.StockInquiry
{
    public class StockInquiry : BaseModel
    {
        //search
        public string TRANSACTION_DT { get; set; }
        public string ADJ_TRANSACTION_DATE { get; set; }
        public string MAT_NO { get; set; }
        public string PROD_PURPOSE_CD { get; set; }
        public string SOURCE_TYPE { get; set; }
        public string PLANT_CD { get; set; }
        public string SLOC_CD { get; set; }
        public string DTN_MAT_NO { get; set; }
        public string DTN_PROD_PURPOSE_CD { get; set; }
        public string DTN_SOURCE_TYPE { get; set; }
        public string DTN_PLANT_CD { get; set; }
        public string DTN_SLOC_CD { get; set; }
        public string POSTING_QUANTITY { get; set; }
        public string STATUS_SEND_TP { get; set; }
        public string IFAST_STS { get; set; }
    }
    public class StockInquirySearch : BaseModel
    {
        //Search Criteria
        public string SLOC_CD_FROM { get; set; }
        public string SLOC_CD_TO { get; set; }
        public string TRANSACTION_DT_fROM { get; set; }
        public string TRANSACTION_DT_TO { get; set; }
        public string STATUS_SEND_TP { get; set; }
        public string IFAST_STS { get; set; }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
    }
}