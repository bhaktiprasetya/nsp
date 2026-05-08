using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Ordering.ServicePartOrder
{
    public class ServicePartOrderRepository
    {
        #region Singleton
        private static readonly ServicePartOrderRepository instance = new ServicePartOrderRepository();
        static ServicePartOrderRepository()
        {

        }
        private ServicePartOrderRepository()
        {

        }
        public static ServicePartOrderRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<ServicePartOrder> Search(ServicePartOrderSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<ServicePartOrder> Result;
            try
            {
                if (param.SearchType == "H")
                {
                    dynamic args = new
                    {
                        param.SUPPLIER_CD,
                        param.SUB_SUPPLIER_CD,
                        param.DOCK_CD,
                        param.ORDER_TYPE,
                        param.MANIFEST_NO,
                        param.ORDER_DT_FR,
                        param.ORDER_DT_TO,
                        param.RECEIVED_DT_FR,
                        param.RECEIVED_DT_TO,
                        param.PO_NO,
                        param.STATUS,
                        param.COMPANY_CD,
                        param.REMAIN_ORDER,
                        RowStart = rowStart,
                        RowEnd = rowEnd

                    };

                    Result = db.Fetch<ServicePartOrder>("Ordering/ServicePartOrder/SearchHeader", args);
                }
                else if (param.SearchType == "D")
                {
                    dynamic args = new
                    {
                        param.SUPPLIER_CD,
                        param.SUB_SUPPLIER_CD,
                        param.DOCK_CD,
                        param.ORDER_TYPE,
                        param.MANIFEST_NO,
                        param.PART_NO,
                        param.ORDER_DT_FR,
                        param.ORDER_DT_TO,
                        param.RECEIVED_DT_FR,
                        param.RECEIVED_DT_TO,
                        param.PO_NO,
                        param.COMPANY_CD,
                        param.REMAIN_ORDER,
                        RowStart = rowStart,
                        RowEnd = rowEnd
                    };

                    Result = db.Fetch<ServicePartOrder>("Ordering/ServicePartOrder/SearchDetail", args);
                }
                else
                {
                    Result = new List<ServicePartOrder>();
                }
            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public int Count(ServicePartOrderSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                if (param.SearchType == "H")
                {
                    result = db.SingleOrDefault<int>("Ordering/ServicePartOrder/CountHeader",
                   new
                   {
                       param.SUPPLIER_CD,
                       param.SUB_SUPPLIER_CD,
                       param.DOCK_CD,
                       param.ORDER_TYPE,
                       param.MANIFEST_NO,
                       param.ORDER_DT_FR,
                       param.ORDER_DT_TO,
                       param.RECEIVED_DT_FR,
                       param.RECEIVED_DT_TO,
                       param.PO_NO,
                       param.COMPANY_CD,
                       param.STATUS,
                       param.REMAIN_ORDER
                   });
                }
                else if (param.SearchType == "D")
                {
                    result = db.SingleOrDefault<int>("Ordering/ServicePartOrder/CountDetail",
                   new
                   {
                       param.SUPPLIER_CD,
                       param.SUB_SUPPLIER_CD,
                       param.DOCK_CD,
                       param.ORDER_TYPE,
                       param.MANIFEST_NO,
                       param.PART_NO,
                       param.ORDER_DT_FR,
                       param.ORDER_DT_TO,
                       param.RECEIVED_DT_FR,
                       param.RECEIVED_DT_TO,
                       param.COMPANY_CD,
                       param.PO_NO,
                       param.REMAIN_ORDER
                   });
                }
                else
                {
                    result = 0;
                }
            }
            finally
            {
                db.Close();
            }
            return result;
        }

        public IEnumerable<ServicePartOrder> Download(string ManifestNo)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IEnumerable<ServicePartOrder> Result;
            try
            {
                Result = db.Query<ServicePartOrder>("Ordering/ServicePartOrder/DownloadTxt", new { ManifestNo });
            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public IEnumerable<SPEXDailyOrderRAWData> DownloadSPEXDailyOrderRAWData(string ManifestNo, string OrderDate,
            string SuppCd, string SuppPlantCd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IEnumerable<SPEXDailyOrderRAWData> Result;
            try
            {
                Result = db.Fetch<SPEXDailyOrderRAWData>("Ordering/ServicePartOrder/GetTXTRawSPEX",
                    new { ManifestNo, OrderDate, SuppCd, SuppPlantCd });
            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public string IsOrderDateInRange(ServicePartOrderSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("Ordering/ServicePartOrder/IsOrderDateInRange",
                new
                {
                    param.ORDER_DT_FR
                    ,
                    param.ORDER_DT_TO
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public string IsReceiveDateInRange(ServicePartOrderSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("Ordering/ServicePartOrder/IsReceiveDateInRange",
                new
                {
                    param.RECEIVED_DT_FR
                    ,
                    param.RECEIVED_DT_TO
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }


    }
}