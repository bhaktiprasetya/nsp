using System;

namespace NSPJob.Models.InterfaceOrderFromNSPToADMJob
{
    public class NSPOrderToADM
    {
        public string? MANIFEST_NO { get; set; }
        public string? SUB_SUPP_CD { get; set; }
        public string? SUB_SUPP_PLANT { get; set; }
        public string? SHIPPING_DOCK { get; set; }
        public string? COMPANY_CD { get; set; } /*5*/
        public string? RCV_PLANT_CD { get; set; }
        public string? DOCK_CD { get; set; }
        public string? ORDER_NO { get; set; }
        public string? CAR_FAMILY_CD { get; set; }
        public string? RE_EXPORT_CD { get; set; }
        
        public string? PART_NO { get; set; } /*10*/
        public string? KANBAN_PRINT_ADDRESS { get; set; }
        public string? ORDER_TYPE { get; set; }
        public DateTime? ORDER_RELEASE_DT { get; set; }
        public string? KANBAN_NO { get; set; }
        public int QTY_PER_CONTAINER { get; set; } /*15*/
        public int ORDER_QTY { get; set; }
        public int ORDER_PLAN_QTY_LOT { get; set; }
        public string? BUILD_OUT_FLAG { get; set; }
        public string? BUILD_OUT_QTY { get; set; }
        public string? AICO_CEPT_FLAG { get; set; } /*20*/
        public string? SUB_SUPP_NAME { get; set; }
        public string? PART_NAME { get; set; }
        public string? ORDER_MODE { get; set; }
        public DateTime? SHIPPING_DT { get; set; }
        public DateTime? ARRIVAL_DT { get; set; } /*25*/
        public string? P_LANE_CD { get; set; }
        public string? P_LANE_SEQ { get; set; }
        public DateTime? P_LANE_DT { get; set; }
        public string? SUB_ROUTE_CD { get; set; }
        public string? SUB_ROUTE_SEQ { get; set; } /*30*/
        public DateTime? SUB_ROUTE_DT { get; set; }
        public string? FST_X_DOC_CD { get; set; }
        public string? FST_X_PLANT_CD { get; set; }
        public string? FST_X_SHIPPING_DOCK_CD { get; set; }
        public DateTime? FST_X_DOCK_ARRIVAL_D { get; set; } /*35*/
        public DateTime? FST_X_DOCK_DEPART_DT { get; set; }
        public string? FST_X_DOCK_ROUTE_GRP_CD { get; set; }
        public string? FST_X_DOCK_SEQ_NO { get; set; }
        public DateTime? FST_X_ROUTE_DT { get; set; }
        public string? SND_X_DOC_CD { get; set; } /*40*/
        public string? SND_X_PLANT_CD { get; set; }
        public string? SND_X_SHIPPING_DOCK_CD { get; set; }
        public DateTime? SND_X_DOCK_ARRIVAL_DT { get; set; }
        public DateTime? SND_X_DOCK_DEPART_DT { get; set; }
        public string? SND_X_DOCK_ROUTE_GRP_CD { get; set; } /*45*/
        public string? SND_X_DOCK_SEQ_NO { get; set; }
        public string? TRD_X_DOC_CD { get; set; }
        public string? TRD_X_PLANT_CD { get; set; }
        public string? TRD_X_SHIPPING_DOCK_CD { get; set; }
        public DateTime? TRD_X_DOCK_ARRIVAL_DT { get; set; } /*50*/
        public DateTime? TRD_X_DOCK_DEPART_DT { get; set; }
        public string? TRD_X_DOCK_ROUTE_GRP_CD { get; set; }
        public string? TRD_X_DOCK_SEQ_NO { get; set; }
        public DateTime? TRD_X_ROUTE_DT { get; set; }
        public string? MANIFEST_PRINT_POINT_CD { get; set; } /*55*/
        public string? MANIFEST_PRINT_DATE_PLANT { get; set; }
        public string? MANIFEST_PRINT_DATE_LOCAL { get; set; }
        public string? KANBAN_PRINT_POINT_CD { get; set; }
        public string? KANBAN_PRINT_DATE_PLANT { get; set; }
        public string? KANBAN_PRINT_DATE_LOCAL { get; set; } /*60*/
        public string? CONVEYANCE_ROUTE { get; set; }
        public DateTime? FERRY_PORT_ARRIVAL_DT { get; set; }
        public DateTime? FERRY_PORT_DEPART_DT { get; set; }
        public string? PRINT_FLAG { get; set; }
        public DateTime? PRINT_DT { get; set; } /*65*/
        public string? RECEIVE_FLAG { get; set; }
        public DateTime? RECEIVE_DT { get; set; }
        public string? USAGE_FLAG { get; set; }
        public DateTime? USAGE_DT { get; set; }
        public string? DELETION_FLAG { get; set; } /*70*/
        public DateTime? DELETION_DT { get; set; }
        public string? DROP_STATUS_FLAG { get; set; }
        public DateTime? DROP_STATUS_DT { get; set; }
        public int RECEIVED_QTY { get; set; }
        public string? SAP_FLAG { get; set; } /*75*/
        public DateTime? SAP_DT { get; set; }
        public string? TOTAL_PAG { get; set; }
        public string? EKBS_FLAG { get; set; }
        public DateTime? EKBS_DT { get; set; }
        public string? PAT_DP_FLAG { get; set; } /*80*/
        public string? PAT_PL_FLAG { get; set; }
        public string? RECEIVE_PLANT_NAME { get; set; }
        public string? PACKAGE_TYPE { get; set; }
        public string? SUPPLIER_INFO1 { get; set; }
        public string? SUPPLIER_INFO2 { get; set; } /*85*/
        public string? SUPPLIER_INFO3 { get; set; }
        public string? PRINT_CD { get; set; }
        public string? IMPORTER_INFO1 { get; set; }
        public string? IMPORTER_INFO2 { get; set; }
        public string? IMPORTER_INFO3 { get; set; } /*90*/
        public string? IMPORTER_INFO4 { get; set; }
        public string? PART_BARCODE { get; set; }
        public string? MOD_DST_CD { get; set; }
        public string? CASE_NO { get; set; }
        public DateTime? PLN_PCK_DT { get; set; } /*95*/
        public string? BOX_NO { get; set; }
        public string? CONT_SNO { get; set; }
        public string? PROCESS_TYPE { get; set; }
        public string? REMARK { get; set; }
        public string? SUPPLIER_CD { get; set; } /*100*/
        public string? SUPPLIER_PLANT_CD { get; set; }
        public string? SHIP_TO_PARTY { get; set; }
        public string? ADM_ORDER_TYPE { get; set; }
        public string? MANIFEST_ITEM_NO { get; set; }
    
    }
}
