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

            string query = BuildInsertQuery();
            int rowIndex = 0;
            int colIndex = 0;

            try
            {
                ProcessSheetRows(sheet, db, query, ref rowIndex, ref colIndex);
                db.CommitTransaction();
                return ProcessID;
            }
            catch (Exception e)
            {
                db.AbortTransaction();
                Console.WriteLine(
                    e.Message + "\n" +
                    "Row : " + rowIndex + "\n" +
                    "Col : " + colIndex);
                throw;
            }
        }

        private string BuildInsertQuery()
        {
            StringBuilder query = new StringBuilder("INSERT INTO ")
                .Append(config.TableName)
                .Append(" (");

            foreach (Column column in config.Columns)
            {
                query.Append(column.Name).Append(", ");
            }
            query.Append("ROW_NO, PROCESS_ID) VALUES (");

            int paramIndex = 0;
            foreach (Column column in config.Columns)
            {
                query.Append("@").Append(paramIndex).Append(", ");
                paramIndex++;
            }

            query.Append("@").Append(paramIndex++).Append(", ")
                 .Append("@").Append(paramIndex++).Append(") ");

            return query.ToString();
        }

        private void ProcessSheetRows(ISheet sheet, IDBContext db, string query, ref int rowIndex, ref int colIndex)
        {
            int indexReadRow = this.config.StartRow - 1;

            while (indexReadRow <= sheet.LastRowNum)
            {
                rowIndex = indexReadRow;
                IRow row = sheet.GetRow(indexReadRow);

                List<string> rowData = ExtractRowData(row, ref colIndex);
                rowData.Add(rowIndex.ToString());
                rowData.Add(ProcessID);

                db.Execute(query, rowData.ToArray());
                indexReadRow++;
            }
        }

        private List<string> ExtractRowData(IRow row, ref int colIndex)
        {
            List<string> parsed = new List<string>();

            foreach (Column column in config.Columns)
            {
                colIndex = column.Position - 1;
                string cellData = GetCellData(row, colIndex);
                parsed.Add(cellData);
            }

            return parsed;
        }

        private string GetCellData(IRow row, int columnIndex)
        {
            if (row == null)
                return string.Empty;

            ICell cell = row.GetCell(columnIndex);
            if (cell == null)
                return string.Empty;

            return getCellValue(cell);
        }

        private String getCellValue(ICell cell)
        {
            switch (cell.CellType)
            {
                case CellType.Boolean:
                    return cell.BooleanCellValue ? "true" : "false";

                case CellType.String:
                    return cell.StringCellValue;

                case CellType.Numeric:
                    return GetNumericCellValue(cell);

                case CellType.Formula:
                    return GetFormulaCellValue(cell);

                case CellType.Blank:
                    return "";

                case CellType.Error:
                    return "#ERROR#";

                case CellType.Unknown:
                    return "#Unknown#";

                default:
                    return "";
            }
        }

        private string GetNumericCellValue(ICell cell)
        {
            if (HSSFDateUtil.IsCellDateFormatted(cell))
            {
                return cell.DateCellValue.ToShortDateString();
            }
            return cell.ToString();
        }

        private string GetFormulaCellValue(ICell cell)
        {
            switch (cell.CachedFormulaResultType)
            {
                case CellType.Boolean:
                    return cell.BooleanCellValue ? "true" : "false";

                case CellType.String:
                    return cell.StringCellValue;

                case CellType.Numeric:
                    return cell.NumericCellValue.ToString();

                case CellType.Formula:
                    return cell.CachedFormulaResultType.ToString();

                case CellType.Blank:
                    return "";

                case CellType.Error:
                    return "#ERROR#";

                case CellType.Unknown:
                    return "#Unknown#";

                default:
                    return "";
            }
        }
    }
}