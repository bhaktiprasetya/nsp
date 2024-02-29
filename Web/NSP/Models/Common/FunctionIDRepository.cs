using System;
using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common
{
    public class FunctionIDRepository
    {
        #region Singleton
        private static readonly FunctionIDRepository instance = new FunctionIDRepository();
        static FunctionIDRepository()
        {

        }
        private FunctionIDRepository()
        {

        }
        public static FunctionIDRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion
        public string GetFunctionID(FunctionID param, string SID)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string result;
            try
            {
                result = db.SingleOrDefault<string>("Common/LogMonitoring/SearchFunctionID",
                   new
                   {
                       SID = SID
                   });
            }
            finally
            {
                db.Close();
            }

            return result;
        }

        public int GetLockedProcessId(string funcId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Common/LogMonitoring/GetLockedProcessId",
                   new
                   {
                       FuncId = funcId
                   });
            }
            finally
            {
                db.Close();
            }

            return result;
        }

        public IList<FunctionID> GetListFunction()
        {
            IDBContext db = DatabaseManager.Instance.GetContext("SecurityCenter");
            IList<FunctionID> Result;
            try
            {
                dynamic args = new
                {
                 
                };

                Result = db.Fetch<FunctionID>("Common/FunctionId/GetListFunction", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

        public bool CheckValidUrl(string Referer)
        {
            if (!String.IsNullOrEmpty(Referer))
            {
                IList<FunctionID> ListFunction = FunctionIDRepository.Instance.GetListFunction();
                bool IsValidReferer = false;
 
                for (int i = 0; i < ListFunction.Count; i++)
                {
                    if (Referer.Contains(ListFunction[i].URL))
                    {
                        IsValidReferer = true;
                        i = ListFunction.Count;
                    }
                }


                if (IsValidReferer == false ) // handle reffere after add OTP Login
                {
                    int length = Referer.Length;
                    int count = 0;
                    for (int n = length - 1; n >= 0; n--)
                    {
                        if (Referer[n] == '/')
                            count++;
                    }
                    if (count == 3)
                    {
                        IsValidReferer = true;
                    }
                }


                IsValidReferer = true;// set always valid
                return IsValidReferer;

            }
            else
            {
                return true;
            }
        }
    }
}