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
    public class InterfaceOrderFromSurrToNSPJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "OD01";
        private string ModuleId = "OD";
        private string ProcessName = "Interface Order from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory  + @"\Sql\";

        public InterfaceOrderFromSurrToNSPJob(IConfiguration configuration)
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
            bool isUpdatedDt = false;
            try
            {
                processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Interface Order From Surr To NSP" }, "Start Log", UserId);
                Log.Info(context, "Process Id : " + processId.ToString());

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get PO Domestic from Surrounding" }, "Get PO Domestic", UserId);

                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderFromSurrToNSP/GetPODomestic.sql"));
                string[] columns = "DEPOT_CD,SUPPLIER_CD,FACTORY_CD,SUPPLIER_NAME,PO_NO,PO_DT,MAKER_CD,PO_TRANSPORTATION_CD,ORDER_TYPE_SUPPLIER,CROSS_DOCK_FIRM_ORDER,PO_ITEM_NO,DELIVERY_DT,PO_PART_NO,PART_NAME,PO_QTY,SUPPLIER_PART_NO,SEND_DATA_NSP,CREATE_DT,CREATE_BY,UPDATE_DT,UPDATE_BY,PURCHASE_UNIT_PRICE,PURCHASE_PRICE,SEND_DT,SEND_BY,PROCESS_DT,PROCESS_BY,PROCESS_ID".Split(",");
                IList<KeyValuePair<string, string>> columnMap = new List<KeyValuePair<string, string>>();
                foreach (string column in columns)
                {
                    columnMap.Add(new KeyValuePair<string, string>(column, column));
                }
                SqlConnection sqlConnection = null;
                SqlTransaction sqlTransaction = null;
                OracleConnection oracleConnection_new = null;
                //OracleTransaction oracleTransaction = null;
                OracleTransaction oracleTransaction_new = null;
                

                try
                {
                    sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    sqlConnection.Open();

                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderFromSurrToNSP/CreatePODomesticTempTable.sql"));
                    SqlCommand command = new SqlCommand(
                             sql, sqlConnection);

                    command.ExecuteNonQuery();

                    sqlTransaction = sqlConnection.BeginTransaction();
                    IEnumerable<DataTable> dts = GetData(sqlStr, "##TEMP_PO_DOMESTIC", columns);
                    foreach (DataTable tbl in dts)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert {tbl.Rows.Count} records to Temp Table in NSP" }, "Get PO Domestic", UserId);
                        WriteChunkData(sqlConnection, sqlTransaction, tbl, "##TEMP_PO_DOMESTIC", columnMap);
                    }
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Delete Insert to TB_T_B03_PO_DOMESTIC in NSP" }, "Get PO Domestic", UserId);
                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderFromSurrToNSP/InsertPODomestic.sql"));
                    sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout: 7200);

                    sqlTransaction.Commit();
                    

                    if (dts.Count() > 0)
                    {
                        isUpdatedDt = true;
                    }

                }
                catch (Exception e)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Get PO Domestic", UserId);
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

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get Kanban File from Surrounding" }, "Get Kanban File", UserId);

                sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderFromSurrToNSP/GetKanbanFile.sql"));
                columns = "DEPOT_CD,SUPPLIER_CD,SUPPLIER_NAME,FACTORY_CD,PO_NO,PO_ITEM_NO,MAKER_CD,PART_NO,PART_NAME,DELIVERY_DT,KANBAN_SERIAL_NO,BACK_NO,DELIVERY_UNIT,KANBAN_CYCLE,RECEIVING_AREA_CD,RECEIVING_CONTAINER_BOX_CD,LOCATION_NO,PALLETIZE_CD,INSPECTION_CD,INNER_PACK_MAT_PART_NO1,INNER_PACK_CAPACITY1,INNER_PACK_MAT_LOCATION_NO1,INNER_PACK_MAT_PART_NO2,INNER_PACK_CAPACITY2,INNER_PACK_MAT_LOCATION_NO2,INNER_PACK_MAT_PART_NO3,INNER_PACK_CAPACITY3,INNER_PACK_MAT_LOCATION_NO3,IND_PACK_MAT_PART_NO,IND_PACK_CAPACITY,IND_PACK_MAT_LOCATION_NO,OUTER_PACK_MAT_PART_NO,OUTER_PACK_CAPACITY,OUTER_PACK_MAT_LOCATION,CAR_FAMILY_CD,CROSS_DOCK_FIRM_ORDER,CREATE_DT,CREATE_BY,UPDATE_DT,UPDATE_BY,PROCESS_DT,PROCESS_BY,PROCESS_ID".Split(",");
                columnMap = new List<KeyValuePair<string, string>>();
                foreach (string column in columns)
                {
                    columnMap.Add(new KeyValuePair<string, string>(column, column));
                }
                sqlConnection = null;
                sqlTransaction = null;
                try
                {
                    sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    sqlConnection.Open();

                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderFromSurrToNSP/CreateKanbanFileTempTable.sql"));
                    SqlCommand command = new SqlCommand(
                             sql, sqlConnection);

                    command.ExecuteNonQuery();
                    sqlTransaction = sqlConnection.BeginTransaction();

                    IEnumerable<DataTable> dts = GetData(sqlStr, "##TEMP_KANBAN_FILE", columns);
                    foreach (DataTable tbl in dts)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert {tbl.Rows.Count} records to Temp Table in NSP" }, "Get Kanban File", UserId);
                        WriteChunkData(sqlConnection, sqlTransaction, tbl, "##TEMP_KANBAN_FILE", columnMap);
                    }
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Delete Insert to TB_T_B16_KANBAN_FILE in NSP" }, "Get Kanban File", UserId);

                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderFromSurrToNSP/InsertKanbanFile.sql"));
                    sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout: 7200);

                    sqlTransaction.Commit();


                }
                catch (Exception e)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Get Kanban File", UserId);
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


                if (isUpdatedDt)
                { 
                    //Running DT modified by FID.bhakti 2025-08-15
                        oracleConnection_new = new OracleConnection(_configuration.GetConnectionString("DPV"));
                    oracleConnection_new.Open();

                    string orasql_new = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderFromSurrToNSP/UpdateRunningDT.sql"));

                    oracleTransaction_new = oracleConnection_new.BeginTransaction();
                    oracleConnection_new.Execute(orasql_new, transaction: oracleTransaction_new);

                    oracleTransaction_new.Commit();
                    if (oracleConnection_new != null)
                    {
                        oracleConnection_new.Close();
                        oracleConnection_new.Dispose();
                    }
                }

                if (isJobSuccess)
                {

                    sqlConnection = null;
                    sqlTransaction = null;
                    try
                    {
                        
                        sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                        sqlConnection.Open();

                        //sqlTransaction = sqlConnection.BeginTransaction();
                        sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderFromSurrToNSP/CallSPODS01.sql"));
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Exec SP_OD0S1_INTERFACE_DATA_FINAL_ORDER in NSP" }, "Exec SP_OD0S1_INTERFACE_DATA_FINAL_ORDER", UserId);
                        var reader = sqlConnection.ExecuteReader(sqlStr, null, transaction: null, commandTimeout:7200);

                        if (reader.Read())
                        {
                            var PROCESS_ID = reader.GetInt64(reader.GetOrdinal("PROCESS_ID"));
                            Log.Info(context, "SP Process Id : " + PROCESS_ID.ToString());
                        }
                        reader.Close();
                        //sqlTransaction.Commit();
                        
                        
                    }
                    catch (Exception e)
                    {
                        ErrorFlag = 2;
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback SP_OD0S1_INTERFACE_DATA_FINAL_ORDER", UserId);
                        isJobSuccess = false;
                        if (sqlTransaction != null)
                        {
                            sqlTransaction.Rollback();
                        }
                    }
                    finally
                    {
                        if (sqlConnection != null)
                        {
                            sqlConnection.Close();
                            sqlConnection.Dispose();
                        }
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
