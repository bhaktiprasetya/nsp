using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using NSPBatch.Common.Upload;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

namespace NSPBatch.CrossDockPartMasterUpload
{
    class CrossDockPartMasterUploadMain : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CrossDockPartMasterUploadMain));
        private static readonly string[] TemplateHeaders = { "Part No", "PERIOD (YYYYMM)", "MIN MAD", "PCS/Case", "MAX Case/Day", "Part Status" };

        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;
            var result = new Dictionary<string, object>();
            const string reportBatchName = "Cross Dock Part Master Upload";
            string processStatus = CSTDDBLogUtil.FinishSystemError;
            string filePath = reportParameters != null && reportParameters.Length > 3 ? reportParameters[3] : null;
            var dto = new CrossDockPartMasterUploadDTO { ProcessId = long.Parse(processId), UserId = userId };

            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new[] { reportBatchName }, "Start log", userId);

                if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
                    throw new FileNotFoundException("Upload file was not found.", filePath);

                if (!string.Equals(Path.GetExtension(filePath), ".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E",
                        new[] { "Invalid file format. Only .xlsx files are allowed" }, "File validation", userId);
                    processStatus = CSTDDBLogUtil.FinishBusinessError;
                    return result;
                }

                int expectedRows = ValidateWorkbook(filePath);
                if (expectedRows == 0)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E",
                        new[] { "The upload template has no data rows." }, "File validation", userId);
                    processStatus = CSTDDBLogUtil.FinishBusinessError;
                    return result;
                }

                CSTDMapper.Instance().Delete("CrossDockPartMasterUpload.DeleteTemp", dto.ProcessId);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I",
                    new[] { "Read data and insert into temporary table" }, "Read data and insert into temporary table", userId);

                using (var stream = File.OpenRead(filePath))
                {
                    var processor = new XlsxUploadProcessor(CreateUploadConfig(), processId, userId);
                    processor.Upload(stream);
                }

                int loadedRows = CSTDMapper.Instance().QueryForObject<int>("CrossDockPartMasterUpload.CountTemp", dto.ProcessId);
                if (loadedRows != expectedRows)
                    throw new InvalidDataException("Not all workbook rows could be loaded into the temporary table.");

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I",
                    new[] { "Insert data into temporary table" }, "Successfully inserted data into temporary table", userId);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I",
                    new[] { "Validate and save Cross Dock Part Master data" }, "Validate and save Cross Dock Part Master data", userId);

                CSTDMapper.Instance().QueryForList<string>("CrossDockPartMasterUpload.Upload", dto);
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I",
                    new[] { "Insert or update permanent part master data" }, "Successfully inserted or updated permanent data", userId);
                processStatus = CSTDDBLogUtil.FinishSuccessfully;
            }
            catch (Exception ex)
            {
                log.Error("Cross Dock Part Master upload failed.", ex);
                var sqlException = ex.GetBaseException() as SqlException;
                if (ex is InvalidDataException || (sqlException != null && sqlException.Number == 51001))
                    processStatus = CSTDDBLogUtil.FinishBusinessError;
                else
                    processStatus = CSTDDBLogUtil.FinishSystemError;

                // The stored procedure writes row-level details before throwing 51001.
                if (sqlException == null || sqlException.Number != 51001)
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new[] { ex.Message }, "Upload error", userId);
            }
            finally
            {
                try
                {
                    if (con != null)
                    {
                        try
                        {
                            CSTDMapper.Instance().Delete("CrossDockPartMasterUpload.DeleteTemp", dto.ProcessId);
                        }
                        catch (Exception ex)
                        {
                            log.Error("Cross Dock Part Master temporary rows could not be removed.", ex);
                        }

                        try
                        {
                            string endMessageId = processStatus == CSTDDBLogUtil.FinishSuccessfully ? "MCEDSTD008I" : "MCEDSTD009I";
                            CSTDDBLogUtil.CreateLogDetail(con, processId, endMessageId,
                                new[] { reportBatchName }, "End Log", userId);
                            CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processStatus, "");
                        }
                        finally
                        {
                            con.Close();
                        }
                    }
                }
                finally
                {
                    if (!string.IsNullOrWhiteSpace(filePath) && System.IO.File.Exists(filePath))
                    {
                        try { System.IO.File.Delete(filePath); }
                        catch (Exception ex) { log.Error("Cross Dock Part Master upload file could not be removed.", ex); }
                    }
                }
            }

            return result;
        }

        private static int ValidateWorkbook(string filePath)
        {
            try
            {
                using (var stream = File.OpenRead(filePath))
                {
                    var workbook = new XSSFWorkbook(stream);
                    try
                    {
                        ISheet sheet = workbook.GetSheet("Template Upload");
                        if (sheet == null)
                            throw new InvalidDataException("The workbook must contain a 'Template Upload' worksheet.");

                        IRow header = sheet.GetRow(0);
                        if (header == null)
                            throw new InvalidDataException("The upload template header row is missing.");

                        var formatter = new DataFormatter();
                        for (int column = 0; column < TemplateHeaders.Length; column++)
                        {
                            ICell cell = header.GetCell(column);
                            string actual = cell == null ? string.Empty : formatter.FormatCellValue(cell).Trim();
                            if (!string.Equals(actual, TemplateHeaders[column], StringComparison.OrdinalIgnoreCase))
                                throw new InvalidDataException("The upload template columns do not match the Cross Dock Part Master template.");
                        }
                        if (header.LastCellNum > TemplateHeaders.Length)
                            throw new InvalidDataException("The upload template must contain exactly six columns.");

                        int rowCount = 0;
                        for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
                        {
                            IRow row = sheet.GetRow(rowIndex);
                            if (row == null) continue;
                            bool hasValue = false;
                            foreach (ICell cell in row.Cells)
                            {
                                if (!string.IsNullOrWhiteSpace(formatter.FormatCellValue(cell)))
                                {
                                    hasValue = true;
                                    break;
                                }
                            }
                            if (hasValue) rowCount++;
                        }
                        return rowCount;
                    }
                    finally
                    {
                        workbook.Close();
                    }
                }
            }
            catch (InvalidDataException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("The uploaded workbook is not a readable .xlsx template.", ex);
            }
        }

        private static UploadConfigH CreateUploadConfig()
        {
            // ACTION is intentionally omitted because it is not a template column; ADD/EDIT is derived from the candidate upsert.
            var config = new UploadConfigH
            {
                UploadId = "CrossDockPartMasterUpload",
                TableNm = "dbo.TB_T_PART_CANDIDATE",
                SheetNm = "Template Upload",
                StartRow = 2,
                ConfigDetail = new List<UploadConfigD>()
            };

            config.ConfigDetail.Add(new UploadConfigD { ColumnNm = "PART_NO", ColumnDesc = "Part No", ColumnNo = 1, DataType = "string", DataMandatory = "Y", DataLength = 15 });
            config.ConfigDetail.Add(new UploadConfigD { ColumnNm = "PERIOD", ColumnDesc = "PERIOD (YYYYMM)", ColumnNo = 2, DataType = "string", DataMandatory = "Y", DataLength = 6 });
            config.ConfigDetail.Add(new UploadConfigD { ColumnNm = "MIN_MAD", ColumnDesc = "MIN MAD", ColumnNo = 3, DataType = "string", DataMandatory = "Y" });
            config.ConfigDetail.Add(new UploadConfigD { ColumnNm = "PCS_CASE", ColumnDesc = "PCS/Case", ColumnNo = 4, DataType = "string", DataMandatory = "Y" });
            config.ConfigDetail.Add(new UploadConfigD { ColumnNm = "MAX_CASE_DAY", ColumnDesc = "MAX Case/Day", ColumnNo = 5, DataType = "string", DataMandatory = "Y" });
            config.ConfigDetail.Add(new UploadConfigD { ColumnNm = "PART_STATUS", ColumnDesc = "Part Status", ColumnNo = 6, DataType = "string", DataMandatory = "Y", DataLength = 1 });
            return config;
        }
    }
}
