using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using Dapper;
using NSPJob.Models.DBArchivingAndPurging;

namespace NSPJob.Job
{
    public class DBArchivingAndPurgingJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "CO01";
        private string ModuleId = "CO";
        private string ProcessName = "DB Archiving and Purging";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        public DBArchivingAndPurgingJob(IConfiguration configuration)
        {
            _configuration = configuration;
            rscConnString = _configuration.GetConnectionString("nsp");
        }

        [SkipConcurrentExecution(5)]
        [SkipWhenPreviousJobIsRunning]
        public void Execute(PerformContext context)
        {
            Log.Info(context, "Worker running at:" + DateTimeOffset.Now);//# context.WriteLine("Worker running at:" + DateTimeOffset.Now);
            #region Do Stuff
            isJobSuccess = true;
            JobType = context.GetJobData<String>("JobType");
            try
            {              
               Task task = ProcessData(context);
               task.Wait();
            }
            catch (Exception ex)
            {
                Log.Error(context, ex, "Error occured while execute sp!");
                isJobSuccess = false;

            }

            #endregion

            Log.Info(context, "Worker ended for SP: " + DateTimeOffset.Now);
            if (!isJobSuccess)
            {
                throw new JobFailedException("Job Failed");
            }
        }


        protected async Task ProcessData(PerformContext context)
        {
            int processId = 0;

            try
            {
                processId = WriteLogHeader(context);

                Log.Info(context, "Process Id : " + processId.ToString());
               

                Log.Info(context, "Step 1.Start Log");
                //CSTDDBLogUtil.CreateLogDetail(con, processId, "MRSCSTD006I", new String[] { reportBatchName }, "Start Process", UserId);
                //Step 2 Loc
                Log.Info(context, "Step 2.a insert info log");
                Log.Info(context, "Step 2.b get batch parameter");
                WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get Batch Parameter Process" }, "Get Batch Parameter", UserId);

                WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { ProcessName }, ProcessName, UserId);

                
                

                if (JobType == "DB_ARCHIVING" || JobType == "DB_PURGING")
                {
                    WriteLogDetail(context, processId, "MNSPSTD002I", new String[] {"Checking Active Flag" }, ProcessName, UserId);

                    SystemMaster sys = GetSystemMaster("ARCHIVE_PURGE_FLAG", JobType);
                    if (sys != null && sys.SYSTEM_VALUE == "1")
                    {

                        if (ErrorFlag == 0)
                        {
                            Log.Info(context, "Step 4.b read configuration data");
                            WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Checking Config Master Data" }, "Check Configuration", UserId);

                            var CountConfig = GetConfigCount(JobType);
                            if (CountConfig == 0)
                            {
                                ErrorFlag = 1;
                                ErrorMessage = "ERROR : Count Config is " + CountConfig.ToString();
                                Log.Info(context, ErrorMessage);
                                WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Config master data does not exist" }, "Check Configuration", UserId);
                            }

                        }

                        if (ErrorFlag == 0)
                        {
                            Log.Info(context, "Step 5.a check concurrent process");
                            WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Check Concurrent" }, "Check Concurrent", UserId);

                            int GetConcurrent = GetConcurrentCount(JobType);
                            if (GetConcurrent > 0)
                            {
                                ErrorFlag = 1;
                                ErrorMessage = "ERROR : Concurrent checking " + GetConcurrent.ToString();
                                Log.Info(context, ErrorMessage);
                                WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Concurrent process is found for Process Name " + JobType }, "Check Concurrent", UserId);

                            }
                        }

                        if (ErrorFlag == 0)
                        {
                            Log.Info(context, "Step 6. call SP DB Archiving/DB Purging");
                            WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Data Purging/Archiving" }, "Main", UserId);

                            var DataArchive = ProcessDBArchivingPurging(context, processId);
                            if (DataArchive != "SUCCESS")
                            {
                                ErrorFlag = 1;
                            }

                        }
                    } 
                    else
                    {
                        //Job is not active
                        //ErrorFlag = 1;
                        ErrorMessage = "Job is not Active";
                        Log.Info(context, ErrorMessage);
                        WriteLogDetail(context, processId, "MNSPSTD013I", new string[] { "Job Is not Active" }, ProcessName, UserId);
                    }
                } 
                
                else
                {
                    ErrorFlag = 1;
                    ErrorMessage = "Invalid Job Type";
                    Log.Info(context, ErrorMessage);
                    WriteLogDetail(context, processId, "MNSPSTD012E", new string[] { "Job Parameter", "DB_ARCHIVING or DB_PURGING" }, ProcessName, UserId);
                }

                if (ErrorFlag == 0)
                {
                   
                    WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { ProcessName }, "End Process", UserId);
                    WriteLogFinish(context, processId, "0");
                }
                else
                {

                    WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                    WriteLogFinish(context, processId, "2");
                }

               

            }
            catch (Exception e)
            {
                //step 16 Release Lock
                Log.Info(context, "Step 16. Release Lock");
                WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Delete data from lock table" }, "Release Lock", UserId);

                Log.Info(context, "ERROR CATCH :" + e.Message);
                WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message}, "Error Catch", UserId);
                WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                WriteLogFinish(context, processId, "2");
            }
            

        }

        private string ProcessDBArchivingPurging(PerformContext context,  int processId)
        {
            string result = "";
            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    Log.Info(context, $"{ProcessName}: Archiving process is started");
                    var p = new DynamicParameters();
                    /* p.Add("@RET", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                     p.Add("@PROCESS_ID", processId);
                     p.Add("@USER_ID", UserId);
                     connection.Execute("dbo.Sp_CO01_ProcessDbArchiving", p, commandType: CommandType.StoredProcedure, commandTimeout: 86400);
                     */
                    result = connection.QuerySingle<string>(JobType == "DB_ARCHIVING" ? "EXEC dbo.Sp_CO01_ProcessDbArchiving @ProcessId, @UserId" : "EXEC dbo.Sp_CO01_ProcessDbPurging @ProcessId, @UserId", new { ProcessId = processId, UserId = UserId }, commandTimeout: 86400);
                    connection.Close();
                    connection.Dispose();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error occured while creating Log Header!");
                    connection.Close();
                    connection.Dispose();
                    throw ex;
                }

            }

            return result;
        }

        
        private int WriteLogHeader(PerformContext context)
        {
            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    Log.Info(context, $"{ProcessName} process is started");
                    var p = new DynamicParameters();
                    p.Add("@RET", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    p.Add("@PROCESS_ID", DbType.Int32, direction: ParameterDirection.Output);
                    p.Add("@FUNCTION_ID", FunctionId);
                    p.Add("@MODULE_ID", ModuleId);
                    p.Add("@PROCESS_STS", "4");
                    p.Add("@USER_ID", UserId);
                    p.Add("@READ_FLAG", null);
                    p.Add("@REMARK", null);
                    connection.Execute("dbo.Sp_Common_LogWriteHeader", p, commandType: CommandType.StoredProcedure);
                    var b = p.Get<Int32>("@PROCESS_ID");
                    connection.Close();
                    connection.Dispose();
                    return b;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error occured while creating Log Header!");
                    connection.Close();
                    connection.Dispose();
                    throw ex;
                }

            }
        }

        private int WriteLogFinish(PerformContext context, Int32 processId, string processStatus)
        {
            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    Log.Info(context, $"{ProcessName} process is finished");
                    var p = new DynamicParameters();
                    p.Add("@RET", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    p.Add("@PROCESS_ID", processId);
                    p.Add("@USER_ID", UserId);
                    p.Add("@@PROCESS_NAME", ProcessName);

                    p.Add("@PROCESS_STS", processStatus);
                    p.Add("@NR_ERR", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    connection.Execute("dbo.Sp_Common_LogWriteFinish", p, commandType: CommandType.StoredProcedure);
                    var b = p.Get<Int32>("@RET");
                    connection.Close();
                    connection.Dispose();
                    return b;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error occured while creating Log Header!");
                    connection.Close();
                    connection.Dispose();
                    throw ex;
                }

            }
        }

        private int WriteLogDetail(PerformContext context, Int32 processId, string messageId, string[] messageParameters, string logLocation, string UserId)
        {
            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    string msgText = GetMessage(connection, messageId, messageParameters);

                    Log.Info(context, $"{messageId}: {msgText}");
                    var p = new DynamicParameters();
                    p.Add("@RET", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    p.Add("@PROCESS_ID", processId);
                    p.Add("@USER_ID", UserId);
                    p.Add("@ERR_LOC", logLocation);
                    p.Add("@MSG_ID", messageId);
                    p.Add("@MSG_TEXT", msgText);
                    p.Add("@NR_ERR", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    connection.Execute("dbo.Sp_Common_LogWriteDetail", p, commandType: CommandType.StoredProcedure);
                    var b = p.Get<Int32>("@RET");
                    connection.Close();
                    connection.Dispose();
                    return b;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error occured while creating Log Header!");
                    connection.Close();
                    connection.Dispose();
                    throw ex;
                }

            }
        }

        private SystemMaster GetSystemMaster(string systemType, string systemCd)
        {
            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    SystemMaster sys = connection.QueryFirstOrDefault<SystemMaster>("SELECT * FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = @type and SYSTEM_CD = @code", new { type = systemType, code = systemCd });
                    return sys;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error occured while getting system master");
                    isJobSuccess = false;
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
                return null;
            }
        }

        private int GetConfigCount(string JobType)
        {
            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    int cnt = connection.QuerySingle<int>("SELECT COUNT(*) As ResultId FROM TB_M_DB_ARCHIVE_PURGE_CONFIG WHERE PROCESS_NM = @Type", new { Type = JobType});
                    return cnt;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error occured while getting Config");
                    isJobSuccess = false;
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
                return 0;
            }
        }

        private int GetConcurrentCount(string JobType)
        {
            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    int cnt = connection.QuerySingle<int>("SELECT COUNT(*) As ResultId FROM TB_M_DB_ARCHIVE_PURGE_CONFIG WHERE PROCESS_NM = @Type AND LAST_PROCESS_STS = 1", new { Type = JobType });
                    return cnt;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error occured while getting Concurrent");
                    isJobSuccess = false;
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
                return 0;
            }
        }

        
        
        private String GetMessage(IDbConnection conn, String msgId, String[] msgParameters)
        {

            Message dt = conn.QueryFirstOrDefault<Message>("SELECT A.MSG_TEXT FROM TB_M_MESSAGE A WHERE A.MSG_ID = @msgId", new { msgId = msgId });
            if (dt != null)
            {
                String message = msgId + " : " + dt.MSG_TEXT;
                return ReplaceMessageParameters(message, msgParameters);
            }
            return null;

        }

        private String ReplaceMessageParameters(String message, String[] messageParameters)
        {
            if (messageParameters != null && messageParameters.Length > 0)
            {
                for (int i = 0; i < messageParameters.Length; i++)
                {
                    message = message.Replace("{" + i + "}", messageParameters[i]);
                }
            }
            return message;
        }

    }
}
