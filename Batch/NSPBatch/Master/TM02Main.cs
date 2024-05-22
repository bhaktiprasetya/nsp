using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using IBatisNet.DataMapper.Configuration.Statements;
using Microsoft.VisualBasic.Logging;
using NPOI.POIFS.Crypt.Dsig;
using NSPBatch.Common.Upload;
using NSPBatch.Master;
using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using static NPOI.HSSF.Util.HSSFColor;
using NSPBatch.Common;
using NPOI.SS.Formula.Functions;

namespace NSPBatch.Master
{
    public class TM02Main : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(TM01Main));

        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;

            Dictionary<String, Object> result = new Dictionary<string, object>();
            IList<string> lo = new List<string>();
            String reportBatchName = "Upload Order Assignment";
            String processSts = "1";
            TM02DTO dto = new TM02DTO();
            dto.ProcessId = Int32.Parse(processId);
            dto.UserId = userId;
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                CSTDDBLogUtil.UpdateLogHeader(con, null, processId, CSTDDBLogUtil.InProgress, "RUN TM02");
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "do", userId);
                if (reportParameters.Length< 4) 
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "incomplete Report Paramter", string.Join("  ", reportParameters) }, "init", userId);
                }

                string filePath = reportParameters[3];
                CSTDMapper.Instance().Delete("TM02.Delete",dto);
                using (FileStream fs = File.Open(filePath, FileMode.Open))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I"
                        , new String[] { "Read data, insert to TB_T_ORDER_ASSIGNMENT" }, "Read data and insert into temporary table", userId);
                    XlsxUploadProcessor xlsx = new XlsxUploadProcessor("TM02", processId, userId);
                    xlsx.Upload(fs);
                }
                lo = CSTDMapper.Instance().QueryForList<string>("TM02.Upload", dto);
                
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "done", userId);
                processSts = CSTDDBLogUtil.FinishSuccessfully;
            }
            catch (Exception e)
            {
                processSts = CSTDDBLogUtil.FinishSystemError;
                string pesan = e.Error("TM02Upload", string.Join("\r\n", lo));
                log.Error(pesan, e);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { pesan }, "err", userId);
            }
            finally
            {
                CSTDDBLogUtil.UpdateLogHeader(con, null, processId, processSts, "fin TM02");
                con?.Close();
            }
            return result;
        }
    }
}
