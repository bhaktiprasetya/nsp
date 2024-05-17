using Common.STD.Util;
using log4net;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace NSPBatch.Common.Upload
{
    public class XlsxUploadProcessor : IUploadProcessor
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(XlsxUploadProcessor));
        private const string DefMessageIdMandatory = "MNSPSTD057E";
        private const string DefMessageIdLength = "MNSPSTD055E";
        private const string DefMessageIdDateFormat = "MNSP0504005E";
        private const string DefMessageIdNumFormat = "MNSPSTD056E";
        private const string DefDateFormat = "dd.MM.yyyy";
        private const string RegexPrecisionScale = @"^\d{1,Precision}(\.\d{1,Scale})?$";
        private const string RegexPrecision = @"^\d{1,Precision}$";


        private UploadConfigH config;
        private String ErrorMessage;


        private string userId;
        private string processId;
        public XlsxUploadProcessor(UploadConfigH config, string processId, string userId)
        {
            this.config = config;
            this.userId = userId;
            this.processId = processId;
        }

        public XlsxUploadProcessor(String configName, string processId, string userId)
        {
            this.config = UploadConfigs.GetDbUploadConfig(configName);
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

                Read(sheet);
            }
            catch (Exception e)
            {
                ErrorMessage = e.Message;
                Log.Error("Invalid Excel File", e);
                throw;
            }
        }

        private void Read(ISheet sheet)
        {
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

            int i = 0;
            foreach (UploadConfigD column in config.ConfigDetail)
            {
                Query.Append("@").Append(column.ColumnNm).Append(", ");
                i++;
            }

            Query.Append("@PROCESS_ID, @ERR_FLAG, @SEQ_NO, @CREATED_BY, @CREATED_DT").Append(") ");
            i = 0;
            int j = 0;
            string sql = Query.ToString();

            try
            {
                int indexReadRow = this.config.StartRow - 1;

                Boolean readNext = true;
                int seqNo = 0;
                while (readNext)
                {
                    seqNo++;
                    i = indexReadRow;
                    if (indexReadRow > sheet.LastRowNum)
                    {
                        break;
                    }


                    IRow row = sheet.GetRow(indexReadRow);
                    Boolean noData = true;
                    if (row != null)
                    {
                        foreach (UploadConfigD column in config.ConfigDetail)
                        {
                            if (row.GetCell(column.ColumnNo - 1) != null && getCellValue(row.GetCell(column.ColumnNo - 1), column.DataFormat) != String.Empty)
                            {
                                noData = false;
                            }
                        }
                    }
                    else
                    {
                        break;
                    }

                    if (noData)
                    {
                        break;
                    }
                    Boolean errorInRow = false;
                    if (readNext)
                    {
                        Hashtable param = new Hashtable();

                        string Data = string.Empty;
                        foreach (UploadConfigD column in config.ConfigDetail)
                        {
                            if (row != null)
                            {
                                j = column.ColumnNo - 1;
                                if (row.GetCell(j) != null)
                                {
                                    string a = row.GetCell(j).ToString();
                                    Data = getCellValue(row.GetCell(j), column.DataFormat);
                                    //if (Data == String.Empty && column.DataMandatory == "Y")
                                    //{
                                    //    errorInRow = true;
                                    //    CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection, processId,
                                    //        String.IsNullOrEmpty(config.MsgIdMandatory)
                                    //            ? DefMessageIdMandatory
                                    //            : config.MsgIdMandatory,
                                    //        new String[] {String.IsNullOrEmpty(column.ColumnDesc)? column.ColumnNm: column.ColumnDesc, (indexReadRow + 1).ToString()},
                                    //        "Basic Validation", userId);

                                    //    //Log Mandatory
                                    //}

                                    //if (Data != String.Empty && column.DataType.ToLower() == "text")
                                    //{
                                    //    if (Data.Length > column.DataLength)
                                    //    {
                                    //        errorInRow = true;
                                    //        CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection, processId,
                                    //            String.IsNullOrEmpty(config.MsgIdLength) ? DefMessageIdLength : config.MsgIdLength,
                                    //            new String[]
                                    //            {
                                    //                (indexReadRow + 1).ToString(), String.IsNullOrEmpty(column.ColumnDesc)? column.ColumnNm: column.ColumnDesc,
                                    //                column.DataLength.ToString()
                                    //            }, "Basic Validation", userId);

                                    //    }
                                    //}

                                    if (Data != String.Empty && column.DataType.ToLower() == "date")
                                    {
                                        DateTime d;
                                        Boolean validDate = DateTime.TryParseExact(Data, String.IsNullOrEmpty(column.DataFormat) ? DefDateFormat : column.DataFormat,
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out d);
                                        if (validDate)
                                        {
                                            Data = d.ToString(String.IsNullOrEmpty(column.DataFormat)
                                                ? DefDateFormat
                                                : column.DataFormat);
                                        }
                                        else
                                        {
                                            errorInRow = true;
                                            CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection, processId,
                                                String.IsNullOrEmpty(config.MsgIdDateFormat)
                                                    ? DefMessageIdDateFormat
                                                    : config.MsgIdDateFormat,
                                                new String[]
                                                {
                                                    (indexReadRow + 1).ToString(), String.IsNullOrEmpty(column.ColumnDesc)? column.ColumnNm: column.ColumnDesc,
                                                    String.IsNullOrEmpty(column.DataFormat) ? DefDateFormat : column.DataFormat
                                                }, "Basic Validation", userId);
                                        }
                                    }

                                    if (Data != String.Empty && column.DataType.ToLower() == "number")
                                    {
                                        if (String.IsNullOrEmpty(column.DataFormat))
                                        {
                                            Decimal d;
                                            Boolean validNumber = Decimal.TryParse(Data, out d);
                                            if (!validNumber)
                                            {
                                                errorInRow = true;
                                                CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection,
                                                    processId,
                                                    String.IsNullOrEmpty(config.MsgIdNumFormat)
                                                        ? DefMessageIdNumFormat
                                                        : config.MsgIdNumFormat,
                                                    new String[]
                                                    {
                                                        (indexReadRow + 1).ToString(), String.IsNullOrEmpty(column.ColumnDesc)? column.ColumnNm: column.ColumnDesc,
                                                        String.IsNullOrEmpty(column.DataFormat) ? "Numeric" : column.DataFormat
                                                    }, "Basic Validation", userId);
                                            }
                                        }
                                        else
                                        {
                                            string regex = GetRegexForNumberFormat(column.DataFormat);
                                            var match = Regex.Match(Data, regex, RegexOptions.IgnoreCase);
                                            if (!match.Success)
                                            {
                                                errorInRow = true;
                                                CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection,
                                                    processId,
                                                    String.IsNullOrEmpty(config.MsgIdNumFormat)
                                                        ? DefMessageIdNumFormat
                                                        : config.MsgIdNumFormat,
                                                    new String[]
                                                    {
                                                        (indexReadRow + 1).ToString(), String.IsNullOrEmpty(column.ColumnDesc)? column.ColumnNm: column.ColumnDesc,
                                                        String.IsNullOrEmpty(column.DataFormat) ? "Numeric" : column.DataFormat
                                                    }, "Basic Validation", userId);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    Data = String.Empty;
                                    //if (column.DataMandatory == "Y")
                                    //{
                                    //    errorInRow = true;
                                    //    CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection, processId,
                                    //        String.IsNullOrEmpty(config.MsgIdMandatory)
                                    //            ? DefMessageIdMandatory
                                    //            : config.MsgIdMandatory,
                                    //        new String[] { String.IsNullOrEmpty(column.ColumnDesc) ? column.ColumnNm : column.ColumnDesc, (indexReadRow + 1).ToString()},
                                    //        "Basic Validation", userId);

                                    //}
                                }
                            }
                            else
                            {
                                Data = String.Empty;
                                //if (column.DataMandatory == "Y")
                                //{
                                //    errorInRow = true;
                                //    CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection, processId,
                                //        String.IsNullOrEmpty(config.MsgIdMandatory) ? DefMessageIdMandatory : config.MsgIdMandatory,
                                //        new String[] { String.IsNullOrEmpty(column.ColumnDesc) ? column.ColumnNm : column.ColumnDesc, (indexReadRow + 1).ToString()}, "Basic Validation",
                                //        userId);

                                //}
                            }

                            param["@" + column.ColumnNm] = Data;
                        }

                        param["@PROCESS_ID"] = processId;
                        param["@ERR_FLAG"] = errorInRow ? "1" : "0";
                        param["@SEQ_NO"] = seqNo;
                        param["@CREATED_BY"] = userId;
                        param["@CREATED_DT"] = DateTime.Now;
                        parm = param; 
                        CSTDDBUtil.ExecuteUpdate(conn, trans, sql, param);

                    }

                    indexReadRow++;
                    i = indexReadRow;

                }

                trans.Commit();


            }
            catch (Exception e)
            {
                trans.Rollback();
                ErrorMessage = e.Message;
                Console.WriteLine(
                    e.Message + "\r\n" +
                    $"Row, Col : {i}, {j} \r\n {sql}\r\n" +                    
                    JsonConvert.SerializeObject(parm));
                throw;
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

        }

        private String getCellValue(ICell cell, string format)
        {
            if (cell.CellType.Equals(CellType.Boolean))
            {
                return cell.BooleanCellValue ? "true" : "false";
            }

            if (cell.CellType.Equals(CellType.String))
            {
                return cell.StringCellValue;
            }

            if (cell.CellType.Equals(CellType.Numeric))
            {
                if (HSSFDateUtil.IsCellDateFormatted(cell))
                {
                    return cell.DateCellValue.ToString(String.IsNullOrEmpty(format) ? DefDateFormat : format);
                }

                else
                {

                    //decimal h = Convert.ToDecimal(cell.ToString());
                    string returnvalue = decimal.Parse(cell.ToString(), System.Globalization.NumberStyles.Any).ToString();
                    //return cell.NumericCellValue.ToString();
                    return returnvalue;
                }
            }

            if (cell.CellType.Equals(CellType.Formula))
            {
                if (cell.CachedFormulaResultType.Equals(CellType.Boolean))
                {
                    return cell.BooleanCellValue ? "true" : "false";
                }
                if (cell.CachedFormulaResultType.Equals(CellType.String))
                {
                    return cell.StringCellValue;
                }
                if (cell.CachedFormulaResultType.Equals(CellType.Numeric))
                {
                    return cell.NumericCellValue.ToString();
                }
                if (cell.CachedFormulaResultType.Equals(CellType.Formula))
                {
                    return cell.CachedFormulaResultType.ToString();
                }
                if (cell.CachedFormulaResultType.Equals(CellType.Blank))
                {
                    return "";
                }
                if (cell.CachedFormulaResultType.Equals(CellType.Error))
                {
                    return "#ERROR#";
                }
                if (cell.CachedFormulaResultType.Equals(CellType.Unknown))
                {
                    return "#Unknown#";
                }
            }

            if (cell.CellType.Equals(CellType.Blank))
            {
                return "";
            }

            if (cell.CellType.Equals(CellType.Error))
            {
                return "#ERROR#";
            }

            if (cell.CellType.Equals(CellType.Unknown))
            {
                return "#Unknown#";
            }

            return "";
        }

        //9999999.99
        private string GetRegexForNumberFormat(String format)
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