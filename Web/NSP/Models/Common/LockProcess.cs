using System;
using System.Collections.Generic;
using Toyota.Common.Credential;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common
{
    public class LockProcess
    {
        #region Singleton
        private static readonly LockProcess instance = new LockProcess();
        static LockProcess()
        {

        }
        private LockProcess()
        {

        }
        public static LockProcess Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion
        public string CheckLock(string function, string lockReff)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string result;
            try
            {
                result = db.SingleOrDefault<string>("Common/Transaction/GetLock",
                   new
                   {
                       FUNCTION_ID = function,
                       LOCK_REFF = lockReff
                   });
            }
            finally
            {
                db.Close();
            }

            return result;
        }

        public string RegisterLock(string function, string userid, string lock_reff)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string result;
            try
            {
                result = db.SingleOrDefault<string>("Common/Transaction/AddLock",
                   new
                   {
                       FUNCTION_ID = function,
                       LOCK_REFF = lock_reff,
                       USERNAME = userid
                   });
            }
            finally
            {
                db.Close();
            }

            return result;
        }

        public string ReleaseLock(string function, string lockReff)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string result;
            try
            {
                result = db.SingleOrDefault<string>("Common/Transaction/ReleaseLock",
                   new
                   {
                       FUNCTION_ID = function,
                       LOCK_REFF = lockReff,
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