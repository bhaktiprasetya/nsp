using System;
using System.Collections.Generic;
using System.Linq;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common
{
    public class LoginRepository
    {
        #region Singleton
        private static readonly LoginRepository instance = new LoginRepository();
        static LoginRepository()
        {

        }
        private LoginRepository()
        {

        }
        public static LoginRepository Instance
        {
            get
            {
                return instance;
            }
        }

        #endregion


        public int CheckLockLogin(string ProcessId, string Username, int LockTimeLogin, int MaxTimeLogin)
        {
            int CountData = 0;

            try
            {
                IDBContext db = DatabaseManager.Instance.GetContext();

                CountData = db.SingleOrDefault<int>("Common/Login/CheckLockLogin",
                   new
                   {
                       PROCESS_ID = ProcessId,
                       USER_ID = Username,
                       LOCK_TIME_LOGIN = LockTimeLogin, 
                       MAX_TIME_LOGIN = MaxTimeLogin
                   });
            }
            catch (System.Exception ex)
            {
                throw ex.InnerException;
            }

            return CountData;

        }

        public void ReleaseLockLogin(string Username)
        {

            try
            {
                IDBContext db = DatabaseManager.Instance.GetContext();

                string result = db.SingleOrDefault<string>("Common/Login/ReleaseLockLogin",
                   new
                   {
                       USER_ID = Username
                   });
            }
            catch (System.Exception ex)
            {
                throw ex.InnerException;
            }

        }


    }
}