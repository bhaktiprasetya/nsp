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
            if (String.IsNullOrEmpty(Referer))
                return true;

            IList<FunctionID> ListFunction = FunctionIDRepository.Instance.GetListFunction();

            if (IsUrlInFunctionList(Referer, ListFunction))
                return true;

            // handle referer after add OTP Login
            if (IsOtpLoginUrl(Referer))
                return true;

            return false;
        }

        private bool IsUrlInFunctionList(string referer, IList<FunctionID> functionList)
        {
            foreach (var function in functionList)
            {
                if (referer.Contains(function.URL))
                    return true;
            }
            return false;
        }

        private bool IsOtpLoginUrl(string referer)
        {
            int slashCount = 0;
            for (int i = referer.Length - 1; i >= 0; i--)
            {
                if (referer[i] == '/')
                    slashCount++;
            }
            return slashCount == 3;
        }
    }
}