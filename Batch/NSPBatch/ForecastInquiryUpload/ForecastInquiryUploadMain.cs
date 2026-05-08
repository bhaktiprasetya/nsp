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
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

namespace NSPBatch.ForecastInquiryUpload
{
    class ForecastInquiryUploadMain : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ForecastInquiryUploadMain));

        private void LogTableStructure(SqlConnection con, string tableName)
        {
            using (SqlCommand cmd = con.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT c.COLUMN_NAME, c.DATA_TYPE, c.IS_NULLABLE, 
                           CASE WHEN pk.COLUMN_NAME IS NOT NULL THEN 'YES' ELSE 'NO' END AS IS_PRIMARY_KEY
                    FROM INFORMATION_SCHEMA.COLUMNS c
                    LEFT JOIN (
                        SELECT ku.COLUMN_NAME
                        FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                        JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE ku
                            ON tc.CONSTRAINT_NAME = ku.CONSTRAINT_NAME
                        WHERE tc.TABLE_NAME = @tableName
                        AND tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
                    ) pk ON c.COLUMN_NAME = pk.COLUMN_NAME
                    WHERE c.TABLE_NAME = @tableName
                    ORDER BY c.ORDINAL_POSITION";

                cmd.Parameters.AddWithValue("@tableName", tableName);

                Console.WriteLine($"\nStruktur detail tabel {tableName}:");
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"Kolom: {reader["COLUMN_NAME"]}, " +
                                        $"Tipe: {reader["DATA_TYPE"]}, " +
                                        $"Nullable: {reader["IS_NULLABLE"]}, " +
                                        $"Primary Key: {reader["IS_PRIMARY_KEY"]}");
                    }
                }
            }
        }

        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;

            Dictionary<String, Object> result = new Dictionary<string, object>();

            String reportBatchName = "Forecast Inquiry Upload";
            String processSts = "";
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                con.Open(); // Pastikan koneksi terbuka
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "Start log", userId);

                string filePath = reportParameters[3];
                Console.WriteLine($"File path: {filePath}");
                Console.WriteLine($"File exists: {File.Exists(filePath)}");

                // Log struktur detail tabel
                LogTableStructure(con, "TB_T_FORECAST_UPLOAD");

                // Cek konfigurasi upload
                using (SqlCommand cmdConfig = con.CreateCommand())
                {
                    // Tampilkan semua konfigurasi
                    cmdConfig.CommandText = @"
                        SELECT COLUMN_NM, COLUMN_DESC, COLUMN_NO, DATA_TYPE, DATA_MANDATORY, DATA_LENGTH, 
                               CASE WHEN DATA_MANDATORY = 'Y' THEN 'WAJIB' ELSE 'OPTIONAL' END as STATUS
                        FROM TB_M_UPLOAD_CONFIG_D 
                        WHERE UPLOAD_ID = 'ForecastInquiryUpload'
                        ORDER BY COLUMN_NO";

                    Console.WriteLine("\nDetail Konfigurasi Upload:");
                    using (SqlDataReader reader = cmdConfig.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"Kolom DB: {reader["COLUMN_NM"]}, " +
                                            $"Excel: {reader["COLUMN_DESC"]}, " +
                                            $"No: {reader["COLUMN_NO"]}, " +
                                            $"Tipe: {reader["DATA_TYPE"]}, " +
                                            $"Status: {reader["STATUS"]}, " +
                                            $"Panjang: {reader["DATA_LENGTH"]}");
                        }
                    }
                }

                // Baca dan tampilkan isi Excel sebelum upload
                Console.WriteLine("\nMembaca isi file Excel:");
                using (FileStream fs = File.Open(filePath, FileMode.Open, FileAccess.Read))
                {
                    IWorkbook workbook = new XSSFWorkbook(fs);
                    ISheet sheet = workbook.GetSheetAt(0);

                    // Tampilkan header
                    IRow headerRow = sheet.GetRow(0);
                    if (headerRow != null)
                    {
                        Console.WriteLine("\nHeader Excel:");
                        for (int i = 0; i < headerRow.LastCellNum; i++)
                        {
                            var cell = headerRow.GetCell(i);
                            Console.WriteLine($"Kolom {i + 1}: {(cell?.ToString() ?? "KOSONG")}");
                        }
                    }

                    // Tampilkan 2 baris pertama data
                    Console.WriteLine("\nSample 2 baris data:");
                    for (int rowIdx = 1; rowIdx <= 2 && rowIdx <= sheet.LastRowNum; rowIdx++)
                    {
                        IRow row = sheet.GetRow(rowIdx);
                        if (row != null)
                        {
                            Console.WriteLine($"\nBaris {rowIdx + 1}:");
                            for (int i = 0; i < row.LastCellNum; i++)
                            {
                                var cell = row.GetCell(i);
                                Console.WriteLine($"Kolom {i + 1}: {(cell?.ToString() ?? "KOSONG")}");
                            }
                        }
                    }
                }

                // Proses upload
                using (FileStream fs = File.Open(filePath, FileMode.Open))
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Insert data into temp" }, "Insert data into table temp", userId);
                    Console.WriteLine("\nMemulai proses upload...");

                    // Hapus data lama jika ada
                    using (SqlCommand cmdCleanup = con.CreateCommand())
                    {
                        cmdCleanup.CommandText = "DELETE FROM TB_T_FORECAST_UPLOAD";
                        int rowsDeleted = cmdCleanup.ExecuteNonQuery();
                        Console.WriteLine($"Membersihkan {rowsDeleted} baris data lama");
                    }

                    try
                    {
                        Console.WriteLine("Inisialisasi XlsxUploadProcessor...");
                        XlsxUploadProcessor xlsx = new XlsxUploadProcessor("ForecastInquiryUpload", processId, userId);
                        Console.WriteLine("Memulai proses Upload...");
                        xlsx.Upload(fs);
                        Console.WriteLine("Proses upload selesai");

                        // Cek hasil setelah upload
                        using (SqlCommand cmdCheck = con.CreateCommand())
                        {
                            cmdCheck.CommandText = "SELECT COUNT(*) FROM TB_T_FORECAST_UPLOAD";
                            int countAfterUpload = (int)cmdCheck.ExecuteScalar();
                            Console.WriteLine($"Jumlah data setelah upload: {countAfterUpload}");
                        }
                    }
                    catch (Exception uploadEx)
                    {
                        Console.WriteLine($"Error saat upload: {uploadEx.Message}");
                        if (uploadEx.InnerException != null)
                        {
                            Console.WriteLine($"Detail error: {uploadEx.InnerException.Message}");
                        }
                        throw;
                    }
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Insert data into temp" }, "Successfully Insert data into table temp", userId);
                }

                // Cek hasil upload
                using (SqlCommand cmd = con.CreateCommand())
                {
                    // Hitung total record
                    cmd.CommandText = "SELECT COUNT(*) FROM TB_T_FORECAST_UPLOAD";
                    int count = (int)cmd.ExecuteScalar();
                    Console.WriteLine($"\nJumlah total data di TB_T_FORECAST_UPLOAD: {count}");

                    if (count > 0)
                    {
                        // Tampilkan sample data
                        cmd.CommandText = "SELECT TOP 1 * FROM TB_T_FORECAST_UPLOAD";
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Console.WriteLine("\nSample data yang berhasil diupload:");
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    Console.WriteLine($"{reader.GetName(i)}: {reader[i]}");
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nPeriksa constraint dan foreign key yang mungkin menghalangi insert:");
                        cmd.CommandText = @"
                            SELECT 
                                OBJECT_NAME(fk.parent_object_id) AS TableName,
                                COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
                                OBJECT_NAME(fk.referenced_object_id) AS ReferenceTableName,
                                COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ReferenceColumnName
                            FROM sys.foreign_keys fk
                            INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
                            WHERE OBJECT_NAME(fk.parent_object_id) = 'TB_T_FORECAST_UPLOAD'";

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine($"Foreign Key: {reader["ColumnName"]} -> " +
                                                $"{reader["ReferenceTableName"]}.{reader["ReferenceColumnName"]}");
                            }
                        }
                    }
                }

                ForecastInquiryUploadDTO dto = new ForecastInquiryUploadDTO();
                dto.ProcessId = Int32.Parse(processId);
                dto.UserId = userId;

                Console.WriteLine("\nMencoba upload data tanpa SP...");
                // Execute stored procedure
                var spResult = CSTDMapper.Instance().QueryForList<string>("ForecastInquiryUpload.Upload", dto);
                Console.WriteLine($"Hasil eksekusi stored procedure: {(spResult != null ? string.Join(", ", spResult) : "null")}");
                Console.WriteLine($"Result dari DTO: {dto.Result}");

                // Check if there are any records with ERROR_FLAG = 'Y' in TB_T_FORECAST_UPLOAD
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM TB_T_FORECAST_UPLOAD WHERE ERROR_FLAG = 'Y'";
                    int errorCount = (int)cmd.ExecuteScalar();
                    processSts = errorCount > 0 ? "1" : "0";
                }

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);
            }
            catch (Exception e)
            {
                log.Error("", e);
                processSts = "2";
                Console.WriteLine($"Error detail: {e.Message}");
                if (e.InnerException != null)
                {
                    Console.WriteLine($"Inner error: {e.InnerException.Message}");
                }
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { e.Message }, "", userId);
            }
            finally
            {
                if (con != null)
                {
                    CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    con.Close();
                }
            }
            return result;
        }
    }
}