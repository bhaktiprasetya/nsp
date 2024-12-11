using NSP.Common.Validation;
using NSP.Commons.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace NSP.Models.ASN.DeliveryNoteCreation
{
    public class DeliveryNoteCreation : BaseModel
    {
        public string SEQ_NO { get; set; }
        public string MANIFEST_NO { get; set; }
        public string MANIFEST_ITEM { get; set; }
        public string PO_NO { get; set; }
        public string COMPANY_CD { get; set; }
        public string ORDER_TYPE { get; set; }
        public string PART_NO { get; set; }
        public string ITEM_NO { get; set; }
        public string file { get; set; }
        
        public string PART_NAME { get; set; }
        public string PO_DT { get; set; }
        public string DOCK_CD { get; set; }
        public string SUB_ROUTE_CD { get; set; }
        public DateTime ORDER_DATE { get; set; }
        public int ORDER_QTY { get; set; }
        public int REMAIN_QTY { get; set; }
        public int DELIVERY_QTY { get; set; }

        public DateTime DELIVERY_DT { get; set; }

        public string ROUTE { get; set; }
        public string RIT { get; set; }

        public string RIT_ADDITIONAL { get; set; }
        public string CASE_NO { get; set; }
        public string SUPP_REFF_1 { get; set; }
        public string SUPP_REFF_2 { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT { get; set; }
        public string SUB_SUPP_CD { get; set; }
        public string SUB_SUPP_PLANT { get; set; }
        public string SUPPLIER { get; set; }
        public string SUB_SUPP { get; set; }
        public string PALLETIZE_CD { get; set; }

        public Boolean IS_TOTAL_ASN { get; set; }

    }

    public class DeliveryNoteCreationSubmanifestSearch : BaseModel
    {
        //public string PO_NO { get; set; }
        public string COMPANY_CD { get; set; }
        public string MANIFEST_NO_SRC { get; set; }
        public string ORDER_TYPE_SRC { get; set; }
        public string PO_DATE_FROM_SRC { get; set; }
        public string PO_DATE_TO_SRC { get; set; }
        public string DOCK_CD_SRC { get; set; }
        public string MANIFEST_NO { get; set; }
        public string WHERE { get; set; }
        public string PALLETIZE_CD_SRC { get; set; }
        public string SUPPLIER_CD_SRC { get; set; }
        public string SUB_SUPP_CD_SRC { get; set; }
        public string PART_NO_SRC { get; set; }
    }

    public class DeliveryNoteCreationSubmanifest : BaseModel
    {

        public string MANIFEST_NO { get; set; }
        public DateTime ORDER_DATE { get; set; }
        public string ORDER_TYPE { get; set; }
        public string ITEM_NO { get; set; }
        public string MANIFEST_ITEM { get; set; }
        public string DOCK_CD { get; set; }
        public string PO_NO { get; set; }
        public DateTime PO_DATE { get; set; }
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public int ORDER_QTY { get; set; }
        public int DELIVERY_QTY { get; set; }
        public int REMAIN_QTY { get; set; }
        public DateTime DELIVERY_DATE { get; set; }
        public string ROUTE { get; set; }
        public string RIT { get; set; }
        public string RIT_ADDITIONAL { get; set; }
        public string CASE_NO { get; set; }
        public string REF_1 { get; set; }
        public string REF_2 { get; set; }
        public string SUB_ROUTE_CD { get; set; }
        public string PALLETIZE_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        //public string SUPPLIER_PLANT { get; set; }
        public string SUB_SUPP_CD { get; set; }
        //public string SUB_SUPP_PLANT { get; set; }

    }

    public class SearchTotalASNModel {
        public DateTime DELIVERY_DT { get; set; }
        public string ROUTE { get; set; }
        public string RIT { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT { get; set; }
        public string SUB_SUPP_CD { get; set; }
        public string SUB_SUPP_PLANT { get; set; }
        public string CREATED_BY { get; set; }
        public string COMPANY_CD { get; set; }

    } 

    public class SubmitASNModel
    {
        public string MANIFEST_NO { get; set; }
        public string TOTAL_ITEM { get; set; }
        public string TOTAL_QTY { get; set; }
    }
}