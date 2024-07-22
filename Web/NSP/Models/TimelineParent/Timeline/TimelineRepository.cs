using NPOI.SS.Formula.Functions;
using NSP.Models.ASN.DeliveryNoteASNInquiry;
using NSP.Models.Master.SubSupplierMaintenance;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Toyota.Common.Credential;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;


namespace NSP.Models.TimelineParent.Timeline
{
    public class TimelineRepository
    {
        private static readonly TimelineRepository instance = new TimelineRepository();

        static TimelineRepository()
        {
        }

        public static TimelineRepository Instance
        {
            get { return instance; }
        }

        public TimelineData Search(TimelineSearch param) {
            var data = new TimelineData();
            int dataType = 0;
            int.TryParse(param.DATA_TYPE, out dataType);

            if (dataType == 0)
            {
                data.OrderAssignment = SearchOrderAssignment(param);
                data.Driver = new List<TimelineDriver>(); 
            }
            else
            {
                data.Driver = SearchDriver(param);
                data.OrderAssignment = new List<TimelineOrderAssignment>() { };
            }
            return data;
        }

        public IList<TimelineOrderAssignment> SearchOrderAssignment(TimelineSearch param) 
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<TimelineOrderAssignment> Result;
            
            try
            {
                Result = db.Fetch<TimelineOrderAssignment>("TimelineParent/Timeline/SearchOrderAssignment",
                    new { 
                        page=param.CurrentPage, 
                        param.RowsPerPage, 
                        SUP=param.SUPPLIER_CD?? param.COMPANY_CD, 
                        RTE=param.ROUTE_CD??"",
                        DFR=param.DATE_FROM??"", 
                        DTO=param.DATE_TO??"",
                        param.TL_TYPE} );
            }
            finally
            {
                db.Close();
            }
            return Result;

        }

        public IList<TimelineDriver> SearchDriver(TimelineSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<TimelineDriver> Result;
            try
            {
                Result = db.Fetch<TimelineDriver>("TimelineParent/Timeline/SearchDriver", new
                {
                    page = param.CurrentPage,
                    param.RowsPerPage,
                    SUP = param.SUPPLIER_CD ?? param.COMPANY_CD,
                    RTE = param.ROUTE_CD ?? "",
                    DFR = param.DATE_FROM??"",
                    DTO = param.DATE_TO??"",
                    param.TL_TYPE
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