

using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;

namespace NSP.Models.Master.SubSupplierMaintenance
{
    public class SubSupplierMaintenance : BaseModel
    {
        public string Title { get; set; }
        public string DockCd { get; set; }
        public string CaseNo { get; set; }
        public string PrintOn { get; set; }
        public string PrintBy { get; set; }
        public string PathBarcode { get; set; }
        
        //search
        public string SUB_SUPPLIER_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public string SUPPLIER_PLANT_CD { get; set; }
        public string _CREATED_BY { get; set; }
        public string _CREATED_DT { get; set; }
        public string _CHANGED_BY { get; set; }
        public string _CHANGED_DT { get; set; }
    }

    public class SubSupplierMaintenanceSearch : BaseModel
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
        [ConditionalAttribute(new string[] { "Generate" }, typeof(NumericPrecisionAndScale),  new object[] { 2,0})]
        public string QTY { get; set; }

        //Search Criteria
        public string SUB_SUPPLIER_CD { get; set; }

    }
}