using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using IBatisNet.DataMapper.Configuration.Statements;
using Microsoft.VisualBasic.Logging;
using NPOI.POIFS.Crypt.Dsig;
using NSPBatch.Common.Upload;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static NPOI.HSSF.Util.HSSFColor;

namespace NSPBatch.SubManifestUpload
{
    class SubManifestUploadMain : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(SubManifestUploadMain));
        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;

            Dictionary<String, Object> result = new Dictionary<string, object>();

            String reportBatchName = "Sub Manifest Upload";
            String processSts = "";
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "Start log", userId);

                string filePath = reportParameters[3];
                string company = reportParameters[4];

                if (company == "1000")
                    company = null;

                CSTDMapper.Instance().Delete("SubManifestUpload.DeleteTemp", null);

                using (FileStream fs = File.Open(filePath, FileMode.Open))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Read data and insert into temporary table" }, "Read data and insert into temporary table", userId);
                    XlsxUploadProcessor xlsx = new XlsxUploadProcessor("SubManifestUpload", processId, userId);
                    xlsx.Upload(fs);
                }

                SubManifestUploadDTO dto = new SubManifestUploadDTO();
                dto.ProcessId = Int32.Parse(processId);
                dto.UserId = userId;
                dto.SupplierId = company;
                CSTDMapper.Instance().QueryForList<string>("SubManifestUpload.Upload", dto);

                //Console.WriteLine(dto.Result);

                //processSts = "0";

                //CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);

            }
            catch (Exception e)
            {
                log.Error("", e);
                processSts = "2";
                Console.WriteLine(e.Message);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { e.Message }, "", userId);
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
    }
}
