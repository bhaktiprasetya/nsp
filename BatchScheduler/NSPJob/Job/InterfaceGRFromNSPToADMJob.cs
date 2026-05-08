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
using Microsoft.Extensions.Localization;


namespace NSPJob.Job
{
    public class InterfaceGRFromNSPToADMJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "GR02";
        private string ModuleId = "GR";
        private string ProcessName = "Interface GR from NSP to ADM";
        private string JobType = "";
        public int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory  + @"\Sql\";

        public InterfaceGRFromNSPToADMJob(IConfiguration configuration)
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
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Interface GR from NSP to ADM" }, "Start Log", UserId);
                Log.Info(context, "Process Id : " + processId.ToString());

                string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceGRFromNSPToADM/GetMasterInterface.sql"));
                MInterface mInterface = sqlConnection.QueryFirstOrDefault<MInterface>(sql);
                if (mInterface != null)
                {
                    var fileName = mInterface.FILE_ID; // + "." + DateTime.Now.ToString("yyyyMMddHHmmss");

                    sqlTransaction = sqlConnection.BeginTransaction();

                    string sqlValidation = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceGRFromNSPToADM/GetLengthValidation.sql"));
                    var p = new DynamicParameters();
                    p.Add("@PROCESS_ID", processId);
                    p.Add("@USER_ID", UserId);
                    IEnumerable<dynamic> dataLegthValidation = sqlConnection.Query<dynamic>(sqlValidation, p, sqlTransaction);

                    long fileLength = DoProcessTxt(context, processId, sqlConnection, sqlTransaction, mInterface, fileName, dataLegthValidation);
                    DoProcessCTF(context, processId, sqlConnection, sqlTransaction, mInterface, fileName, fileLength);
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Update Success Send Flag" }, "Update Success Send Flag", UserId);

                    if (ErrorFlag == 0)
                    {
                        string sqlUpdate = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceGRFromNSPToADM/UpdateFlagDOM.sql"));
                        SqlCommand command = new SqlCommand(
                                    sqlUpdate, sqlConnection);
                        command.Transaction = sqlTransaction;
                        command.ExecuteNonQuery();

                        sqlTransaction.Commit();

                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Succesfully Update Success Send Flag" }, "Update Success Send Flag", UserId);

                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { ProcessName }, "End Process", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "0");
                    }
                    else
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Update Success Send Flag" }, "Update Success Send Flag", UserId);
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
                    }
                }
                else
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Master Interface File ADM_GOOD_RECEIPT not found" }, "Start Log", UserId);
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
                }
            }
            catch (Exception e)
            {
                if (sqlTransaction != null)
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                    if (sqlTransaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Process Data to ADM", UserId);
                        sqlTransaction.Rollback();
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

        private long DoProcessTxt(PerformContext context, int processId, SqlConnection sqlConnection, SqlTransaction sqlTransaction, MInterface mInterface, string fileName, IEnumerable<dynamic> dataLengthValidation)
        {
            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"get data NSP to TB_S_GR_TO_ADM" }, "Get Data NSP", UserId);

            DBLogger.WriteLogDetail(context, processId, "MNSPSTD030I", new String[] { $"Executing Checking Basic Validation" }, "Get Data NSP", UserId);

            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Length Validation" }, "Get Data NSP", UserId);
            if (dataLengthValidation.Any())
            {
                ErrorFlag++;
                foreach (var item in dataLengthValidation) {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD020E", new String[] { item.LOCATION,item.FIELD,item.LENGTH }, "Get Data NSP", UserId);
                }
            }


            IDbCommand command = sqlConnection.CreateCommand();

            command.Transaction = sqlTransaction;

            command.CommandText = "SP_GR02_SEND_ORDER_TO_ADM_BATCH_PROCESS";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = "@ri_n_process_id";
            parameter.Value = processId;
            command.Parameters.Add(parameter);

            var fileLength = (long)0;
            MemoryStream memoryStreamTxt = new MemoryStream();
            string data = "";
            using (IDataReader reader = command.ExecuteReader())
            {
                StreamWriter writer = new StreamWriter(memoryStreamTxt, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                //StreamWriter writer = new StreamWriter(memoryStreamTxt, Encoding.UTF8);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"generate .txt save to memory" }, "Generate .txt", UserId);
                if (ErrorFlag == 0)
                {
                    if (reader.Read())
                    {
                        reader.Close();

                        using (IDataReader readerAgain = command.ExecuteReader())
                        {
                            while (readerAgain.Read())
                            {
                                data = readerAgain.GetString(readerAgain.GetOrdinal("DATA"));
                                writer.WriteLine(data);
                                
                            }
                        }
                        
                        writer.Flush();
                        fileLength = memoryStreamTxt.Length;

                        //memoryStreamTxt.Position = 0;
                        //var sr = new StreamReader(memoryStreamTxt);
                        //data = sr.ReadToEnd();
                        //sr.Dispose();

                    }
                    else
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Error data not found" }, "Generate .txt", UserId);
                        ErrorFlag++;
                    }
                }
                else {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Error generate .txt" }, "Generate .txt", UserId);
                }
            }

            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"send file .txt via ftp" }, "Send file via ftp", UserId);

            if (ErrorFlag == 0)
            {
                string tempFilePath = WriteMemoryStreamToTempFile(memoryStreamTxt, fileName);
                UploadFileToFTPAsync(mInterface, tempFilePath, memoryStreamTxt, fileName, UserId, processId, context);
            }
            else {
                ErrorFlag++;
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Failed Sending file to FTP" }, "Send file via ftp", UserId);
            }
            
           
            return fileLength;
        }

        private void DoProcessCTF(PerformContext context, int processId, SqlConnection sqlConnection, SqlTransaction sqlTransaction, MInterface mInterface, string fileName, long fileLength)
        {
            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"generate .CTF save to memory" }, "Generate .CTF", UserId);

            IDbCommand command2 = sqlConnection.CreateCommand();

            command2.Transaction = sqlTransaction;
            command2.CommandText = "SP_GR02_SEND_ORDER_TO_ADM_BATCH_GENERATE_CTF";
            command2.CommandType = CommandType.StoredProcedure;

            IDbDataParameter parameter1 = command2.CreateParameter();
            parameter1.ParameterName = "@ri_n_process_id";
            parameter1.Value = processId;
            command2.Parameters.Add(parameter1);

            IDbDataParameter parameter2 = command2.CreateParameter();
            parameter2.ParameterName = "@ri_v_user_id";
            parameter2.Value = "SYSTEM";
            command2.Parameters.Add(parameter2);

            IDbDataParameter parameter3 = command2.CreateParameter();
            parameter3.ParameterName = "@l_v_file_size";
            parameter3.Value = fileLength;
            command2.Parameters.Add(parameter3);
            MemoryStream memoryStreamCtf = new MemoryStream();
            string data = "";
            using (IDataReader reader = command2.ExecuteReader())
            {
                StreamWriter writer = new StreamWriter(memoryStreamCtf, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                if (reader.Read())
                {
                    reader.Close();

                    using (IDataReader readerAgain = command2.ExecuteReader())
                    {
                        while (readerAgain.Read())
                        {
                            data = readerAgain.GetString(readerAgain.GetOrdinal("DATA"));
                            writer.WriteLine(data);
                        }
                    }

                    writer.Flush();


                    //memoryStreamCtf.Position = 0;
                    //var sr2 = new StreamReader(memoryStreamCtf);
                    //data = sr2.ReadToEnd();
                    //sr2.Dispose();

                }
                else
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Error data not found" }, "Generate .CFT", UserId);
                    ErrorFlag++;
                }

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Send file .CTF via ftp" }, "Send file via ftp", UserId);

                if (ErrorFlag == 0)
                {
                    string tempFilePathCtf = WriteMemoryStreamToTempFile(memoryStreamCtf, fileName + ".CTF");
                    UploadFileToFTPAsync(mInterface, tempFilePathCtf, memoryStreamCtf, fileName + ".CTF", UserId, processId, context);
                }
                else
                {
                    ErrorFlag++;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Failed Sending file to FTP" }, "Send file via ftp", UserId);
                }
            }
        }

        static string WriteMemoryStreamToTempFile(MemoryStream memoryStream,string fileName)
        {
            try
            {
                // Generate a unique file name
                string tempFilePath = Path.Combine(Path.GetTempPath(), fileName);

                // Write MemoryStream contents to the temporary file
                using (FileStream fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
                {
                    memoryStream.WriteTo(fileStream);
                }

                return tempFilePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }

        void UploadFileToFTPAsync(MInterface mInterface, string tempFilePath, MemoryStream data, string fileName, string userId, int processId, PerformContext context)
        {
            // Generate a unique file name
            using (FtpClient client = new FtpClient(mInterface.FTP, mInterface.USERNAME_FTP, mInterface.PASSWORD_FTP))
            {
                // Connect to the FTP server
                client.Connect();

                //save files before send to FTP server
                //saveFileToUpServer(mInterface?.PATH_CREATE_DB, data, fileName, userId, processId, context, "create archive");

                // Ensure the destination folder exists
                if (!client.DirectoryExists(mInterface?.PATH_SUCCES_FTP))
                {
                    //client.CreateDirectory(mInterface.PATH_SUCCES_FTP, true);
                    ErrorFlag++;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Directory not exist on FTP client" }, "Send file via ftp", UserId);
                }
                else
                {
                    // Upload the file to the FTP server

                    client.UploadFile(tempFilePath, mInterface?.PATH_SUCCES_FTP + fileName);

                    if (client.FileExists(mInterface?.PATH_SUCCES_FTP + fileName))
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Succesfully send file to FTP" }, "Send file via ftp", userId);
                        //saveFileToUpServer(mInterface?.PATH_SUCCES_DB, data, fileName, userId, processId, context, "success archive");
                    }
                    else
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Send FTP failed, please make sure if your design network can connect to destination FTP" }, "Send file via ftp", UserId);
                        //saveFileToUpServer(mInterface?.PATH_ERROR_DB, data, fileName, userId, processId, context, "error archive");
                    }
                }

                // Delete the temporary file
                File.Delete(tempFilePath);
            }
        }

        void saveFileToUpServer(string? filePath, MemoryStream data, string fileName, string userId, int processId, PerformContext context, string loc)
        {
            //default //Server/MyDocument/
            string defaultPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); // "C:\\Users\\{USER_WINDOWS}\\Documents

            if (String.IsNullOrEmpty(filePath)) {
                if (!Directory.Exists(filePath))
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013I", new String[] { $"Directory path : "+loc+ " Not Exist. Saving file to default path (/Documents)" }, "Saving Files", userId);
                    
                    //temporary save file to mydocument
                    filePath = defaultPath;
                }
            }

            string filePath2 = Path.Combine(filePath, fileName);
            using (FileStream fileStream = new FileStream(filePath2, FileMode.Create, FileAccess.Write))
            {
                data.WriteTo(fileStream);
            }
        }
    }
}
