using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;

namespace NSP.Models.Ordering.ServicePartOrder
{

    public class ServicePartOrderSearch : BaseModel
    {
        [DisplayName("Header/Detail")]
        [ConditionalAttribute(new string[] { "Search" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "Download" }, typeof(Mandatory))] 
        public string SearchType { get; set; }
        
        public string SUPPLIER_CD { get; set; }
        public string SUB_SUPPLIER_CD { get; set; }
        public string DOCK_CD { get; set; }
        public string ORDER_TYPE { get; set; }
        public string MANIFEST_NO { get; set; }
        public string PART_NO { get; set; }
        [DisplayName("Order Date")]
        [ConditionalAttribute(new string[] { "Search" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "Download" }, typeof(Mandatory))]
        public string ORDER_DT { get; set; }
        public string ORDER_DT_FR { get; set; }
        public string ORDER_DT_TO { get; set; }
        public string PO_NO { get; set; }
        public string STATUS { get; set; }
        public string COMPANY_CD { get; set; }

    }

    public class ServicePartOrderHeader : BaseModel
    {

    }

    public class ServicePartOrder : ServicePartOrderHeader
    {
        public string SearchType { get; set; }
        public string SEQ_NO { get; set; }
        public string PO_NO { get; set; }
        public string MANIFEST_NO { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUB_SUPP_CD { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public string DOCK_CD { get; set; }
        public string TOTAL_QTY { get; set; }
        public string ORDER_QTY { get; set; }
        public string DELIVERY_QTY { get; set; }
        public string RECEIVED_QTY { get; set; }
        public string REMAIN_QTY { get; set; }
        public string PO_DT { get; set; }
        public string ARRIVAL_PLAN_DT { get; set; }
        public string STATUS { get; set; }
        public string ORDER_TYPE { get; set; }
        public string RECEIVED_DT { get; set; }

        public string MANIFEST_ITEM { get; set; }
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string SUPPLIER_PLANT { get; set; }
        public string SUB_SUPP_PLANT { set; get; }
        public string PALLETIZE_CD { get; set; }

        public string SUB_MANIFEST_NO { get; set; }
        public string ASN_NO { get; set; }
        public string CASE_NO { get; set; }
        public string DELIVERY_DT { get; set; }
        public string DELIVERY_DT_ACTUAL { get; set; }


    }
}