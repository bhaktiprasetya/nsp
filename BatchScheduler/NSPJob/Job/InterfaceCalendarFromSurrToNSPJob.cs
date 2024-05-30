using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Dapper;
using NSPJob.Models.InterfaceCalendarFromSurrToNSP;

namespace NSPJob.Job
{
    public class InterfaceCalendarFromSurrToNSPJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "CM01";
        private string ModuleId = "CM";
        private string ProcessName = "Interface Master Calendar from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        public InterfaceCalendarFromSurrToNSPJob(IConfiguration configuration)
        {
            _configuration = configuration;
            rscConnString = _configuration.GetConnectionString("NSP");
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
                processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);
                Log.Info(context, "Process Id : " + processId.ToString());
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Interface Calendar from Surrounding to NSP" }, "Start log", UserId);

                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceCalendarFromSurrToNSPJob/GetMasterCalendarSurr.sql"));
                string[] columns = "CALENDAR_CD,YEAR,MONTH,CALENDAR_COMMENT,OPERATION_DT_CD_DAY1,OPERATION_DT_CD_DAY2,OPERATION_DT_CD_DAY3,OPERATION_DT_CD_DAY4,OPERATION_DT_CD_DAY5,OPERATION_DT_CD_DAY6,OPERATION_DT_CD_DAY7,OPERATION_DT_CD_DAY8,OPERATION_DT_CD_DAY9,OPERATION_DT_CD_DAY10,OPERATION_DT_CD_DAY11,OPERATION_DT_CD_DAY12,OPERATION_DT_CD_DAY13,OPERATION_DT_CD_DAY14,OPERATION_DT_CD_DAY15,OPERATION_DT_CD_DAY16,OPERATION_DT_CD_DAY17,OPERATION_DT_CD_DAY18,OPERATION_DT_CD_DAY19,OPERATION_DT_CD_DAY20,OPERATION_DT_CD_DAY21,OPERATION_DT_CD_DAY22,OPERATION_DT_CD_DAY23,OPERATION_DT_CD_DAY24,OPERATION_DT_CD_DAY25,OPERATION_DT_CD_DAY26,OPERATION_DT_CD_DAY27,OPERATION_DT_CD_DAY28,OPERATION_DT_CD_DAY29,OPERATION_DT_CD_DAY30,OPERATION_DT_CD_DAY31,CONFIRMATION_COMPLETION_FLAG,REGISTRANT_ID,UPDATE_JOB_ID,UPDATE_OPERATOR_ID,INTF_UPDATE_DT,CREATE_DT,CREATE_BY,UPDATE_DT,UPDATE_BY".Split(",");
                IList<KeyValuePair<string, string>> columnMap = new List<KeyValuePair<string, string>>();

                foreach (string column in columns)
                {
                    columnMap.Add(new KeyValuePair<string, string>(column, column));
                }

                SqlConnection sqlConnection = null;
                SqlTransaction sqlTransaction = null;

                try
                {
                    sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    sqlConnection.Open();
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Delete and recreate TEMP_TB_H0131_CALENDAR if exist" }, "Get TEMP_TB_H0131_CALENDAR in NSP", UserId);
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceCalendarFromSurrToNSPJob/CreateMasterCalendarTempTable.sql"));

                    SqlCommand command = new SqlCommand(sql, sqlConnection);
                    command.ExecuteNonQuery();

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully create TEMP_TB_H0131_CALENDAR" }, "Create TEMP_TB_H0131_CALENDAR in NSP", UserId);

                    sqlTransaction = sqlConnection.BeginTransaction();
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Get data Calendar from Surrounding" }, "Data Calendar in Surrounding", UserId);
                    IEnumerable<DataTable> dts = GetData(sqlStr, "#TEMP_H0131_CALENDAR", columns);
                    

                    foreach (DataTable tbl in dts)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Get {tbl.Rows.Count} records Calendar from Surrounding" }, "Get Master Calendar", UserId);//3a
                        WriteChunkData(sqlConnection, sqlTransaction, tbl, "#TEMP_H0131_CALENDAR", columnMap);
                    }
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Inserted data records to TEMP_TB_H0131_CALENDAR in NSP" }, "Insert TEMP_TB_H0131_CALENDAR in NSP", UserId);

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Check length validation on TB_H0131_CALENDAR" }, "Basic validation", UserId);
                    //do checkvalidation
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Succesfully passed check length validation on TB_H0131_CALENDAR" }, "Basic validation", UserId);

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Inserting data records to TB_H0131_CALENDAR in NSP" }, "Insert data Calendar to NSP", UserId);

                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceCalendarFromSurrToNSPJob/InsertCalendar.sql"));//4
                    sqlConnection.Execute(sqlStr, transaction: sqlTransaction);

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Inserted data records to TB_H0131_CALENDAR in NSP" }, "Insert TB_H0131_CALENDAR in NSP", UserId);

