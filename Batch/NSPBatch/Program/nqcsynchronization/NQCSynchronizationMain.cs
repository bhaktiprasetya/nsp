using Common.STD.Base;
using Common.STD.Util;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Transactions;

namespace NSPBatch.NQCSynchronization
{
    /// <summary>
    /// Synchronizes eligible NCS/LPOP records from NSP to IPPCS.
    /// Each database uses a local transaction so synchronization does not require MSDTC.
    /// </summary>
    public class NQCSynchronizationMain : CSTDBaseReport
    {
        private const string NcsTable = "dbo.TB_R_NCS";
        private const string LpopTable = "dbo.TB_R_LPOP_H";
        private const string StartLocation = "Start log";
        private const string GetDataLocation = "Get Data NCS and LPOP";
        private const string ConsolidationLocation = "Check Consolidation Status";
        private const string DeleteLocation = "Delete Existing Data";
        private const string InsertLocation = "Insert Data NCS and LPOP to IPPCS";
        private const string UpdateFlagLocation = "Update Send Flag";
        private const string EndLocation = "End Process";

        // Destination field lists follow the NCS and LPOP mappings in the Data Map sheet.
        // SEND_FLAG_TO_IPPCS is intentionally excluded from the IPPCS NCS insert.
        private static readonly string[] NcsMappedColumns =
        {
            "D_ID", "VERS", "REV_NO", "COMP_CD", "R_PLANT_CD", "DOCK_CD", "SUPPLIER_CD",
            "S_PLANT_CD", "SHIP_CD", "ORD_TYPE", "PACK_MONTH", "CAR_CD", "REX_CD", "SRC",
            "PART_NO", "ORDER_TYPE", "ORDER_LOT_SZ", "KANBAN_NUMBER", "N_VOLUME", "AICO_CEPT",
            "N_1_VOLUME", "AICO_CEPT1", "N_2_VOLUME", "AICO_CEPT2", "N_3_VOLUME", "AICO_CEPT3",
            "N_D01", "N_D02", "N_D03", "N_D04", "N_D05", "N_D06", "N_D07", "N_D08", "N_D09",
            "N_D10", "N_D11", "N_D12", "N_D13", "N_D14", "N_D15", "N_D16", "N_D17", "N_D18",
            "N_D19", "N_D20", "N_D21", "N_D22", "N_D23", "N_D24", "N_D25", "N_D26", "N_D27",
            "N_D28", "N_D29", "N_D30", "N_D31", "N_1_D01", "N_1_D02", "N_1_D03", "N_1_D04",
            "N_1_D05", "N_1_D06", "N_1_D07", "N_1_D08", "N_1_D09", "N_1_D10", "N_1_D11",
            "N_1_D12", "N_1_D13", "N_1_D14", "N_1_D15", "N_1_D16", "N_1_D17", "N_1_D18",
            "N_1_D19", "N_1_D20", "N_1_D21", "N_1_D22", "N_1_D23", "N_1_D24", "N_1_D25",
            "N_1_D26", "N_1_D27", "N_1_D28", "N_1_D29", "N_1_D30", "N_1_D31", "SYSTEM_DATE",
            "SERIES", "LIFE_CYCLE", "B_A_SIGN", "B_A_QUANTITY", "R_U_PREVIOUS", "R_U_PRESENT",
            "SUPPLIER_NAME", "PART_NAME", "DUMMY", "TERM", "CREATED_DT", "CREATED_BY", "CHANGED_DT",
            "CHANGED_BY"
        };

        private static readonly string[] LpopMappedColumns =
        {
            "PRODUCTION_MONTH", "SOURCE_DATA", "TIMING", "RECORDS", "CONSOLIDATION_STATUS",
            "CONSOLIDATION_BY", "CONSOLIDATION_DT", "CREATED_BY", "CREATED_DT", "CHANGED_BY",
            "CHANGED_DT", "DELETION_FLAG", "DELETION_BY", "DELETION_DT"
        };

        private static readonly ILog Log = LogManager.GetLogger(typeof(NQCSynchronizationMain));

        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            var result = new Dictionary<string, object>();
            var hasRecordException = false;
            var processedCount = 0;
            var rejectedCount = 0;
            var businessErrorCount = 0;
            var failedCount = 0;
            var processStatus = "0";

