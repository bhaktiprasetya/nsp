using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Dapper;

namespace NSPJob.Job
{
    public class InterfaceForecastFromSurroundingToNSPJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "FR01";
        private string ModuleId = "FR";
        private string ProcessName = "Interface Forecast from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;
        int rowData = 0;
        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        public InterfaceForecastFromSurroundingToNSPJob(IConfiguration configuration)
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
                processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);//1
                Log.Info(context, "Process Id : " + processId.ToString());
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD001I", new String[] { "Interface Forecast from Surrounding to NSP" }, "Start Log", UserId);//1
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Check Data From NSP" }, "Check Data From NSP", UserId);//1
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Truncate Data Exist From NSP" }, "Truncate All Data", UserId);//1
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get Data Forecast and Katashiki From Surrounding" }, "Get Data Forecast and Katashiki From Surrounding", UserId);//1

                
                // SqlConnection sqlConnection = null;
                // SqlTransaction sqlTransaction = null;
                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceForecastFromSurroundingToNSPJob/GetForecastKatashikiData.sql"));
                string[] columns = "MAKER_CD,PART_NO,DEPOT_CD,DT_REQUEST_MONTH,ORIGINAL_POQ,DAILY_POQ,MONTHLY_FORECAST_QTY,DAILY_KANBAN_QTY,DAILY_KANBAN_UPPER_LIMIT_QTY,DAILY_KANBAN_LOWER_LIMIT_QTY,PRELIMINARY_ORD_DEPOT_CD,SUPPLIER_CD,SUPPLIER_NAME,PRELIMINARY_ORD_OUTPUT_CTRL_CD,PRELIMINARY_ORD_OUTPUT_MONTH,FACTORY_CD,PRODUCT_CD,SUPPLIER_PART_NO,BACK_NO,PROCUREMENT_CTRL_CD,DELIVERY_UNIT,N1_PRELIMINARY_ORD_QTY,N2_PRELIMINARY_ORD_QTY,N3_PRELIMINARY_ORD_QTY,N4_PRELIMINARY_ORD_QTY,N5_PRELIMINARY_ORD_QTY,N6_PRELIMINARY_ORD_QTY,IMPORT_CD,PO_CYCLE_CD,KANBAN_CYCLE_STD,STANDARD_STOCK_DAYS,SS_DEMAND_DAYS,SS_DEMAND_QTY,SS_LT_DAYS,SS_LT_QTY,KANBAN_UPPER_LIMIT_RATIO,KANBAN_LOWER_LIMIT_RATIO,HEIJUNKA_LEVELLING_CD,FIXED_KANBAN_QTY,DEPOT_CALENDAR_CD,SUPPLIER_CALENDAR_CD,RECEIVING_CONTAINER_BOX_CD,DELIVERY_LT_STD,PROCUREMENT_DIV_CD,PROCUREMENT_OPERATOR_ID,CAR_FAMILY_CD,SEND_FLAG_TO_NSP".Split(",");
                IList<KeyValuePair<string, string>> columnMap = new List<KeyValuePair<string, string>>();

                foreach (string column in columns)
                {
                    columnMap.Add(new KeyValuePair<string, string>(column, column));
                }
                // Execute SP_FR01_TEMPORARY_DATAS after successful data insertion
                SqlConnection sqlConnection = null;
                SqlTransaction sqlTransaction = null;
                try
                {
                    sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    sqlConnection.Open();
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceForecastFromSurroundingToNSPJob/CreateForecastKatashikiTempTable.sql"));

                    SqlCommand command = new SqlCommand(sql, sqlConnection);
                    command.ExecuteNonQuery();

                    sqlTransaction = sqlConnection.BeginTransaction();
                    IEnumerable<DataTable> dts = GetData(sqlStr, "#TEMP_TB_T_H0252_PRELIMINARY_CAL", columns);//3
                    rowData = dts.Count();

                    var param = new
                    {
                        processId,
                        UserId
                    };

                    foreach (DataTable tbl in dts)
                    {
                        WriteChunkData(sqlConnection, sqlTransaction, tbl, "#TEMP_TB_T_H0252_PRELIMINARY_CAL", columnMap);
                        rowData += tbl.Rows.Count;
                    }

                    if(rowData > 0)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Insert Data Forecast and Katashiki to NSP" }, "Insert Data Forecast and Katashiki From Surrounding", UserId);//1
                        sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceForecastFromSurroundingToNSPJob/InsertForecastKatashikiDataToNSP.sql"));//4
                        sqlConnection.Execute(sqlStr, param, transaction: sqlTransaction, commandTimeout: 1800);
                        sqlTransaction.Commit();
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { $"Insert {Math.Max(0, (rowData - 1))} records to TB_T_H0252_PRELIMINARY_CAL" }, "Batch is ended with success", UserId);//3a
                    }
                    else
                    {
                        sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceForecastFromSurroundingToNSPJob/InsertForecastKatashikiDataToNSP.sql"));//4
                        sqlConnection.Execute(sqlStr, param, transaction: sqlTransaction, commandTimeout: 1800);
                        sqlTransaction.Commit();
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Get Data Forecast and Katashiki From Surrounding" }, "Get Master Data", UserId);//1
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Executing Insert Data Forecast" }, "Insert Data Forecast and Katashiki to NSP", UserId);//1
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Insert 0 records to TB_T_H0252_PRELIMINARY_CAL" }, "Insert Data Forecast and Katashiki to NSP", UserId);//1
                        ErrorFlag = 2;
                    }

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
                // Execute SP_FR01_TEMPORARY_DATAS after successful data insertion
                // SqlConnection sqlConnection = null;
                // SqlTransaction sqlTransaction = null;
                try
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Executing Interface Forecast From Surrounding to NSP" }, "Execute Stored Procedure", UserId);
                    sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    sqlConnection.Open();
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceForecastFromSurroundingToNSPJob/SP_FR01_TEMPORARY_DATAS.sql"));

                    SqlCommand command = new SqlCommand(sql, sqlConnection);
                    command.CommandTimeout = 3600;
                    command.ExecuteNonQuery();
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { "Interface Forecast From Surrounding to NSP executed successfully" }, "Stored Procedure Execution", UserId);
                }
                catch (Exception spEx)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Error executing Interface Forecast From Surrounding to NSP: {spEx.Message}" }, "Stored Procedure Error", UserId);
                    throw;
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
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "0");
                }
                else
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Interface Forecast from Surrounding to NSP is ended with error." }, "End Log", UserId);
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "1");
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
