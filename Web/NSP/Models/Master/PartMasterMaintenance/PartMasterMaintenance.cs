

using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;

namespace NSP.Models.Master.PartMasterMaintenance
{
    public class PartMasterMaintenance : BaseModel
    {
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string COO { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT_CD { get; set; }
        public string SUB_SUPPLIER_CD { get; set; }
        public string SUB_SUPPLIER_PLANT_CD { get; set; }
        public int KANBAN_QTY { get; set; }
        public string KANBAN_NO { get; set; }
        public string LOCATION_GROUP_CD { get; set; }
        public string PALLETIZE_CD { get; set; }
        public string DOCK_CD { get; set; }
        public string PCK_TYPE { get; set; }
        public string DG_FLAG { get; set; }
        public string SYNC_DATE { get; set; }
        public string SEND_DATE { get; set; }
        public string VALID_FROM { get; set; }
        public string VALID_TO { get; set; }
        public string MAINTAIN_STS { get; set; }
        public string PCC_CD { get; set; }
        public string LOCATION_NO_FULL { get; set; }
        public string _CHANGED_BY { get; set; }
        public string _CHANGED_DT { get; set; }
        public string SEND_TO_IFAST_FLAG { get; set; }
        public string SEND_TO_IFAST_DT { get; set; }
        public string SEND_TO_IPPCS_FLAG { get; set; }
        public string SEND_TO_IPPCS_DT { get; set; }
        public string SEND_TO_SPEX_FLAG { get; set; }
        public string SEND_TO_SPEX_DT { get; set; }
        public string RE_EXPORT_CD { get; set; }
        public string CAR_FAMILY_CD { get; set; }
        public string GT_SUPPLIER_CD { get; set; }


    }

    public class PartMasterMaintenanceUpload : BaseModel
    {
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string COO { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT_CD { get; set; }
        public string SUB_SUPPLIER_CD { get; set; }
        public string SUB_SUPPLIER_PLANT_CD { get; set; }
        public int KANBAN_QTY { get; set; }
        public string KANBAN_NO { get; set; }
        public string LOCATION_GROUP_CD { get; set; }
        public string PALLETIZE_CD { get; set; }
        public string DOCK_CD { get; set; }
        public string PCK_TYPE { get; set; }
        public string DG_FLAG { get; set; }
        public string SYNC_DATE { get; set; }
        public string VALID_FROM { get; set; }
        public string VALID_TO { get; set; }
        public string MAINTAIN_STS { get; set; }
        public string PCC_CD { get; set; }
        public string LOCATION_NO_FULL { get; set; }
        public string _CHANGED_BY { get; set; }
        public string _CHANGED_DT { get; set; }
        public string SEND_TO_IFAST_FLAG { get; set; }
        public string SEND_TO_IFAST_DT { get; set; }
        public string SEND_TO_IPPCS_FLAG { get; set; }
        public string SEND_TO_IPPCS_DT { get; set; }
        public string SEND_TO_SPEX_FLAG { get; set; }
        public string SEND_TO_SPEX_DT { get; set; }
        public string RE_EXPORT_CD { get; set; }
        public string CAR_FAMILY_CD { get; set; }
        public string GT_SUPPLIER_CD { get; set; }


    }

    public class PartMasterMaintenanceSearch : BaseModel
    {
        public string COMPANY_CD { get; set; }
        [DisplayName("Supplier")]
        [ConditionalAttribute(new string[] { "Generate" }, typeof(Mandatory))]
        public string SUPPLIER_CD { get; set; }
        public string GT_SUPPLIER_CD { get; set; }
        [DisplayName("Pallete Code")]
        [ConditionalAttribute(new string[] { "Generate" }, typeof(Mandatory))]
        public string PALLETE_CD { get; set; }
        [DisplayName("Quantity")]
        [ConditionalAttribute(new string[] { "Generate" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "Generate" }, typeof(NumericPrecisionAndScale), new object[] { 2, 0 })]
        public string QTY { get; set; }

        //Search Criteria
        public string SUB_SUPPLIER_CD { get; set; }
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string _CHANGED_DT { get; set; }
        public string CHANGED_DT_FR { get; set; }
        public string CHANGED_DT_TO { get; set; }
        public string VALID_FROM_FR { get; set; }
        public string VALID_FROM_TO { get; set; }
        [DisplayName("SYNC DATE Date From/To")]
        public string START_SYNC_DT { get; set; }
        public string END_SYNC_DT { get; set; }
        [DisplayName("SEND DATE Date From/To")]
        public string START_SEND_DATE { get; set; }
        public string END_SEND_DATE { get; set; }
        public string START_SEND_TO_SPEX_DT { get; set; }
        public string END_SEND_TO_SPEX_DT { get; set; }
        public string SEND_TO_IFAST_DT { get; set; }
        public string START_SEND_TO_IFAST_DT { get; set; }
        public string END_SEND_TO_IFAST_DT { get; set; }
        public string START_SEND_TO_IPPCS_DT { get; set; }
        public string END_SEND_TO_IPPCS_DT { get; set; }
        public string PALLETIZE_CD { get; set; }
        public string LOCATION_GROUP_CD { get; set; }
        public string PCC_CD { get; set; }
        public string CHANGE_BY { get; set; }
        public string MAINTAIN_STS { get; set; }
        public string file { get; set; }

    }

    public class PartMasterMaintenanceSumbit : BaseModel
    {
        public string MSG_TEXT { get; set; }
        public string MSG_STS { get; set; }
    }

}