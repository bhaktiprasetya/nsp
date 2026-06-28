
using NSP.Common.Validation;
using NSP.Commons.Models;
using System;
using System.ComponentModel;
using Toyota.Common.Download;

namespace NSP.Models.InventoryTaking.YellowLineandCYStock
{
    public class YellowLineandCYStock : BaseModel
    {
        public string SEQ_NO { get; set; }
        public string INTAK_PERIOD { get; set; }
        public DateTime? DATE_FROM { get; set; }
        public DateTime? DATE_TO { get; set; }
        public string DATE_FROM_PARAM { get; set; }
        public string DATE_TO_PARAM { get; set; }
        public string DATE_PARAM { get; set; }
        public string INITIAL_QTY { get; set; }
        public string INITIAL_AMOUNT { get; set; }
        public string YL_QTY { get; set; }
        public string YL_AMOUNT { get; set; }
        public string RC_QTY { get; set; }
        public string RC_AMOUNT { get; set; }
        public string INV_QTY { get; set; }
        public string INV_AMOUNT { get; set; }
        public string GI_QTY { get; set; }
        public string GI_AMOUNT { get; set; }
        public string TOTAL_QTY { get; set; }
        public string TOTAL_AMOUNT { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }

        public DownloadConfig DownloadConfig { get; set; }
    }

    public class YellowLineandCYStockDetail : BaseModel
    {
        public string SEQ_NO { get; set; }
        public string INTAK_PERIOD { get; set; }
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string SOURCE_TYPE { get; set; }
        public string PROD_PURPOSE_CD { get; set; }
        public string STANDARD_PRICE { get; set; }
        public string INITIAL_QTY { get; set; }
        public string INITIAL_AMOUNT { get; set; }
        public string YL_QTY { get; set; }
        public string YL_AMOUNT { get; set; }
        public string RC_QTY { get; set; }
        public string RC_AMOUNT { get; set; }
        public string INV_QTY { get; set; }
        public string INV_AMOUNT { get; set; }
        public string GI_QTY { get; set; }
        public string GI_AMOUNT { get; set; }
        public string TOTAL_QTY { get; set; }
        public string TOTAL_AMOUNT { get; set; }


        public int? INITIAL_QTY_HEADER { get; set; }
        public decimal? INITIAL_AMOUNT_HEADER { get; set; }
        public int? YL_QTY_HEADER { get; set; }
        public decimal? YL_AMOUNT_HEADER { get; set; }
        public int? RC_QTY_HEADER { get; set; }
        public decimal? RC_AMOUNT_HEADER { get; set; }
        public int? INV_QTY_HEADER { get; set; }
        public decimal? INV_AMOUNT_HEADER { get; set; }
        public int? GI_QTY_HEADER { get; set; }
        public decimal? GI_AMOUNT_HEADER { get; set; }
        public int? TOTAL_QTY_HEADER { get; set; }
        public decimal? TOTAL_AMOUNT_HEADER { get; set; }

        public int page { get; set; }
        public int pageSize { get; set; }

        public DownloadConfig DownloadConfig { get; set; }
    }
}