                    sqlTransaction.Commit();
                }
                catch (Exception e)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);//3b

                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback Process", UserId);
                        sqlTransaction.Rollback();
                    }

                    isJobSuccess = false;
                }
                finally
                {
                    if (sqlConnection != null)
                    {
                        sqlConnection.Close();
                        sqlConnection.Dispose();
                    }
                }



                if (ErrorFlag == 0)
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { ProcessName }, "End Process", UserId);
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "0");
                }
                else
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
                }
            }
            catch (Exception e)
            {
                isJobSuccess = false;
                Log.Info(context, "ERROR CATCH :" + e.Message);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
            }
        }

        public IEnumerable<DataTable> GetData(string sql, string table, string[] columns)
        {
            bool firstLineOfChunk = true;
            int chunkRowCount = 0;
            DataTable chunkDataTable = null;

            using (IDbConnection connection = new OracleConnection(_configuration.GetConnectionString("DPV")))
            {
                connection.Open();
                try
                {
                    var data = connection.Query(sql, buffered: false);

                    foreach (var row in data)
                    {
                        IDictionary<string, object> rowDict = (IDictionary<string, object>)row;

                        /*foreach (var kv in rowDict)
                        {
                            Console.WriteLine($"{kv.Key}: {kv.Value}");
                        }
                        Console.WriteLine(rowDict.ToString());
                        break;*/

                        if (firstLineOfChunk)
                        {
                            firstLineOfChunk = false;
                            chunkDataTable = CreateEmptyDataTable(columns, table);
                        }

                        AddRow(chunkDataTable, columns, row);
                        chunkRowCount++;

                        if (chunkRowCount == _chunkRowLimit)
                        {
                            firstLineOfChunk = true;
                            chunkRowCount = 0;
                            yield return chunkDataTable;
                            chunkDataTable = null;
                        }
                    }

                    Console.WriteLine(data);
                }
                finally
                {
                    connection.Close();
                }
            }

            //return last set of data which less then chunk size
            if (null != chunkDataTable)
                yield return chunkDataTable;
        }

        private DataTable CreateEmptyDataTable(string[] columnList, string table)
        {

            var dataTable = new DataTable(table);
            dataTable.Columns.AddRange(columnList.Select(v => new DataColumn(v)).ToArray());
            return dataTable;
        }

        private void AddRow(DataTable dataTable, string[] columnList, IDictionary<string, object> data)
        {
            DataRow newRow = dataTable.NewRow();
            for (int columnIndex = 0; columnIndex < columnList.Length; columnIndex++)
            {
                newRow[columnList[columnIndex]] = data[columnList[columnIndex]];
            }
            dataTable.Rows.Add(newRow);
        }

        public void WriteChunkData(SqlConnection connection, SqlTransaction transaction, DataTable table, string distinationTable, IList<KeyValuePair<string, string>> mapList)
        {
            using (var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, transaction))
            {
                bulkCopy.BatchSize = _chunkRowLimit;
                bulkCopy.BulkCopyTimeout = 0;//unlimited
                bulkCopy.DestinationTableName = distinationTable;
                foreach (KeyValuePair<string, string> map in mapList)
                {
                    bulkCopy.ColumnMappings.Add(map.Key, map.Value);
                }
                bulkCopy.WriteToServer(table, DataRowState.Added);
            }
        }

    }
}
