using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Dapper;
using Hangfire.Storage;


namespace NSPJob.Job
{
    public class InterfaceBinningAreaMasterFromSurrToNSPJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "MD05";
        private string ModuleId = "MD";
        private string ProcessName = "Interface Binning Area Master from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;
        int rowData = 0;
        int failedData = 0;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory  + @"\Sql\";

        public InterfaceBinningAreaMasterFromSurrToNSPJob(IConfiguration configuration)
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
                processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Interface Binning Area Masters From Surr To NSP" }, "Start Log", UserId);
                Log.Info(context, "Process Ids : " + processId.ToString());

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get Binning Area Master from Surrounding" }, "Get Binning Area Master", UserId);

                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceBinningAreaMasterFromSurrToNSP/GetBinningAreaMaster.sql"));
                string[] columns = "DOCK_CD,LOCATION_GROUP_CD,PALLETIZE_CD,DOCK_VALID_START,DOCK_VALID_END,SYNC_DT,CREATED_DT,CREATED_BY,CHANGED_DT,CHANGED_BY,MAINTAIN_STS,INITIAL_PALLETIZE,OCCUPATIONAL_FIELD_CD,BINNING_INSTRUCTION_AREA_CD,RECEIVING_STANDARD_LT".Split(",");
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
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceBinningAreaMasterFromSurrToNSP/CreateBinningAreaMasterTempTable.sql"));
                    SqlCommand command = new SqlCommand(
                             sql, sqlConnection);

                    command.ExecuteNonQuery();
                    sqlTransaction = sqlConnection.BeginTransaction();
                    IEnumerable<DataTable> dts = GetData(sqlStr, "##TB_T_DOCK", columns);
                    foreach (DataTable tbl in dts)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert {tbl.Rows.Count} records to Temp Table in NSP" }, "Get PO Binning Area Master", UserId);
                        rowData += tbl.Rows.Count;
                        WriteChunkData(sqlConnection, sqlTransaction, tbl, "##TB_T_DOCK", columnMap);
                    }
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert to TB_T_DOCK in NSP" }, "Insert Binning Area Master", UserId);
                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceBinningAreaMasterFromSurrToNSP/InsertTBinningAreaMaster.sql"));
                    sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout: 1800);

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Validate Data" }, "Insert Binning Area Master", UserId);
                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceBinningAreaMasterFromSurrToNSP/GetTempData.sql"));
                    var vData = sqlConnection.Query(sqlStr, transaction: sqlTransaction, commandTimeout: 1800);

                    foreach (var item in vData)
                    {
                        if (item.LOCATION_GROUP_CD.Length > 2)
                        {
                            DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Found : LOCATION_GROUP_CD length > 2" }, "Insert Binning Area Master", UserId);
                            ErrorFlag++;
                        }
                    }

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert to TB_M_DOCK in NSP" }, "Insert Binning Area Master", UserId);
                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceBinningAreaMasterFromSurrToNSP/InsertMBinningAreaMaster.sql"));
                    sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout: 1800);


                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Summary" }, "Summary", UserId);
                    string sqlFailed = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceBinningAreaMasterFromSurrToNSP/GetFailedData.sql"));
                    failedData = (int)sqlConnection.ExecuteScalar(sqlFailed, null, sqlTransaction, commandTimeout: 180);

                    var totalInsert = rowData - failedData;

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Total Record: " + rowData + ",Success: " + totalInsert +",Error: " + failedData }, ProcessName, UserId);

                    sqlTransaction.Commit();
                }
                catch (Exception e)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Get DDD", UserId);
                        sqlTransaction.Rollback();
                    }
                    isJobSuccess = false;
                    //Log.Error(ex, "Error");
                    //isCommited = false;
                }
                finally
                {
                    if (sqlConnection != null)
                    {
                        sqlConnection.Close();
                        sqlConnection.Dispose();
                        //connection.Dispose();
                    }

                }

                //if (isJobSuccess)
                //{
                //    try
                //    {
                //        sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                //        sqlConnection.Open();

                //        sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceBinningAreaMasterFromSurrToNSP/CallSPODS01.sql"));
                //        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Exec SP_OD0S1_INTERFACE_DATA_FINAL_DDD in NSP" }, "Exec SP_OD0S1_INTERFACE_DATA_FINAL_DDD", UserId);
                //        var reader = sqlConnection.ExecuteReader(sqlStr, null, transaction: sqlTransaction, commandTimeout:1800);

                //        if (reader.Read())
                //        {
                //            var PROCESS_ID = reader.GetInt64(reader.GetOrdinal("PROCESS_ID"));
                //            Log.Info(context, "SP Process Id : " + PROCESS_ID.ToString());
                //        }
                //    }
                //    catch (Exception e)
                //    {
                //        ErrorFlag = 2;
                //        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);

                //        if (sqlTransaction != null)
                //        {
                //            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback SP_OD0S1_INTERFACE_DATA_FINAL_DDD", UserId);
                //            sqlTransaction.Rollback();
                //        }

                //        isJobSuccess = false;
                //    }
                //    finally
                //    {
                //        if (sqlConnection != null)
                //        {
                //            sqlConnection.Close();
                //            sqlConnection.Dispose();
                //        }
                //    }
                //}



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
