using Dapper;
using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace NSPJob.Job
{
    public class InterfaceStatusGRFromSurroundingToNSPJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "GRS01";
        private string ModuleId = "GRS";
        private string ProcessName = "Interface Status GR from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        public InterfaceStatusGRFromSurroundingToNSPJob(IConfiguration configuration)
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
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Start Log" }, "Start Log", UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Send Receiving Update Flag N" }, "Receiving Update Flag N", UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Truncate Data Exist From Table" }, "Truncate Data Exist From Table", UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get Receiving Update from Surrounding" }, "Get Receiving Update", UserId);

                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceStatusGRFromSurroundingToNSPJob/GetReceivingUpdate.sql"));
                string[] columns = "DEPOT_CD,SUPPLIER_CD,SUPPLIER_INVOICE_NO,RECEIVING_CONTAINER_NO,RECEIVING_CASE_NO,PO_NO,PO_ITEM_NO,MAKER_CD,DELIVERED_PART_NO,RECEIVING_DT,ACTUAL_DELIVERY_QTY,DATA_TYPE_SUPPLIER_INVOICE,PO_TRANSPORTATION_CD,IMPORT_CURRENCY_CD,IMPORT_CD,FACTORY_CD,LC_CAL_COMPLETION_FLAG,AP_CREATION_FLAG".Split(",");
                IList<KeyValuePair<string, string>> columnMap = new List<KeyValuePair<string, string>>();

                foreach (string column in columns)
                {
                    columnMap.Add(new KeyValuePair<string, string>(column, column));
                }

                SqlConnection sqlConnection = null;
                SqlTransaction sqlTransaction = null;
                OracleConnection oracleConnection_new = null;
                OracleTransaction oracleTransaction = null;

                try
                {
                    sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    sqlConnection.Open();
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceStatusGRFromSurroundingToNSPJob/CreateReceivingUpdateTempTable.sql"));

                    SqlCommand command = new SqlCommand(sql, sqlConnection);
                    command.ExecuteNonQuery();

                    IEnumerable<DataTable> dts = GetData(sqlStr, "##TEMP_RECEIVING_UPDATE", columns);
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Successfully Get Receiving Update from Surrounding" }, "Get Receiving Update", UserId);

                    if (dts.Count() == 0)
                    {
                        sqlTransaction = sqlConnection.BeginTransaction();
                        sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceStatusGRFromSurroundingToNSPJob/DeleteData.sql"));
                        sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout: 1800);
                        sqlTransaction.Commit();

                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Data Not Found" }, "Error Data", UserId);
                    }
                    else if (dts.Count() > 0)
                    {
                        sqlTransaction = sqlConnection.BeginTransaction();

                        foreach (DataTable tbl in dts)
                        {
                            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert {tbl.Rows.Count} records to Temp Table in NSP" }, "Insert Receiving Update", UserId);
                            WriteChunkData(sqlConnection, sqlTransaction, tbl, "##TEMP_RECEIVING_UPDATE", columnMap);
                        }

                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Delete Data and Insert to TB_T_H0204_RECEIVING_UPDATE in NSP" }, "Insert Receiving Update", UserId);

                        sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceStatusGRFromSurroundingToNSPJob/InsertReceivingUpdate.sql"));
                        sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout: 1800);

                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Insert to TB_T_H0204_RECEIVING_UPDATE in NSP" }, "Insert Receiving Update", UserId);
                        sqlTransaction.Commit();

                        // running dt added 23 oct 2024
                        oracleConnection_new = new OracleConnection(_configuration.GetConnectionString("DPV"));
                        oracleConnection_new.Open();
                        string orasql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceStatusGRFromSurroundingToNSPJob/UpdateRunningDT.sql"));

                        oracleTransaction = oracleConnection_new.BeginTransaction();
                        oracleConnection_new.Execute(orasql, transaction: oracleTransaction, commandTimeout: 1800);
                        oracleTransaction.Commit();
                    }

                }
                catch (Exception e)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);

                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback Receiving Update", UserId);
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

                    if (isJobSuccess){
                        ExecSPGR01(context, processId);
                    }

                    if (oracleConnection_new != null) {
                        oracleConnection_new.Close();
                        oracleConnection_new.Dispose();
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


        private void ExecSPGR01(PerformContext context, int processId)
        {
            SqlConnection sqlConn = null;
            SqlTransaction sqlTrans = null;

            sqlConn = new SqlConnection(_configuration.GetConnectionString("NSP"));
            sqlConn.Open();

            try
            {
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Exec SP_GR01_UpdateGRStatus" }, "Exec SP_GR01_UpdateGRStatus", UserId);
                //sqlTransaction = sqlConnection.BeginTransaction();
                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceStatusGRFromSurroundingToNSPJob/CallSPGR01.sql"));
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Exec SP_GR01_UpdateGRStatus in NSP" }, "Exec SP_GR01_UpdateGRStatus", UserId);
                var reader = sqlConn.ExecuteReader(sqlStr, null, transaction: sqlTrans, commandTimeout: 1800);

                if (reader.Read())
                {
                    var PROCESS_ID = reader.GetInt64(reader.GetOrdinal("PROCESS_ID"));
                    Log.Info(context, "SP Process Id : " + PROCESS_ID.ToString());
                }

                //sqlTransaction.Commit();
            }
            catch (Exception e)
            {
                ErrorFlag = 2;
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);

                if (sqlTrans != null)
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback Part Master", UserId);
                    sqlTrans.Rollback();
                }

                isJobSuccess = false;
            }
            finally
            {
                if (sqlConn != null)
                {
                    sqlConn.Close();
                    sqlConn.Dispose();
                }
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
