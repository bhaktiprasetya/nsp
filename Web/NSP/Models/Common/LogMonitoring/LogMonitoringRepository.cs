using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common.LogMonitoring
{
    public class LogMonitoringRepository
    {
        #region Singleton
        private static readonly LogMonitoringRepository instance = new LogMonitoringRepository();
        static LogMonitoringRepository()
        {

        }
        private LogMonitoringRepository()
        {

        }
        public static LogMonitoringRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<LogHeader> SearchLogHeader(LogHeader param, long rowStart, long rowEnd, string type = "")
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<LogHeader> Result;
            try
            {
                dynamic args = new
                {
                    param.logDateFrom,
                    param.logDateTo,
                    param.processId,
                    param.moduleId,
                    param.functionId,
                    param.processSts,
                    param.userId,
                    RowStart = rowStart,
                    RowEnd = rowEnd,
                    Type = type
                };

                Result = db.Fetch<LogHeader>("Common/LogMonitoring/SearchHeader", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

        public IList<LogHeader> SearchLogHeaderSingle(LogHeader param, long rowStart, long rowEnd, string type = "")
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<LogHeader> Result;
            try
            {
                dynamic args = new
                {
                    param.logDateFrom,
                    param.logDateTo,
                    param.processId,
                    param.moduleId,
                    param.functionId,
                    param.processSts,
                    param.userId,
                    RowStart = rowStart,
                    RowEnd = rowEnd,
                    Type = type
                };

                Result = db.Fetch<LogHeader>("Common/LogMonitoring/SearchHeaderSingle", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

        public int CountLogHeader(LogHeader param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Common/LogMonitoring/SearchHeaderCount",
                   new
                   {
                       param.logDateFrom,
                       param.logDateTo,
                       param.processId,
                       param.moduleId,
                       param.functionId,
                       param.processSts,
                       param.userId
                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }

        public string GetStatusLog(LogHeader param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string result;
            try
            {
                result = db.SingleOrDefault<string>("Common/LogMonitoring/GetStatusLog",
                   new
                   {
                       PROCESS_ID = param.processId
                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }

        public IList<LogDetail> SearchLogDetail(LogDetail param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                param.processId,
                param.msgType,
                RowStart = rowStart,
                RowEnd = rowEnd
            };

            IList<LogDetail> Result = db.Fetch<LogDetail>("Common/LogMonitoring/SearchDetail", args);
            db.Close();
            return Result;
        }

        public int CountLogDetail(LogDetail param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Common/LogMonitoring/SearchDetailCount",
                   new
                   {
                       param.processId,
                       param.msgType
                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }

        public int StartLog(string FunctionId, string ModuleId, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Common/LogMonitoring/StartLog",
                   new
                   {
                       FUNCTION_ID = FunctionId,
                       MODULE_ID = ModuleId,
                       USER_ID = UserId,
                       READ_FLAG = "",
                       REMARK = ""
                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }

        public int WriteLog(string ProcessId, string UserId, string MessageId, string MessageText, string ErrorLoc)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Common/LogMonitoring/WriteLog",
                   new
                   {
                       PROCESS_ID = ProcessId,
                       USER_ID = UserId,
                       MSG_ID = MessageId,
                       MSG_TEXT = MessageText,
                       ERR_LOC = ErrorLoc
                   });
            }
            finally
            {
                db.Close();
            }


            return result;
        }

        public int FinishLog(string ProcessId, string UserId, string ProcessName, string ProcessStatus)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                return db.SingleOrDefault<int>("Common/LogMonitoring/FinishLog", new
                {
                    PROCESS_ID = ProcessId,
                    USER_ID = UserId,
                    PROCESS_NAME = ProcessName,
                    PROCESS_STS = ProcessStatus
                });
            }
            finally
            {
                db.Close();
            }
        }

        public long GetProcessId()
        {
            IDBContext db = DatabaseManager.Instance.GetContext();

            long result;
            try
            {
                result = db.SingleOrDefault<long>("Common/LogMonitoring/GetProcessId", new { });
            }
            finally
            {
                db.Close();
            }

            return result;
        }


        public int InsertLogHeader(string FunctionId, string ModuleId, string UserId, int ProcessId, string ReadFlag, string Remark)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                result = db.SingleOrDefault<int>("Common/LogMonitoring/InsertLogHeader",
                   new
                   {
                       FUNCTION_ID = FunctionId,
                       MODULE_ID = ModuleId,
                       USER_ID = UserId,
                       PROCESS_ID = ProcessId,
                       READ_FLAG = ReadFlag,
                       REMARK = Remark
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
