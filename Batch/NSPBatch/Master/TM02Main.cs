using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using NPOI.SS.Formula.Functions;
using NSPBatch.Common;
using NSPBatch.Common.Upload;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace NSPBatch.Master
{
    public class TM02Main : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(TM01Main));

        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;

            Dictionary<string, Object> result = new Dictionary<string, object>();
            IList<string> lo = new List<string>();
            string reportBatchName = "Upload Order Assignment";
            string processSts = "1";
            string lastErrid = null;
            TM02DTO dto = new TM02DTO();
            dto.ProcessId = Int32.Parse(processId);
            dto.UserId = userId;
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                processSts = CSTDDBLogUtil.InProgress; 
                
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new string[] { reportBatchName }, $"Start {reportBatchName}", userId);
                if (reportParameters.Length< 4) 
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new string[] { Word.INCMP + "["+ string.Join("  ", reportParameters)+"]" }, "init", userId);
                }

                string filePath = reportParameters[3];
                CSTDMapper.Instance().Delete("TM02.Delete", dto);
                using (FileStream fs = File.Open(filePath, FileMode.Open))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I"
                        , new string[] { "Read data and insert to TB_T_ORDER_ASSIGNMENT" }, Word.RITMP, userId);
                    XlsxUploadProcessor xlsx = new XlsxUploadProcessor("TM02", processId, userId);
					lastErrid = "MNSPSTD021E";
                    xlsx.Upload(fs);
 					CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD021I"
                       , new string[] { "TB_T_ORDER_ASSIGNMENT" }, Word.IUTMP, userId);
                }

                int cError = ValidateData(processId, userId, con, dto);

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD070I"
                       , new string[] { "TB_T_ORDER_ASSIGNMENT" }, Word.IUTBL, userId);
                lastErrid = "MNSPSTD071E";

                if (cError == 0)
                {
                    lo = CSTDMapper.Instance().QueryForList<string>("TM02.Upload", dto);

                    // modified : disable log detail cause tobe handle on stored procedure
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD071I"
                          , new string[] { "TB_R_ORDER_ASSIGNMENT" }, Word.IUTBL, userId);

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
                string pesan = e.Error("TM02Upload", string.Join("\r\n", lo));
                log.Error(pesan, e);
				if (string.IsNullOrEmpty(lastErrid)) lastErrid = "MNSPSTD013E";
                CSTDDBLogUtil.CreateLogDetail(con, processId, lastErrid, new string[] { "Driver data", pesan }, Word.BANG, userId);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD100E", new string[] { reportBatchName }, Word.BANG, userId);
            }
            finally
            {
                con?.Close();
            }
            return result;
        }

        private static int ValidateData(string processId, string userId, SqlConnection con, TM02DTO dto)
        {
            var data = CSTDMapper.Instance().QueryForList<dynamic>("TM02.Select", dto).ToList();

            var cError = 0;
            var RteCount = 0;
            var currentData = 0;

            if (!data.Any())
            {
                cError++;
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Data Not Found" }, "Basic Validation", userId);
            }


            var duplicates = data //RTEGRPCD x.RUNSEQ, x.RTEDATE, x.RCVCOMPDOCKCD, x.SUPPCD, x.SUPPPLANTCD
            .GroupBy(x => new { Dynamic = x[1], Dynamic1 = x[2], Dynamic2 = x[3], Dynamic3 = x[4], Dynamic4 = x[5], Dynamic5 =  x[6] }) // <== gabungkan kolom di sini
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .ToList();

            string dupMessage = string.Empty;
            foreach (var item in duplicates)
            {
                cError++;
                if (dupMessage.Length > 0)
                    dupMessage += ",";

                dupMessage += item[18];
            }

            if (!string.IsNullOrEmpty(dupMessage))
            {
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                , new string[] { "Data duplicate in line " + dupMessage + ". Remove duplicate before upload " }, "Duplicate Validation", userId);
            }

            foreach (var detail in data)
            {
                currentData++;
                if (!string.IsNullOrEmpty(detail[0]) && detail[0].Length > 2) //TL_TYPE
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : TL Type Length > 2 : " + detail[0] }, "Basic Validation", userId);
                }

                if (string.IsNullOrEmpty(detail[1]))//RTEGRPCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty RTEGRPCD" }, "Basic Validation", userId);
                }

                if (!string.IsNullOrEmpty(detail[1]) && detail[1].Length > 4) //RTEGRPCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Route Length > 4 : " + detail[1] }, "Basic Validation", userId);
                }
                if (string.IsNullOrEmpty(detail[2]))//RUNSEQ
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty RUNSEQ" }, "Basic Validation", userId);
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
                if (string.IsNullOrEmpty(detail[3]))//RTEDATE
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty RTEDATE" }, "Basic Validation", userId);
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
                    else
                    {
                        if (temp.Date < DateTime.Today)
                        {
                            cError++;
                            RteCount++;
                        }
                    }
                }
                if (RteCount > 0 && data.Count() == currentData )
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                    , new string[] { "Error Found : Total "+RteCount+ " RTEDATE not valid , RTEDATE must be greater than or equal to the current date" }, "RTEDATE Validation", userId);
                }
                if (string.IsNullOrEmpty(detail[4]))//RCVCOMPDOCKCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty RCVCOMPDOCKCD" }, "Basic Validation", userId);
                }

                if (!string.IsNullOrEmpty(detail[4]) && detail[4].Length > 4)//RCVCOMPDOCKCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Rcv Dock Cd Length > 4 : " + detail[4] }, "Basic Validation", userId);
                }

                if (string.IsNullOrEmpty(detail[5]))//SUPPCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty SUPPCD"}, "Basic Validation", userId);
                }

                if (!string.IsNullOrEmpty(detail[5]) && detail[5].Length > 15)//SUPPCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                        , new string[] { "Error Found : Supp Cd Length > 15 : " + detail[5] }, "Basic Validation", userId);
                }

                if (string.IsNullOrEmpty(detail[6]))//SUPPPLANTCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty SUPPPLANTCD" }, "Basic Validation", userId);
                }

                if (!string.IsNullOrEmpty(detail[6]) && detail[6].Length > 10)//SUPPPLANTCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                         , new string[] { "Error Found : Supp Plant Length > 10 : " + detail[6] }, "Basic Validation", userId);
                }
                if (!string.IsNullOrEmpty(detail[7]) && detail[7].Length > 10)//SUPPDOCKCD
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                         , new string[] { "Error Found : Supp Dock Length > 10 : " + detail[7] }, "Basic Validation", userId);
                } 
                //DHNDSTRTIME2
                if (!string.IsNullOrEmpty(detail[8]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[8], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date Unload Start DTM : " + detail[8] }, "Basic Validation", userId);
                    }
                }
                //DHNDENDTIME2
                if (!string.IsNullOrEmpty(detail[9]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[9], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date Unload End DTM: " + detail[9] }, "Basic Validation", userId);
                    }
                } //DHNDENDTIME2
                if (!string.IsNullOrEmpty(detail[10]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[10], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date Unload Start Date: " + detail[10] }, "Basic Validation", userId);
                    }
                }
                //UNLOADSTRTIME
                if (!string.IsNullOrEmpty(detail[11]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[11], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date Unload Start Time: " + detail[11] }, "Basic Validation", userId);
                    }
                } //UNLOADENDDATE
                if (!string.IsNullOrEmpty(detail[12]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[12], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date Unload End Date: " + detail[12] }, "Basic Validation", userId);
                    }
                }//UNLOADENDTIME
                if (!string.IsNullOrEmpty(detail[13]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[13], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date Unload End Time: " + detail[13] }, "Basic Validation", userId);
                    }
                }//DORDDATE
                if (!string.IsNullOrEmpty(detail[14]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[14], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date DORDATE: " + detail[14] }, "Basic Validation", userId);
                    }
                }

                if (string.IsNullOrEmpty(detail[15]))//ORDDATE
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty ORDDATE" }, "Basic Validation", userId);
                }
                //ORDDATE
                if (!string.IsNullOrEmpty(detail[15]))
                {
                    DateTime temp;
                    if (!DateTime.TryParse(detail[15], out temp))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Date ORDDATE: " + detail[15] }, "Basic Validation", userId);
                    }
                }
                if (string.IsNullOrEmpty(detail[16]))//ORDSEQ
                {
                    cError++;
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                       , new string[] { "Error Found : Mandatory column can not be empty ORDDATE"  }, "Basic Validation", userId);
                }
                //ORDSEQ
                if (!string.IsNullOrEmpty(detail[16]))
                {
                    if (!int.TryParse(detail[16], out int value))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Numeric Value ORDSEQ  : " + detail[16] }, "Basic Validation", userId);
                    }
                }// PLANE
                if (!string.IsNullOrEmpty(detail[17]))
                {
                    if (!int.TryParse(detail[17], out int value))
                    {
                        cError++;
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E"
                      , new string[] { "Error Found : Invalid Numeric Value PLANE  : " + detail[17] }, "Basic Validation", userId);
                    }
                }
            }

            return cError;
        }
    }
}
