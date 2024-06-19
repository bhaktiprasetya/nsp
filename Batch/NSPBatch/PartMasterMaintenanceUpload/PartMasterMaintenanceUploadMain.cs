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

namespace NSPBatch.PartMasterMaintenanceUpload
{
    class PartMasterMaintenanceUploadMain : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PartMasterMaintenanceUploadMain));
        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;

            Dictionary<String, Object> result = new Dictionary<string, object>();

            String reportBatchName = "Part Master Maintenance Upload";
            String processSts = "";
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "Start log", userId);

                string filePath = reportParameters[3];


                CSTDMapper.Instance().Delete("PartMasterMaintenanceUpload.DeleteTemp", null);

                using (FileStream fs = File.Open(filePath, FileMode.Open))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Insert data into temp" }, "Insert data into table temp", userId);
                    XlsxUploadProcessor xlsx = new XlsxUploadProcessor("PartMasterMaintenanceUpload", processId, userId);
                    xlsx.Upload(fs);
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Insert data into temp" }, "Successfully Insert data into table temp", userId);
                }

                //PartMasterMaintenanceUploadDTO dto = new PartMasterMaintenanceUploadDTO();
                //dto.ProcessId = Int32.Parse(processId);
                //dto.UserId = userId;
                //CSTDMapper.Instance().QueryForList<string>("PartMasterMaintenanceUpload.Upload", dto);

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
