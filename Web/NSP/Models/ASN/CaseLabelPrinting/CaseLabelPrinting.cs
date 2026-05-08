

using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;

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
        [DisplayName("Supplier")]
        [ConditionalAttribute(new string[] { "Generate" }, typeof(Mandatory))]
        public string SUPPLIER_CD { get; set; }
        [DisplayName("Pallete Code")]
        [ConditionalAttribute(new string[] { "Generate" }, typeof(Mandatory))]
        public string PALLETE_CD { get; set; }
        [DisplayName("Quantity")]
        [ConditionalAttribute(new string[] { "Generate" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "Generate" }, typeof(NumericPrecisionAndScale), new object[] { 2, 0 })]
        public string QTY { get; set; }

    }
}