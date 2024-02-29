namespace NSP.Models.Common
{
    public class MaterialLookupModel
    {
        public string RowNo { get; set; }
        public string PART_NO { get; set; }
        public int SelectionType { get; set; }

        public string IdTextReturn { get; set; }

        public string idPartNameReturn { get; set; }

        public MaterialLookupModel(string matNo, int type, string text)
        {
            PART_NO = matNo;
            SelectionType = type;
            IdTextReturn = text;

        }

        public MaterialLookupModel()
        {

        }
    }
}