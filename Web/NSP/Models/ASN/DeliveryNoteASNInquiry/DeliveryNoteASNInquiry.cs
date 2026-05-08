using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;

namespace NSP.Models.ASN.DeliveryNoteASNInquiry
{
    public class DeliveryNoteASNSearch : BaseModel
    {
        [DisplayName("Search Type")]
        [ConditionalAttribute(new string[] { "Search" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "Download" }, typeof(Mandatory))]
        public string SearchType { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string DOCK_CD { get; set; }
        public string ASN_NO { get; set; }
        public string COMPANY_CD { get; set; }
        public string ROUTE_RATE { get; set; }
        [DisplayName("Created Date From/To")]
        public string CREATED_DT_FR { get; set; }
        public string CREATED_DT_TO { get; set; }
        [DisplayName("ETD From/To")]
        public string ETD_FR { get; set; }
        public string ETD_TO { get; set; }
        public string COMPLETE_DT_FR { get; set; }
        public string COMPLETE_DT_TO { get; set; }
        public string RECEIVE_DT_FR { get; set; }
        public string RECEIVE_DT_TO { get; set; }
        public string SEND_DT_FR { get; set; }
        public string SEND_DT_TO { get; set; }
        public string SEND_ASN_FLAG { get; set; }
        public string STATUS { get; set; }
        public string REF_NO { get; set; }
        public string SUB_MANIFEST_NO { get; set; }
        public string SUB_MANIFEST_NO_H { get; set; }
        public string CASE_NO { get; set; }
    }
    public class DeliveryNoteASN : BaseModel
    {  //header
        public string SearchType { get; set; }
        public string SEQ_NO { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public string CASE_DELIVERED { get; set; }
        public string ITEM_DELIVERED { get; set; }
        public string QTY_DELIVERED { get; set; }
        public string CASE_RECEIVED { get; set; }
        public string ITEM_RECEIVED { get; set; }
        public string QTY_RECEIVED { get; set; }
        public string COMPLETE_DT { get; set; }
        public string STATUS { get; set; }
        public string SEND_ASN_DT { get; set; }
        public string SEND_ASN_FLAG { get; set; }
        public string SUPP_REFF_1 { get; set; }
        public string SUPP_REFF_2 { get; set; }


        //detail
        public string ASN_NO { get; set; }
        public string CASE_NO { get; set; }
        public string PO_NO { get; set; }
        public string MANIFEST_NO { get; set; }
        public string SUB_MANIFEST_NO { get; set; }
        public string ORDER_TYPE { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUB_SUPP_CD { get; set; }
        public string DOCK_CD { get; set; }
        public string ROUTE_RATE { get; set; }
        public string MANIFEST_ITEM { get; set; }
        public string DELIVERY_QTY { get; set; }
        public string DELIVERY_DT_ORI { get; set; }
        public string DELIVERY_DT_ADJUST { get; set; }
        public string DELIVERY_DT_ACTUAL { get; set; }
        public string PO_DT { get; set; }
        public string PART_NO { get; set; }
        public string RECEIVED_DT { get; set; }
        public string _CREATED_DT { get; set; }
    }
}