using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NSP.Models.ASN.ChangeOrderNumber
{
    public static class ChangeOrderNumberExcel
    {
        private static readonly string[] OrderColumns =
            { "Order Date", "Customer Order", "Destination", "Detail Item No", "Serial Card No", "Order Qty" };

        public static byte[] Write(IList<OriginalOrder> orders)
        {
            IWorkbook workbook = new XSSFWorkbook();
            try
            {
                var sheet = workbook.CreateSheet("Change Order Number");
                var header = workbook.CreateCellStyle();
                header.FillForegroundColor = IndexedColors.DarkBlue.Index;
                header.FillPattern = FillPattern.SolidForeground;
                header.Alignment = HorizontalAlignment.Center;
                header.VerticalAlignment = VerticalAlignment.Center;
                var font = workbook.CreateFont();
                font.IsBold = true;
                font.Color = IndexedColors.White.Index;
                header.SetFont(font);

                var titles = new[] { "ASN No", "PO No", "Part No", "Case No" }.Concat(OrderColumns)
                    .Concat(OrderColumns).Concat(new[] { "Status Original", "Status Replacement", "Created By",
                        "Created Date", "Changed By", "Changed Date" }).ToArray();
                var top = sheet.CreateRow(0);
                var sub = sheet.CreateRow(1);
                for (int i = 0; i < titles.Length; i++)
                {
                    bool grouped = i >= 4 && i < 16;
                    sheet.SetColumnWidth(i, (i < 4 || i == 17 ? 25 : 18) * 256);
                    top.CreateCell(i).CellStyle = header;
                    sub.CreateCell(i).CellStyle = header;
                    if (grouped) sub.GetCell(i).SetCellValue(titles[i]);
                    else
                    {
                        top.GetCell(i).SetCellValue(titles[i]);
                        sheet.AddMergedRegion(new CellRangeAddress(0, 1, i, i));
                    }
                }
                top.GetCell(4).SetCellValue("Original");
                top.GetCell(10).SetCellValue("Replacement");
                sheet.AddMergedRegion(new CellRangeAddress(0, 0, 4, 9));
                sheet.AddMergedRegion(new CellRangeAddress(0, 0, 10, 15));
                sheet.CreateFreezePane(4, 2);

                int next = 2;
                foreach (var item in orders)
                {
                    var row = sheet.CreateRow(next++);
                    row.CreateCell(0).SetCellValue(item.ASN_NO);
                    row.CreateCell(1).SetCellValue(item.PO_NO);
                    row.CreateCell(2).SetCellValue(item.SHIPPING_PART_NO);
                    row.CreateCell(3).SetCellValue(item.Cases);
                    WriteOrder(row, 4, item);
                    row.CreateCell(16).SetCellValue(item.OriginalStatus);
                    row.CreateCell(17).SetCellValue(item.ReplacementStatus);
                    row.CreateCell(18).SetCellValue(item.CREATED_BY);
                    row.CreateCell(19).SetCellValue(item.CREATED_DT?.ToString("yyyy-MM-dd"));
                    row.CreateCell(20).SetCellValue(item.CHANGED_BY);
                    row.CreateCell(21).SetCellValue(item.CHANGED_DT?.ToString("yyyy-MM-dd"));
                    // One row per pair. Never repeat or add up the original qty on continuation rows.
                    for (int i = 0; i < item.Replacements.Count; i++)
                        WriteOrder(i == 0 ? row : sheet.CreateRow(next++), 10, item.Replacements[i]);
                }
                using (var stream = new MemoryStream())
                {
                    workbook.Write(stream);
                    return stream.ToArray();
                }
            }
            finally { workbook.Close(); }
        }

        private static void WriteOrder(IRow row, int offset, OrderLine order)
        {
            row.CreateCell(offset).SetCellValue(order.ORDER_DT.ToString("yyyy-MM-dd"));
            row.CreateCell(offset + 1).SetCellValue(order.CUSTOMER_ORDER_NO);
            row.CreateCell(offset + 2).SetCellValue(order.DESTINATION_CD);
            row.CreateCell(offset + 3).SetCellValue(order.DETAILED_ITEM_NO);
            row.CreateCell(offset + 4).SetCellValue(order.SERIAL_NO);
            row.CreateCell(offset + 5).SetCellValue(order.QTY);
        }
    }
}
