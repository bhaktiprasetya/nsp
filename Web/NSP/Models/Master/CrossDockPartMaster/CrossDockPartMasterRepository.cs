using System;
using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Master.CrossDockPartMaster
{
    public class CrossDockPartMasterRepository
    {
        private static readonly CrossDockPartMasterRepository instance = new CrossDockPartMasterRepository();
        private CrossDockPartMasterRepository() { }
        public static CrossDockPartMasterRepository Instance { get { return instance; } }

        public CrossDockPartMasterViewModel GetInitialData()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                var model = new CrossDockPartMasterViewModel
                {
                    PartStatuses = db.Fetch<NSP.Models.Common.ComboboxModel>("Master/CrossDockPartMaster/PartStatuses"),
                    SyncStatuses = db.Fetch<NSP.Models.Common.ComboboxModel>("Master/CrossDockPartMaster/SyncStatuses"),
                    OrderTypes = db.Fetch<NSP.Models.Common.ComboboxModel>("Master/CrossDockPartMaster/OrderTypes"),
                    DestinationOptions = db.Fetch<NSP.Models.Common.ComboboxModel>("Master/CrossDockPartMaster/DestinationOptions")
                };
                return model;
            }
            finally { db.Close(); }
        }

        public string GetSystemMonth()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.SingleOrDefault<string>("Master/CrossDockPartMaster/GetSystemMonth"); }
            finally { db.Close(); }
        }

        public bool IsDADCalculationRunning()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.SingleOrDefault<int>("Master/CrossDockPartMaster/IsDADCalculationRunning") != 0; }
            finally { db.Close(); }
        }

        public IList<CrossDockPart> SearchParts(CrossDockPartSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return SearchParts(db, param); }
            finally { db.Close(); }
        }

        private static IList<CrossDockPart> SearchParts(IDBContext db, CrossDockPartSearch param)
        {
            return db.Fetch<CrossDockPart>("Master/CrossDockPartMaster/SearchParts", new {
                param.PART_NO, param.PART_NAME, param.PERIOD, param.PART_STATUS,
                RowStart = ((param.page < 1 ? 1 : param.page) - 1) * (param.pageSize < 1 ? 10 : param.pageSize) + 1,
                RowEnd = (param.page < 1 ? 1 : param.page) * (param.pageSize < 1 ? 10 : param.pageSize)
            });
        }

        public IList<CrossDockDestination> SearchDestinations(CrossDockDestinationSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return SearchDestinations(db, param); }
            finally { db.Close(); }
        }

        private static IList<CrossDockDestination> SearchDestinations(IDBContext db, CrossDockDestinationSearch param)
        {
            return db.Fetch<CrossDockDestination>("Master/CrossDockPartMaster/SearchDestinations", new {
                param.PERIOD, param.PART_NO, param.SYNC_STATUS,
                RowStart = ((param.page < 1 ? 1 : param.page) - 1) * (param.pageSize < 1 ? 10 : param.pageSize) + 1,
                RowEnd = (param.page < 1 ? 1 : param.page) * (param.pageSize < 1 ? 10 : param.pageSize)
            });
        }

        public int CountParts(CrossDockPartSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.SingleOrDefault<int>("Master/CrossDockPartMaster/CountParts", param); }
            finally { db.Close(); }
        }

        public int CountDestinations(CrossDockDestinationSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.SingleOrDefault<int>("Master/CrossDockPartMaster/CountDestinations", param); }
            finally { db.Close(); }
        }

        public IList<CrossDockDestination> DownloadDestinations(CrossDockDestinationSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<CrossDockDestination>("Master/CrossDockPartMaster/DownloadDestinations", new {
                    param.PERIOD, param.PART_NO, param.SYNC_STATUS,
                    SELECTED_KEYS = param.SELECTED_KEYS
                });
            }
            finally { db.Close(); }
        }

        public IList<CrossDockPart> DownloadParts(CrossDockPartSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<CrossDockPart>("Master/CrossDockPartMaster/DownloadParts", new {
                    param.PART_NO, param.PART_NAME, param.PERIOD, param.PART_STATUS,
                    SELECTED_KEYS = param.SELECTED_KEYS
                });
            }
            finally { db.Close(); }
        }

        public IList<CrossDockPartHistory> GetPartHistory(string partNo, string period)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.Fetch<CrossDockPartHistory>("Master/CrossDockPartMaster/PartHistory", new { PART_NO = partNo, PERIOD = period }); }
            finally { db.Close(); }
        }

        public IList<NSP.Models.Common.ComboboxModel> GetDestinationOptions()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.Fetch<NSP.Models.Common.ComboboxModel>("Master/CrossDockPartMaster/DestinationOptions"); }
            finally { db.Close(); }
        }

        public IList<NSP.Models.Common.ComboboxModel> GetOrderTypes()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try { return db.Fetch<NSP.Models.Common.ComboboxModel>("Master/CrossDockPartMaster/OrderTypes"); }
            finally { db.Close(); }
        }

        public IList<NSP.Models.Common.ComboboxModel> SearchAddPartOptions(string search)
        {
            if (string.IsNullOrWhiteSpace(search) || search.Trim().Length < 2)
                return new List<NSP.Models.Common.ComboboxModel>();

            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<NSP.Models.Common.ComboboxModel>("Master/CrossDockPartMaster/AddPartOptions", new { SEARCH = search });
            }
            finally { db.Close(); }
        }

        public bool PartCandidateExists(string partNo, string period)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.SingleOrDefault<int>("Master/CrossDockPartMaster/PartCandidateExists", new { PART_NO = partNo, PERIOD = period }) != 0;
            }
            finally { db.Close(); }
        }

        public IList<NSP.Models.Common.ComboboxModel> SearchPartFilterOptions(string search, int page)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<NSP.Models.Common.ComboboxModel>("Master/CrossDockPartMaster/PartOptions", new
                {
                    SEARCH = search ?? string.Empty,
                    PAGE = page < 1 ? 1 : page
                });
            }
            finally { db.Close(); }
        }

        public void SavePart(CrossDockPart part, string username, bool edit)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute(edit ? "Master/CrossDockPartMaster/UpdatePart" : "Master/CrossDockPartMaster/InsertPart",
                    new { part.PART_NO, NSP_PART_NO = FormatNspPartNo(part.PART_NO), part.PART_NAME, part.PERIOD,
                        part.MIN_MAD, part.PCS_CASE, part.MAX_CASE_DAY, part.PART_STATUS, USER_ID = username });
            }
            finally { db.Close(); }
        }

        public void SaveDestination(CrossDockDestination row, string username)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute(row.IS_EDIT ? "Master/CrossDockPartMaster/UpdateDestination" : "Master/CrossDockPartMaster/InsertDestination",
                    new { row.PART_NO, NSP_PART_NO = FormatNspPartNo(row.PART_NO), row.PERIOD, row.DEST_CODE,
                        row.ORDER_TYPE, row.ORIGINAL_ORDER_TYPE, row.CASE_DAY, USER_ID = username });
            }
            finally { db.Close(); }
        }

        private static string FormatNspPartNo(string partNo)
        {
            if (string.IsNullOrEmpty(partNo)) return partNo;
            var groups = new System.Collections.Generic.List<string>();
            for (var start = 0; start < partNo.Length; start += 5)
                groups.Add(partNo.Substring(start, Math.Min(5, partNo.Length - start)));
            return string.Join("-", groups);
        }

        public void DeleteDestination(CrossDockDestination row, string username)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute("Master/CrossDockPartMaster/DeleteDestination", new
                {
                    row.PART_NO,
                    NSP_PART_NO = FormatNspPartNo(row.PART_NO),
                    row.PERIOD,
                    row.DEST_CODE,
                    row.ORDER_TYPE,
                    USER_ID = username
                });
            }
            finally { db.Close(); }
        }
    }
}
