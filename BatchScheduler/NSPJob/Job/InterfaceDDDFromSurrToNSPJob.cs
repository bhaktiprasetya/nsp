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
    public class InterfaceDDDFromSurrToNSPJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "OD03";
        private string ModuleId = "OD";
        private string ProcessName = "Interface DDD from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;
        int rowData = 0;
        int failedData = 0;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory  + @"\Sql\";

        public InterfaceDDDFromSurrToNSPJob(IConfiguration configuration)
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
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Interface DDD From Surr To NSP" }, "Start Log", UserId);
                Log.Info(context, "Process Ids : " + processId.ToString());

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get DDD from Surrounding" }, "Get DDD", UserId);

                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDDDFromSurrToNSP/GETDDD.sql"));
                string[] columns = "PO_NO,PO_ITEM_NO,DEPOT_NO,MAKER_CD,DELIVERED_PART_NO,DIVISION_NO,RECEIVING_COMPLETION_QTY,DDD_ADJUSTMENT_DT,ADJUSTED_DELIVERY_QTY,ACTUAL_DELIVERY_DT,ACTUAL_DELIVERY_QTY,ESTIMATE_TIME_OF_DEPARTURE,ESTIMATE_TIME_OF_ARRIVAL,POSS_PEPLY_STATUS_FLAG,BO_REPLY_STATUS_FLAG,SUPP_INV_REPLY_STATUS_FLAG,DATA_ADJUSTMENT_CD,SUPPLIER_INVOICE_NO,PO_TYPE,PO_TRANSPORTATION_CD,DIRECT_DELIVERY_CD,DIRECT_DELIVERY_FLAG,PREVIOUS_DDD_ADJUSTMENT_DT,DDD_ADJUSTMENT_QTY,SUPPLIER_CD,SCHEDULED_DELIVERY_DT,VESSEL_DEPARTURE_DT,ORIGINAL_ETD,ADJ_DDD_ONTIME_DELIVERY_PACES,CROSS_DOCK_FLAG,OO_EXCEPTION_FLAG,CUSTOMER_CD,CUSTOMER_ORDER_NO,ORDER_DT,ORDER_TIME,DETAILED_ITEM_NO,DESTINATION_CD,SERIAL_NO_CARD_NO,REGISTRANT_ID,UPDATE_JOB_ID,UPDATE_OPERATION_ID,INTF_UPDATE_DT,CREATE_DT,CREATE_BY,UPDATE_DT,UPDATE_BY".Split(",");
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
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDDDFromSurrToNSP/CreateDDDTempTable.sql"));
                    SqlCommand command = new SqlCommand(
                             sql, sqlConnection);

                    command.ExecuteNonQuery();
                    sqlTransaction = sqlConnection.BeginTransaction();
                    IEnumerable<DataTable> dts = GetData(sqlStr, "##TB_T_H0260_DDD_INFO_DETAIL", columns);
                    foreach (DataTable tbl in dts)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert {tbl.Rows.Count} records to Temp Table in NSP" }, "Get PO DDD", UserId);
                        rowData += tbl.Rows.Count;
                        WriteChunkData(sqlConnection, sqlTransaction, tbl, "##TB_T_H0260_DDD_INFO_DETAIL", columnMap);
                    }
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Delete Insert to TB_T_H0260_DDD_INFO_DETAIL in NSP" }, "Get PO DDD", UserId);
                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDDDFromSurrToNSP/InsertDDD.sql"));
                    sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout:1800);

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Update DDD" }, "Update DDD", UserId);
                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDDDFromSurrToNSP/UpdateDDD.sql"));
                    sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout: 1800);

                    //DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Summary" }, "Summary", UserId);
                    //string sqlFailed = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDDDFromSurrToNSP/GetFailedData.sql"));
                    //failedData = (int)sqlConnection.ExecuteScalar(sqlFailed, null, sqlTransaction, commandTimeout: 180);

                    //var totalInsert = rowData - failedData;

                    //DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Total Record: " + rowData + ",Total Success: " + totalInsert + ",Total Error: " + failedData }, ProcessName, UserId);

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

                //        sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDDDFromSurrToNSP/CallSPODS01.sql"));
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
