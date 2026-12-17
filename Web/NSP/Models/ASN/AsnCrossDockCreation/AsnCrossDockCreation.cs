using NSP.Commons.Models;
using System;
using System.Collections.Generic;

namespace NSP.Models.ASN.AsnCrossDockCreation
{
    public class AsnCrossDockSearch : BaseModel
    {
        public DateTime? DeliveryDate { get; set; }
        public string Route { get; set; }
        public IList<string> Rits { get; set; }
        public string PartNo { get; set; }
        public IList<string> SubmitStatuses { get; set; }
    }

    public class PartOptionSearchRequest : BaseModel
    {
        public DateTime? DeliveryDate { get; set; }
        public string Term { get; set; }
        public int Page { get; set; }
    }

    public class DeliveryDateRequest : BaseModel
    {
        public DateTime? DeliveryDate { get; set; }
        public IList<string> CaseNos { get; set; }
    }

    public class CrossDockSelectOption
    {
        public string id { get; set; }
        public string text { get; set; }
    }

    public class CrossDockRouteRitOption
    {
        public string ROUTE { get; set; }
        public string RIT { get; set; }
    }

    public class CrossDockUnit : BaseModel
    {
        public DateTime ORDER_DT { get; set; }
        public string SHIPPING_PART_NO { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT { get; set; }
        public string SUB_SUPP_CD { get; set; }
        public string SUB_SUPP_PLANT { get; set; }
        public int ORDER_STATUS_QTY { get; set; }
        public int CASE_QTY { get; set; }
        public int CASE_QTY_READINESS { get; set; }
        public string SUBMIT_ASN_STS { get; set; }
        public string SUBMIT_ASN_STATUS_TEXT { get; set; }
        public string HOLD_STS { get; set; }
        public int TotalCount { get; set; }
    }

    public class CrossDockExpandRow
    {
        public string CASE_NO { get; set; }
        public string CUSTOMER_ORDER_NO { get; set; }
        public string DESTINATION_CD { get; set; }
        public string DESTINATION_NAME_ENG { get; set; }
        public string PO_NO { get; set; }
        public int QTY { get; set; }
        public int REMAINING_QTY { get; set; }
        public int ORDER_QTY { get; set; }
        public string PO_STS { get; set; }
        public string HOLD_STS { get; set; }
        public int GROUP_SEQ { get; set; }
    }

    public class CrossDockUnitKey
    {
        public DateTime ORDER_DT { get; set; }
        public string SHIPPING_PART_NO { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT { get; set; }
    }

    public class CrossDockCaseKey
    {
        public string CASE_NO { get; set; }
        public string CUSTOMER_ORDER_NO { get; set; }
    }

    public class HoldPartRequest : BaseModel
    {
        public IList<CrossDockUnitKey> Units { get; set; }
        public bool Hold { get; set; }
    }

    public class HoldCaseRequest : BaseModel
    {
        public IList<CrossDockCaseKey> Cases { get; set; }
        public bool Hold { get; set; }
    }

    public class AsnCrossDockRequest : BaseModel
    {
        public IList<string> CaseNos { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Route { get; set; }
        public string Rit { get; set; }
    }

    public class AsnCrossDockResult
    {
        public bool OK { get; set; }
        public string MessageId { get; set; }
        public string Message { get; set; }
        public string CASE_NO { get; set; }
        public string NEW_CASE_NO { get; set; }
        public string ASN_NO { get; set; }
        public string DOCK_CD { get; set; }
        public string ROUTE { get; set; }
        public string RIT { get; set; }
        public string SHIPPING_PART_NO { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT { get; set; }
        public string SUB_SUPP_CD { get; set; }
        public string SUB_SUPP_PLANT { get; set; }
        public string PO_NO { get; set; }
        public string PO_ITEM { get; set; }
        public string MANIFEST_NO { get; set; }
        public string MANIFEST_ITEM { get; set; }
        public DateTime? DELIVERY_DATE { get; set; }
        public int QTY { get; set; }
        public int ROWS_CHANGED { get; set; }
        public long PROCESS_ID { get; set; }
        public int ORDERS { get; set; }
        public int CANCELLED_DELETED { get; set; }
        public int DELETED { get; set; }
        public int INSERTED { get; set; }
        public int WITH_PO { get; set; }
        public int WITHOUT_PO { get; set; }
        public int MAPPED { get; set; }
        public int NEW_LABELS { get; set; }
        public string ERROR_TEXT { get; set; }
        public string LOG_JSON { get; set; }
    }

    public class CrossDockLogMessage
    {
        public string MSG_NO { get; set; }
        public string MSG_TYPE { get; set; }
        public string MSG_TEXT { get; set; }
    }

    public class CrossDockFilterOption
    {
        public string VALUE { get; set; }
        public string DESCRIPTION { get; set; }
    }
}
