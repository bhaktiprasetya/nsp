using Org.BouncyCastle.Crypto.Tls;

namespace NSP.Common
{
    public class Constant
    {
        public const string DATE_FORMAT = "dd.MM.yyyy";

        //Change to ICS, currenty sales
        public const string MSLSSTD060E = "MVISSTD035E: Invalid length for {0}. It should be {1} digits.";
        public const string MCSTSTD004E = "MVISSTD010E: {0} should not be empty";
        public const string MSLSSTD062E = "MSLSSTD062E: Invalid format for {0}. The format must be {1}";
        public const string MSLSSTD040E = "MSLSSTD040E: Date From must be older than Date To";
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

        public const string FormatDate = "dd-MMM-yyyy";
        public const string FormatDateTime = "dd-MMM-yyyy HH:mm:ss";
        public const string FormatAmount = "###,##0.00";

        public const string MaxTimeOut = "1800";
        public const string MaxInt = "2147483647";
        public const string SpecialChar = "/:;()$&@\",?!][{}#%^*+\\|~<>";
        public const string TmminCode = "1000";
        public const string LockLogin = "1";
        public const string MaxLoginFalse = "100";



    }
}