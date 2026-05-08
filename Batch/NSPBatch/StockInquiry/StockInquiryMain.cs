using Common.STD.Base;
using Common.STD.Util;
using Dapper;
using FluentFTP;
//using Hangfire.RecurringJobExtensions;
//using Hangfire.Server;
using Microsoft.VisualBasic;
using NSPBatch.Common;
//using NSPJob.Models.Common;
//using NSPJob.Models.InterfaceDeliveryNoteASNtoSurrounding;
using NSPJob.Util;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;


namespace NSPBatch.StockInquiry
{
    public class StockInquiryMain : CSTDBaseReport
    {
        //private readonly IConfiguration _configuration;
        //private string rscConnString;
        //private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        //private string FunctionId = "TPS02";
        //private string ModuleId = "TP";
        private string ProcessName = "Transfer Data to IFAST";
        public int ErrorFlag = 0;
        //private string ErrorMessage = "";
        //int _chunkRowLimit = 4000;
        private string apiUrl = "";

        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        //public TransferPostingToIFASTMain(IConfiguration configuration)
        //{
        //_configuration = configuration;
        //rscConnString = _configuration.GetConnectionString("nsp");
        //}

        //[SkipConcurrentExecution(5)]
        //[SkipWhenPreviousJobIsRunning]
        //public void Execute(PerformContext context)
        //{
        //    //Log.Info(context, "Worker running at:" + DateTimeOffset.Now);//# context.WriteLine("Worker running at:" + DateTimeOffset.Now);
        //    #region Do Stuff
        //    isJobSuccess = true;
        //    JobType = context.GetJobData<String>("JobType");
        //    try
        //    {
        //        Task task = ProcessData(context);
        //        task.Wait();
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(context, ex, "Error occured while execute sp!");
        //        isJobSuccess = false;

        //    }

        //    #endregion

        //    Log.Info(context, "Worker ended for SP: " + DateTimeOffset.Now);
        //    if (!isJobSuccess)
        //    {
        //        throw new JobFailedException("Job Failed");
        //    }
        //}


    public static void updateFlagFailed(SqlConnection con,  String processId, String UserId)
    {
        // CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Error Update Flag on TB_R_STOCK AND TB_R_TRANSFER_POSTING from NSP" }, "Update Flag", UserId);
        string updateFlag = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/UpdateFailedFlag.sql"));
        ////var update = 
        //con.Execute(updateFlag, null, null, commandTimeout: 60);
        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { $"Error Update Flag on TB_R_STOCK AND TB_R_TRANSFER_POSTING from NSP" }, "Update Flag", UserId);
        String status_tp = "3";
        //String updateQuery = "UPDATE TB_R_STOCK SET STATUS_SEND_TP =" +
        //CSTDBaseDAO.LeadingSQLParameter + "status_tp WHERE (STATUS_SEND_TP IS NULL OR STATUS_SEND_TP = '' OR STATUS_SEND_TP = '0' OR STATUS_SEND_TP = '3')";
        Hashtable queryParams = new Hashtable();
        queryParams[CSTDBaseDAO.LeadingSQLParameter + "status_tp"] = status_tp;
        CSTDDBUtil.ExecuteUpdate(con, null, updateFlag, queryParams);
        }

    public static void UpdateLogHeader(SqlConnection con, String processId, String processSts, String remarks)
        {
            String updateQuery = "UPDATE TB_R_LOG_H SET PROCESS_STS=" +
                CSTDBaseDAO.LeadingSQLParameter + "processSts, REMARK = " +
                CSTDBaseDAO.LeadingSQLParameter + "remarks, END_DT = CURRENT_TIMESTAMP WHERE PROCESS_ID = " +
                CSTDBaseDAO.LeadingSQLParameter + "processId";
            Hashtable queryParams = new Hashtable();
            queryParams[CSTDBaseDAO.LeadingSQLParameter + "processId"] = processId;
            queryParams[CSTDBaseDAO.LeadingSQLParameter + "processSts"] = processSts;
            queryParams[CSTDBaseDAO.LeadingSQLParameter + "remarks"] = remarks;

            
            CSTDDBUtil.ExecuteUpdate(con, null, updateQuery, queryParams);
        }


        //protected async Task ProcessData(PerformContext context)
        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            //string processId = "";
            SqlConnection sqlConnection = null;
            SqlTransaction sqlTransaction = null;
            SqlConnection con = null;

            Dictionary<String, Object> result = new Dictionary<string, object>();

