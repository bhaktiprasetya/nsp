using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using NSPBatch.Common;
using NSPBatch.Common.Upload;
using NSPBatch.PartMasterMaintenanceUpload;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;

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

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new string[] { reportBatchName }, $"Start {reportBatchName}", userId);
                if (reportParameters.Length < 4)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new string[] { Word.INCMP + "[" + string.Join("  ", reportParameters) + "]" }, "Report Parameter", userId);
                }
                string filePath = reportParameters[3];
                CSTDMapper.Instance().Delete("TM01.Delete", dto);
                using (FileStream fs = File.Open(filePath, FileMode.Open))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I"
                        , new string[] { "Read data and insert into TB_T_DRIVER_DATA" }, Word.RITMP, userId);
                    XlsxUploadProcessor xlsx = new XlsxUploadProcessor("TM01", processId, userId);
                    lastErrid = "MNSPSTD021E";

                    xlsx.Upload(fs);

                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD021I"
                       , new string[] { "TB_T_DRIVER_DATA" }, Word.IUTMP, userId);
                }

                int cError = ValidateData(processId, userId, con, dto);

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD070I"
                       , new string[] { "TB_R_DRIVER_DATA" }, Word.IUTBL, userId);
                lastErrid = "MNSPSTD071E";

                if (cError == 0)
                {
                    lo = CSTDMapper.Instance().QueryForList<string>("TM01.Upload", dto);

                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD071I"
                           , new string[] { "TB_R_DRIVER_DATA" }, Word.IUTBL, userId);

                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD099I", new string[] { reportBatchName }, Word.BAOK, userId);
                    processSts = CSTDDBLogUtil.FinishSuccessfully;
                    CSTDDBLogUtil.CreateFinishLog(con, reportBatchName, processId, processSts, reportBatchName, userId);
                }
                else
                {
                    processSts = CSTDDBLogUtil.FinishBusinessError;
                    lastErrid = "MNSPSTD003I";
                    CSTDDBLogUtil.CreateFinishLog(con, reportBatchName, processId, processSts, reportBatchName, userId);
                }

            }
            catch (Exception e)
            {
                processSts = CSTDDBLogUtil.FinishSystemError;
                //string pesan = e.Error("TM01Upload", string.Join("\r\n", lo));
                //log.Error(pesan, e);
                //if (string.IsNullOrEmpty(lastErrid)) lastErrid = "MNSPSTD013E";
                //CSTDDBLogUtil.CreateLogDetail(con, processId, lastErrid, new string[] { "Driver data", pesan }, Word.BANG, userId);
                //CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD100E", new string[] { reportBatchName }, Word.BANG, userId);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { e.Message }, "TM01_Upload", userId);
                CSTDDBLogUtil.CreateFinishLog(con, reportBatchName, processId, processSts, reportBatchName, userId);
            }
            finally
            {
                con?.Close();
            }
            return result;
        }

        private static int ValidateData(string processId, string userId, SqlConnection con, TM01DTO dto)
        {
            var data = CSTDMapper.Instance().QueryForList<dynamic>("TM01.Select", dto).ToList();

            var cError = 0;

            if (!data.Any())
            {
                cError++;
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Data Not Found" }, "Basic Validation", userId);
            }

            foreach (var detail in data)
            {
                if (!string.IsNullOrEmpty(detail[0]) && detail[0].Length > 2) //TL_TYPE
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : TL Type Length > 2 : " + detail[0] }, "Basic Validation", userId);
                }
                if (!string.IsNullOrEmpty(detail[1]) && detail[1].Length > 4) //RTEGRPCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Route Length > 4 : " + detail[1] }, "Basic Validation", userId);
                }
                if (!string.IsNullOrEmpty(detail[2]))//RUNSEQ
                {
                    if (!int.TryParse(detail[2], out int value))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Numeric Value Rit  : " + detail[2] }, "Basic Validation", userId);
                    }
                }
                //RTEDATE
                if (!string.IsNullOrEmpty(detail[3]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[3], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date Format Route Date : " + detail[3] }, "Basic Validation", userId);
                    }
                }

                if (string.IsNullOrEmpty(detail[4]))//LOGPTCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty Supplier Code : " + detail[4] }, "Basic Validation", userId);
                }
                if (!string.IsNullOrEmpty(detail[4]) && detail[4].Length > 4)//LOGPTCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Supplier Code Length > 4 : " + detail[4] }, "Basic Validation", userId);
                }
                if (string.IsNullOrEmpty(detail[5]))//PLANTCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                        , new string[] { "Error Found : Mandatory column can not be empty Plant Cd : " + detail[5] }, "Basic Validation", userId);
                }
                if (!string.IsNullOrEmpty(detail[5]) && detail[5].Length > 1)//PLANTCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                        , new string[] { "Error Found : Plant Cd Length > 1 : " + detail[5] }, "Basic Validation", userId);
                }
                if (!string.IsNullOrEmpty(detail[6]))//DOCKCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                         , new string[] { "Error Found : Mandatory column can not be empty Dock Cd  : " + detail[6] }, "Basic Validation", userId);
                }
                if (!string.IsNullOrEmpty(detail[6]) && detail[6].Length > 5)//DOCKCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                         , new string[] { "Error Found : Dock Cd Length > 5 : " + detail[6] }, "Basic Validation", userId);
                }
                //ARRVDATETIME
                if (!string.IsNullOrEmpty(detail[7]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[7], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Invalid Date Format Arrival DTM : " + detail[7] }, "Basic Validation", userId);
                    }
                }
                //DPTDATETIME
                if (!string.IsNullOrEmpty(detail[8]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[8], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date Format Departure DTM : " + detail[8] }, "Basic Validation", userId);
                    }
                }
                if (!string.IsNullOrEmpty(detail[9]) && detail[9].Length > 5)//LOGPARTNERCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                         , new string[] { "Error Found : LP Code Length > 5 : " + detail[9] }, "Basic Validation", userId);
                }
            }

            return cError;
        }
    }
}
