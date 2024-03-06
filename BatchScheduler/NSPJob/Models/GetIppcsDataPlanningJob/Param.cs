namespace NSPJob.Models.GetIppcsDataPlanningJob
{
    public class Delivery
    {
        public string RATE { get; set; }
        public string ROUTE { get; set; }
        public string DELIVERY_NO { get; set; }
        public string LP_CD { get; set; }
        public string DEPARTURE_PLAN_DT { get; set; }
        public string DEPARTURE_ACTUAL_DT { get; set; }
        public string ARRIVAL_PLAN_DT { get; set; }
        public string ARRIVAL_ACTUAL_DT { get; set; }
        public string ARRIVAL_STATUS { get; set; }
        public string DOCK_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string ORDER_NO { get; set; }
        public string ARRIVAL_GAP { get; set; }
        public string SUPPLIER_PLANT_CD { get; set; }
        public string CREATED_DT { get; set; }
    }

    public class DailyOrderManifest
    {
        public string MANIFEST_NO { get; set; }
        public string DOCK_CD { get; set; }
        public string ORDER_NO { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT { get; set; }
        public string ORDER_TYPE { get; set; }
        public string ORDER_RELEASE_DT { get; set; }
        public string COMPANY_CD { get; set; }
        public string RCV_PLANT_CD { get; set; }
        public string TOTAL_ITEM { get; set; }
        public string TOTAL_QTY { get; set; }
        public string ARRIVAL_PLAN_DT { get; set; }
        public string ARRIVAL_ACTUAL_DT { get; set; }
        public string DELAY_FLAG { get; set; }
        public string MANIFEST_RECEIVE_FLAG { get; set; }
        public string PO_NO { get; set; }
        public string P_LANE_CD { get; set; }
        public string P_LANE_DT { get; set; }
        public string P_LANE_SEQ { get; set; }
        public string FST_X_DOCK_ARRIVAL_DT { get; set; }
        public string CREATED_DT { get; set; }
        public string CREATED_BY { get; set; }
        public string CHANGED_DT { get; set; }
        public string CHANGED_BY { get; set; }
    }

    public class DailyOrderPart
    {
        public string MANIFEST_NO { get; set; }
        public string ITEM_NO { get; set; }
        public string SUPPLIER_PLANT { get; set; }
        public string PART_NO { get; set; }
        public string RCV_PLANT_CD { get; set; }
        public string DOCK_CD { get; set; }

        public string KANBAN_ADDRESS { get; set; }
        public string KANBAN_NO { get; set; }
        public string ORDER_QTY { get; set; }
        public string RECEIVED_STATUS { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public string PART_NAME { get; set; }
        public string ORDER_MODE { get; set; }
        public string CREATED_DT { get; set; }
        public string CREATED_BY { get; set; }
        public string CHANGED_DT { get; set; }
        public string CHANGED_BY { get; set; }
        public string QTY_PER_CONTAINER { get; set; }
        public string ORDER_PLAN_QTY_LOT { get; set; }

    }

}
