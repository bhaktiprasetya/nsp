using NSP.Commons.Models;

namespace NSP.Models.Common
{
    public class SupplierLookupModel : BaseModel
    {
        public string RowNo { get; set; }
        public string SUPP_CD { get; set; }
        public int SelectionType { get; set; }

        public string IdTextReturn { get; set; }

        public string idPartNameReturn { get; set; }

        public string IdUOMReturn { get; set; }
        public int page { get; set; }

        public int pageSize { get; set; }

        public SupplierLookupModel(string suppCd, int type, string text)
        {
            SUPP_CD = suppCd;
            SelectionType = type;
            IdTextReturn = text;

        }

        public SupplierLookupModel()
        {

        }
    }
}