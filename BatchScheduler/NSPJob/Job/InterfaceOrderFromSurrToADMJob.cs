using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Dapper;
using NSPJob.Models.InterfaceDeliveryNoteASNtoSurrounding;
using NSPJob.Models.InterfaceOrderFromSurrToADM;
using System.Text;


namespace NSPJob.Job
{
    public class InterfaceOrderFromSurrToADMJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "GR02";
        private string ModuleId = "GR";
        private string ProcessName = "Interface Order from Surrounding to ADM";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory  + @"\Sql\";

        public InterfaceOrderFromSurrToADMJob(IConfiguration configuration)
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
            SqlConnection sqlConnection = null;
            SqlTransaction sqlTransaction = null;

            try
            {
                sqlConnection = new SqlConnection(_configuration.GetConnectionString("NSP"));
                sqlConnection.Open();

                sqlTransaction = sqlConnection.BeginTransaction();

                processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);
                Log.Info(context, "Process Id : " + processId.ToString());

                using (IDbCommand command = sqlConnection.CreateCommand())
                {
                    command.CommandText = "Sp_GR02_GetDataOrderToADM";
                    command.CommandType = CommandType.StoredProcedure;

                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@PROCESS_ID";
                    parameter.Value = processId;
                    command.Parameters.Add(parameter);

                    var datas = new List<OrderToADM>();
                    using (IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new OrderToADM();
                            data.RCV_NO = reader.IsDBNull(0) ? null : reader.GetString(0);
                            data.PROCESS_ID = reader.IsDBNull(1) ? 0 : reader.GetInt64(1);
                            data.INVOICE_NO = reader.IsDBNull(2) ? null : reader.GetString(2);
                            data.CASE_NO = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                            data.PO_TAM = reader.IsDBNull(4) ? null : reader.GetString(4);
                            data.PO_TMMIN = reader.IsDBNull(5) ? null : reader.GetString(5);
                            data.SUPPLIER_TAM = reader.IsDBNull(6) ? null : reader.GetString(6);
                            data.SUPPLIER_TMMIN = reader.IsDBNull(7) ? null : reader.GetString(7);
                            data.PART_NO = reader.IsDBNull(8) ? null : reader.GetString(8);
                            data.MATERIAL_DESC = reader.IsDBNull(9) ? null : reader.GetString(9);
                            data.UNLOADING_DT = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10);
                            data.BINING_DT = reader.IsDBNull(11) ? (DateTime?)null : reader.GetDateTime(11);
                            data.UNLOADING_QTY = reader.IsDBNull(12) ? 0 : reader.GetInt32(12);
                            data.BINING_QTY = reader.IsDBNull(13) ? 0 : reader.GetInt32(13);
                            datas.Add(data);
                        }
                    }

                    //string filePath = @"D:\FUJITSU\output.txt";

                    // Write data to file
                    //using (StreamWriter writer = new StreamWriter(filePath))
                    //{
                    //    foreach (var row in datas)
                    //    {
                    //        writer.WriteLine($"{row.RCV_NO}\t{row.INVOICE_NO}\t{row.CASE_NO}\t{row.PO_TAM}" +
                    //            $"\t{row.PO_TMMIN}\t{row.SUPPLIER_TAM}\t{row.SUPPLIER_TMMIN}\t" +
                    //            $"{row.PART_NO}\t{row.MATERIAL_DESC}\t{row.UNLOADING_DT}\t" +
                    //            $"{row.BINING_DT}\t{row.UNLOADING_QTY}\t{row.BINING_QTY}");
                    //    }
                    //}

                    // Declare MemoryStream outside the using block
                    MemoryStream memoryStream = new MemoryStream();
                    StreamWriter writer = new StreamWriter(memoryStream, Encoding.UTF8);
                    foreach (var row in datas)
                    {
                        writer.WriteLine($"{row.RCV_NO}\t{row.INVOICE_NO}\t{row.CASE_NO}\t{row.PO_TAM}" +
                            $"\t{row.PO_TMMIN}\t{row.SUPPLIER_TAM}\t{row.SUPPLIER_TMMIN}\t" +
                            $"{row.PART_NO}\t{row.MATERIAL_DESC}\t{row.UNLOADING_DT}\t" +
                            $"{row.BINING_DT}\t{row.UNLOADING_QTY}\t{row.BINING_QTY}");
                    }

                    writer.Flush(); // Flush the writer to ensure all data is written to the streamusing block disposes the StreamWriter and implicitly the MemoryStream

                    // Reset the position of the MemoryStream to the beginning
                    memoryStream.Position = 0;

                    // Convert the MemoryStream to byte array
                    byte[] dataArr = memoryStream.ToArray();

                    // Example path to the shared folder on the server
                    string serverFolderPath = @"D:\FUJITSU"; // Replace with your server and shared folder path

                    // Save the data to a file in the shared folder
                    string fileName = "data.txt"; // Specify the file name
                    string filePath = Path.Combine(serverFolderPath, fileName);
                    File.WriteAllBytes(filePath, dataArr);

                    Console.WriteLine("Data saved to: " + filePath);

                    // Dispose the MemoryStream when you're done with it
                    memoryStream.Dispose();
                    writer.Dispose();
                }
            }
            catch (Exception ex)
            {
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
