using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NSP.Models.NQC.PartDockMappingMaintenance
{
    public static class PartDockMappingWorkbookWriter
    {
        private const int MaximumDataRowsPerSheet = 1048575;
        private static readonly string[] Headers =
        {
            "Part No",
            "Part Name",
            "Car Family Code",
            "Supplier Code",
            "Supplier Plant Code",
            "Supplier Name",
            "Recv Company Code",
            "Recv Company Plant Code",
            "Recv Dock CD",
            "Created By",
            "Created Date",
            "Changed By",
            "Changed Date"
        };

        public static IWorkbook Create(IList<PartDockMapping> rows)
        {
            var workbook = new XSSFWorkbook();
            var headerStyle = workbook.CreateCellStyle();
            var headerFont = workbook.CreateFont();
            headerFont.IsBold = true;
            headerStyle.SetFont(headerFont);

            ISheet sheet = CreateSheet(workbook, 1, headerStyle);
            int rowIndex = 0;
            int sheetNumber = 1;

            foreach (PartDockMapping mapping in rows)
            {
                if (rowIndex == MaximumDataRowsPerSheet)
                {
                    sheet = CreateSheet(workbook, ++sheetNumber, headerStyle);
                    rowIndex = 0;
                }

                IRow row = sheet.CreateRow(rowIndex++ + 1);
                string[] values =
                {
                    mapping.PART_NO,
                    mapping.PART_NAME,
                    mapping.CAR_FAMILY_CD,
                    mapping.SUPPLIER_CD,
                    mapping.SUPPLIER_PLANT_CD,
                    mapping.SUPPLIER_NAME,
                    mapping.RECV_COMP_CD,
                    mapping.RECV_COMP_PLANT_CD,
                    mapping.RECV_DOCK_CD,
                    mapping.CREATED_BY,
                    mapping.CREATED_DT.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
                    mapping.CHANGED_BY,
                    mapping.CHANGED_DT.HasValue
                        ? mapping.CHANGED_DT.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)
                        : string.Empty
                };

                for (int column = 0; column < values.Length; column++)
                {
                    SetTextCell(row.CreateCell(column), values[column]);
                }
            }

            return workbook;
        }

        private static ISheet CreateSheet(IWorkbook workbook, int sheetNumber, ICellStyle headerStyle)
        {
            string name = sheetNumber == 1 ? "Part Dock Mapping" : "Part Dock Mapping " + sheetNumber;
            ISheet sheet = workbook.CreateSheet(name);
            IRow header = sheet.CreateRow(0);
            for (int column = 0; column < Headers.Length; column++)
            {
                ICell cell = header.CreateCell(column);
                SetTextCell(cell, Headers[column]);
                cell.CellStyle = headerStyle;
                sheet.SetColumnWidth(column, column == 1 || column == 5 ? 30 * 256 : 18 * 256);
            }
            return sheet;
        }

        private static void SetTextCell(ICell cell, string value)
        {
            cell.SetCellType(CellType.String);
            cell.SetCellValue(value ?? string.Empty);
        }
    }
}
