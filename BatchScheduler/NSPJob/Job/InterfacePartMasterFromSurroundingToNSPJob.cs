using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Dapper;
using NSPJob.Models.InterfaceDeliveryNoteASNtoSurrounding;
using NSPJob.Models.DBArchivingAndPurging;
using System.Numerics;


namespace NSPJob.Job
{
    public class InterfacePartMasterFromSurroundingToNSPJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "MD02";
        private string ModuleId = "MD";
        private string ProcessName = "Interface Part Master from Surrounding to NSP";
        private string JobType = "";
        int ErrorFlag = 0;
        int rowData = 0;
        int failedData = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 10000;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        public InterfacePartMasterFromSurroundingToNSPJob(IConfiguration configuration)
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
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get Procurement Control from Surrounding" }, "Get Procurement Control", UserId);

                string sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePartMasterFromSurroundingToNSPJob/GetProcurementControl.sql"));
                string[] columns = "PART_NO,GT_SUPPLIER_CD,GT_SUPPLIER_PLANT_CD,KANBAN_QTY,VALID_FROM,VALID_TO,DEPOT_CD,MAKER_CD,KANBAN_GROUPING_CD,PRODUCTION_LT,INSPECTION_CD,RECEIVING_CONTAINER_BOX_CD,RECEIVING_CONTAINER_BOX_UNIT,UPDATE_JOB_ID,UPDATE_OPERATOR_ID,INTF_UPDATE_DT,CREATE_BY,CREATE_DT,REGISTRANT_ID,PART_NAME,COUNTRY_ORIGIN_CD,LOCATION_NO,SEND_FLAG_MASTER,DG_FLAG,PALLETIZE_CD,RECEIVING_AREA_CD,CAR_FAMILY_CD,LOCATION_NO_FULL,PCC_CD".Split(",");
                IList<KeyValuePair<string, string>> columnMap = new List<KeyValuePair<string, string>>();

                foreach (string column in columns)
                {
                    columnMap.Add(new KeyValuePair<string, string>(column, column));
                }

                string sqlStr2 = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePartMasterFromSurroundingToNSPJob/GetProcurentControlByPart.sql"));
                string[] columns2 = "PART_NO,EXIST_PART_ON_GT_PART,EXIST_PART_ON_STORAGE,EXIST_LOCATION_ON_BINNING,EXIST_PART_ON_KATASHIKI,EXIST_COO_CD".Split(",");
                IList<KeyValuePair<string, string>> columnMap2 = new List<KeyValuePair<string, string>>();

                foreach (string column2 in columns2)
                {
                    columnMap2.Add(new KeyValuePair<string, string>(column2, column2));
                }


                SqlConnection sqlConnection = null;
                SqlTransaction sqlTransaction = null;

                try
                {
                    sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    sqlConnection.Open();
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePartMasterFromSurroundingToNSPJob/CreateProcurementControlTempTable.sql"));

                    SqlCommand command = new SqlCommand(sql, sqlConnection);
                    command.ExecuteNonQuery();

                    string sql2 = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePartMasterFromSurroundingToNSPJob/CreatePartNotExistTempTable.sql"));

                    SqlCommand command2 = new SqlCommand(sql2, sqlConnection);
                    command2.ExecuteNonQuery();

                    sqlTransaction = sqlConnection.BeginTransaction();
                    IEnumerable<DataTable> dts = GetData(sqlStr, "##TEMP_PROCUREMENT_CONTROL", columns);
                    //Log.Info(context, "Found Total Data : " + dts.Count()); 
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Successfully Get Procurement Control from Surrounding" }, "Get Procurement Control", UserId);

                    foreach (DataTable tbl in dts)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert {tbl.Rows.Count} records to Temp Table in NSP" }, "Insert Procurement Control", UserId);
                        rowData += tbl.Rows.Count;
                        WriteChunkData(sqlConnection, sqlTransaction, tbl, "##TEMP_PROCUREMENT_CONTROL", columnMap);
                    }

                    IEnumerable<DataTable> dts2 = GetData(sqlStr2, "##TEMP_PART_NOTEXIST", columns2);
                    //Log.Info(context, "Found Total Data : " + dts.Count()); 
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Successfully Get Procurement Control from Surrounding" }, "Get Procurement Control", UserId);

                    foreach (DataTable tbl2 in dts2)
                    {
                        WriteChunkData(sqlConnection, sqlTransaction, tbl2, "##TEMP_PART_NOTEXIST", columnMap2);
                    }

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert to TB_T_H0124_PROCUREMENT_CONTROL in NSP" }, "Insert Procurement Control", UserId);

                    sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePartMasterFromSurroundingToNSPJob/InsertProcurementControl.sql"));

                    var param = new
                    {
                        processId,
                        UserId
                    };

                    sqlConnection.Execute(sqlStr, param, transaction: sqlTransaction, commandTimeout: 1800);

                    string sqlFailed = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePartMasterFromSurroundingToNSPJob/GetFailedData.sql"));
                    failedData = (int)sqlConnection.ExecuteScalar(sqlFailed, null, sqlTransaction, commandTimeout: 1800);

                    var totalInsert = Math.Max(0, (rowData - failedData));

                    sqlTransaction.Commit();

                    //02-aug-2024 - print log to dashboard for checking GT supplier
                    List<Message> dtm = GetDataLog(processId);
                    foreach (Message m in dtm)
                    {
                        Log.Info(context, $"{m.MSG_ID}: {m.MSG_TEXT}");
                    }

                    if (rowData > 0)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Insert to TB_T_H0124_PROCUREMENT_CONTROL in NSP" }, "Insert Procurement Control", UserId);
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Update/Insert TB_M_PART_MASTER" }, "Update/Insert TB_M_PART_MASTER", UserId);

                        sqlTransaction = sqlConnection.BeginTransaction();

                        sqlStr = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfacePartMasterFromSurroundingToNSPJob/UpdateOrInsertPartMaster.sql"));
                        sqlConnection.Execute(sqlStr, transaction: sqlTransaction, commandTimeout: 1800);

                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Update/Insert TB_M_PART_MASTER in NSP" }, "Update/Insert Part Master", UserId);
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Update Send Flag Master TB_T_H0124_PROCUREMENT_CONTROL" }, "Update Send Flag Master", UserId);

                        sqlTransaction.Commit();
                    }
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Record: " + (rowData+failedData) + ",Success: " + rowData + ",Error: " + failedData }, ProcessName, UserId);
                    
                }
                catch (Exception e)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);

                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback Procurement Control", UserId);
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
                    if (failedData > 0) {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "1");
                    }
                    else {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { ProcessName }, "End Process", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "0");
                    }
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

        public List<Message> GetDataLog(int processId)
        {
            string sql = "select msg_id, msg_text from tb_r_log_d where loc = 'Checking GT Supplier' and process_id = "+ processId + " order by seq_no asc";

            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("NSP")))
            {
                connection.Open();
                List<Message> result = new List<Message>();
                result = connection.Query<Message>(sql, commandType: CommandType.Text, commandTimeout:1800).ToList();
                connection.Close();

            return result;
            }
        }

    }
}
