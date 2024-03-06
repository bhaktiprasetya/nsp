namespace NSPJob.Model.CommonStockUpdate
{
    public class Dock
    {
        public Dock()
        {
        }
        public string PLANT_CD { get; set; }
        public string DOCK_CD { get; set; }
    }
    public class StockMovement
    {
        public StockMovement() { }
        public Int64 ID { get; set; }
        public string PLANT_CD { get; set; }
        public string DOCK_CD { get; set; }
        public string PART_NO { get; set; }
        public string FROM { get; set; }
        public string TO { get; set; }
        public Int64 MOVEMENT_QTY { get; set; }
        public string KANBAN_NO { get; set; }
        public string KANBAN_ADDRESS { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string OVERFLOW_ADDRESS { get; set; }
    }
}