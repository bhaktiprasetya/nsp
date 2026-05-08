using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using NSPJob.Models.InterfaceOrderFromNSPToADMJob;
using System.Text;
using System.Transactions;
using System.Data.Common;
using System.Net;
using System.IO;
using FluentFTP;
using NSPJob.Models.Common;
using System;
using System.Diagnostics;
using Dapper;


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

                processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Interface Order Part from NSP to ADM" }, "Start Log", UserId);
                Log.Info(context, "Process Id : " + processId.ToString());

                string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderPartFromNSPToADM/GetMasterInterface.sql"));
                MInterface mInterface = sqlConnection.QueryFirstOrDefault<MInterface>(sql);
                if (mInterface != null)
                {
                    var fileName = mInterface.FILE_ID; //+ "." + DateTime.Now.ToString("yyyyMMddHHmmss");

                    sqlTransaction = sqlConnection.BeginTransaction();

                    long fileLength = DoProcessTxt(context, processId, sqlConnection, sqlTransaction, mInterface, fileName);

                    DoProcessCTF(context, processId, sqlConnection, sqlTransaction, mInterface, fileName, fileLength);

                    if (ErrorFlag == 0)
                    {
                        string sqlUpdate = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceOrderPartFromNSPToADM/UpdateFlagPRADOM.sql"));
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
                        sqlTransaction.Commit();
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Update Success Send Flag" }, "Update Success Send Flag", UserId);
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                        DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
                    }
                }
                else {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Error Master Interface File ADM_ORDER not found" }, "Start Log", UserId);
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
                }
            }
            catch (Exception ex)
            {

                if (sqlTransaction != null)
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { ex.Message }, "Error Catch", UserId);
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


        private long DoProcessTxt(PerformContext context, int processId, SqlConnection sqlConnection, SqlTransaction sqlTransaction, MInterface mInterface, string fileName)
        {
            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"get data NSP to TB_S_ORDER_PART_TO_ADM" }, "Get Data NSP", UserId);

            var fileLength = (long)0;
            MemoryStream memoryStreamTxt = new MemoryStream();
            var p = new DynamicParameters();
            p.Add("@PROCESS_ID", processId);

            var reader = sqlConnection.ExecuteReader("SP_OD02_SEND_ORDER_PART_TO_ADM_BATCH_PROCESS", p, sqlTransaction, commandTimeout: 1800, CommandType.StoredProcedure);
            StreamWriter writer = new StreamWriter(memoryStreamTxt, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            //StreamWriter writer = new StreamWriter(memoryStreamTxt, Encoding.UTF8);
            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"generate .txt save to memory" }, "Generate .txt", UserId);

            string data = string.Empty;

            while (reader.Read())
            {

                data = reader.GetString(reader.GetOrdinal("DATA"));
                writer.WriteLine(data);
            }

            writer.Flush();
            fileLength = memoryStreamTxt.Length;

            //memoryStreamTxt.Position = 0;
            //var sr = new StreamReader(memoryStreamTxt);
            //data = sr.ReadToEnd();
            //sr.Dispose();

            reader.Close();

            if (data == string.Empty)
            {
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"error data not found" }, "Generate .txt", UserId);
                ErrorFlag++;
            }

            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"send file .txt via ftp" }, "Send file via ftp", UserId);

            if (ErrorFlag == 0)
            {
                string tempFilePath = WriteMemoryStreamToTempFile(memoryStreamTxt, fileName);
                UploadFileToFTPAsync(mInterface, tempFilePath, memoryStreamTxt, fileName, UserId, processId, context);
            }
            else
            {
                ErrorFlag++;
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { $"Failed Sending file to FTP" }, "Send file via ftp", UserId);
            }

            return fileLength;
        }

       

        private void DoProcessCTF(PerformContext context, int processId, SqlConnection sqlConnection, SqlTransaction sqlTransaction, MInterface mInterface, string fileName, long fileLength)
        {
            MemoryStream memoryStreamCtf = new MemoryStream();
            var p = new DynamicParameters();
            p.Add("@ri_n_process_id", processId);
            p.Add("@@ri_v_user_id", "SYSTEM");
            p.Add("@l_v_file_size", fileLength);

            var reader = sqlConnection.ExecuteReader("SP_OD02_SEND_ORDER_PART_NSP_TO_ADM_BATCH_GENERATE_CTF", p, sqlTransaction, commandTimeout: 1800, CommandType.StoredProcedure);
            string data = string.Empty;
            StreamWriter writer = new StreamWriter(memoryStreamCtf, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            while (reader.Read())
            {

                data = reader.GetString(reader.GetOrdinal("DATA"));
                writer.WriteLine(data);
            }

            writer.Flush();

            //memoryStreamCtf.Position = 0;
            //var sr2 = new StreamReader(memoryStreamCtf);
            //data = sr2.ReadToEnd();
            //sr2.Dispose();

            reader.Close();

            if (data == string.Empty)
            {
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"error data not found" }, "Generate .CTF", UserId);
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

        static string WriteMemoryStreamToTempFile(MemoryStream memoryStream, string fileName)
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

            if (String.IsNullOrEmpty(filePath))
            {
                if (!Directory.Exists(filePath))
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013I", new String[] { $"Directory path : " + loc + " Not Exist. Saving file to default path (/Documents)" }, "Saving Files", userId);

                    //temporary save file to mydocument
                    filePath = defaultPath;
                }
            }

            //using (StreamWriter outputFile = new StreamWriter(Path.Combine(filePath, fileName)))
            //{
            //    outputFile.WriteLine(data);
            //}

            string filePath2 = Path.Combine(filePath, fileName);

            // Write MemoryStream contents to the temporary file
            using (FileStream fileStream = new FileStream(filePath2, FileMode.Create, FileAccess.Write))
            {
                data.WriteTo(fileStream);
            }

        }
    }
}