            try
            { 
                sqlConnection = CSTDDBUtil.GetPooledConnection; //new SqlConnection(_configuration.GetConnectionString("NSP"));
                sqlConnection.Open();
                con = CSTDDBUtil.GetNonPooledConnection;
                //processId = CSTDDBLogUtil.CreateLogHeader(con, null, FunctionId, UserId);
                //Log.Info(context, "Process Id : " + processId.ToString());
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Transfer Data to IFAST" }, "Start Log", UserId);

                string sqlInterface = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/GetMInterface.sql"));
                apiUrl = sqlConnection.QueryFirstOrDefault<string>(sqlInterface, null, sqlTransaction);

                if (!string.IsNullOrEmpty(apiUrl))
                {
                    sqlTransaction = sqlConnection.BeginTransaction();

                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Get data Stock from NSP" }, "Get Data from TB_R_STOCK", UserId);
                    string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/GetStock.sql"));
                    var data = sqlConnection.Query<StockInquiryDTO>(sql, null, sqlTransaction);
                    var errorFound = 0;
                    if (data.Any())
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Successfully Get Data Stock" }, "Get Data from TB_R_STOCK", UserId);
                        sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/InsertStock.sql"));
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Successfully Insert Data Stock" }, "Insert Data from TB_R_STOCK", UserId);
                        var p = new DynamicParameters();
                        p.Add("@PROCESS_ID", processId);
                        p.Add("@USER_ID", UserId);
                        sqlConnection.Execute(sql, p, sqlTransaction, commandTimeout: 1800);

                        DoTransferPosting(con, processId, sqlConnection, sqlTransaction, ref errorFound);
                    }
                    else
                    {
                        errorFound++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error found : Error Get Data Stock not found" }, "Get Data from TB_R_STOCK", UserId);
                        //DoTransferPosting(con, processId, sqlConnection, sqlTransaction, ref errorFound);
                    }


                    if (errorFound == 0)
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD004I", new String[] { ProcessName }, "End Process", UserId);
                        UpdateLogHeader(con, processId, CSTDDBLogUtil.FinishSuccessfully, "");

                    }
                    else
                    {
                        updateFlagFailed(con, processId, UserId);
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                        UpdateLogHeader(con, processId, CSTDDBLogUtil.FinishBusinessError, "");
                    }

                    sqlTransaction.Commit();
                }
                else {
                    updateFlagFailed(con, processId, UserId);
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error found : Master Interface TRANSFER_POSTING_TO_IFAST not found" }, "Error Catch", UserId);
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                    UpdateLogHeader(con, processId, "2", "");
                }
                
            }
            catch (Exception e)
            {
                
                if (sqlTransaction != null)
                {

                    if (sqlTransaction != null)
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Transfer Data to IFAST", UserId);
                        sqlTransaction.Rollback();
                    }

                    if (e.Message.Contains("404"))
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { $"FTP not Found" }, "Error 404", UserId);
                        UpdateLogHeader(con, processId, CSTDDBLogUtil.FinishSystemError, "");
                    }
                    else
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                        UpdateLogHeader(con, processId, CSTDDBLogUtil.FinishSystemError, "");
                    }
                    //isJobSuccess = false;
                }
                updateFlagFailed(con, processId, UserId);
            }
            finally
            {
                if (sqlConnection != null)
                {
                    sqlConnection.Close();
                }

                if (con != null)
                {
                    con.Close();
                }   
            }
            return result;
        }

        private void DoTransferPosting(SqlConnection con , string processId, SqlConnection sqlConnection, SqlTransaction sqlTransaction, ref int errorFound)
        {
            CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Get data Transfer Posting" }, "Get data Transfer Posting", UserId);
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
                dataTp["File"] = new Common.FormFile() { Name = Path.GetFileName(ZipFilename), ContentType = MimeUtil.GetMimeType(Path.GetExtension(ZipFilename)), FilePath = ZipFilename }; //ZipFilename;

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Successfully Send CSV to IFAST" }, "Send Data CSV to IFAST", UserId);

                response isResult = WebAPIUtil.RequestFile<SendICSRes>(dataTp, "TPInterface", null, "POST", apiUrl);

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Successfully Read JSON IFAST" }, "Read data result from IFAST", UserId);


                if (isResult.MESSAGE_TEXT != null)
                {
                    if (!isResult.MESSAGE_TEXT.ToLower().Contains("success"))
                    {
                        errorFound++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { $"Error found : " + isResult.MESSAGE_TEXT +", PROCESS_ID : "+isResult.PROCESS_ID}, "Read data result from IFAST", UserId);

                        // updateflag
                        updateFlagFailed(con, processId, UserId);
                    }
                    else
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Send File CSV to IFAST Success, PROCESS_ID : "+isResult.PROCESS_ID }, "Send File CSV to IFAST", UserId);

                        
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { $"Successfuly Update Flag on TB_R_STOCK AND TB_R_TRANSFER_POSTING from NSP" }, "Update Flag", UserId);
                        string updateFlag = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "TransferPostingToIFAST/UpdateFlag.sql"));
                        var update = sqlConnection.Execute(updateFlag, null, sqlTransaction, commandTimeout: 1800);
                    }
                }

                Directory.Delete(downdir, true);
                #endregion
            }
            else {
                errorFound++;
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { $"Error found : Error Get Data Transfer Posting not found" }, "Get data Transfer Posting", UserId);
                updateFlagFailed(con, processId, UserId);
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
