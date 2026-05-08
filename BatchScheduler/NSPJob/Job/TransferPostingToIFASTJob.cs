using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Dapper;
using NSPJob.Models.InterfaceDeliveryNoteASNtoSurrounding;
using System.Text;
using System.Transactions;
using System.Data.Common;
using System.Net;
using System.IO;
using FluentFTP;
using NSPJob.Models.Common;
using System;
using System.Diagnostics;
using Microsoft.VisualBasic;
using System.Drawing;
using System.IO.Compression;
using NSPJob.Models.TransferDataToIFAST;


namespace NSPJob.Job
{
    public class TransferPostingToIFASTJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "TPS02";
        private string ModuleId = "TP";
        private string ProcessName = "Transfer Data to IFAST";
        private string JobType = "";
        public int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;
        private string apiUrl = "";

        static string Dir = AppDomain.CurrentDomain.BaseDirectory  + @"\Sql\";

        public TransferPostingToIFASTJob(IConfiguration configuration)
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

                processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);
                Log.Info(context, "Process Id : " + processId.ToString());
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transfer Data to IFAST" }, "Start Log", UserId);

                string sqlInterface = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/GetMInterface.sql"));
                apiUrl = sqlConnection.QueryFirstOrDefault<string>(sqlInterface, null, sqlTransaction);

                if (!string.IsNullOrEmpty(apiUrl))
                {
                    sqlTransaction = sqlConnection.BeginTransaction();

                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Get data Stock from NSP" }, "Get Data from TB_R_STOCK", UserId);
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/GetStock.sql"));
                    var data = sqlConnection.Query<Stock>(sql, null, sqlTransaction);
                    var errorFound = 0;
                    if (data.Any())
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Get Data Stock" }, "Get Data from TB_R_STOCK", UserId);
                        sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/InsertStock.sql"));
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Insert Data Stock" }, "Insert Data from TB_R_STOCK", UserId);
                        var p = new DynamicParameters();
                        p.Add("@PROCESS_ID", processId);
                        p.Add("@USER_ID", UserId);
                        sqlConnection.Execute(sql, p, sqlTransaction, commandTimeout: 1800);

                        DoTransferPosting(context, processId, sqlConnection, sqlTransaction, ref errorFound);
                    }
                    else
                    {
                        errorFound++;
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error found : Error Get Data Stock not found" }, "Get Data from TB_R_STOCK", UserId);
                        DoTransferPosting(context, processId, sqlConnection, sqlTransaction, ref errorFound);
                    }


                    if (errorFound == 0)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { ProcessName }, "End Process", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "0");

                    }
                    else
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
                    }

                    sqlTransaction.Commit();
                }
                else {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error found : Master Interface TRANSFER_POSTING_TO_IFAST not found" }, "Error Catch", UserId);
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
                }
                
            }
            catch (Exception e)
            {
                if (sqlTransaction != null)
                {
                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Transfer Data to IFAST", UserId);
                        sqlTransaction.Rollback();
                    }

                    if (e.Message.Contains("404"))
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"FTP not Found" }, "Error 404", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "3");
                    }
                    else
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "3");
                    }

                    isJobSuccess = false;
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

        private void DoTransferPosting(PerformContext context, int processId, SqlConnection sqlConnection, SqlTransaction sqlTransaction, ref int errorFound)
        {
            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Get data Transfer Posting" }, "Get data Transfer Posting", UserId);
            string sTransferPosting = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/GetTransferPosting.sql"));
            var dTransferPosting = sqlConnection.Query(sTransferPosting, null, sqlTransaction);

            StringBuilder tp = new StringBuilder("");
            if (dTransferPosting.Any())
            {
                #region create csv file
                for (int i = 0; i < CsvCol.Count; i++)
                {
                    if (i < CsvCol.Count - 1)
                    {
                        tp.Append(Quote(CsvCol[i].Text)); tp.Append(CSV_SEP);
                    }
                    if (i == CsvCol.Count - 1)
                    { tp.Append(Quote(CsvCol[i].Text)); }
                }

                tp.Append(Environment.NewLine);

                foreach (var d in dTransferPosting)
                {
                    csvAddLine(tp, new string[] {
                            Equs(d.PROCESS_ID),
                            Equs(d.PROCESS_KEY),
                            Equs(d.SYSTEM_SOURCE),
                            Equs(d.CLIENT_ID),
                            Equs(d.MOVEMENT_TYPE),
                            Equs(d.DOC_DT),
                            Equs(d.POSTING_DT),
                            Equs(d.REF_NO),
                            Equs(d.MAT_DOC_DESC),
                            Equs(d.IM_PERIOD),
                            Equs(d.IM_YEAR),
                            Equs(d.SND_PART_NO),
                            Equs(d.SND_PROD_PURPOSE_CD),
                            Equs(d.SND_SOURCE_TYPE),
                            Equs(d.SND_PLANT_CD),
                            Equs(d.SND_SLOC_CD),
                            Equs(d.SND_BATCH_NO),
                            Equs(d.RCV_PART_NO),
                            Equs(d.RCV_PROD_PURPOSE_CD),
                            Equs(d.RCV_SOURCE_TYPE),
                            Equs(d.RCV_PLANT_CD),
                            Equs(d.RCV_SLOC_CD),
                            Equs(d.RCV_BATCH_NO),
                            Equs(d.QUANTITY),
                            Equs(d.UOM),
                            Equs(d.CREATED_BY),
                            Equs(d.CREATED_DT)
                            }
                    );
                }

                string fileFormatNm = "TRANSFER_POSTING";
                var cek = tp.ToString();

                Byte[] bin = UTF8Encoding.UTF8.GetBytes(tp.ToString());
                string DownloadDirectory = "Temp/TP/" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "/";
                string downdir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DownloadDirectory);

                System.IO.Directory.CreateDirectory(downdir);

                var pathfile = Path.Combine(downdir, fileFormatNm + ".csv");

                System.IO.File.WriteAllBytes(pathfile, bin);
                #endregion

                #region create zip file
                string ZipFilename = downdir + fileFormatNm + ".zip";
                using (ZipArchive newFile = ZipFile.Open(ZipFilename, ZipArchiveMode.Create))
                {
                    newFile.CreateEntryFromFile(pathfile, fileFormatNm + ".csv", CompressionLevel.Fastest);
                }

                Dictionary<string, object> dataTp = new Dictionary<string, object>();
                dataTp["Username"] = "abi";
                dataTp["SystemSource"] = "NSP";
                dataTp["File"] = new Models.Common.FormFile() { Name = Path.GetFileName(ZipFilename), ContentType = MimeUtil.GetMimeType(Path.GetExtension(ZipFilename)), FilePath = ZipFilename }; //ZipFilename;

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Send CSV to IFAST" }, "Send Data CSV to IFAST", UserId);

                response isResult = WebAPIUtil.RequestFile<SendICSRes>(dataTp, "TPInterface", null, "POST", apiUrl);

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Read JSON IFAST" }, "Read data result from IFAST", UserId);


                if (isResult.MESSAGE_TEXT != null)
                {
                    if (!isResult.MESSAGE_TEXT.ToLower().Contains("success"))
                    {
                        errorFound++;
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Error found : " + isResult.MESSAGE_TEXT +", PROCESS_ID : "+isResult.PROCESS_ID}, "Read data result from IFAST", UserId);
                        
                        string updateFlag = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/UpdateFailedFlag.sql"));
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Error Update Flag on TB_R_STOCK AND TB_R_TRANSFER_POSTING from NSP" }, "Update Flag", UserId);
                        var update = sqlConnection.Execute(updateFlag, null, sqlTransaction, commandTimeout: 1800);
                    }
                    else
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Send File CSV to IFAST Success, PROCESS_ID : "+isResult.PROCESS_ID }, "Send File CSV to IFAST", UserId);

                        
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfuly Update Flag on TB_R_STOCK AND TB_R_TRANSFER_POSTING from NSP" }, "Update Flag", UserId);
                        string updateFlag = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/UpdateFlag.sql"));
                        var update = sqlConnection.Execute(updateFlag, null, sqlTransaction, commandTimeout: 1800);
                    }
                }

                Directory.Delete(downdir, true);
                #endregion
            }
            else {
                errorFound++;
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Error found : Error Get Data Transfer Posting not found" }, "Get data Transfer Posting", UserId);
            }
        }


        #region CSV Function
        private string _csv_sep;
        private string CSV_SEP
        {
            get
            {
                if (string.IsNullOrEmpty(_csv_sep))
                {

                    //_csv_sep = ConfigurationManager.AppSettings["CSV_SEPARATOR"];
                    _csv_sep = ",";//System.Globalization.CultureInfo.CurrentCulture.TextInfo.ListSeparator;
                    if (string.IsNullOrEmpty(_csv_sep)) _csv_sep = ",";
                }
                return _csv_sep;
            }
        }

        public void csvAddLine(StringBuilder b, string[] values)
        {
            string SEP = CSV_SEP;
            for (int i = 0; i < values.Length - 1; i++)
            {
                b.Append(values[i]); b.Append(SEP);
            }
            b.Append(values[values.Length - 1]);
            b.Append(Environment.NewLine);
        }

        private List<CsvColumn> CsvCol = CsvColumn.Parse(
             "PROCESS_ID|C|20|0|PROCESS_ID;" +
             "PROCESS_KEY|C|20|0|PROCESS_KEY;" +
             "SYSTEM_SOURCE|C|10|0|SYSTEM_SOURCE;" +
             "CLIENT_ID|C|20|1|CLIENT_ID;" +
             "MOVEMENT_TYPE|C|20|1|MOV_TYPE;" +
             "DOC_DT|C|30|1|DOC_DT;" +
             "POSTING_DT|C|30|1|POSTING_DT;" +
             "REF_NO|C|16|1|REF_NO;" +
             "MAT_DOC_DESC|C|50|1|MAT_DOC_DESC;" +
             "IM_PERIOD|C|30|1|IM_PERIOD;" +
             "IM_YEAR|C|30|1|IM_YEAR;" +
             "SND_PART_NO|C|20|1|SND_PART_NO;" +
             "SND_PROD_PURPOSE_CD|C|20|1|SND_PROD_PURPOSE_CD;" +
             "SND_SOURCE_TYPE|C|20|1|SND_SOURCE_TYPE;" +
             "SND_PLANT_CD|C|20|1|SND_PLANT_CD;" +
             "SND_SLOC_CD|C|20|1|SND_SLOC_CD;" +
             "SND_BATCH_NO|C|20|1|SND_BATCH_NO;" +
             "RCV_PART_NO|C|20|1|RCV_PART_NO;" +
             "RCV_PROD_PURPOSE_CD|C|20|1|RCV_PROD_PURPOSE_CD;" +
             "RCV_SOURCE_TYPE|C|20|1|RCV_SOURCE_TYPE;" +
             "RCV_PLANT_CD|C|20|1|RCV_PLANT_CD;" +
             "RCV_SLOC_CD|C|20|1|RCV_SLOC_CD;" +
             "RCV_BATCH_NO|C|20|1|RCV_BATCH_NO;" +
             "QUANTITY|C|20|1|QUANTITY;" +
             "UOM|C|20|1|UOM;" +
             "CREATED_BY|C|20|1|CREATED_BY;" +
             "CREATED_DT|C|30|1|CREATED_DT;")
             ;

        private string Quote(string s)
        {
            return s != null ? "\"" + s + "\"" : s;
        }

        /// <summary>
        /// put Equal Sign in front and quote char to prevent 'numerization' by Excel
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        private string Equs(string s)
        {
            string separator = ",";// System.Globalization.CultureInfo.CurrentCulture.TextInfo.ListSeparator;
            if (s != null)
            {
                if (s.Contains(separator))
                {
                    s = "\"" + s + "\"";
                }
                else
                {
                    s = "\"" + s + "\"";//s = "=\"" + s + "\"";
                }
            }
            return s;
        }

        public class CsvColumn
        {
            public string Text { get; set; }
            public string Column { get; set; }
            public string DataType { get; set; }
            public int Len { get; set; }
            public int Mandatory { get; set; }

            public static List<CsvColumn> Parse(string v)
            {
                List<CsvColumn> l = new List<CsvColumn>();

                string[] x = v.Split(';');


                for (int i = 0; i < x.Length; i++)
                {
                    string[] y = x[i].Split('|');
                    CsvColumn me = null;
                    if (y.Length >= 4)
                    {
                        int len = 0;
                        int mandat = 0;
                        int.TryParse(y[2], out len);
                        int.TryParse(y[3], out mandat);
                        me = new CsvColumn()
                        {
                            Text = y[0],
                            DataType = y[1],
                            Len = len,
                            Mandatory = mandat
                        };
                        l.Add(me);
                    }

                    if (y.Length > 4 && me != null)
                    {
                        me.Column = y[4];
                    }
                }
                return l;
            }


        }
        #endregion
    }
}
