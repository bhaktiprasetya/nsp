using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Master.PartDockMappingMaintenance
{
    public class PartDockMappingMaintenanceRepository
    {
        private static readonly PartDockMappingMaintenanceRepository instance = new PartDockMappingMaintenanceRepository();

        private PartDockMappingMaintenanceRepository()
        {
        }

        public static PartDockMappingMaintenanceRepository Instance
        {
            get { return instance; }
        }

        public IList<PartDockMappingOption> GetSupplierOptions()
        {
            return FetchOptions("Master/PartDockMappingMaintenance/SupplierOptions");
        }

        public IList<PartDockMappingOption> GetRecvCompanyOptions()
        {
            return FetchOptions("Master/PartDockMappingMaintenance/RecvCompanyOptions");
        }

        public IList<string> GetRecvDockOptions()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<string>("Master/PartDockMappingMaintenance/RecvDockOptions", new { }).ToList();
            }
            finally
            {
                db.Close();
            }
        }

        public PartDockMappingSearchResult Search(PartDockMappingSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                var args = CreateSearchArguments(param);
                var rows = db.Fetch<PartDockMapping>("Master/PartDockMappingMaintenance/Search", new
                {
                    args.PART_NO,
                    args.SUPPLIER_CD,
                    args.SUPPLIER_PLANT_CD,
                    args.RECV_COMP_CD,
                    args.RECV_COMP_PLANT_CD,
                    args.RECV_DOCK_CD,
                    RowStart = rowStart,
                    RowEnd = rowEnd
                }).ToList();
                int count = db.SingleOrDefault<int>("Master/PartDockMappingMaintenance/Count", args);
                return new PartDockMappingSearchResult { Rows = rows, TotalCount = count };
            }
            finally
            {
                db.Close();
            }
        }

        public IList<PartDockMapping> Download(PartDockMappingSearch param, IList<PartDockMappingKey> selectedKeys)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                var args = CreateSearchArguments(param);
                string selectedKeysXml = selectedKeys == null || selectedKeys.Count == 0
                    ? null
                    : new XElement("keys", selectedKeys.Select(key => new XElement("key",
                        new XElement("PART_NO", key.PART_NO),
                        new XElement("RECV_COMP_PLANT_CD", key.RECV_COMP_PLANT_CD))))
                        .ToString(SaveOptions.DisableFormatting);

                return db.Fetch<PartDockMapping>("Master/PartDockMappingMaintenance/Download", new
                {
                    args.PART_NO,
                    args.SUPPLIER_CD,
                    args.SUPPLIER_PLANT_CD,
                    args.RECV_COMP_CD,
                    args.RECV_COMP_PLANT_CD,
                    args.RECV_DOCK_CD,
                    SelectedKeysXml = selectedKeysXml
                }).ToList();
            }
            finally
            {
                db.Close();
            }
        }

        private IList<PartDockMappingOption> FetchOptions(string queryName)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.Fetch<PartDockMappingOption>(queryName, new { }).ToList();
            }
            finally
            {
                db.Close();
            }
        }

        private static PartDockMappingSearch CreateSearchArguments(PartDockMappingSearch param)
        {
            return new PartDockMappingSearch
            {
                PART_NO = string.IsNullOrWhiteSpace(param.PART_NO) ? null : param.PART_NO.Trim(),
                SUPPLIER_CD = param.SUPPLIER_CD,
                SUPPLIER_PLANT_CD = param.SUPPLIER_PLANT_CD,
                RECV_COMP_CD = param.RECV_COMP_CD,
                RECV_COMP_PLANT_CD = param.RECV_COMP_PLANT_CD,
                RECV_DOCK_CD = param.RECV_DOCK_CD
            };
        }
    }
}