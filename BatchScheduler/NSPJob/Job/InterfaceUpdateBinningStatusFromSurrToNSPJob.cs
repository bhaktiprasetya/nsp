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
    public class InterfaceUpdateBinningStatusFromSurrToNSPJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "BN01";
        private string ModuleId = "BN";
        private string ProcessName = "Interface Update Binning Status from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;
        int rowData = 0;
        int failedData = 0;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        public InterfaceUpdateBinningStatusFromSurrToNSPJob(IConfiguration configuration)
        {
            _configuration = configuration;
            rscConnString = _configuration.GetConnectionString("NSP");
        }

        [SkipConcurrentExecution(5)]
        [SkipWhenPreviousJobIsRunning]
        public void Execute(PerformContext context)
        {
            Log.Info(context, "Worker running at:" + DateTimeOffset.Now);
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
                Log.Error(context, ex, "Error occured while execute!");
                isJobSuccess = false;
            }
            #endregion

            Log.Info(context, "Worker ended: " + DateTimeOffset.Now);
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
                // 1. Start log
                processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { ProcessName }, "Start Log", UserId);
                Log.Info(context, "Process Ids : " + processId.ToString());

                // 2. Insert info log
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Update Binning Status from Surrounding" }, "Update Binning Status from Surrounding", UserId);

                // 3. Get data Binning from Surrounding
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get data Binning from Surrounding" }, "Get data Binning from Surrounding", UserId);

                // First, get SYSTEM_VALUE from NSP database
                string systemValueSql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/GetSystemValue.sql"));
                string systemValues = "";
                
                using (SqlConnection nspConnection = new SqlConnection(_configuration.GetConnectionString("NSP")))
                {
                    nspConnection.Open();
                    var systemValueResult = nspConnection.QueryFirstOrDefault<string>(systemValueSql);
                    systemValues = systemValueResult ?? "";
                    nspConnection.Close();
                }

                if (string.IsNullOrEmpty(systemValues))
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "No SYSTEM_VALUE found for IF_BINNING" }, "System Data IF_BINNING Check", UserId);
                    ErrorFlag = 2;
                    return;
                }

                // Parse system values (like "333;331;225")
                var systemValueArray = systemValues.Split(';').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToArray();
                string inClause = string.Join(",", systemValueArray.Select(v => $"'{v}'"));
                
                // Build Oracle query with IN clause
                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/GetDataBinning.sql"));
                
                // Add the IN clause condition for RECV_OPERATION_RECORDS_CD
                sqlStr = sqlStr.Replace("@inClause", inClause);
                
                // Define columns based on TB_R_H0208_RECEIVING_OPERATION structure
                string[] columns = "DEPOT_CD,OPERATION_COMPLETE_UPDATE_DT,OPERATION_COMPLETE_SERIAL_NO,RECV_OPERATION_RECORDS_CD,ACCOUNTING_ID,RECV_CASE_NO,SUPPLIER_CD,RECEIVING_CONTAINER_NO,SUPPLIER_INVOICE_NO,UNLOADING_INCONSIS_CD,RECV_CASE_DT,RECV_CASE_COMPLETE_OPER_ID,RECV_CASE_SMR_COMPLETE_DT,RECV_CASE_SMR_COMPLETE_OPER_ID,RECV_OPERATION_INSTRUCTION_CD,SORTING_AREA_CD,PO_NO,PO_ITEM_NO,MAKER_CD,RECEIVED_PART_NO,BINNING_CARD_NO,SCHEDULED_RECEIVED_QTY,SORTING_QTY,SCHEDULED_BINNING_QTY,RECV_POSITION_NO,SORTING_INCONSIS_CD,RECV_ITEM_COMPLETE_DT,RECV_ITEM_COMPLETE_OPER_ID,RECV_ITEM_SMR_COMPLETE_DT,RECV_ITEM_SMR_COMPLETE_OPER_ID,RECV_ITEM_COMPLETE_QTY,STD_BATCH_COMPLETE_DT,STD_BATCH_COMPLETE_OPER_ID,ORIGINAL_DESTINATION_CD,SORTING_SOURCE_MU_NO,BINNING_MU_NO,BINNING_CYCLE_NO,BINNING_CYCLE_SERIAL_NO,BINNING_UPDATE_QTY,LOCATION_NO,BINNING_ZONE_CD,BINNING_ITEMS_UPDATE_DT,BINNING_ITEMS_UPDATE_OPER_ID,BINNING_ITEMS_COMPLETE_QTY,CURRENT_PART_NO,CURRENT_OH_QTY,REGISTRANT_ID,UPDATE_JOB_ID,UPDATE_OPERATOR_ID,INTF_UPDATE_DT,CREATE_DT,CREATE_BY,UPDATE_DT,UPDATE_BY,SEND_NSP_FLAG".Split(",");
                
                IList<KeyValuePair<string, string>> columnMap = new List<KeyValuePair<string, string>>();
                foreach (string column in columns)
                {
                    columnMap.Add(new KeyValuePair<string, string>(column, column));
                }

                SqlConnection sqlConnection = null;
                SqlTransaction sqlTransaction = null;
                OracleConnection oracleConnection = null;
                OracleTransaction oracleTransaction = null;
                //SqlConnection sqlConnection_new = null;
                //SqlTransaction sqlTransaction_new = null;

                try
                {
                    sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    sqlConnection.Open();
                    sqlTransaction = sqlConnection.BeginTransaction();

                    //sqlConnection_new = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    //sqlConnection_new.Open();
                    //sqlTransaction_new = sqlConnection_new.BeginTransaction();

                    // 4. Restore data Binning in NSP
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Restore data Binning into NSP" }, "Restore data Binning into NSP", UserId);
                    // Create temp table
                    string createTempTableSql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/CreateTempTable.sql"));
                    SqlCommand command = new SqlCommand(createTempTableSql, sqlConnection, sqlTransaction);
                    command.ExecuteNonQuery();

                    // Delete existing data with PROCESS_FLAG = 'Y'
                    string deleteSql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/DeleteExistingData.sql"));
                    sqlConnection.Execute(deleteSql, transaction: sqlTransaction, commandTimeout: 1800);

                    // Get data from Surrounding and insert to NSP temp table
                    IEnumerable<DataTable> dts = GetData(sqlStr, "##TB_T_H0208_RECEIVING_OPERATION", columns);
                    bool hasData = false;

                    foreach (DataTable tbl in dts)
                    {
                        hasData = true;
                        rowData += tbl.Rows.Count;
                        WriteChunkData(sqlConnection, sqlTransaction, tbl, "##TB_T_H0208_RECEIVING_OPERATION", columnMap);
                    }

                    // Check if data exists in Surrounding
                    if (!hasData)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Data Not Found" }, "Get Data Binning Surrounding", UserId);
                        ErrorFlag = 0;
                        goto end_process;
                        //throw new Exception("DATA NOT FOUND");
                    }

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get data Binning from Surrounding" }, "Successfully Get data Binning from Surrounding", UserId);

                    // Insert from temp table to main table
                    string insertSql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/InsertToMainTable.sql"));
                    sqlConnection.Execute(insertSql, transaction: sqlTransaction, commandTimeout: 1800);

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Restore data Binning into NSP" }, "Successfully Restore data Binning into NSP", UserId);

                    try
                    {
                        // 5. Update Send Flag SurroundingTB_R_H0208_RECEIVING_OPERATION
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Update Send Flag Surrounding" }, "Update Send Flag Surrounding", UserId);

                        oracleConnection = new OracleConnection(_configuration.GetConnectionString("DPV"));
                        oracleConnection.Open();

                        oracleTransaction = oracleConnection.BeginTransaction();

                        string updateSendFlagSql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/UpdateSendFlag.sql"));
                        updateSendFlagSql = updateSendFlagSql.Replace("@SYSTEM_VALUES", inClause);
                        oracleConnection.Execute(updateSendFlagSql, transaction: oracleTransaction, commandTimeout: 1800);

                        // Commit transaksi Update Send Flag
                        oracleTransaction.Commit();
                        Log.Info(context, "Update Send Flag transaction committed successfully");
                        
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Update Send Flag Surrounding" }, "Successfully Update Send Flag Surrounding", UserId);
                    }
                    catch (Exception ex)
                    {
                        if (oracleTransaction != null)
                        {
                            oracleTransaction.Rollback();
                            Log.Error(context, ex, "Error in Update Send Flag, transaction rolled back");
                        }
                        throw;
                    }
                    finally
                    {
                        if (oracleTransaction != null)
                        {
                            oracleTransaction.Dispose();
                            oracleTransaction = null;
                        }
                    }

                    // Commit SQL Server transaction only (Oracle transactions are committed per function)

                    
                    call_sp:

                    if (sqlTransaction != null) sqlTransaction.Commit();

                    if (isJobSuccess)
                    {
                        using (SqlConnection nspConnection2 = new SqlConnection(_configuration.GetConnectionString("NSP")))
                        {
                            nspConnection2.Open();
                            sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/CallSPBN01.sql"));
                            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Exec SP_BN01" }, "Exec SP_UPDATE_BINNING_STATUS", UserId);
                            var reader = nspConnection2.ExecuteReader(sqlStr, null, transaction: null, commandTimeout: 7200);

                            if (reader.Read())
                            {
                                var PROCESS_ID = reader.GetInt64(reader.GetOrdinal("PROCESS_ID"));
                                Log.Info(context, "SP Process Id : " + PROCESS_ID.ToString());
                            }
                            reader.Close();
                            nspConnection2.Close();
                        }

                        //try
                        //{
                        //    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/CallSPBN01.sql"));
                        //    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Exec SP_BN01" }, "Exec SP_UPDATE_BINNING_STATUS", UserId);
                        //    var reader = sqlConnection.ExecuteReader(sqlStr, null, transaction: sqlTransaction, commandTimeout: 7200);

                        //    if (reader.Read())
                        //    {
                        //        var PROCESS_ID = reader.GetInt64(reader.GetOrdinal("PROCESS_ID"));
                        //        Log.Info(context, "SP Process Id : " + PROCESS_ID.ToString());
                        //    }
                        //    reader.Close();

                        //}
                        //catch (Exception e)
                        //{
                        //    ErrorFlag = 2;
                        //    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);

                        //    if (sqlTransaction != null)
                        //    {
                        //        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback SP_UPDATE_BINNING_STS_BN01", UserId);
                        //        sqlTransaction.Rollback();
                        //    }

                        //    isJobSuccess = false;
                        //}
                    }
                    // Get failed data count
                    string sqlFailed = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceUpdateBinningStatusFromSurrToNSP/GetFailedData.sql"));
                    // if (systemValueArray.Length > 0)
                    // {
                        sqlFailed = sqlFailed.Replace("@SYSTEM_VALUES", inClause);
                    // }
                    failedData = (int)sqlConnection.ExecuteScalar(sqlFailed, null, sqlTransaction, commandTimeout: 180);

                    int totalInsert = rowData - failedData;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Total Record: " + rowData + ",Success: " + totalInsert + ",Error: " + failedData }, ProcessName, UserId);

                }
                catch (Exception e)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                    
                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "SQL Transaction Rollback" }, "Rollback", UserId);
                        sqlTransaction.Rollback();
                    }
                    
                    // Oracle transactions are handled individually per function, no need to rollback here
                    
                    isJobSuccess = false;
                }
                finally
                {
                    if (sqlConnection != null)
                    {
                        sqlConnection.Close();
                        sqlConnection.Dispose();
                    }
                    
                    if (oracleConnection != null)
                    {
                        oracleConnection.Close();
                        oracleConnection.Dispose();
                    }
                }

                end_process:
                // 9 & 10. End log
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