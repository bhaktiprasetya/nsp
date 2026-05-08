using NSP.Common.Validation;
using NSP.Commons.Models;
using System;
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
        public string ORDER_DT_FR { get; set; }
        public string ORDER_DT_TO { get; set; }
        public string RECEIVED_DT_FR { get; set; }
        public string RECEIVED_DT_TO { get; set; }
        public string PO_NO { get; set; }
        public string STATUS { get; set; }
        public string COMPANY_CD { get; set; }
        public string REMAIN_ORDER { get; set; }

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
        public int ORDER_QTY { get; set; }
        public int ORDER_PLAN_QTY_LOT { get; set; }
        public string DELIVERY_QTY { get; set; }
        public string RECEIVED_QTY { get; set; }
        public string REMAIN_QTY { get; set; }
        public DateTime? PO_DT { get; set; }
        public string ARRIVAL_PLAN_DT { get; set; }
        public string STATUS { get; set; }
        public string ORDER_TYPE { get; set; }
        public DateTime? RECEIVED_DT { get; set; }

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
        public string SHIPPING_DOCK { get; set; }
        public string COMPANY_CD { get; set; }
        public string CAR_FAMILY_CD { get; set; }
        public string RE_EXPORT_CD { get; set; }
        public DateTime? ORDER_RELEASE_DT { get; set; }
        public DateTime? SHIPPING_DT { get; set; }
        public string P_LANE_CD { get; set; }
        public string P_LANE_SEQ { get; set; }
        public DateTime? P_LANE_DT { get; set; }
        public string SUB_ROUTE_CD { get; set; }
        public string SUB_ROUTE_SEQ { get; set; }
        public DateTime? SUB_ROUTE_DT { get; set; }
        public string FST_X_DOC_CD { get; set; }
        public string FST_X_PLANT_CD { get; set; }
        public string FST_X_SHIPPING_DOCK_CD { get; set; }
        public DateTime? FST_X_DOCK_ARRIVAL_DT { get; set; }
        public DateTime? FST_X_DOCK_DEPART_DT { get; set; }
        public string FST_X_DOCK_ROUTE_GRP_CD { get; set; }
        public string FST_X_DOCK_SEQ_NO { get; set; }
        public DateTime? FST_X_ROUTE_DT { get; set; }
        public string SND_X_DOC_CD { get; set; }
        public string SND_X_PLANT_CD { get; set; }
        public string SND_X_SHIPPING_DOCK_CD { get; set; }
        public DateTime? SND_X_DOCK_ARRIVAL_DT { get; set; }
        public DateTime? SND_X_DOCK_DEPART_DT { get; set; }
        public string SND_X_DOCK_ROUTE_GRP_CD { get; set; }
        public string SND_X_DOCK_SEQ_NO { get; set; }
        public string TRD_X_DOC_CD { get; set; }
        public string TRD_X_PLANT_CD { get; set; }
        public string TRD_X_SHIPPING_DOCK_CD { get; set; }
        public DateTime? TRD_X_DOCK_ARRIVAL_DT { get; set; }
        public DateTime? TRD_X_DOCK_DEPART_DT { get; set; }
        public string TRD_X_DOCK_SEQ_NO { get; set; }
        public string TRD_X_ROUTE { get; set; }
        public string TRD_X_ROUTE_DT { get; set; }
        public string MANIFEST_PRINT_POINT_CD { get; set; }
        public string MANIFEST_PRINT_DATE_PLANT { get; set; }
        public string MANIFEST_PRINT_DATE_LOCAL { get; set; }
        public string PRINT_FLAG { get; set; }
        public DateTime? PRINT_DATE { get; set; }
        public string RECEIVE_FLAG { get; set; }
        public DateTime? RECEIVE_DT { get; set; }
        public string USAGE_FLAG { get; set; }
        public DateTime? USAGE_DT { get; set; }
        public string DELETION_FLAG { get; set; }
        public DateTime? DELETION_DT { get; set; }
        public string DROP_STATUS_FLAG { get; set; }
        public DateTime? DROP_STATUS_DT { get; set; }
        public DateTime? MANIFEST_CHANGE_DT { get; set; }
        public string MANIFEST_CHANGE_BY { get; set; }
        public DateTime? MANIFEST_CREATED_DT { get; set; }
        public string MANIFEST_CREATED_BY { get; set; }
        public string RCV_PLANT_CD { get; set; }
        public string KANBAN_PRINT_ADDRESS { get; set; }
        public string KANBAN_NO { get; set; }
        public int QTY_PER_CONTAINER { get; set; }
        public string BUILD_OUT_FLAG { get; set; }
        public int BUILD_OUT_QTY { get; set; }
        public string AICO_CEPT_FLAG { get; set; }
        public string ORDER_MODE { get; set; }
        public DateTime? PLN_PCK_DT { get; set; }
        public string BOX_NO { get; set; }
        public string CONT_SNO { get; set; }
        public string PROCESS_TYPE { get; set; }
        public string EKBS_FLAG { get; set; }
        public DateTime? EKBS_DT { get; set; }
        public string RECEIVE_PLANT_NAME { get; set; }
        public string PACKAGE_TYPE { get; set; }
        public string SUPPLIER_INFO1 { get; set; }
        public string SUPPLIER_INFO2 { get; set; }
        public string SUPPLIER_INFO3 { get; set; }
        public string PRINT_CD { get; set; }
        public string IMPORTIR_INFO { get; set; }
        public string IMPORTIR_INFO2 { get; set; }
        public string IMPORTIR_INFO3 { get; set; }
        public string IMPORTIR_INFO4 { get; set; }
        public string PART_BARCODE { get; set; }
        public string MOD_DST_CD { get; set; }
        public string OP_ORDER_QTY { get; set; }
        public DateTime? OP_CHANGED_DT { get; set; }
        public string OP_CHANGED_BY { get; set; }
        public DateTime? OP_CREATED_DT { get; set; }
        public string OP_CREATED_BY { get; set; }
        public string SUPPLIER_CODE { get; set; }
        public string SUPPLIER_PLANT_CD { get; set; }
        public DateTime? SUPPLIER_CHANGED_DT { get; set; }
        public string SUPPLIER_CHANGED_BY { get; set; }
        public DateTime? SUPPLIER_CREATED_DT { get; set; }
        public string SUPPLIER_CREATED_BY { get; set; }
        public string SUB_SUPP_NAME { get; set; }
        public DateTime? SUB_SUPP_CHANGED_DT { get; set; }
        public string SUB_SUPP_CHANGED_BY { get; set; }
        public DateTime? SUB_SUPP_CREATED_DT { get; set; }
        public string SUB_SUPP_CREATED_BY { get; set; }
        public string RECEIVE_QTY { get; set; }
        public string CANCEL_QTY { get; set; }
        public DateTime? CANCEl_DT { get; set; }
    }
}