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

namespace NSPBatch.Master
{
    public class TM02Main : CSTDBaseReport
    {
        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;

            Dictionary<String, Object> result = new Dictionary<string, object>();
            IList<string> lo = new List<string>();
            String reportBatchName = "Upload Driver Data";
            String processSts = "";
            TM02DTO dto = new TM02DTO();
            dto.ProcessId = Int32.Parse(processId);
            dto.UserId = userId;
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "Start log", userId);

                string filePath = reportParameters[3];
                CSTDMapper.Instance().Delete("TM02.Delete",dto);
                using (FileStream fs = File.Open(filePath, FileMode.Open))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I"
                        , new String[] { "Read data and insert into temporary table" }, "Read data and insert into temporary table", userId);
                    XlsxUploadProcessor xlsx = new XlsxUploadProcessor("TM02", processId, userId);
                    xlsx.Upload(fs);
                }
                lo = CSTDMapper.Instance().QueryForList<string>("TM02.Upload", dto);
                Console.WriteLine("Return: {0}", string.Join("\r\n", lo));

            }
            catch (Exception e)
            {
                processSts = "2";
                string pesan = e.Error("TM01Upload", string.Join("\r\n", lo));
                Console.WriteLine(pesan);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { pesan }, "", userId);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
            Console.WriteLine(string.Join("\r\n", lo));
            return result;
        }
    }
}
