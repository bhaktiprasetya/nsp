

using NSP.Commons.Models;

namespace NSP.Models.ASN.CaseLabelPrinting
{
    public class CaseLabelPrinting : BaseModel
    {
        public string Title { get; set; }
        public string DockCd { get; set; }
        public string CaseNo { get; set; }
        public string PrintOn { get; set; }
        public string PrintBy { get; set; }
        public string PathBarcode { get; set; }
    }

    public class CaseLabelPrintingSearch : BaseModel
    {
        public string COMPANY_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string PALLETE_CD { get; set; }
        public string QTY { get; set; }

    }
}