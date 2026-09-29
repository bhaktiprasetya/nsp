using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using Microsoft.Office.Interop.Excel;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NSPBatch.Common.Upload;
using NSPBatch.InvoiceVerification;
using OfficeOpenXml;
using Oracle.ManagedDataAccess.Client;
//using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DataTable = System.Data.DataTable;
//using LicenseContext = OfficeOpenXml.LicenseContext;

namespace NSPBatch.ReportPainter
{
     class ReportPainterMain : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ReportPainterMain));
        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;

            Dictionary<String, Object> result = new Dictionary<string, object>();
            int ErrorFlag = 0;
            String reportBatchName = "Report Painter Batch";
            String ProcessSts = "";
            InvoiceVerificationDTO commonDto = new InvoiceVerificationDTO();
            commonDto.ProcessId = Int32.Parse(processId);
            commonDto.UserId = userId;
            commonDto.FunctionId = "0403";

            
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD001I", new String[] { reportBatchName }, "Start log", userId);

                var pathDownload = CSTDSystemMasterHelper.GetValue("0403", "PATH_DOWNLOAD");
                var resChar = CSTDSystemMasterHelper.GetValue("0402", "RESTRICTED_CHAR");

                if (string.IsNullOrEmpty(pathDownload))
                {
                    throw new Exception("Please setup pathdownload");
                }

                if (!Directory.Exists(pathDownload))
                {
                    throw new Exception($"Directory {pathDownload} not exists");
                }

                //CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Lock Checking" }, "Lock Checking", userId);

                //var startLock = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CheckLock", commonDto);
                //if ( startLock[0].FUNCTION_LOCKED == 1)
                //{
                    //CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD001E", new String[] { startLock[0].RUN_PROCESS_ID.ToString() }, "Lock Checking", userId);

                    //ErrorFlag = 1;
                //}
                if(true)  //else
                {

                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Retrieve Report Painter Data" }, "Retrieve Data", userId);

                    var parameter = reportParameters[3].Split('#');
                    var reportId = parameter[0];
                    ReportPainterDTO dtx = new ReportPainterDTO();
                    dtx.ReportPainterId = reportId;
                    // Ambil 3 digit pertama sebagai dbKey
                    string dbKey = reportId.Substring(0, 3).ToLower();
                    dtx.UserId = userId;
                    var header = CSTDMapper.Instance().QueryForObject<ReportPainterHeader>("ReportPainter.GetHeader", dtx);

                    if (header == null)
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD004E", new String[] { $"Report Id: {reportId}","Master Report Painter" }, "Retrieve Data", userId);

                        ErrorFlag = 1;
                    }
                    else
                    {

                        var variableList = CSTDMapper.Instance().QueryForList<ReportPainterDetail>("ReportPainter.GetDetail", dtx);

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Query Generator", userId);


                        //CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Validate Query", userId);

                        //var listWord = resChar.Split(';');
                        //foreach (var w in listWord)
                        //{
                        //    if (header.Query.Contains(w))
                        //    {
                        //        ErrorFlag = 1;
                        //        break;
                        //    }
                        //}

                        //if (ErrorFlag == 1)
                        //{
                        //    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSP0401002E", new String[] { resChar }, "Validate Query", userId);

                        //}
                        //else
                        //{

                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text", userId);


                            string connStr;
                            DbConnection connection;
                            DbCommand command;
                            DbDataAdapter adapter;

                            switch (dbKey)
                            {
                                case "spe": //spex
                                    connStr = CSTDMapper.SpexInstance().DataSource.ConnectionString;
                                    connection = new SqlConnection(connStr);
                                    command = new SqlCommand();
                                    adapter = new SqlDataAdapter((SqlCommand)command);
                                    break;

                                case "ifa": //ifast
                                    connStr = CSTDMapper.IfastInstance().DataSource.ConnectionString;
                                    connection = new SqlConnection(connStr);
                                    command = new SqlCommand();
                                    adapter = new SqlDataAdapter((SqlCommand)command);
                                    break;

                                case "rcs": //rcs
                                    connStr = CSTDMapper.IfastInstance().DataSource.ConnectionString;
                                    connection = new SqlConnection(connStr);
                                    command = new SqlCommand();
                                    adapter = new SqlDataAdapter((SqlCommand)command);
                                    break;

                                case "ipp": //ipp
                                    connStr = CSTDMapper.IppcsInstance().DataSource.ConnectionString;
                                    connection = new SqlConnection(connStr);
                                    command = new SqlCommand();
                                    adapter = new SqlDataAdapter((SqlCommand)command);
                                    break;

                                case "nsp":
                                    connStr = CSTDMapper.Instance().DataSource.ConnectionString; // default NSP
                                    connection = new SqlConnection(connStr);
                                    command = new SqlCommand();
                                    adapter = new SqlDataAdapter((SqlCommand)command);
                                    break;

                                case "sur": // Oracle surrounding
                                    connStr = CSTDMapper.SurroundingInstance().DataSource.ConnectionString;
                                    connection = new OracleConnection(connStr);
                                    command = new OracleCommand();
                                    adapter = new OracleDataAdapter((OracleCommand)command);
                                    break;

                                default:
                                    throw new Exception($"Unknown dbKey: {dbKey}");
                            }

                            var dsx = new DataSet();
                            DataTable dataTable = new DataTable();

                            using (connection)
                            using (adapter)
                            {
                                connection.Open();
                                command.Connection = connection;
                                command.CommandText = header.Query;
                                command.CommandType = CommandType.Text;

                                int index = 1;
                                foreach (var item in variableList)
                                {
                                    var val = "";
                                    if (parameter.Length > index)
                                    {
                                        val = parameter[index];
                                    }

                                    if (command is SqlCommand sqlCmd)
                                        sqlCmd.Parameters.AddWithValue(item.VariableName, val);
                                    else if (command is OracleCommand oraCmd)
                                        oraCmd.Parameters.Add(new OracleParameter(item.VariableName, val));

                                    index++;
                                }

                                adapter.Fill(dataTable);
                            }


                            //var connStr = mapper.DataSource.ConnectionString;


                            //var connStr = CSTDMapper.Instance().DataSource.ConnectionString;
                            /*
                            var dsx = new DataSet();

                            using (SqlConnection connection = new SqlConnection(connStr))
                            {
                                // Create the command and set its properties.
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text 1", userId);
                                SqlCommand command = new SqlCommand();
                                command.Connection = connection;
                                command.CommandText = header.Query;
                                command.CommandTimeout = 0;
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text 2", userId);
                                int index = 1;
                                foreach (var item in variableList)
                                {
                                    var val = "";
                                    if (parameter.Length > index)
                                    {
                                        val = parameter[index];
                                    }
                                    command.Parameters.AddWithValue(item.VariableName, val);
                                    index++;
                                }
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text 3", userId);
                                command.CommandType = CommandType.Text;
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text 4", userId);
                                connection.Open();
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text 5", userId);
                                command.ExecuteNonQuery();
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text 6", userId);
                                var adapter = new SqlDataAdapter(command);
                                adapter.SelectCommand.CommandTimeout = 0; // Optional: Set command timeout to infinity
                                adapter.UpdateBatchSize = 1000000; // Adjust batch size as needed
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text 7", userId);
                                adapter.Fill(dsx);
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Get Query Text 8", userId);
                            }


                            int totalData = dsx.Tables[0].Rows.Count;
                            */

                            //var dsx = new DataSet();
                            //DataTable dataTable = new DataTable();
                            //using (SqlConnection connection = new SqlConnection(connStr))
                            //{
                            //    connection.Open();

                            //    SqlCommand command = new SqlCommand();
                            //    command.Connection = connection;
                            //    command.CommandText = header.Query;
                            //    command.CommandTimeout = 0;
                            //    int index = 1;
                            //    foreach (var item in variableList)
                            //    {
                            //        var val = "";
                            //        if (parameter.Length > index)
                            //        {
                            //            val = parameter[index];
                            //        }
                            //        command.Parameters.AddWithValue(item.VariableName, val);
                            //        index++;
                            //    }

                            //    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            //    {
                            //        adapter.Fill(dataTable);

                            //    }
                            //}



                            //int totalData = dsx.Tables[0].Rows.Count;
                            int totalData = dataTable.Rows.Count;
                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Query Generator" }, "Total Data :"+ totalData.ToString(), userId);

                            if (totalData > header.Limit)
                            {
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD028E", new String[] { "Total retrieved data", $"{header.Limit}" }, "Limit Checking", userId);

                                ErrorFlag = 1;
                            }
                            else //valid
                            {
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Excel File Generation" }, "Convert data to dataset table", userId);

                                // Generate CSV file
                                string fn = $"{header.ReportName.Replace(" ", "_")}_{DateTime.Now:yyyyMMddhhmmss}.xlsx";
                                string FullPath = System.IO.Path.Combine(pathDownload, fn);
                                ConvertDataTableToExcel(dataTable,FullPath);


                                //GenerateCsv(dataTable, FullPath);
                                /*
                                var dt2 = Convert2(dsx.Tables[0]);

                                DataSet ds = new DataSet();
                                ds.Tables.Add(dt2);
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Excel File Generation" }, "Write result to excel", userId);

                                string fn = $"{header.ReportName.Replace(" ", "_")}_{DateTime.Now:yyyyMMddhhmmss}.xls";
                                string filename = System.IO.Path.Combine(pathDownload, fn);

                                //easy one to convert to xls
                                //ExcelLibrary.DataSetHelper.CreateWorkbook(filename, ds);



                                using (FileStream stream = new FileStream(filename, FileMode.Create, FileAccess.Write))
                                {
                                    IWorkbook wb = new XSSFWorkbook();

                                    ICellStyle dataStyle = wb.CreateCellStyle();
                                    dataStyle.BorderBottom = dataStyle.BorderLeft = dataStyle.BorderRight = dataStyle.BorderTop = BorderStyle.Thin;

                                    ICellStyle headerStyle = wb.CreateCellStyle();
                                    headerStyle.BorderBottom = headerStyle.BorderLeft = headerStyle.BorderRight = headerStyle.BorderTop = BorderStyle.Thin;
                                    headerStyle.FillForegroundColor = 5;
                                    headerStyle.FillPattern = FillPattern.ThinHorizontalBands;


                                    ISheet sheet = wb.CreateSheet("Sheet1");
                                    ICreationHelper cH = wb.GetCreationHelper();

                                    IRow rowHeader = sheet.CreateRow(0);
                                    for (int i = 0; i < dt2.Columns.Count; i++)
                                    {
                                        ICell cell = rowHeader.CreateCell(i);
                                        cell.SetCellValue(cH.CreateRichTextString(dt2.Columns[i].ToString()));
                                        cell.CellStyle = headerStyle;
                                    }

                                    for (int i = 0; i < dt2.Rows.Count; i++)
                                    {
                                        IRow row = sheet.CreateRow(i + 1);
                                        for (int j = 0; j < dt2.Columns.Count; j++)
                                        {
                                            ICell cell = row.CreateCell(j);
                                            cell.SetCellValue(cH.CreateRichTextString(dt2.Rows[i].ItemArray[j].ToString()));
                                            cell.CellStyle = dataStyle;
                                        }
                                    }
                                    wb.Write(stream);
                                }

                                */
                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSP0403001I", new String[] { $"<a href=../File/Download?file={FullPath}>{fn}</a>" }, "Download Link File", userId);

                                CSTDMapper.Instance().QueryForObject<ReportPainterHeader>("ReportPainter.UpdateLastDownload", dtx);
                            }
                        //}
                    }
                }
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Release Lock" }, "Release Lock", userId);

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Delete data from lock table" }, "Release Lock", userId);
                //CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.ReleaseLock", commonDto);


                //step 17 Create Log End And Update Log Header
                Console.WriteLine("Step 17. Create Log End And Update Log Header");

                if (ErrorFlag == 0)
                {
                    ProcessSts = "0";
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD004I", new String[] { reportBatchName }, "End Process", userId);
                    CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, ProcessSts, userId);

                }
                else
                {
                    ProcessSts = "2";
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD003I", new String[] { reportBatchName }, "End Process", userId);
                    CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, ProcessSts, userId);

                }
            }
            //catch (Exception e)
            //{
            //    log.Error("", e);
            //    ProcessSts = "2";
            //    Console.WriteLine(e.Message);
            //    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Delete data from lock table" }, "Release Lock", userId);
            //    //CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.ReleaseLock", commonDto);
            //    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD019E", new String[] { e.Message }, "", userId);
            //     CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD003I", new String[] { reportBatchName }, "End Process", userId);
            //        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, ProcessSts, userId);
            //}

            catch (Exception e)
            {
                log.Error("", e);
                ProcessSts = "2";

                string userFriendlyMessage = e.Message;
                string tableName = "";

                // Deteksi error permission denied
                if (e.Message.Contains("The SELECT permission was denied"))
                {
                    // Cari nama tabel dari pesan error
                    int startIndex = e.Message.IndexOf("object '");
                    if (startIndex >= 0)
                    {
                        startIndex += "object '".Length;
                        int endIndex = e.Message.IndexOf("'", startIndex);
                        if (endIndex > startIndex)
                        {
                            tableName = e.Message.Substring(startIndex, endIndex - startIndex);
                        }
                    }

                    userFriendlyMessage = $"You don’t have permission to access data in table '{tableName}'. Please contact the system administrator.";
                }

                Console.WriteLine(userFriendlyMessage);

                // Log detail proses
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Delete data from lock table" }, "Release Lock", userId);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD019E", new String[] { userFriendlyMessage }, "", userId);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD003I", new String[] { reportBatchName }, "End Process", userId);
                CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, ProcessSts, userId);
            }
            finally
            {
                if (con != null)
                {
                    //CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    con.Close();
                }
            }
            return result;
        }

        static void ConvertDataTableToExcel(DataTable dt, string filePath)
        {
            //ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            // EPPlus 8+ requires using the static ExcelPackage.License property to declare license usage.
            // Use SetNonCommercialOrganization or SetNonCommercialPersonal for non-commercial usage.
            // Replace the organization name below with an appropriate value for your project/environment.
            ExcelPackage.License.SetNonCommercialOrganization("NSPBatch");
            

            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");

                // Add column headers
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    ws.Cells[1, col + 1].Value = dt.Columns[col].ColumnName;
                    ws.Cells[1, col + 1].Style.Font.Bold = true;
                    ws.Cells[1, col + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells[1, col + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells[1, col + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // Add rows
                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    for (int col = 0; col < dt.Columns.Count; col++)
                    {
                        //ws.Cells[row + 2, col + 1].Value = dt.Rows[row][col];
                        var cell = ws.Cells[row + 2, col + 1];
                        cell.Value = dt.Rows[row][col];
                        if (dt.Columns[col].DataType == typeof(DateTime))
                        {
                            cell.Style.Numberformat.Format = "yyyy-mm-dd hh:mm:ss"; // Custom format for DateTime
                        }
                        else if (dt.Columns[col].DataType == typeof(string))
                        {
                            cell.Style.Numberformat.Format = "@"; // Text format
                        }
                    }
                }

                // AutoFit columns
                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                // Save the Excel file
                FileInfo fi = new FileInfo(filePath);
                pck.SaveAs(fi);
            }
        }

        static void GenerateCsv(DataTable dataTable,string filePath)
        {
            char delimiter = ','; // Change delimiter as needed
            string textQualifier = "\""; // Use double quotes as text qualifier
            // Write data to CSV file
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // Write column headers
                foreach (DataColumn column in dataTable.Columns)
                {
                    writer.Write($"{textQualifier}{column.ColumnName}{textQualifier}{delimiter}");
                }
                writer.WriteLine();

                // Write data rows
                foreach (DataRow row in dataTable.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        writer.Write($"{textQualifier}{item}{textQualifier}{delimiter}");
                    }
                    writer.WriteLine();
                }
            }

        }

        private DataTable Convert2(DataTable dt1)
        {
            DataTable dt2 = dt1.Clone();

            // Alter all columns datatype
            foreach (DataColumn col in dt2.Columns)
                col.DataType = typeof(string);

            // Import all rows from existing table
            foreach (DataRow row in dt1.Rows)
                dt2.ImportRow(row);

            foreach (DataRow row in dt2.Rows)
            {
                foreach (DataColumn column in dt2.Columns)
                {
                    row[column] = row[column].ToString();
                }
            }

            return dt2;
        }

    }
}
