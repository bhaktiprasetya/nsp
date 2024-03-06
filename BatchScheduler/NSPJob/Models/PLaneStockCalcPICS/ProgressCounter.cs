namespace NSPJob.Models.PLaneStockCalcPICS
{
    public class ProgressCounter
    {
        public string PICS_ID { get; set; }
        public string COUNTER_NO { get; set; }
        public string COUNTER_VALUE { get; set; }
        public string LANE { get; set; }
        public string NUMBER_OF_LINE_OFF { get; set; }
        public DateTime OPERATION_DATE { get; set; }
        public DateTime UPDATE_DATE { get; set; }
        public string ORDER_NO { get; set; }
        public string SHIFT { get; set; }

        public string UPDATE_DATE_FMT { get; set; }
    }
}
