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
    public class InterfaceMasterPickingOperationFromSurrToNSP : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "MD04";
        private string ModuleId = "MD";
        private string ProcessName = "Interface Master Picking Operation from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;
        int rowData = 0;
        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        public InterfaceMasterPickingOperationFromSurrToNSP(IConfiguration configuration)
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
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get Master Picking Operation Data from Surrounding" }, "Get Master Picking Operation Data", UserId);//1

                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePickingOperationFromSurrToNSP/GetMasterPickingOperation.sql"));
                string[] columns = "MAKER_CD,PART_NO,PART_NO_LENGTH,PART_NO_WIDTH,PART_NO_HEIGHT,PART_NO_VOL,PART_NO_WEIGHT,CREATE_DT,CREATE_BY,UPDATE_DT,UPDATE_BY".Split(",");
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
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePickingOperationFromSurrToNSP/CreateTempTablePickingOperation.sql"));

                    SqlCommand command = new SqlCommand(sql, sqlConnection);
                    command.ExecuteNonQuery();

                    sqlTransaction = sqlConnection.BeginTransaction();
                    IEnumerable<DataTable> dts = GetData(sqlStr, "#TEMP_TB_M_H0107_PICKING_OPERATION", columns);//3
                    //count row data 
                    rowData = dts.Count();

                    if (rowData > 0)
                    {

                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013I", new String[] { "Successfully Get Master Data" }, "Get Picking Operation Master", UserId);//3a
                        foreach (DataTable tbl in dts)
                        {                       
                        try
                            {
                                WriteChunkData(sqlConnection, sqlTransaction, tbl, "#TEMP_TB_M_H0107_PICKING_OPERATION", columnMap);
                                rowData += tbl.Rows.Count;
                                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013I", new String[] { "Successfully Mandatory Check Validation" }, "Checking Basic Validation", UserId);//3a
                                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013I", new String[] { "Successfully Length and Data Type Validation" }, "Checking Basic Validation", UserId);//3a
                                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013I", new String[] { "Successfully Insert Data Into #TEMP_TB_M_H0107_PICKING_OPERATION" }, "Insert Data Into #TEMP_TB_M_H0107_PICKING_OPERATION", UserId);//3a
                               
                            }
                            catch
                            {
                                ErrorFlag = 2;
                                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Mandatory Checking Validation" }, "Checking Basic Validation", UserId);//1
                                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Length or Type Checking Validation" }, "Checking Basic Validation", UserId);//1
                            }
                        }

                        if (ErrorFlag != 2)
                        {
                            try
                            {
                                sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePickingOperationFromSurrToNSP/InsertReplacePickingOperation.sql"));//4
                                sqlConnection.Execute(sqlStr, transaction: sqlTransaction);
                                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Successfully Insert to Picking Operation Master" }, "Insert to Picking Operation Master", UserId);
                                sqlTransaction.Commit();
                                DBLogger.WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { $"Insert {Math.Max(0, (rowData - 1))} records to Picking Operation Master" }, "Batch is ended with success", UserId);//3a
                            }
                            catch
                            {
                                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Data Not Found in Table TB_M_H0107_PICKING_OPERATION" }, "Insert Picking Operation Master", UserId);//1
                                ErrorFlag = 2;
                            }

                        }
                    }
                    else
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Mandatory Checking Validation" }, "Checking Basic Validation", UserId);//1
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Length or Type Checking Validation" }, "Checking Basic Validation", UserId);//1
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Found : Master data not found from TB_M_H0107_PICKING_OPERATION" }, "Get Master Data", UserId);//1
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Found : Error Insert Data Into #TEMP_TB_M_H0107_PICKING_OPERATION" }, "Insert Master Data", UserId);//1
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Found : Error Insert Into Table Picking Operation" }, "Insert Temp Data", UserId);//1
                        ErrorFlag = 2;
                        //throw new InvalidOperationException("No Data to be Executed");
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
