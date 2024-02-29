using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Common.Upload
{
    public class XLSXUploadProcessor : IUploadProcessor
    {

        private UploadConfig config;
        private string ProcessID;
        private String ErrorMessage;
        public XLSXUploadProcessor(UploadConfig config, IProcessIDProvider ProcessIDP)
        {
            this.config = config;
            this.ProcessID = ProcessIDP.GetProcessId();
        }


        public string Upload(Stream file)
        {
            XSSFWorkbook xssfworkbook;
            try
            {
                xssfworkbook = new XSSFWorkbook(file);
                ISheet sheet = xssfworkbook.GetSheetAt(config.SheetNumber - 1);
                return Read(sheet);
            }
            catch (Exception e)
            {
                ErrorMessage = e.Message;
                Console.WriteLine(
                    e.Message);
                throw e;
            }
        }

        private string Read(ISheet sheet)
        {

            IDBContext db = DatabaseManager.Instance.GetContext();
            db.SetExecutionMode(DBContextExecutionMode.Direct);
            db.BeginTransaction();
            StringBuilder Query = new StringBuilder("INSERT INTO ").Append(config.TableName).Append(" (");
            foreach (Column column in config.Columns)
            {
                Query.Append(column.Name).Append(", ");
            }
            Query.Append("ROW_NO, PROCESS_ID) VALUES (");

            int i = 0;
            foreach (Column column in config.Columns)
            {
                Query.Append("@").Append(i).Append(", ");
                i++;
            }

            Query.Append("@").Append(i++).Append(", ").Append("@").Append(i++).Append(") ");
            i = 0;
            int j = 0;
            try
            {
                int IndexReadRow = this.config.StartRow - 1;

                Boolean ReadNext = true;
                while (ReadNext)
                {
                    i = IndexReadRow;
                    if (IndexReadRow > sheet.LastRowNum)
                    {
                        break;
                    }
                    IRow row = sheet.GetRow(IndexReadRow);

                    if (ReadNext)
                    {
                        List<String> parsed = new List<String>();
                        string Data = string.Empty;
                        foreach (Column column in config.Columns)
                        {
                            if (row != null)
                            {
                                j = column.Position - 1;
                                if (row.GetCell(j) != null)
                                {
                                    Data = getCellValue(row.GetCell(j));
                                }
                                else
                                {
                                    Data = String.Empty;
                                }
                            }
                            else
                            {
                                Data = String.Empty;
                            }

                            parsed.Add(Data);
                        }
                        parsed.Add(i.ToString());
                        parsed.Add(ProcessID);
                        db.Execute(Query.ToString(), parsed.ToArray());
                    }
                    IndexReadRow++;
                    i = IndexReadRow;

                }
                //throw new Exception("abc");
                db.CommitTransaction();

                return ProcessID;
            }
            catch (Exception e)
            {
                db.AbortTransaction();
                ErrorMessage = e.Message;
                Console.WriteLine(
                    e.Message + "\n" +
                    "Row : " + i + "\n" +
                    "Col : " + j);
                throw e;
            }


        }

        private String getCellValue(ICell cell)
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
                    return cell.DateCellValue.ToShortDateString();
                }
                else
                {
                    //return cell.NumericCellValue.ToString();
                    return cell.ToString();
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
    }
}