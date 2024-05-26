using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using NSPBatch.Common;
using NSPBatch.Common.Upload;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

namespace NSPBatch.Master
{
    public class TM01Main : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof (TM01Main));

        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;
            IList<string> lo = new List<string>();
            Dictionary<string, Object> result = new Dictionary<string, object>();
            string lastErrid = null;

            TM01DTO dto = new TM01DTO();
            dto.ProcessId = int.Parse(processId);
            dto.UserId = userId;
            string reportBatchName = "Upload Driver Data";
            string processSts = "1";
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                processSts = CSTDDBLogUtil.InProgress; 
                
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new string[] { reportBatchName }, "do", userId);
                if (reportParameters.Length < 4)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new string[] { "incomplete Report Paramter ["+ string.Join("  ", reportParameters) + "]" }, "init", userId);
                }
                string filePath = reportParameters[3];
                CSTDMapper.Instance().Delete("TM01.Delete", dto);
                using (FileStream fs = File.Open(filePath, FileMode.Open))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I"
                        , new string[] { "Read data and insert into TB_T_DRIVER_DATA" }, "Read data and insert into temporary table", userId);
                    XlsxUploadProcessor xlsx = new XlsxUploadProcessor("TM01", processId, userId);
                    lastErrid = "MNSPSTD021E";

                    xlsx.Upload(fs);
                    
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD021I"
                       , new string[] { "TB_T_DRIVER_DATA" }, "Insert data into table temp", userId);
                }
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD070I"
                       , new string[] { "TB_R_DRIVER_DATA" }, "Insert or Update into permanent table", userId);
                lastErrid = "MNSPSTD071E";

                lo = CSTDMapper.Instance().QueryForList<string>("TM01.Upload", dto);
                
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD071I"
                       , new string[] { "TB_R_DRIVER_DATA" }, "Insert or Update into permanent table", userId);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new string[] { reportBatchName }, "Insert or Update into permanent table", userId);

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD099I", new string[] { reportBatchName }, "DONE", userId);
                processSts = CSTDDBLogUtil.FinishSuccessfully;
            }
            catch (Exception e)
            {
                processSts = CSTDDBLogUtil.FinishSystemError;
                string pesan = e.Error("TM01Upload", string.Join("\r\n", lo));
                log.Error(pesan, e);
                if (string.IsNullOrEmpty(lastErrid)) lastErrid = "MNSPSTD013E";
                CSTDDBLogUtil.CreateLogDetail(con, processId, lastErrid, new string[] { "Driver data", pesan }, "END", userId);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD100E", new string[] { reportBatchName }, "ERROR", userId);
            }
            finally
            {
                con?.Close();
            }
            return result;
        }
    }
}
