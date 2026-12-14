using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;

namespace NSPBatch.CrossDockPartMasterDADCalculation
{
    class CrossDockPartMasterDADCalculationMain : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CrossDockPartMasterDADCalculationMain));

        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            var result = new Dictionary<string, object>();
            const string reportBatchName = "Cross Dock Part Master DAD Calculation";
            string processStatus = CSTDDBLogUtil.FinishSystemError;
            string sourcePeriod = reportParameters != null && reportParameters.Length > 3 ? reportParameters[3] : null;
            string targetPeriod = sourcePeriod;
            SqlConnection connection = null;

            try
            {
                DateTime sourceMonth;
                if (string.IsNullOrWhiteSpace(sourcePeriod) ||
                    !DateTime.TryParseExact(sourcePeriod + "01", "yyyyMMdd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out sourceMonth))
                    throw new InvalidOperationException("The DAD calculation source period is missing or invalid.");

                targetPeriod = sourceMonth.AddMonths(1).ToString("yyyyMM", CultureInfo.InvariantCulture);
                connection = CSTDDBUtil.GetNonPooledConnection;
                CSTDDBLogUtil.CreateLogDetail(connection, processId, "MNSPSTD013I",
                    new[] { reportBatchName }, "Start log", userId);
                CSTDDBLogUtil.CreateLogDetail(connection, processId, "MNSPSTD002I",
                    new[] { "Read candidates and calculate DAD volume outputs" }, "DAD calculation", userId);

                var request = new CrossDockPartMasterDADCalculationDTO
                {
                    ProcessId = long.Parse(processId, CultureInfo.InvariantCulture),
                    UserId = userId,
                    SourcePeriod = sourcePeriod
                };

                CSTDMapper.Instance().QueryForList<string>("CrossDockPartMasterDADCalculation.Execute", request);

                CSTDDBLogUtil.CreateLogDetail(connection, processId, "MNSPXD01024I",
                    new[] { targetPeriod }, "DAD calculation completed", userId);
                processStatus = CSTDDBLogUtil.FinishSuccessfully;
            }
            catch (Exception ex)
            {
                log.Error("Cross Dock Part Master DAD calculation failed.", ex);
                SqlException sqlException = ex.GetBaseException() as SqlException;

                if (sqlException != null && sqlException.Number == 51022)
                {
                    CSTDDBLogUtil.CreateLogDetail(connection, processId, "MNSPXD01022E",
                        new[] { sourcePeriod ?? string.Empty }, "DAD source candidates", userId);
                    processStatus = CSTDDBLogUtil.FinishBusinessError;
                }
                else if (sqlException != null && sqlException.Number == 51023)
                {
                    CSTDDBLogUtil.CreateLogDetail(connection, processId, "MNSPXD01023E",
                        new string[0], "DAD actual demand", userId);
                    processStatus = CSTDDBLogUtil.FinishBusinessError;
                }
                else if (sqlException != null && sqlException.Number == 51026)
                {
                    CSTDDBLogUtil.CreateLogDetail(connection, processId, "MNSPXD01026E",
                        new[] { targetPeriod ?? string.Empty }, "DAD duplicate run", userId);
                    processStatus = CSTDDBLogUtil.FinishBusinessError;
                }
                else
                {
                    CSTDDBLogUtil.CreateLogDetail(connection, processId, "MNSPXD01025E",
                        new[] { targetPeriod ?? string.Empty, processId }, "DAD calculation error", userId);
                    processStatus = CSTDDBLogUtil.FinishSystemError;
                }
            }
            finally
            {
                if (connection != null)
                {
                    try
                    {
                        CSTDDBLogUtil.CreateFinishLog(connection, reportBatchName, processId,
                            processStatus, reportBatchName, userId);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }

            return result;
        }
    }
}
