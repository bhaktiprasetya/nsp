using Newtonsoft.Json;
using NSP.Commons.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;

namespace NSP.Models.ASN.ChangeOrderNumber
{
    public class OrderSearch : BaseModel
    {
        [StringLength(20)]
        public string AsnNo { get; set; }
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        [RegularExpression("2|6")]
        public string Original { get; set; }
        [RegularExpression("Need|Already Replacement|No Need")]
        public string Replacement { get; set; }
        public IList<string> Selected { get; set; }
    }

    public class ChangeRequest : BaseModel
    {
        public IList<string> Tokens { get; set; }
    }

    public class StatusOption
    {
        public string SYSTEM_CD { get; set; }
        public string SYSTEM_VALUE { get; set; }
    }

    public class OrderLine : BaseModel
    {
        public DateTime ORDER_DT { get; set; }
        public string SHIPPING_PART_NO { get; set; }
        public string CUSTOMER_ORDER_NO { get; set; }
        public string DESTINATION_CD { get; set; }
        public string DETAILED_ITEM_NO { get; set; }
        public string SERIAL_NO { get; set; }
        public string CUSTOMER_CD { get; set; }
        public string ORDER_TIME { get; set; }
        public int QTY { get; set; }
        public string HeldVersion { get; set; }
        public string Token { get; set; }

        public virtual string Identity()
        {
            return JsonConvert.SerializeObject(new { ORDER_DT, SHIPPING_PART_NO, CUSTOMER_ORDER_NO,
                DESTINATION_CD, DETAILED_ITEM_NO, SERIAL_NO, CUSTOMER_CD, ORDER_TIME });
        }

        // A stable identifier synchronizes checkboxes. Only a protected, user-bound
        // selection issued by Search/Expand can be submitted to Change.
        public void IssueToken(string company, string user)
        {
            var original = this as OriginalOrder;
            var selection = new
            {
                Kind = original == null ? "R" : "O",
                ORDER_DT, SHIPPING_PART_NO, CUSTOMER_ORDER_NO, DESTINATION_CD, DETAILED_ITEM_NO,
                SERIAL_NO, CUSTOMER_CD, ORDER_TIME, QTY, HeldVersion,
                SUPPLIER_CD = original?.SUPPLIER_CD, SUPPLIER_PLANT = original?.SUPPLIER_PLANT,
                ASN_NO = original?.ASN_NO, PO_NO = original?.PO_NO
            };
            var bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(selection));
            Token = Convert.ToBase64String(MachineKey.Protect(bytes, "XD11", company, user));
        }

        public static string ReadToken(string token, string company, string user)
        {
            if (string.IsNullOrEmpty(token)) throw new FormatException();
            var bytes = MachineKey.Unprotect(Convert.FromBase64String(token), "XD11", company, user);
            if (bytes == null) throw new CryptographicException();
            return Encoding.UTF8.GetString(bytes);
        }
    }

    public class OriginalOrder : OrderLine
    {
        public string ASN_NO { get; set; }
        public string PO_NO { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT { get; set; }
        public string Cases { get; set; }
        public string UPD_STATUS { get; set; }
        public string ReplacementStatus { get; set; }
        public int TotalCount { get; set; }
        public string ReplacementJson { get; set; }
        public IList<OrderLine> Replacements { get; set; }
        public string OriginalStatus
        {
            get { return UPD_STATUS == "2" ? "2 - Cancel" : UPD_STATUS == "6" ? "6 - Receive" : UPD_STATUS; }
        }

        public override string Identity()
        {
            return JsonConvert.SerializeObject(new { ASN_NO, PO_NO, SUPPLIER_CD, SUPPLIER_PLANT,
                ORDER_DT, SHIPPING_PART_NO, CUSTOMER_ORDER_NO, DESTINATION_CD, DETAILED_ITEM_NO, SERIAL_NO });
        }
    }

    public class ChangeResult
    {
        public string Code { get; set; }
        public string OrderNo { get; set; }
        public string Destination { get; set; }

        public string MessageId { get; set; }
        public static string EMPTY_ID = "MNSPXD11009E";
        public static string DATE_ID = "MNSPXD11011E";

        public string Message()
        {
            switch (Code)
            {
                case "M1": MessageId = "MNSPXD11001E"; break;
                case "M2": MessageId = "MNSPXD11002E"; break;
                case "M3": MessageId = "MNSPXD11003E"; break;
                case "M4": MessageId = "MNSPXD11004E"; break;
                case "M5": MessageId = "MNSPXD11005E"; break;
                case "M6": MessageId = "MNSPXD11006E"; break;
                case "M7": MessageId = "MNSPXD11007E"; break;
                case "M8": MessageId = "MNSPXD11008E"; break;
                case "M10": MessageId = "MNSPXD11010E"; break;
                default: return null;
            }
            return MessageId;
        }
    }
}
