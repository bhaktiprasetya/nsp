using Common.STD.Util;
using log4net;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Util;

namespace NSPBatch.Common.Upload
{
    public class XlsxUploadProcessor : IUploadProcessor
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(XlsxUploadProcessor));
        private const string DefMessageIdMandatory = "MNSPSTD057E";
        private const string DefMessageIdLength = "MNSPSTD055E";
        private const string DefMessageIdDateFormat = "MNSPSTD054E";
        private const string DefMessageIdNumFormat = "MNSPSTD056E";

        private const string DefDateFormat = "dd.MM.yyyy";
        private const string RegexPrecisionScale = @"^\d{1,Precision}(\.\d{1,Scale})?$";
        private const string RegexPrecision = @"^\d{1,Precision}$";
        
        private List<Errinfo> errs;
        private string ConfigName; 
        private UploadConfigH config;
        private string ErrorMessage;

        private string RowColCell(int row, int col)
        {
            return (new CellReference(row, col)).FormatAsString();
        }

        private string userId;
        private string processId;
        public XlsxUploadProcessor(UploadConfigH config, string processId, string userId)
        {
            this.config = config;
            this.userId = userId;
            this.processId = processId;
        }

        public XlsxUploadProcessor(string configName, string processId, string userId)
        {
            this.config = UploadConfigs.GetDbUploadConfig(configName);
            this.ConfigName = configName;
            this.userId = userId;
            this.processId = processId;
        }

        public void Upload(Stream file)
        {
            XSSFWorkbook xssfworkbook;
            try
            {
                xssfworkbook = new XSSFWorkbook(file);
                int sheetNo = 0;
                Boolean b = Int32.TryParse(config.SheetNm, out sheetNo);

                ISheet sheet;
                if (!b)
                {
                    sheet = xssfworkbook.GetSheet(config.SheetNm);
                }
                else
                {
                    sheet = xssfworkbook.GetSheetAt(sheetNo - 1);
                }
                int validate = ((config != null)
                    && ( !string.IsNullOrEmpty(DefMessageIdMandatory) 
                      || !string.IsNullOrEmpty(DefMessageIdLength)
                      || !string.IsNullOrEmpty(DefMessageIdDateFormat) 
                      || !string.IsNullOrEmpty(DefMessageIdNumFormat))) ? 1 : 0;
                //not used use manually error validate 
                //Read(sheet, validate);
                //LogErrs();

                Read(sheet, 0);
            }
            catch (Exception e)
            {
                ErrorMessage = e.Message;
                Log.Error("Invalid Excel File", e);
                throw;
            }
        }

        private string nvl(params string [] o) 
        {
            string r = "";
            for (int c = 0; c < o.Length; c++)
            {
                if (!string.IsNullOrEmpty(o[c])) {
                    r = o[c];
                    break;
                }
            }
            return r;
        }

        private int LogErrs(int summarize=0) 
        {
            if (errs.Count < 1)
                return 0;
            int ok = 0;
            char[] etyp = new char[] { 'I', 'W', 'E' };

            using (SqlConnection kon = CSTDDBUtil.GetNonPooledConnection)
            {
                kon.Open();
                /// summarizes errors based on columns 
                if (!errs.Exists(a => a.err == (int)Validaterr.Mandatory))
                {
                    errs.Add(new Errinfo() { err = 0, icol = 57, row = 0 });
                }

                if (!errs.Exists(a => a.err == (int)Validaterr.Length || a.err == (int) Validaterr.DataType))
                {
                    errs.Add(new Errinfo() { err = 0, icol = 55, row = 0 });
                }

                for (int i = 0; i < errs.Count; i++)
                {
                    var e = errs[i];
                    var k = (e.icol > 0) ? config.ConfigDetail.FirstOrDefault(a => a.ColumnNo == e.icol) : null;
                    Validaterr ve; 
                    Enum.TryParse<Validaterr>(e.err.ToString(), out ve);
                    string eko; 
                    switch (ve)
                    {
                        case Validaterr.Mandatory: 
                            eko = nvl(config.MsgIdMandatory, DefMessageIdMandatory); break;
                        case Validaterr.DataType:
                            eko = nvl(config.MsgIdDateFormat, DefMessageIdDateFormat); break;
                        case Validaterr.Length:
                            eko = nvl(config.MsgIdLength, DefMessageIdLength); break;
                        case Validaterr.Format:
                            eko = nvl(config.MsgIdNumFormat, DefMessageIdNumFormat); break;
                        case Validaterr.None:
                            eko = string.Format("MNSPSTD{0:000}{1}", e.icol, etyp[e.row]);
                            break;
                        default: eko = "MNSPSTD013I"; break;
                    }
                    if (e.err == 0)
                    {
                        CSTDDBLogUtil.CreateLogDetail(kon, null, processId, eko,
                        new string[] { e.msg }, "Basic Validation", userId);
                    }
                    else
                    {
                        CSTDDBLogUtil.CreateLogDetail(kon, null, processId, eko,
                        new string[] {  nvl(k?.ColumnDesc, k?.ColumnNm), RowColCell(e.row, e.col),
                           e.msg
                        }, "Basic Validation", userId);
                    }
                    ok++;
                }
                
                if (kon.State == ConnectionState.Open)
                {
                    kon.Close();
                }
            }
            return ok; 
        }

        private string CleanData(string data, UploadConfigD column)
        {
            if (string.IsNullOrEmpty(data))
                return data;

            if (ConfigName == "ForecastInquiryUpload")
            {
                
                if (column.DataMandatory.Equals("Y", StringComparison.InvariantCultureIgnoreCase) ||
                    column.DataType.Equals("number", StringComparison.InvariantCultureIgnoreCase))
                {
                    Log.Info($"Trimming data for column {column.ColumnNm} in ForecastInquiryUpload. Original: '{data}', Trimmed: '{data.Trim()}'");
                    data = data.Trim();
                }
            }

            return data;
        }

        private void Read(ISheet sheet, int validate = 0)
        {
            errs = new List<Errinfo>();
            Log.Info("Starting Read method...");

            SqlConnection conn = CSTDDBUtil.GetNonPooledConnection;
            conn.Open();
            SqlTransaction trans = conn.BeginTransaction();
            Hashtable parm = new Hashtable(); 

            StringBuilder Query = new StringBuilder("INSERT INTO ").Append(config.TableNm).Append(" (");
            foreach (UploadConfigD column in config.ConfigDetail)
            {
                Query.Append(column.ColumnNm).Append(", ");
            }
            Query.Append("PROCESS_ID, ERR_FLAG, SEQ_NO, CREATED_BY, CREATED_DT) VALUES (");

            foreach (UploadConfigD column in config.ConfigDetail)
            {
                Query.Append("@").Append(column.ColumnNm).Append(", ");
            }

            Query.Append("@PROCESS_ID, @ERR_FLAG, @SEQ_NO, @CREATED_BY, @CREATED_DT").Append(") ");
            int i = 0;
            int j = 0;
            string sql = Query.ToString();
            Log.Info($"Generated SQL: {sql}");

            try
            {
                int indexReadRow = this.config.StartRow - 1;
                int lastRow = sheet.LastRowNum;
                Log.Info($"Processing rows from {indexReadRow} to {lastRow}");

                Boolean readNext = true;
                int seqNo = 0;
                errs.Add(new Errinfo() { err = 0, row = 0, icol = 30 });
                errs.Add(new Errinfo() { err = 0, row = 0, icol = 60 });

                while (indexReadRow <= lastRow)
                {
                    seqNo++;
                    i = indexReadRow;

                    IRow row = sheet.GetRow(indexReadRow);
                    Log.Info($"Processing row {indexReadRow}");

                    if (row == null || row.Cells.All(d => d.CellType == CellType.Blank))
                    {
                        Log.Info($"Skipping empty row {indexReadRow}");
                        indexReadRow++;
                        continue;
                    }

                    bool errorInRow = false;
                    Hashtable param = new Hashtable();

                    string Data = string.Empty;
                    foreach (UploadConfigD column in config.ConfigDetail)
                    {
                        j = column.ColumnNo - 1;
                        ICell c = row.GetCell(j);
                        Data = (c != null) ? getCellValue(c, column.DataFormat) : null;
                        
                        // Clean data before validation
                        Data = CleanData(Data, column);
                        
                        bool dataIsEmpty = string.IsNullOrEmpty(Data);

                        if (!dataIsEmpty)
                        {
                            Log.Info($"Column {column.ColumnNm}: Value = {Data}");
                            string columnType = column.DataType.ToLower();

                            if (columnType.Equals("date"))
                            {
                                DateTime d;
                                bool validDate = DateTime.TryParseExact(Data, string.IsNullOrEmpty(column.DataFormat) ? DefDateFormat : column.DataFormat,
                                    CultureInfo.InvariantCulture,
                                    DateTimeStyles.None, out d);

                                if (validDate)
                                {
                                    Data = d.ToString(string.IsNullOrEmpty(column.DataFormat)
                                        ? DefDateFormat
                                        : column.DataFormat);
                                }
                                else
                                {
                                    Log.Error($"Invalid date format in column {column.ColumnNm}: {Data}");
                                    errorInRow = true;
                                    errs.Add(new Errinfo() { err = (int)Validaterr.Format, row = indexReadRow + 1, col = j, icol = column.ColumnNo });
                                }
                            }
                            else if (columnType.Equals("number"))
                            {
                                if (string.IsNullOrEmpty(column.DataFormat))
                                {
                                    Decimal d;
                                    Boolean validNumber = Decimal.TryParse(Data, out d);
                                    if (!validNumber)
                                    {
                                        Log.Error($"Invalid number format in column {column.ColumnNm}: {Data}");
                                        errorInRow = true;
                                        errs.Add(new Errinfo() { err = (int)Validaterr.Format, row = indexReadRow + 1, col = j, icol = column.ColumnNo });
                                    }
                                }
                                else
                                {
                                    if ((validate & 1) > 0)
                                    {
                                        string regex = GetRegexForNumberFormat(column.DataFormat);
                                        var match = Regex.Match(Data, regex, RegexOptions.IgnoreCase);
                                        if (!match.Success)
                                        {
                                            errorInRow = true;
                                            errs.Add(new Errinfo() {
                                                err = (int)Validaterr.Format,
                                                row = indexReadRow + 1,
                                                col = j,
                                                icol = column.ColumnNo });
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (((validate & 1) > 0) && column.DataLength > 0)
                                {
                                    if (column.DataLength < Data.Length)
                                    {
                                        errorInRow = true;
                                        errs.Add(new Errinfo() {
                                            err = (int)Validaterr.Length,
                                            row = indexReadRow + 1,
                                            col = j,
                                            icol = column.ColumnNo });
                                    }
                                }
                            }
                        }
                        else
                        {
                            Data = string.Empty;
                            if ((validate & 1) == 1 && column.DataMandatory.Equals("Y", StringComparison.InvariantCultureIgnoreCase))
                            {
                                errorInRow = true;
                                errs.Add(new Errinfo() {
                                    err = (int)Validaterr.Mandatory,
                                    row = indexReadRow + 1,
                                    col = j,
                                    icol = column.ColumnNo });
                            }
                        }
                        param["@" + column.ColumnNm] = Data;
                    }

                    param["@PROCESS_ID"] = processId;
                    param["@ERR_FLAG"] = errorInRow ? "1" : "0";
                    param["@SEQ_NO"] = seqNo;
                    param["@CREATED_BY"] = userId;
                    param["@CREATED_DT"] = DateTime.Now;
                    parm = param;

                    try 
                    {
                        Log.Info($"Attempting to insert row {indexReadRow}");
                        CSTDDBUtil.ExecuteUpdate(conn, trans, sql, param);
                        Log.Info($"Successfully inserted row {indexReadRow}");
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Error inserting row {indexReadRow}: {ex.Message}", ex);
                        errorInRow = true;
                    }

                    indexReadRow++;
                    i = indexReadRow;
                }

                if (!errs.Any(e => e.err != 0))
                {
                    Log.Info("Committing transaction...");
                    trans.Commit();
                    Log.Info("Transaction committed successfully");
                }
                else
                {
                    Log.Error("Errors found during processing, rolling back transaction");
                    trans.Rollback();
                }
            }
            catch (Exception e)
            {
                Log.Error("Error in Read method", e);
                trans.Rollback();
                errs.Add(new Errinfo() { 
                    err = 0, 
                    icol = 21, 
                    row = 2,
                    msg = string.Format("{0} {1}\r\n{2}\r\n{3}", 
                        config.TableNm, 
                        e.Message, 
                        Helper.Stringify(parm), 
                        e.StackTrace)
                });
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private string getCellValue(ICell cell, string format)
        {
            string v = "";
            var t = (cell.CellType == CellType.Formula) ? cell.CachedFormulaResultType : cell.CellType;
            switch (t)
            {
                case CellType.Boolean: 
                    v = cell.BooleanCellValue.ToString(); 
                    break;
                case CellType.String: 
                    v = cell.StringCellValue;
                    break;
                case CellType.Numeric:
                    if (HSSFDateUtil.IsCellDateFormatted(cell))
                    {
                        v = cell.DateCellValue.ToString(string.IsNullOrEmpty(format) ? DefDateFormat : format);
                    }
                    else
                    {
                        decimal d = 0;
                        if (!decimal.TryParse(cell.ToString(), System.Globalization.NumberStyles.Any, CultureInfo.InvariantCulture, out d))
                            v = cell.NumericCellValue.ToString();
                        else
                            v = d.ToString();                         
                    }
                    break;
                case CellType.Formula:
                    v = cell.CachedFormulaResultType.ToString();
                    break;
                case CellType.Blank:
                    v = ""; 
                    break;
                case CellType.Error:
                    v = "#ERROR#";
                    break;
                case CellType.Unknown:
                    v = "#UNKNOWN#";
                    break;
                default:
                    v = "";
                    break;
            }
            return v;
        }

        //9999999.99
        private string GetRegexForNumberFormat(string format)
        {
            if (format.IndexOf('.') > -1)
            {
                string[] split = format.Split('.');
                return RegexPrecisionScale.Replace("Precision", split[0].Length.ToString())
                    .Replace("Scale", split[1].Length.ToString());
            }
            else if (format.IndexOf(',') > -1)
            {
                string[] split = format.Split(',');
                return RegexPrecisionScale.Replace("Precision", split[0].Length.ToString())
                    .Replace("Scale", split[1].Length.ToString());
            }
            else
            {
                return RegexPrecision.Replace("Precision", format.Length.ToString());
            }
        }

    }
}