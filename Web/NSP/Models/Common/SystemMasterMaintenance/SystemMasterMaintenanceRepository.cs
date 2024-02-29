using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NSP.Common;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common.SystemMasterMaintenance
{
    public class SystemMasterMaintenanceRepository
    {
        #region Singleton
        private static readonly SystemMasterMaintenanceRepository instance = new SystemMasterMaintenanceRepository();
        static SystemMasterMaintenanceRepository()
        {

        }
        private SystemMasterMaintenanceRepository()
        {

        }
        public static SystemMasterMaintenanceRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<SystemMasterMaintenance> Search(SystemMasterMaintenance param, long rowStart, long pageSize)
        {


            IDBContext db = DatabaseManager.Instance.GetContext(Constant.DBContextSurrounding);
            IList<SystemMasterMaintenance> Result;

            try
            {
                dynamic args = new
                {
                    param.SYSTEM_CD,
                    param.SYSTEM_TYPE,                  
                    RowStart = rowStart,
                    PageSize = pageSize
                    
                };

                Result = db.Fetch<SystemMasterMaintenance>("Common/SystemMasterMaintenance/Search", args);
            }
            finally
            {
                db.Close();
            }

            return Result;

        }

        
        public int Count(SystemMasterMaintenance param)
        {

            IDBContext db = DatabaseManager.Instance.GetContext(Constant.DBContextSurrounding);


            
            int result;

            

            try
            {
                result = db.SingleOrDefault<int>("Common/SystemMasterMaintenance/Count",
                   new
                   {
                       param.SYSTEM_CD,
                       param.SYSTEM_TYPE,
                       
                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }
    }
}