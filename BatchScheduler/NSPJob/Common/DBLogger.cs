using Dapper;
using Hangfire.Server;
using NSPJob.Models.DBArchivingAndPurging;
using System.Data.SqlClient;
using System.Data;
using System.Reflection;
using NSPJob.Util;

namespace NSPJob.Common
{
    public class DBLogger
    {

        public DBLogger(IConfiguration _configuration)
        {

        }

        public static int WriteLogHeader(PerformContext context, string ModuleId, string FunctionId, string UserId)
        {
            using (IDbConnection connection = new SqlConnection(ConfigurationHelper.config.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    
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
                    Log.Error(context, ex, "Error occured while creating Log Header!");
                    connection.Close();
                    connection.Dispose();
                    throw ex;
                }

            }
        }

        public static int WriteLogFinish(PerformContext context, Int32 processId, string UserId, string ProcessName, string ProcessStatus)
        {
            using (IDbConnection connection = new SqlConnection(ConfigurationHelper.config.GetConnectionString("nsp")))
            {
                connection.Open();
                try
                {
                    var p = new DynamicParameters();
                    p.Add("@RET", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    p.Add("@PROCESS_ID", processId);
                    p.Add("@USER_ID", UserId);
                    p.Add("@@PROCESS_NAME", ProcessName);

                    p.Add("@PROCESS_STS", ProcessStatus);
                    p.Add("@NR_ERR", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    connection.Execute("dbo.Sp_Common_LogWriteFinish", p, commandType: CommandType.StoredProcedure);
                    var b = p.Get<Int32>("@RET");
                    connection.Close();
                    connection.Dispose();
                    return b;
                }
                catch (Exception ex)
                {
                    Log.Error(context, ex, "Error occured while creating Log Header!");
                    connection.Close();
                    connection.Dispose();
                    throw ex;
                }

            }
        }

        public static int WriteLogDetail(PerformContext context, Int32 processId, string messageId, string[] messageParameters, string logLocation, string UserId)
        {
            using (IDbConnection connection = new SqlConnection(ConfigurationHelper.config.GetConnectionString("nsp")))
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

        

        


        private static string GetMessage(IDbConnection conn, String msgId, String[] msgParameters)
        {

            Message dt = conn.QueryFirstOrDefault<Message>("SELECT A.MSG_TEXT FROM TB_M_MESSAGE A WHERE A.MSG_ID = @msgId", new { msgId = msgId });
            if (dt != null)
            {
                String message = msgId + " : " + dt.MSG_TEXT;
                return ReplaceMessageParameters(message, msgParameters);
            }
            return null;

        }

        private static string ReplaceMessageParameters(String message, String[] messageParameters)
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
