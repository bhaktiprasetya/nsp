using Newtonsoft.Json;
using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.ASN.ChangeOrderNumber
{
    public class ChangeOrderNumberRepository
    {
        private const string PATH = "ASN/ChangeOrderNumber/";
        private static readonly ChangeOrderNumberRepository instance = new ChangeOrderNumberRepository();
        private ChangeOrderNumberRepository() { }
        public static ChangeOrderNumberRepository Instance { get { return instance; } }

        public OrderSearch Defaults()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.SingleOrDefault<OrderSearch>(PATH + "Defaults", new { }) ?? new OrderSearch(); }
            finally { db.Close(); }
        }

        public IList<StatusOption> StatusOptions(string type)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.Fetch<StatusOption>(PATH + "StatusOptions", new { SYSTEM_TYPE = type }); }
            finally { db.Close(); }
        }

        public IList<OriginalOrder> Search(OrderSearch filter, string company, bool download = false)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                var rows = db.Fetch<OriginalOrder>(PATH + "Search", new
                {
                    FROM_DT = filter.CreatedFrom.Value.Date, TO_DT = filter.CreatedTo.Value.Date,
                    ASN_NO = filter.AsnNo ?? "", ORIGINAL = filter.Original ?? "",
                    REPLACEMENT = filter.Replacement ?? "", COMPANY_CD = company,
                    PAGE_NO = filter.CurrentPage, PAGE_SIZE = download ? 0 : filter.RowsPerPage
                });
                foreach (var row in rows)
                    row.Replacements = JsonConvert.DeserializeObject<List<OrderLine>>(row.ReplacementJson ?? "[]");
                return rows;
            }
            finally { db.Close(); }
        }

        public IList<OrderLine> Expand(string company)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.Fetch<OrderLine>(PATH + "Expand", new { COMPANY_CD = company }); }
            finally { db.Close(); }
        }

        public ChangeResult Change(IEnumerable<string> selection, string company, string user)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                // Elements are server-issued JSON objects authenticated with MachineKey.
                return db.SingleOrDefault<ChangeResult>(PATH + "Change", new
                {
                    SELECTION = "[" + string.Join(",", selection) + "]", COMPANY_CD = company, USER_LOGIN = user
                });
            }
            finally { db.Close(); }
        }
    }
}
