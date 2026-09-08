namespace NSP.Common
{
    public class Constant
    {
        public const string DATE_FORMAT = "dd.MM.yyyy";

        //Change to ICS, currenty sales
        public const string MSLSSTD060E = "MNSPSTD035E: Invalid length for {0}. It should be {1} digits.";
        public const string MCSTSTD004E = "MNSPSTD010E: {0} should not be empty";
        public const string MSLSSTD062E = "MNSPSTD062E: Invalid format for {0}. The format must be {1}";
        public const string MSLSSTD040E = "MNSPSTD040E: Date From must be older than Date To";
        //End

        //Regex
        public const string RegexEmail = @"^[A-z0-9!#$%&\'*+/=?^_`{|}~-]+(?:\.[A-z0-9!#$%&\'*+/=?^_`{|}~-]+)*@(?:[A-z0-9](?:[A-z0-9-]*[A-z0-9])?\.)+[A-z0-9](?:[A-z0-9-]*[A-z0-9])$";
        public const string RegexIp = @"^(\d{1,3}\.){3}\d{1,3}$";
        public const string RegexDate = @"^\d{2}[- \/.]\d{2}[- \/.]\d{4}$";
        public const string RegexDatetime = @"^\d{2}[- \/.]\d{2}[- \/.]\d{4}\s*?\d{2}[- :.]\d{2}$";

        public const string RegexYearMonth = @"^\d{4}[- \/.]?\d{2}$";
        public const string RegexDateYYYYMMDD = @"^\d{4}[- \/.]?(0[1-9]|1[0-2])[- \/.]?([0-2]\d|3[0-1])$";
        public const string RegexDatetimeYYYYMMDD = @"^\d{4}[- \/.]?\d{2}[- \/.]?\d{2}\s*?\d{2}[- :.]?\d{2}[- :.]?\d{2}$";
        public const string RegexDatetimeDDMMYYYY = @"^[0-3]\d\/[0-1]\d\/[1-3]\d{3} [0-2]\d:[0-5]\d:[0-5]\d$";
        public const string RegexDatetimeYYYYMM = @"^\d{4}[- \/.]?\d{2}[- \/.]?\s*?\d{2}[- :.]?\d{2}[- :.]?\d{2}$";
        public const string RegexDateDDMONYYYY = @"^\d{2}[- \/.]Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec[- \/.]\d{4}$";
        public const string RegexDateMONYYYY = @"^Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec[- \/.]\d{4}$";

        public const string RegexDateMMYYYY = @"^\d{2}[- \/.]?\d{4}$";

        public const string RegexTimeHHMMSS = @"^(?:(?:([01]?\d|2[0-3]):)?([0-5]?\d):)?([0-5]?\d)$";

        public const string RegexDatetimeYYYYMMDDHHMI = @"^\d{4}[- \/.]?\d{2}[- \/.]?\d{2}\s*?\d{2}[- :.]?\d{2}$";
        public const string RegexTimeHHMM = @"^\d{2}[- :.]?\d{2}$";

        public const string RegexPhone = @"^\+?\(?\+?\d{1,4}?\)?-?\s?\d{1,16}$";
        public const string RegexZipUS = @"^(\d{5})(-\d{4})?$";
        public const string RegexZipCanada = @"^[A-z][0-9][A-z]\s*?[0-9][A-z][0-9]$";
        public const string RegexCreditCard = @"^\d{13,16}$";
        public const string RegexNumeric = @"^([-]{0,1})\d+$";
        public const string RegexDecimal = @"^([-]{0,1})([0-9]{1,3})(,[0-9]{3})*([.]{0}|[.]{1}[0-9]+)$";
        public const string RegexAlphaNumeric = @"^([A-Za-z]|\d|\s|-|\.|_|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+$";
        public const string RegexAlphaNumericWildcard = @"^(([A-z]|\d|\s|-|\.|_){1})+([*]{0,1})+$";
        public const string RegexAllCharacter = @"^([A-z~`!@#$%^&*()-=_+\{\}\:\"";'<>?,.\/\[\]\|\\]|\d|\s|-|\.|_|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+$";

        public const string RegexVariant = @"^([A-Za-z]|\d|\s|-|\.|\(|\))+$";

        public const string RegexVariantWildCard = @"^([A-Za-z]|\d|\s|-|\.|\(|\))+([*]{0,1})+$";

        public const string RegexNIKEngine = @"^([A-Za-z]|\d)+$";

        public const string RegexEngine = @"^([A-Za-z]|\d|-)+$";

        public const string RegexSupplierName = @"^([A-Za-z]|\d|\s|-|\.|_|\(|\)|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+$";
        public const string RegexYesNo = @"^(Y|y|N|n)+$";

        public const string DBContextODB = "ODB";
        public const string DBContextSurrounding = "ORACLE";

        public const string DBContextSpex = "SPEX";

        public const string DBContextIppcs = "IPPCS";

        public const string DBContextIfast = "IFAST";

        public const string DBContextRCS = "RCS";

        public const string FormatDate = "yyyy-MM-dd";
        public const string FormatDateTime = "yyyy-MM-dd HH:mm:ss";
        public const string FormatTime = "HH:mm";
        public const string FormatAmount = "###,##0.00";

        public const string MaxTimeOut = "1800";
        public const string MaxInt = "2147483647";
        public const string SpecialChar = "/:;()$&@\",?!][{}#%^*+\\|~<>";
        public const string TmminCode = "1000";
        public const string LockLogin = "1";
        public const string MaxLoginFalse = "100";

        public const int MAX_TRY_LOGIN = 5;
        public const int MAX_LOCK_TIME_LOGIN = 1; // in minute

        public class Length
        {
            private const int DEFAULT_LENGTH = 0;
            private const int DEFAULT_DATE_LENGTH = 23;
            private const int DEFAULT_QTY_LENGTH = 18;
            public const int TAB = 4;
            public const int DATA_TAB = 1;
            public const int MANIFEST_NO = 16;
            public const int SUB_SUPP_CD = 6;
            public const int SUB_SUPP_PLANT = 1;
            public const int SHIPPING_DOCK = 3;
            public const int COMPANY_CD = 4;
            public const int PO_NO = 20;
            public const int CAR_FAMILY_CD = 10;
            public const int RE_EXPORT_CD = DEFAULT_LENGTH;
            public const int ORDER_TYPE = 1;
            public const int ORDER_RELEASE_DT = DEFAULT_DATE_LENGTH;
            public const int PO_DT = DEFAULT_DATE_LENGTH;
            public const int SHIPPING_DT = 10;
            public const int ARRIVAL_PLAN_DT = DEFAULT_DATE_LENGTH;
            public const int P_LANE_CD = 10;
            public const int P_LANE_SEQ = 10;
            public const int P_LANE_DT = 10;
            public const int SUB_ROUTE_CD = 10;
            public const int SUB_ROUTE_SEQ = 2;
            public const int SUB_ROUTE_DT = DEFAULT_DATE_LENGTH;
            public const int FST_X_DOC_CD = 15;
            public const int FST_X_PLANT_CD = 10;
            public const int FST_X_SHIPPING_DOCK_CD = 10;
            public const int FST_X_DOCK_ARRIVAL_DT = DEFAULT_DATE_LENGTH;
            public const int FST_X_DOCK_DEPART_DT = DEFAULT_DATE_LENGTH;
            public const int FST_X_DOCK_ROUTE_GRP_CD = 10;
            public const int FST_X_DOCK_SEQ_NO = 2;
            public const int FST_X_ROUTE_DT = DEFAULT_DATE_LENGTH;
            public const int SND_X_DOC_CD = DEFAULT_LENGTH;
            public const int SND_X_PLANT_CD = DEFAULT_LENGTH;
            public const int SND_X_SHIPPING_DOCK_CD = DEFAULT_LENGTH;
            public const int SND_X_DOCK_ARRIVAL_DT = DEFAULT_DATE_LENGTH;
            public const int RECEIVE_DT = DEFAULT_DATE_LENGTH;
            public const int SND_X_DOCK_DEPART_DT = DEFAULT_DATE_LENGTH;
            public const int SND_X_DOCK_ROUTE_GRP_CD = DEFAULT_LENGTH;
            public const int SND_X_DOCK_SEQ_NO = DEFAULT_LENGTH;
            public const int TRD_X_DOC_CD = DEFAULT_LENGTH;
            public const int TRD_X_PLANT_CD = DEFAULT_LENGTH;
            public const int TRD_X_SHIPPING_DOCK_CD = DEFAULT_LENGTH;
            public const int TRD_X_DOCK_ARRIVAL_DT = DEFAULT_DATE_LENGTH;
            public const int TRD_X_DOCK_DEPART_DT = DEFAULT_DATE_LENGTH;
            public const int TRD_X_DOCK_SEQ_NO = DEFAULT_LENGTH;
            public const int TRD_X_ROUTE_DT = DEFAULT_LENGTH;
            public const int MANIFEST_PRINT_POINT_CD = DEFAULT_LENGTH;
            public const int MANIFEST_PRINT_DATE_PLANT = DEFAULT_LENGTH;
            public const int MANIFEST_PRINT_DATE_LOCAL = DEFAULT_LENGTH;
            public const int PRINT_FLAG = DEFAULT_LENGTH;
            public const int PRINT_DATE = DEFAULT_DATE_LENGTH;
            public const int RECEIVE_FLAG = DEFAULT_LENGTH;
            public const int RECEIVED_DT = DEFAULT_DATE_LENGTH;
            public const int USAGE_FLAG = DEFAULT_LENGTH;
            public const int USAGE_DT = DEFAULT_DATE_LENGTH;
            public const int DELETION_FLAG = DEFAULT_LENGTH;
            public const int DELETION_DT = DEFAULT_DATE_LENGTH;
            public const int DROP_STATUS_FLAG = DEFAULT_LENGTH;
            public const int DROP_STATUS_DT = DEFAULT_DATE_LENGTH;
            public const int MANIFEST_CHANGE_DT = DEFAULT_DATE_LENGTH;
            public const int MANIFEST_CHANGE_BY = 20;
            public const int MANIFEST_CREATED_DT = DEFAULT_DATE_LENGTH;
            public const int MANIFEST_CREATED_BY = 20;
            public const int RCV_PLANT_CD = 1;
            public const int DOCK_CD = 2;
            public const int PART_NO = 20;
            public const int KANBAN_PRINT_ADDRESS = 20;
            public const int KANBAN_NO = 4;
            public const int QTY_PER_CONTAINER = DEFAULT_QTY_LENGTH;
            public const int BUILD_OUT_FLAG = DEFAULT_LENGTH;
            public const int BUILD_OUT_QTY = DEFAULT_QTY_LENGTH;
            public const int AICO_CEPT_FLAG = DEFAULT_LENGTH;
            public const int SUPPLIER_NAME = 40;
            public const int PART_NAME = 100;
            public const int ORDER_MODE = DEFAULT_LENGTH;
            public const int PLN_PCK_DT = DEFAULT_DATE_LENGTH;
            public const int BOX_NO = DEFAULT_LENGTH;
            public const int CONT_SNO = DEFAULT_LENGTH;
            public const int PROCESS_TYPE = DEFAULT_LENGTH;
            public const int SUPPLIER_CD = DEFAULT_LENGTH;
            public const int EKBS_FLAG = DEFAULT_LENGTH;
            public const int EKBS_DT = DEFAULT_DATE_LENGTH;
            public const int RECEIVE_PLANT_NAME = 30;
            public const int PACKAGE_TYPE = DEFAULT_LENGTH;
            public const int SUPPLIER_INFO1 = 15;
            public const int SUPPLIER_INFO2 = 15;
            public const int SUPPLIER_INFO3 = 15;
            public const int PRINT_CD = DEFAULT_LENGTH;
            public const int IMPORTIR_INFO = 10;
            public const int IMPORTIR_INFO2 = 10;
            public const int IMPORTIR_INFO3 = 10;
            public const int IMPORTIR_INFO4 = 10;
            public const int MOD_DST_CD = 4;
            public const int CASE_NO = 9;
            public const int ORDER_QTY = DEFAULT_QTY_LENGTH;
            public const int ORDER_PLAN_QTY_LOT = DEFAULT_QTY_LENGTH;
            public const int CHANGED_DT = DEFAULT_DATE_LENGTH;
            public const int CHANGED_BY = 20;
            public const int CREATED_DT = DEFAULT_DATE_LENGTH;
            public const int CREATED_BY = 20;
            public const int SUPPLIER_CODE = 10;
            public const int SUPPLIER_PLANT_CD = 1;
            public const int SUPPLIER_CHANGED_DT = DEFAULT_DATE_LENGTH;
            public const int SUPPLIER_CHANGED_BY = 20;
            public const int SUPPLIER_CREATED_DT = DEFAULT_DATE_LENGTH;
            public const int SUPPLIER_CREATED_BY = 20;
            public const int SUB_SUPP_NAME = 50;
            public const int SUB_SUPP_CHANGED_DT = DEFAULT_DATE_LENGTH;
            public const int SUB_SUPP_CHANGED_BY = 20;
            public const int SUB_SUPP_CREATED_DT = DEFAULT_DATE_LENGTH;
            public const int SUB_SUPP_CREATED_BY = 20;
            public const int PART_BARCODE = 25;
            public const int RECEIVED_QTY = DEFAULT_QTY_LENGTH;
        }
    }
}