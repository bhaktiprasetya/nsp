namespace NSPJob.Models.InterfaceOrderFromSurrToADM
{
    public class OrderToADM
    {
        public int MyProperty { get; set; }
        public string? RCV_NO { get; set; }
        public string? INVOICE_NO { get; set; }
        public decimal CASE_NO { get; set; }
        public string? PO_TAM { get; set; }
        public string? PO_TMMIN { get; set; }
        public string? SUPPLIER_TAM { get; set; }
        public string? SUPPLIER_TMMIN { get; set; }
        public string? PART_NO { get; set; }
        public string? MATERIAL_DESC { get; set; }
        public DateTime? UNLOADING_DT { get; set; }
        public DateTime? BINING_DT { get; set; }
        public int UNLOADING_QTY { get; set; }
        public int BINING_QTY { get; set; }
        public long PROCESS_ID { get; set; }
    }
}
