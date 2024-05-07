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
using NSPJob.Models.InterfaceOrderFromNSPToADMJob;


namespace NSPJob.Job
{
    public class InterfaceOrderFromNSPToADMJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "OD02";
        private string ModuleId = "OD";
        private string ProcessName = "Interface Order from NSP to ADM";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        public InterfaceOrderFromNSPToADMJob(IConfiguration configuration)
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
                    command.CommandText = "Sp_OD02_GetDataOrderNSPToADM";
                    command.CommandType = CommandType.StoredProcedure;
                    command.Transaction = sqlTransaction;

                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@PROCESS_ID";
                    parameter.Value = processId;
                    command.Parameters.Add(parameter);

                    var datas = new List<NSPOrderToADM>();
                    using (IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new NSPOrderToADM();
                            data.MANIFEST_NO = reader.IsDBNull(0) ? null : reader.GetString(0);
                            data.SUB_SUPP_CD = reader.IsDBNull(1) ? null : reader.GetString(1);
                            data.SUB_SUPP_PLANT = reader.IsDBNull(2) ? null : reader.GetString(2);
                            data.SHIPPING_DOCK = reader.IsDBNull(3) ? null : reader.GetString(3);
                            data.COMPANY_CD = reader.IsDBNull(4) ? null : reader.GetString(4); /*5*/
                            data.RCV_PLANT_CD = reader.IsDBNull(5) ? null : reader.GetString(5);
                            data.DOCK_CD = reader.IsDBNull(6) ? null : reader.GetString(6);
                            data.ORDER_NO = reader.IsDBNull(7) ? null : reader.GetString(7);
                            data.CAR_FAMILY_CD = reader.IsDBNull(8) ? null : reader.GetString(8);
                            data.RE_EXPORT_CD = reader.IsDBNull(9) ? null : reader.GetString(9);
                            data.PART_NO = reader.IsDBNull(10) ? null : reader.GetString(10); /*10*/
                            data.KANBAN_PRINT_ADDRESS = reader.IsDBNull(11) ? null : reader.GetString(11);
                            data.ORDER_TYPE = reader.IsDBNull(12) ? null : reader.GetString(12);
                            data.ORDER_RELEASE_DT = reader.IsDBNull(13) ? (DateTime?)null : reader.GetDateTime(13);
                            data.KANBAN_NO = reader.IsDBNull(14) ? null : reader.GetString(14);
                            data.QTY_PER_CONTAINER = reader.IsDBNull(15) ? 0 : reader.GetInt32(15);  /*15*/
                            data.ORDER_QTY = reader.IsDBNull(16) ? 0 : reader.GetInt32(16);
                            data.ORDER_PLAN_QTY_LOT = reader.IsDBNull(17) ? 0 : reader.GetInt32(17);
                            data.BUILD_OUT_FLAG = reader.IsDBNull(18) ? null : reader.GetString(18);
                            data.BUILD_OUT_QTY = reader.IsDBNull(19) ? null : reader.GetString(19);
                            data.AICO_CEPT_FLAG = reader.IsDBNull(20) ? null : reader.GetString(20); /*20*/

                            data.SUB_SUPP_NAME = reader.IsDBNull(21) ? null : reader.GetString(21);
                            data.PART_NAME = reader.IsDBNull(22) ? null : reader.GetString(22);
                            data.ORDER_MODE = reader.IsDBNull(23) ? null : reader.GetString(23);
                            data.SHIPPING_DT = reader.IsDBNull(24) ? (DateTime?)null : reader.GetDateTime(24);
                            data.ARRIVAL_DT = reader.IsDBNull(25) ? (DateTime?)null : reader.GetDateTime(25); /*25*/
                            data.P_LANE_CD = reader.IsDBNull(26) ? null : reader.GetString(26);
                            data.P_LANE_SEQ = reader.IsDBNull(27) ? null : reader.GetString(27);
                            data.P_LANE_DT = reader.IsDBNull(28) ? (DateTime?)null : reader.GetDateTime(28);
                            data.SUB_ROUTE_CD = reader.IsDBNull(29) ? null : reader.GetString(29);
                            data.SUB_ROUTE_SEQ = reader.IsDBNull(30) ? null : reader.GetString(30); /*30*/
                            data.SUB_ROUTE_DT = reader.IsDBNull(31) ? (DateTime?)null : reader.GetDateTime(31);
                            data.FST_X_DOC_CD = reader.IsDBNull(32) ? null : reader.GetString(32);
                            data.FST_X_PLANT_CD = reader.IsDBNull(33) ? null : reader.GetString(33);
                            data.FST_X_SHIPPING_DOCK_CD = reader.IsDBNull(34) ? null : reader.GetString(34);
                            data.FST_X_DOCK_ARRIVAL_D = reader.IsDBNull(35) ? (DateTime?)null : reader.GetDateTime(35); /*35*/
                            data.FST_X_DOCK_DEPART_DT = reader.IsDBNull(36) ? (DateTime?)null : reader.GetDateTime(36);
                            data.FST_X_DOCK_ROUTE_GRP_CD = reader.IsDBNull(37) ? null : reader.GetString(37);
                            data.FST_X_DOCK_SEQ_NO = reader.IsDBNull(38) ? null : reader.GetString(38);
                            data.FST_X_ROUTE_DT = reader.IsDBNull(39) ? (DateTime?)null : reader.GetDateTime(39);
                            data.SND_X_DOC_CD = reader.IsDBNull(40) ? null : reader.GetString(40); /*40*/

                            data.SND_X_PLANT_CD = reader.IsDBNull(41) ? null : reader.GetString(41);
                            data.SND_X_SHIPPING_DOCK_CD = reader.IsDBNull(42) ? null : reader.GetString(42);
                            data.SND_X_DOCK_ARRIVAL_DT = reader.IsDBNull(43) ? (DateTime?)null : reader.GetDateTime(43);
                            data.SND_X_DOCK_DEPART_DT = reader.IsDBNull(44) ? (DateTime?)null : reader.GetDateTime(44);
                            data.SND_X_DOCK_ROUTE_GRP_CD = reader.IsDBNull(45) ? null : reader.GetString(45); /*45*/
                            data.SND_X_DOCK_SEQ_NO = reader.IsDBNull(46) ? null : reader.GetString(46);
                            data.TRD_X_DOC_CD = reader.IsDBNull(47) ? null : reader.GetString(47);
                            data.TRD_X_PLANT_CD = reader.IsDBNull(48) ? null : reader.GetString(48);
                            data.TRD_X_SHIPPING_DOCK_CD = reader.IsDBNull(49) ? null : reader.GetString(499);
                            data.TRD_X_DOCK_ARRIVAL_DT = reader.IsDBNull(50) ? (DateTime?)null : reader.GetDateTime(50); /*50*/
                            data.TRD_X_DOCK_DEPART_DT = reader.IsDBNull(51) ? (DateTime?)null : reader.GetDateTime(51);
                            data.TRD_X_DOCK_ROUTE_GRP_CD = reader.IsDBNull(52) ? null : reader.GetString(52);
                            data.TRD_X_DOCK_SEQ_NO = reader.IsDBNull(53) ? null : reader.GetString(53);
                            data.TRD_X_ROUTE_DT = reader.IsDBNull(54) ? (DateTime?)null : reader.GetDateTime(54);
                            data.MANIFEST_PRINT_POINT_CD = reader.IsDBNull(55) ? null : reader.GetString(55); /*55*/
                            data.MANIFEST_PRINT_DATE_PLANT = reader.IsDBNull(56) ? null : reader.GetString(56);
                            data.MANIFEST_PRINT_DATE_LOCAL = reader.IsDBNull(57) ? null : reader.GetString(57);
                            data.KANBAN_PRINT_POINT_CD = reader.IsDBNull(58) ? null : reader.GetString(58);
                            data.KANBAN_PRINT_DATE_PLANT = reader.IsDBNull(59) ? null : reader.GetString(59);
                            data.KANBAN_PRINT_DATE_LOCAL = reader.IsDBNull(60) ? null : reader.GetString(60); /*60*/

                            data.CONVEYANCE_ROUTE = reader.IsDBNull(60) ? null : reader.GetString(60);
                            data.FERRY_PORT_ARRIVAL_DT = reader.IsDBNull(61) ? (DateTime?)null : reader.GetDateTime(62);
                            data.FERRY_PORT_DEPART_DT = reader.IsDBNull(63) ? (DateTime?)null : reader.GetDateTime(63);
                            data.PRINT_FLAG = reader.IsDBNull(63) ? null : reader.GetString(63);
                            data.PRINT_DT = reader.IsDBNull(64) ? (DateTime?)null : reader.GetDateTime(64);
                            data.RECEIVE_FLAG = reader.IsDBNull(65) ? null : reader.GetString(65);  /*65*/
                            data.RECEIVE_DT = reader.IsDBNull(66) ? (DateTime?)null : reader.GetDateTime(66);
                            data.USAGE_FLAG = reader.IsDBNull(67) ? null : reader.GetString(67);
                            data.USAGE_DT = reader.IsDBNull(68) ? (DateTime?)null : reader.GetDateTime(68);
                            data.DELETION_FLAG = reader.IsDBNull(69) ? null : reader.GetString(69); 
                            data.DELETION_DT = reader.IsDBNull(70) ? (DateTime?)null : reader.GetDateTime(70); /*70*/
                            data.DROP_STATUS_FLAG = reader.IsDBNull(71) ? null : reader.GetString(71);
                            data.DROP_STATUS_DT = reader.IsDBNull(72) ? (DateTime?)null : reader.GetDateTime(72);
                            data.RECEIVED_QTY = reader.IsDBNull(73) ? 0 : reader.GetInt32(73);
                            data.SAP_FLAG = reader.IsDBNull(74) ? null : reader.GetString(74);
                            data.SAP_DT = reader.IsDBNull(75) ? (DateTime?)null : reader.GetDateTime(75);  /*75*/
                            data.TOTAL_PAG = reader.IsDBNull(76) ? null : reader.GetString(76);
                            data.EKBS_FLAG = reader.IsDBNull(77) ? null : reader.GetString(77);
                            data.EKBS_DT = reader.IsDBNull(78) ? (DateTime?)null : reader.GetDateTime(78);
                            data.PAT_DP_FLAG = reader.IsDBNull(79) ? null : reader.GetString(79);
                            data.PAT_PL_FLAG = reader.IsDBNull(80) ? null : reader.GetString(80);  /*80*/

                            data.RECEIVE_PLANT_NAME = reader.IsDBNull(81) ? null : reader.GetString(81);
                            data.PACKAGE_TYPE = reader.IsDBNull(82) ? null : reader.GetString(82);
                            data.SUPPLIER_INFO1 = reader.IsDBNull(83) ? null : reader.GetString(83);
                            data.SUPPLIER_INFO2 = reader.IsDBNull(84) ? null : reader.GetString(84);
                            data.SUPPLIER_INFO3 = reader.IsDBNull(85) ? null : reader.GetString(85);  /*85*/
                            data.PRINT_CD = reader.IsDBNull(86) ? null : reader.GetString(86);
                            data.IMPORTER_INFO1 = reader.IsDBNull(87) ? null : reader.GetString(87);
                            data.IMPORTER_INFO2 = reader.IsDBNull(88) ? null : reader.GetString(88);
                            data.IMPORTER_INFO3 = reader.IsDBNull(89) ? null : reader.GetString(89); 
                            data.IMPORTER_INFO4 = reader.IsDBNull(90) ? null : reader.GetString(90); /*90*/
                            data.PART_BARCODE = reader.IsDBNull(91) ? null : reader.GetString(91);
                            data.MOD_DST_CD = reader.IsDBNull(92) ? null : reader.GetString(92);
                            data.CASE_NO = reader.IsDBNull(93) ? null : reader.GetString(93);
                            data.PLN_PCK_DT = reader.IsDBNull(94) ? (DateTime?)null : reader.GetDateTime(94);  
                            data.BOX_NO = reader.IsDBNull(95) ? null : reader.GetString(95); /*95*/
                            data.CONT_SNO = reader.IsDBNull(96) ? null : reader.GetString(96);
                            data.PROCESS_TYPE = reader.IsDBNull(97) ? null : reader.GetString(97);
                            data.REMARK = reader.IsDBNull(98) ? null : reader.GetString(98);
                            data.SUPPLIER_CD = reader.IsDBNull(99) ? null : reader.GetString(99);
                            data.SUPPLIER_PLANT_CD = reader.IsDBNull(100) ? null : reader.GetString(100);  /*100*/

                            data.SHIP_TO_PARTY = reader.IsDBNull(101) ? null : reader.GetString(101);
                            data.ADM_ORDER_TYPE = reader.IsDBNull(102) ? null : reader.GetString(102);
                            data.MANIFEST_ITEM_NO = reader.IsDBNull(103) ? null : reader.GetString(103);
                            datas.Add(data);
                        }
                    }



                    // Declare MemoryStream outside the using block
                    MemoryStream memoryStream = new MemoryStream();
                    StreamWriter writer = new StreamWriter(memoryStream, Encoding.UTF8);
                    foreach (var row in datas)
                    {
                        writer.WriteLine(
                           $"{row.MANIFEST_NO}\t{row.SUB_SUPP_CD}\t{row.SUB_SUPP_PLANT}\t{row.SHIPPING_DOCK}\t{row.COMPANY_CD}\t" +
                           $"{row.RCV_PLANT_CD}\t{row.DOCK_CD}\t{row.ORDER_NO}\t{row.CAR_FAMILY_CD}\t{row.PART_NO}\t" + /*10*/

                           $"{row.KANBAN_PRINT_ADDRESS}\t{row.ORDER_TYPE}\t{row.ORDER_RELEASE_DT}\t{row.KANBAN_NO}\t{row.QTY_PER_CONTAINER}\t" +
                           $"{row.ORDER_QTY}\t{row.ORDER_PLAN_QTY_LOT}\t{row.BUILD_OUT_FLAG}\t{row.BUILD_OUT_QTY}\t{row.AICO_CEPT_FLAG}\t" + /*20*/

                           $"{row.SUB_SUPP_NAME}\t{row.PART_NAME}\t{row.ORDER_MODE}\t{row.SHIPPING_DT}\t{row.ARRIVAL_DT}\t" +
                           $"{row.P_LANE_CD}\t{row.P_LANE_SEQ}\t{row.P_LANE_DT}\t{row.SUB_ROUTE_CD}\t{row.SUB_ROUTE_SEQ}\t" + /*30*/

                           $"{row.SUB_ROUTE_DT}\t{row.FST_X_DOC_CD}\t{row.FST_X_PLANT_CD}\t{row.FST_X_SHIPPING_DOCK_CD}\t{row.FST_X_DOCK_ARRIVAL_D}\t" +
                           $"{row.FST_X_DOCK_DEPART_DT}\t{row.FST_X_DOCK_ROUTE_GRP_CD}\t{row.FST_X_DOCK_SEQ_NO}\t{row.FST_X_ROUTE_DT}\t{row.SND_X_DOC_CD}\t" + /*40*/

                           $"{row.SND_X_PLANT_CD}\t{row.SND_X_SHIPPING_DOCK_CD}\t{row.SND_X_DOCK_ARRIVAL_DT}\t{row.SND_X_DOCK_DEPART_DT}\t{row.SND_X_DOCK_ROUTE_GRP_CD}\t" +
                           $"{row.SND_X_DOCK_SEQ_NO}\t{row.TRD_X_DOC_CD}\t{row.TRD_X_PLANT_CD}\t{row.TRD_X_SHIPPING_DOCK_CD}\t{row.TRD_X_DOCK_ARRIVAL_DT}\t" + /*50*/

                           $"{row.TRD_X_DOCK_DEPART_DT}\t{row.TRD_X_DOCK_ROUTE_GRP_CD}\t{row.TRD_X_DOCK_SEQ_NO}\t{row.TRD_X_ROUTE_DT}\t{row.MANIFEST_PRINT_POINT_CD}\t" +
                           $"{row.MANIFEST_PRINT_DATE_PLANT}\t{row.MANIFEST_PRINT_DATE_LOCAL}\t{row.KANBAN_PRINT_POINT_CD}\t{row.KANBAN_PRINT_DATE_PLANT}\t{row.KANBAN_PRINT_DATE_LOCAL}\t" + /*60*/

                           $"{row.CONVEYANCE_ROUTE}\t{row.FERRY_PORT_ARRIVAL_DT}\t{row.PRINT_FLAG}\t{row.PRINT_DT}\t{row.RECEIVE_FLAG}\t" +
                           $"{row.RECEIVE_DT}\t{row.USAGE_FLAG}\t{row.USAGE_DT}\t{row.DELETION_FLAG}\t{row.DELETION_DT}\t" + /*70*/

                           $"{row.DROP_STATUS_FLAG}\t{row.DROP_STATUS_DT}\t{row.RECEIVED_QTY}\t{row.SAP_FLAG}\t{row.SAP_DT}\t" +
                           $"{row.TOTAL_PAG}\t{row.EKBS_FLAG}\t{row.EKBS_DT}\t{row.PAT_DP_FLAG}\t{row.PAT_PL_FLAG}\t" + /*80*/

                           $"{row.RECEIVE_PLANT_NAME}\t{row.PACKAGE_TYPE}\t{row.SUPPLIER_INFO1}\t{row.SUPPLIER_INFO2}\t{row.SUPPLIER_INFO3}\t" +
                           $"{row.PRINT_CD}\t{row.IMPORTER_INFO1}\t{row.IMPORTER_INFO2}\t{row.IMPORTER_INFO3}\t{row.IMPORTER_INFO4}\t" + /*90*/

                           $"{row.PART_BARCODE}\t{row.MOD_DST_CD}\t{row.CASE_NO}\t{row.PLN_PCK_DT}\t{row.BOX_NO}\t" +
                           $"{row.CONT_SNO}\t{row.PROCESS_TYPE}\t{row.REMARK}\t{row.SUPPLIER_CD}\t{row.SUPPLIER_PLANT_CD}\t" + /*100*/

                           $"{row.SHIP_TO_PARTY}\t{row.ADM_ORDER_TYPE}\t{row.MANIFEST_ITEM_NO}");
                           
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