            try
            {
                if (string.IsNullOrWhiteSpace(userId) || userId.Length > 20)
                {
                    throw new ArgumentException("User ID is required and must not exceed 20 characters.", "userId");
                }

                WriteLog(processId, userId, StartLocation, "NQCSYNC001I", "Starting NCS and LPOP synchronization batch to IPPCS.");

                List<NcsKey> candidateKeys;
                var packMonth = reportParameters != null && reportParameters.Length > 3
                    ? reportParameters[3]
                    : null;
                DateTime parsedPackMonth;
                var isValidPackMonth = DateTime.TryParseExact(
                    packMonth,
                    "yyyyMM",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedPackMonth);
                if (!isValidPackMonth)
                {
                    WriteLog(processId, userId, GetDataLocation, "NQCSYNC024E",
                        "PACK_MONTH is required and must be a valid month in yyyyMM format. No synchronization data was processed.");
                    candidateKeys = new List<NcsKey>();
                    rejectedCount++;
                    businessErrorCount++;
                }
                else
                {
                    packMonth = parsedPackMonth.ToString("yyyyMM", CultureInfo.InvariantCulture);
                    using (var nspConnection = CSTDDBUtil.GetNonPooledConnection)
                    {
                        nspConnection.Open();
                        candidateKeys = GetCandidateKeys(nspConnection, packMonth);
                    }

                    if (candidateKeys.Count == 0)
                    {
                        WriteLog(processId, userId, GetDataLocation, "NQCSYNC025E",
                            "All NCS records for PACK_MONTH: " + packMonth + " already have SEND_FLAG_TO_IPPCS = 'Y'. No records are available for synchronization.");
                        rejectedCount++;
                        businessErrorCount++;
                    }
                }

                if (isValidPackMonth)
                {
                    WriteLog(processId, userId, GetDataLocation, "NQCSYNC002I",
                        "Checked NSP.TB_R_NCS and NSP.TB_R_LPOP_H for records pending synchronization in PACK_MONTH: " + packMonth + ". Found " + candidateKeys.Count + " synchronization group(s). Each group is identified by D_ID, PACK_MONTH, and SOURCE_DATA.");
                }

                foreach (var key in candidateKeys)
                {
                    var transactionCommitted = false;
                    try
                    {
                        var outcome = ProcessKey(key, processId, userId);
                        if (outcome == RecordOutcome.Processed)
                        {
                            transactionCommitted = true;
                            processedCount++;
                            WriteLog(processId, userId, InsertLocation, "NQCSYNC004I",
                                "NCS and LPOP synchronization completed successfully for D_ID: " + key.DId + ", PACK_MONTH: " + key.PackMonth + ", and SOURCE_DATA: " + key.SourceData + ". Destination: IPPCS.");
                        }
                        else if (outcome == RecordOutcome.Rejected)
                        {
                            // This group was already handled by another batch, so it is not a business error.
                        }
                        else if (outcome == RecordOutcome.BusinessError)
                        {
                            rejectedCount++;
                            businessErrorCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        hasRecordException = true;
                        Log.Error("NQC synchronization failed for D_ID: " + key.DId + ", PACK_MONTH: " + key.PackMonth + ", and SOURCE_DATA: " + key.SourceData, ex);
                        if (transactionCommitted)
                        {
                            WriteLog(processId, userId, EndLocation, "NQCSYNC019E",
                                "The IPPCS transaction was committed, but its confirmation log could not be written. Key values are D_ID: " + key.DId + ", PACK_MONTH: " + key.PackMonth + ", and SOURCE_DATA: " + key.SourceData + ". Details: " + GetSafeMessage(ex));
                        }
                        else
                        {
                            failedCount++;
                            WriteLog(processId, userId, "Process NCS and LPOP", "NQCSYNC009E",
                                "Processing failed. Uncommitted changes were rolled back. If a database commit completed before the error, rerun the group to reconcile it. Key values are D_ID: " + key.DId + ", PACK_MONTH: " + key.PackMonth + ", and SOURCE_DATA: " + key.SourceData + ". Details: " + GetSafeMessage(ex));
                        }
                    }
                }

                processStatus = hasRecordException
                    ? CSTDDBLogUtil.FinishSystemError
                    : businessErrorCount > 0
                        ? CSTDDBLogUtil.FinishBusinessError
                        : CSTDDBLogUtil.FinishSuccessfully;
            }
            catch (Exception ex)
            {
                processStatus = CSTDDBLogUtil.FinishSystemError;
                Log.Error("NQC synchronization batch stopped unexpectedly.", ex);
                WriteLog(processId, userId, EndLocation, "NQCSYNC012E", "The batch stopped because of a system error. Details: " + GetSafeMessage(ex));
            }
            finally
            {
                try
                {
                    using (var suppressedScope = new TransactionScope(TransactionScopeOption.Suppress))
                    using (var logConnection = CSTDDBUtil.GetNonPooledConnection)
                    {
                        logConnection.Open();
                        var isSuccess = processStatus == CSTDDBLogUtil.FinishSuccessfully;
                        var isBusinessError = processStatus == CSTDDBLogUtil.FinishBusinessError;
                        var endMessageId = isSuccess ? "NQCSYNC010I" : "NQCSYNC011E";
                        var endMessage = (isSuccess
                            ? "Batch completed successfully."
                            : isBusinessError
                                ? "Batch completed with business validation errors."
                                : "Batch finished with system errors.") +
                            " Successful groups: " + processedCount + ", skipped by business validation: " + rejectedCount + ", failed groups: " + failedCount + ".";
                        CSTDDBLogUtil.CreateLogDetail(logConnection, null, processId, endMessageId, endMessage, EndLocation, userId);
                        var headerRemark = isSuccess
                            ? "Batch completed successfully."
                            : isBusinessError
                                ? "Batch completed with business errors."
                                : "Batch finished with system errors.";
                        UpdateProcessLogStatus(logConnection, processId, processStatus, headerRemark);
                        suppressedScope.Complete();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("Unable to update NQC synchronization batch status.", ex);
                    processStatus = CSTDDBLogUtil.FinishSystemError;
                }
            }

            result["ProcessStatus"] = processStatus;
            result["ProcessedCount"] = processedCount;
            result["RejectedCount"] = rejectedCount;
            result["FailedCount"] = failedCount;
            return result;
        }

        private static void UpdateProcessLogStatus(SqlConnection connection, string processId, string processStatus, string remarks)
        {
            const string updateSql = @"
UPDATE dbo.TB_R_LOG_H
SET PROCESS_STS = @PROCESS_STS,
    REMARK = @REMARK,
    END_DT = CURRENT_TIMESTAMP
WHERE PROCESS_ID = @PROCESS_ID;";

            var processIdValue = long.Parse(processId, CultureInfo.InvariantCulture);
            using (var command = new SqlCommand(updateSql, connection))
            {
                command.CommandTimeout = 30;
                command.Parameters.Add("@PROCESS_STS", SqlDbType.VarChar, 1).Value = processStatus;
                command.Parameters.Add("@REMARK", SqlDbType.VarChar, 50).Value = remarks ?? string.Empty;
                var processIdParameter = command.Parameters.Add("@PROCESS_ID", SqlDbType.BigInt);
                processIdParameter.Value = processIdValue;

                var affectedRows = command.ExecuteNonQuery();
                if (affectedRows != 1)
                {
                    throw new InvalidOperationException("Expected to update one TB_R_LOG_H row for PROCESS_ID " + processId + ", but updated " + affectedRows + ".");
                }
            }

            using (var command = new SqlCommand("SELECT PROCESS_STS FROM dbo.TB_R_LOG_H WHERE PROCESS_ID = @PROCESS_ID;", connection))
            {
                var processIdParameter = command.Parameters.Add("@PROCESS_ID", SqlDbType.BigInt);
                processIdParameter.Value = processIdValue;

                var savedStatus = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
                var expectedStatus = int.Parse(processStatus, CultureInfo.InvariantCulture);
                if (savedStatus != expectedStatus)
                {
                    throw new InvalidOperationException("TB_R_LOG_H status verification failed for PROCESS_ID " + processId + ". Expected " + expectedStatus + ", found " + savedStatus + ".");
                }
            }
        }

        private static List<NcsKey> GetCandidateKeys(SqlConnection connection, string packMonth)
        {
            const string sql = @"
SELECT DISTINCT N.D_ID, N.PACK_MONTH, L.SOURCE_DATA
FROM dbo.TB_R_NCS AS N
INNER JOIN dbo.TB_R_LPOP_H AS L
    ON L.PRODUCTION_MONTH = N.PACK_MONTH
WHERE N.SEND_FLAG_TO_IPPCS IS NULL
  AND N.PACK_MONTH = @PACK_MONTH
  AND L.SOURCE_DATA IS NOT NULL
  AND N.R_PLANT_CD IN (SELECT splitdata FROM Fn_Common_SplitString((SELECT SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = 'NCS_SENDING_IPPCS' AND SYSTEM_CD = 'PLANT_CD'),';'))
  AND N.SRC IN (SELECT SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = 'NCS_SENDING_IPPCS' AND SYSTEM_CD = 'SOURCE_TYPE')
ORDER BY N.D_ID, N.PACK_MONTH, L.SOURCE_DATA;";

            var keys = new List<NcsKey>();
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@PACK_MONTH", SqlDbType.VarChar, 6).Value = packMonth;
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        keys.Add(new NcsKey
                        {
                            DId = Convert.ToString(reader["D_ID"]),
                            PackMonth = Convert.ToString(reader["PACK_MONTH"]),
                            SourceData = Convert.ToString(reader["SOURCE_DATA"])
                        });
                    }
                }
            }
            return keys;
        }

        private static RecordOutcome ProcessKey(NcsKey key, string processId, string userId)
        {
            DataTable ncsData;
            DataTable lpopData;
            DateTime databaseNow;

            using (var suppressedScope = new TransactionScope(TransactionScopeOption.Suppress))
            using (var nspConnection = CSTDDBUtil.GetNonPooledConnection)
            using (var ippcsConnection = CSTDDBUtil.GetIppcsConnection)
            {
                nspConnection.Open();
                ippcsConnection.Open();
                using (var nspTransaction = nspConnection.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                using (var ippcsTransaction = ippcsConnection.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                {

                ncsData = GetNcsData(nspConnection, nspTransaction, key);
                if (ncsData.Rows.Count == 0)
                {
                    WriteLog(processId, userId, GetDataLocation, "NQCSYNC020I",
                        "Data for PRODUCTION_MONTH: " + key.PackMonth + " and SOURCE_DATA: " + key.SourceData + " has SEND_FLAG_TO_IPPCS = 'Y'. Data is already being sent to IPPCS, so this group was not synchronized.");
                    return RecordOutcome.BusinessError;
                }
                WriteLog(processId, userId, GetDataLocation, "NQCSYNC013I",
                    "Executing data retrieval from NSP.TB_R_NCS. Retrieved row count: " + ncsData.Rows.Count + " for D_ID: " + key.DId + " and PACK_MONTH: " + key.PackMonth + ".");

                var invalidNcsRow = FindInvalidNcsRow(ncsData);
                if (invalidNcsRow != null)
                {
                    WriteLog(processId, userId, GetDataLocation, "NQCSYNC005E",
                        "Validation failed for NSP.TB_R_NCS. Key values are D_ID: " + key.DId + " and PACK_MONTH: " + key.PackMonth + ". Issue: " + invalidNcsRow + ". The group was skipped.");
                    return RecordOutcome.BusinessError;
                }

                lpopData = GetLpopData(nspConnection, nspTransaction, key);
                if (lpopData.Rows.Count == 0)
                {
                    WriteLog(processId, userId, GetDataLocation, "NQCSYNC006E",
                        "No matching row was found in NSP.TB_R_LPOP_H for PRODUCTION_MONTH: " + key.PackMonth + " and SOURCE_DATA: " + key.SourceData + ". The group was skipped.");
                    return RecordOutcome.BusinessError;
                }
                WriteLog(processId, userId, GetDataLocation, "NQCSYNC014I",
                    "Executing data retrieval from NSP.TB_R_LPOP_H. Retrieved row count: " + lpopData.Rows.Count + " for PRODUCTION_MONTH: " + key.PackMonth + " and SOURCE_DATA: " + key.SourceData + ".");

                var consolidationCounts = GetConsolidationStatusCounts(ippcsConnection, ippcsTransaction, key);
                if (consolidationCounts.TotalCount == 0)
                {
                    WriteLog(processId, userId, ConsolidationLocation, "NQCSYNC021I",
                        "No existing IPPCS.TB_R_LPOP_H row was found for PRODUCTION_MONTH: " + key.PackMonth + " and SOURCE_DATA: " + key.SourceData + ". The batch will insert the group without deleting existing data.");
                }
                else
                {
                    WriteLog(processId, userId, ConsolidationLocation, "NQCSYNC015I",
                        "Checked consolidation status in IPPCS.TB_R_LPOP_H. Matching rows: " + consolidationCounts.TotalCount + ", rows with CONSOLIDATION_STATUS = 0: " + consolidationCounts.UnconsolidatedCount + " for PRODUCTION_MONTH: " + key.PackMonth + " and SOURCE_DATA: " + key.SourceData + ".");
                }

                if (consolidationCounts.UnconsolidatedCount == 0 && consolidationCounts.ConsolidatedCount > 0)
                {
                    WriteLog(processId, userId, ConsolidationLocation, "NQCSYNC023E",
                        "Data for PRODUCTION_MONTH: " + key.PackMonth + " and SOURCE_DATA: " + key.SourceData + " has CONSOLIDATION_STATUS = 1. The data has already been consolidated in IPPCS.TB_R_LPOP_H. No delete or insert was performed.");
                    return RecordOutcome.BusinessError;
                }

                WriteLog(processId, userId, GetDataLocation, "NQCSYNC003I",
                    "Processing synchronization for D_ID: " + key.DId + ", PACK_MONTH: " + key.PackMonth + ", and SOURCE_DATA: " + key.SourceData + ".");

                databaseNow = GetDatabaseTime(nspConnection, nspTransaction);
                if (consolidationCounts.UnconsolidatedCount > 0)
                {
                    var deletedCounts = DeleteExistingData(ippcsConnection, ippcsTransaction, key);
                    WriteLog(processId, userId, DeleteLocation, "NQCSYNC016I",
                        "CONSOLIDATION_STATUS = 0. Deleted existing IPPCS.TB_R_NCS rows: " + deletedCounts.NcsCount + " and IPPCS.TB_R_LPOP_H rows: " + deletedCounts.LpopCount + ".");
                }
                else
                {
                    WriteLog(processId, userId, DeleteLocation, "NQCSYNC022I",
                        "No matching IPPCS row has CONSOLIDATION_STATUS = 0. Existing IPPCS rows were retained and the group will be inserted without deleting data.");
                }
                SetNcsAuditFields(ncsData, userId, databaseNow);
                SetChangedAuditFieldsToNull(ncsData);
                SetChangedAuditFieldsToNull(lpopData);
                var insertedNcsCount = InsertRows(ippcsConnection, ippcsTransaction, NcsTable, ncsData, NcsMappedColumns);
                var insertedLpopCount = InsertRows(ippcsConnection, ippcsTransaction, LpopTable, lpopData, LpopMappedColumns);
                WriteLog(processId, userId, InsertLocation, "NQCSYNC017I",
                    "Executing insert into IPPCS.TB_R_NCS and IPPCS.TB_R_LPOP_H. Inserted NCS rows: " + insertedNcsCount + " and inserted LPOP rows: " + insertedLpopCount + ".");

                var updatedCount = UpdateSendFlag(nspConnection, nspTransaction, key, userId);
                if (updatedCount != ncsData.Rows.Count)
                {
                    throw new InvalidOperationException(
                        "The number of NCS rows marked as sent did not match. Expected " + ncsData.Rows.Count + ", updated " + updatedCount + ".");
                }
                WriteLog(processId, userId, UpdateFlagLocation, "NQCSYNC018I",
                    "Executing send-flag update on NSP.TB_R_NCS. Updated rows: " + updatedCount + ". SEND_FLAG_TO_IPPCS: Y for D_ID: " + key.DId + " and PACK_MONTH: " + key.PackMonth + ".");

                // Commit IPPCS first. If the local NSP commit then fails, the unflagged source
                // rows remain eligible and a rerun can safely replace the same IPPCS key group.
                ippcsTransaction.Commit();
                nspTransaction.Commit();
                }
                suppressedScope.Complete();
            }

            return RecordOutcome.Processed;
        }

        private static DataTable GetNcsData(SqlConnection connection, SqlTransaction transaction, NcsKey key)
        {
            var sql = @"
SELECT " + GetSelectList(NcsMappedColumns) + @"
FROM dbo.TB_R_NCS WITH (UPDLOCK, ROWLOCK)
WHERE D_ID = @D_ID
  AND PACK_MONTH = @PACK_MONTH
  AND SEND_FLAG_TO_IPPCS IS NULL
  AND R_PLANT_CD IN (SELECT splitdata FROM Fn_Common_SplitString((SELECT SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = 'NCS_SENDING_IPPCS' AND SYSTEM_CD = 'PLANT_CD'),';'))
  AND SRC IN (SELECT SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = 'NCS_SENDING_IPPCS' AND SYSTEM_CD = 'SOURCE_TYPE');";
            return ReadTable(connection, transaction, sql,
                new SqlParameter("@D_ID", SqlDbType.VarChar, 20) { Value = key.DId },
                new SqlParameter("@PACK_MONTH", SqlDbType.VarChar, 6) { Value = key.PackMonth });
        }

        private static DataTable GetLpopData(SqlConnection connection, SqlTransaction transaction, NcsKey key)
        {
            var sql = @"
SELECT " + GetSelectList(LpopMappedColumns) + @"
FROM dbo.TB_R_LPOP_H
WHERE PRODUCTION_MONTH = @PRODUCTION_MONTH
  AND SOURCE_DATA = @SOURCE_DATA;";
            return ReadTable(connection, transaction, sql,
                new SqlParameter("@PRODUCTION_MONTH", SqlDbType.VarChar, 6) { Value = key.PackMonth },
                new SqlParameter("@SOURCE_DATA", SqlDbType.VarChar, 4) { Value = key.SourceData });
        }

        private static string GetSelectList(string[] columns)
        {
            var quotedColumns = new string[columns.Length];
            for (var index = 0; index < columns.Length; index++)
            {
                quotedColumns[index] = "[" + columns[index] + "]";
            }
            return string.Join(", ", quotedColumns);
        }

        private static DataTable ReadTable(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using (var command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 120;
                command.Transaction = transaction;
                command.Parameters.AddRange(parameters);
                using (var adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        private static string FindInvalidNcsRow(DataTable data)
        {
            var mandatoryFields = new[]
            {
                "D_ID", "VERS", "DOCK_CD", "SUPPLIER_CD", "S_PLANT_CD",
                "ORD_TYPE", "PACK_MONTH", "CAR_CD", "SRC", "PART_NO"
            };

            foreach (DataRow row in data.Rows)
            {
                foreach (var fieldName in mandatoryFields)
                {
                    if (!data.Columns.Contains(fieldName) || row.IsNull(fieldName))
                    {
                        return GetRecordIdentity(row, data) + ", required field " + fieldName + " is empty";
                    }
                }

                var maximumLengths = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    { "DOCK_CD", 2 }, { "SUPPLIER_CD", 4 }, { "SHIP_CD", 3 },
                    { "ORD_TYPE", 1 }, { "CAR_CD", 4 }, { "PART_NO", 12 },
                    { "ORDER_TYPE", 1 }, { "KANBAN_NUMBER", 4 }, { "AICO_CEPT", 1 },
                    { "AICO_CEPT1", 1 }, { "AICO_CEPT2", 1 }, { "AICO_CEPT3", 1 },
                    { "LIFE_CYCLE", 1 }, { "B_A_SIGN", 1 }, { "SUPPLIER_NAME", 40 },
                    { "PART_NAME", 40 }, { "TERM", 1 }, { "CREATED_BY", 20 },
                    { "CHANGED_BY", 20 }
                };

                foreach (var pair in maximumLengths)
                {
                    if (data.Columns.Contains(pair.Key) && !row.IsNull(pair.Key) &&
                        row[pair.Key] is string && ((string)row[pair.Key]).Length > pair.Value)
                    {
                        return GetRecordIdentity(row, data) + ", field " + pair.Key + " exceeds " + pair.Value + " characters";
                    }
                }
            }
            return null;
        }

        private static string GetRecordIdentity(DataRow row, DataTable data)
        {
            var partNo = data.Columns.Contains("PART_NO") && !row.IsNull("PART_NO")
                ? Convert.ToString(row["PART_NO"])
                : "(not available)";
            return "PART_NO: " + partNo;
        }

        private static ConsolidationRowCounts GetConsolidationStatusCounts(SqlConnection connection, SqlTransaction transaction, NcsKey key)
        {
            const string sql = @"
SELECT COUNT(1) AS MATCHING_COUNT,
       COALESCE(SUM(CASE WHEN CONSOLIDATION_STATUS = '0' THEN 1 ELSE 0 END), 0) AS UNCONSOLIDATED_COUNT,
       COALESCE(SUM(CASE WHEN CONSOLIDATION_STATUS = '1' THEN 1 ELSE 0 END), 0) AS CONSOLIDATED_COUNT
FROM dbo.TB_R_LPOP_H
WHERE PRODUCTION_MONTH = @PRODUCTION_MONTH
  AND SOURCE_DATA = @SOURCE_DATA;";

            using (var command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 120;
                command.Transaction = transaction;
                command.Parameters.Add("@PRODUCTION_MONTH", SqlDbType.VarChar, 6).Value = key.PackMonth;
                command.Parameters.Add("@SOURCE_DATA", SqlDbType.VarChar, 4).Value = key.SourceData;
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return new ConsolidationRowCounts();
                    }

                    return new ConsolidationRowCounts
                    {
                        TotalCount = Convert.ToInt32(reader["MATCHING_COUNT"], CultureInfo.InvariantCulture),
                        UnconsolidatedCount = Convert.ToInt32(reader["UNCONSOLIDATED_COUNT"], CultureInfo.InvariantCulture),
                        ConsolidatedCount = Convert.ToInt32(reader["CONSOLIDATED_COUNT"], CultureInfo.InvariantCulture)
                    };
                }
            }
        }

        private static DeleteRowCounts DeleteExistingData(SqlConnection connection, SqlTransaction transaction, NcsKey key)
        {
            int ncsCount;
            using (var command = new SqlCommand(@"
DELETE FROM dbo.TB_R_NCS
WHERE D_ID = @D_ID AND PACK_MONTH = @PACK_MONTH;", connection, transaction))
            {
                command.CommandTimeout = 120;
                command.Parameters.Add("@D_ID", SqlDbType.VarChar, 20).Value = key.DId;
                command.Parameters.Add("@PACK_MONTH", SqlDbType.VarChar, 6).Value = key.PackMonth;
                ncsCount = command.ExecuteNonQuery();
            }

            int lpopCount;
            using (var command = new SqlCommand(@"
DELETE FROM dbo.TB_R_LPOP_H
WHERE PRODUCTION_MONTH = @PRODUCTION_MONTH AND SOURCE_DATA = @SOURCE_DATA;", connection, transaction))
            {
                command.CommandTimeout = 120;
                command.Parameters.Add("@PRODUCTION_MONTH", SqlDbType.VarChar, 6).Value = key.PackMonth;
                command.Parameters.Add("@SOURCE_DATA", SqlDbType.VarChar, 4).Value = key.SourceData;
                lpopCount = command.ExecuteNonQuery();
            }
            return new DeleteRowCounts { NcsCount = ncsCount, LpopCount = lpopCount };
        }

        private static void SetNcsAuditFields(DataTable ncsData, string userId, DateTime createdAt)
        {
            foreach (DataRow row in ncsData.Rows)
            {
                row["CREATED_DT"] = createdAt;
                row["CREATED_BY"] = userId;
            }
        }

        private static void SetChangedAuditFieldsToNull(DataTable data)
        {
            foreach (DataRow row in data.Rows)
            {
                row["CHANGED_BY"] = DBNull.Value;
                row["CHANGED_DT"] = DBNull.Value;
            }
        }

        private static int InsertRows(SqlConnection connection, SqlTransaction transaction, string tableName, DataTable source, string[] mappedColumns)
        {
            foreach (var columnName in mappedColumns)
            {
                if (!source.Columns.Contains(columnName))
                {
                    throw new InvalidOperationException("Mapped source field " + columnName + " is missing for " + tableName + ".");
                }
            }

            using (var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.CheckConstraints, transaction))
            {
                bulkCopy.DestinationTableName = tableName;
                bulkCopy.BulkCopyTimeout = 120;
                bulkCopy.BatchSize = 500;
                foreach (var columnName in mappedColumns)
                {
                    bulkCopy.ColumnMappings.Add(columnName, columnName);
                }
                bulkCopy.WriteToServer(source);
            }
            return source.Rows.Count;
        }

        private static int UpdateSendFlag(SqlConnection connection, SqlTransaction transaction, NcsKey key, string userId)
        {
            const string sql = @"
UPDATE dbo.TB_R_NCS
SET SEND_FLAG_TO_IPPCS = 'Y',
    CHANGED_DT = GETDATE(),
    CHANGED_BY = @CHANGED_BY
WHERE D_ID = @D_ID
  AND PACK_MONTH = @PACK_MONTH
  AND SEND_FLAG_TO_IPPCS IS NULL
  AND N.R_PLANT_CD IN (SELECT splitdata FROM Fn_Common_SplitString((SELECT SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = 'NCS_SENDING_IPPCS' AND SYSTEM_CD = 'PLANT_CD'),';'))
  AND N.SRC IN (SELECT SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE = 'NCS_SENDING_IPPCS' AND SYSTEM_CD = 'SOURCE_TYPE');";

            using (var command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 120;
                command.Transaction = transaction;
                command.Parameters.Add("@CHANGED_BY", SqlDbType.VarChar, 20).Value = userId ?? "SYSTEM";
                command.Parameters.Add("@D_ID", SqlDbType.VarChar, 20).Value = key.DId;
                command.Parameters.Add("@PACK_MONTH", SqlDbType.VarChar, 6).Value = key.PackMonth;
                return command.ExecuteNonQuery();
            }
        }

        private static DateTime GetDatabaseTime(SqlConnection connection, SqlTransaction transaction)
        {
            using (var command = new SqlCommand("SELECT GETDATE();", connection, transaction))
            {
                return Convert.ToDateTime(command.ExecuteScalar());
            }
        }

        private static void WriteLog(string processId, string userId, string location, string messageId, string message)
        {
            try
            {
                using (var suppressedScope = new TransactionScope(TransactionScopeOption.Suppress))
                using (var connection = CSTDDBUtil.GetNonPooledConnection)
                {
                    connection.Open();
                    CSTDDBLogUtil.CreateLogDetail(connection, null, processId, messageId, message, location, userId);
                    suppressedScope.Complete();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Unable to write NQC synchronization log: " + message, ex);
                throw new InvalidOperationException("The NQC batch log could not be saved.", ex);
            }
        }

        private static string GetSafeMessage(Exception exception)
        {
            var message = exception == null ? "Unknown error." : exception.GetBaseException().Message;
            return string.IsNullOrWhiteSpace(message) ? "Unknown error." : message;
        }

        private sealed class NcsKey
        {
            public string DId { get; set; }
            public string PackMonth { get; set; }
            public string SourceData { get; set; }
        }

        private sealed class DeleteRowCounts
        {
            public int NcsCount { get; set; }
            public int LpopCount { get; set; }
        }

        private sealed class ConsolidationRowCounts
        {
            public int TotalCount { get; set; }
            public int UnconsolidatedCount { get; set; }
            public int ConsolidatedCount { get; set; }
        }

        private enum RecordOutcome
        {
            Processed,
            Rejected,
            BusinessError
        }
    }
}
