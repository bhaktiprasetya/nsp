using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.YellowLineCYStockCalculation
{
    public class YellowLineCYStockCalculationDTO
    {
        public YellowLineCYStockCalculationDTO()
        {

        }

        public int ProcessId { get; set; }
        public string UserId { get; set; }

        public string IntakPeriod { get; set; }

        public string ErrFlag { get; set; }
        public int Result { get; set; }

        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public int DateFromRange { get; set; }
        public int DateToRange { get; set; }
        public string ProdPurpose { get; set; }
        public string PlantCd { get; set; }
        public string SlocCd { get; set; }
        public string SourceType { get; set; }
        public string MovementType { get; set; }


        public string PART_NO { get; set; }
        public decimal PART_QTY { get; set; }

        public DateTime? SHIPPING_DT { get; set; }
        public string SHIPPING_CONTAINER_NO { get; set; }
        public string SHIPPING_CASE_NO { get; set; }
        public string PROCESS_FLAG_RC01 { get; set; }
        public string ORIGINAL_DEST_CD { get; set; }
        public string ORDER_ITEM_NO { get; set; }
        public string CUSTOMER_ORDER_NO { get; set; }

        public DateTime? MEASUREMENTS_UPDATE_DT { get; set; }

        public string PROD_PURPOSE_CD { get; set; }
        public string PLANT_CD { get; set; }
        public string SLOC_CD { get; set; }
        public string SOURCE_TYPE { get; set; }
        public string MOVEMENT_TYPE { get; set; }
        public string PART_NAME { get; set; }
        public string SUPPLIER_CD { get; set; }
    }

    public class YellowLineCYStockCalculationMainDTO
    {
        public YellowLineCYStockCalculationMainDTO()
        {

        }

        public string PART_NO { get; set; }
        public int? PICKING_QTY { get; set; }

        public DateTime? SHIPPING_DT { get; set; }
        public string SHIPPING_CONTAINER_NO { get; set; }
        public string SHIPPING_CASE_NO { get; set; }
        public string PROCESS_FLAG_RC01 { get; set; }
        public string INVOICE_NO { get; set; }
        public DateTime? INVOICE_DT { get; set; }
        public DateTime? VANNING_DATE { get; set; }
        public string ORIGINAL_DEST_CD { get; set; }
        public string ITEM_NO { get; set; }
        public string ORDER_NO { get; set; }

        public DateTime? MEASUREMENT_UPDATE_DT { get; set; }

        public DateTime? POSTING_DT { get; set; }
        public string MAT_DOC_NO { get; set; }
        public string MAT_DOC_YEAR { get; set; }
        public string TRANSACTION_TYPE { get; set; }
        public int? ITEM_QUANTITY { get; set; }

        public string PROD_PURPOSE_CD { get; set; }
        public string SOURCE_TYPE { get; set; }
        public string PLANT_CD { get; set; }
        public string DELETION_FLAG { get; set; }
        public decimal? STANDARD_PRICE { get; set; }
        public decimal? PART_QTY { get; set; }
    }
}
