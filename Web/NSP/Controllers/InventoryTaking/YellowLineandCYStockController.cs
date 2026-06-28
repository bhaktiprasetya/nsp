using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.InventoryTaking.YellowLineandCYStock;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Download;
using Toyota.Common.Web.Platform;

namespace NSP.Controllers.InventoryTaking
{
    [RoutePrefix("InventoryTaking/YellowLineandCYStock")]
    [Route("{action=index}")]
    public class YellowLineandCYStockController : BaseController
    {
        public const String _YellowLineandCYStock = "/InventoryTaking/YellowLineandCYStock/";
        public const String _Search = _YellowLineandCYStock + "Search";
        public const String _Clear = _YellowLineandCYStock + "Clear";
        public const String _GetMessage = _YellowLineandCYStock + "GetMessage";
        public const String _Calculate = _YellowLineandCYStock + "Calculate";

        public const String _SearchDetail = _YellowLineandCYStock + "SearchDetail";

        protected override void Startup()
        {
            Settings.Title = "Yellow Line and CY Stock";
            bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
            if (IsValidReferer == false)
            {
                throw new RefererException();
            }
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Search(YellowLineandCYStock param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                List<string> ErrorMessages = new List<string>();
                

                List<YellowLineandCYStock> data = YellowLineandCYStockRepository.Instance.Search(param, ((page - 1) * pageSize), pageSize).ToList();
                ViewData["Header"] = data;
                int count = YellowLineandCYStockRepository.Instance.Count(param);
                ViewData["Paging"] = new PagingModel(count, page, pageSize);

                ViewData["CommonDate"] = Constant.FormatDate;
                ViewData["CommonDateTime"] = Constant.FormatDateTime;

                Session["Header"] = ViewData["Header"];
                Session["Paging"] = ViewData["Paging"];

                return PartialView("_YellowLineandCYStockGrid");


            }
            else
            {
                List<string> ErrorMessages = new List<string>();
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        ErrorMessages.Add(error.ErrorMessage);
                    }
                }
                throw new RefererException();
            }
        }

        public ActionResult Clear()
        {
            return View();
        }

        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult Calculate(YellowLineandCYStock obj)
        {
            return RegisterODB("IT01", LookupRepository.Instance.GetFunctionName("IT01"), "YellowLineCYStockCalculation", obj.INTAK_PERIOD + ";" + obj.CHANGED_DT_STR);
        }


        [HttpPost]
        [ValidateJsonAntiForgeryToken]
        [ValidateExtraPayload]
        [SanitizeInput]
        public ActionResult SearchDetail(YellowLineandCYStock param)
        {
            int page = param.CurrentPage, pageSize = param.RowsPerPage;
            if (ModelState.IsValid)
            {
                List<string> ErrorMessages = new List<string>();


                List<YellowLineandCYStockDetail> data = YellowLineandCYStockRepository.Instance.SearchDetail(param, ((page - 1) * pageSize), pageSize).ToList();
                ViewData["Detail"] = data;
                int count = YellowLineandCYStockRepository.Instance.CountDetail(param);
                ViewData["Paging"] = new PagingModel(count, page, pageSize);

                ViewData["CommonDate"] = Constant.FormatDate;
                ViewData["CommonDateTime"] = Constant.FormatDateTime;

                Session["Detail"] = ViewData["Detail"];
                Session["Paging"] = ViewData["Paging"];

                return PartialView("_YellowLineandCYStockDetailGrid");


            }
            else
            {
                List<string> ErrorMessages = new List<string>();
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        ErrorMessages.Add(error.ErrorMessage);
                    }
                }
                throw new RefererException();
            }
        }


        public ActionResult DownloadDetail(string IntakPeriod, string fromDate, string toDate)
        {
            IWorkbook workbook = new XSSFWorkbook();

            // HEADER STYLE
            ICellStyle headerStyle = workbook.CreateCellStyle();

            headerStyle.BorderTop = BorderStyle.Thin;
            headerStyle.BorderBottom = BorderStyle.Thin;
            headerStyle.BorderLeft = BorderStyle.Thin;
            headerStyle.BorderRight = BorderStyle.Thin;
            headerStyle.Alignment = HorizontalAlignment.Center;
            headerStyle.VerticalAlignment = VerticalAlignment.Center;
            headerStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
            headerStyle.FillPattern = FillPattern.SolidForeground;

            IFont headerFont = workbook.CreateFont();
            headerFont.IsBold = true;
            headerStyle.SetFont(headerFont);

            // TOTAL STYLE
            ICellStyle totalStyle = workbook.CreateCellStyle();

            totalStyle.BorderTop = BorderStyle.Thin;
            totalStyle.BorderBottom = BorderStyle.Thin;
            totalStyle.BorderLeft = BorderStyle.Thin;
            totalStyle.BorderRight = BorderStyle.Thin;
            totalStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
            totalStyle.FillPattern = FillPattern.SolidForeground;

            IFont totalFont = workbook.CreateFont();
            totalFont.IsBold = true;
            totalStyle.SetFont(totalFont);

            // NUMBER STYLE
            IDataFormat formatTotal = workbook.CreateDataFormat();

            ICellStyle numberStyleTotal = workbook.CreateCellStyle();
            numberStyleTotal.CloneStyleFrom(totalStyle);
            numberStyleTotal.DataFormat = formatTotal.GetFormat("#,##0");

            // BODY STYLE
            ICellStyle bodyStyle = workbook.CreateCellStyle();

            bodyStyle.BorderTop = BorderStyle.Thin;
            bodyStyle.BorderBottom = BorderStyle.Thin;
            bodyStyle.BorderLeft = BorderStyle.Thin;
            bodyStyle.BorderRight = BorderStyle.Thin;

            // NUMBER STYLE
            IDataFormat format = workbook.CreateDataFormat();

            ICellStyle numberStyle = workbook.CreateCellStyle();
            numberStyle.CloneStyleFrom(bodyStyle);
            numberStyle.DataFormat = format.GetFormat("#,##0");


            ISheet sheet = workbook.CreateSheet("Report");

            int rowIndex = 0;

            // TITLE
            string[] titles =
            {
                "Intak Period : " + IntakPeriod,
                "Date From : " + fromDate,
                "Date To : " + toDate
            };

            IFont titleFont = workbook.CreateFont();
            titleFont.IsBold = true;
            titleFont.FontHeightInPoints = 12;

            ICellStyle titleStyle = workbook.CreateCellStyle();
            titleStyle.SetFont(titleFont);

            foreach (string item in titles)
            {
                IRow row = sheet.CreateRow(rowIndex);

                row.CreateCell(0).SetCellValue(item);
                row.GetCell(0).CellStyle = titleStyle;

                rowIndex++;
            }

            rowIndex += 2;

            #region HEADER

            IRow header = sheet.CreateRow(rowIndex);

            string[] headers =
            {
                "No",
                "Part Number",
                "Part Name",
                "Source Type",
                "Prod Purpose Code",
                "Standard Price",
                "Intial Stock Quantity",
                "Intial Stock Amount",
                "A1 Quantity",
                "A1 Amount",
                "A2 Quantity",
                "A2 Amount",
                "Yellow Line Qty",
                "Yellow Line Amount",
                "B1 Quantity",
                "B1 Amount",
                "B2 Quantity",
                "B2 Amount",
                "B3 Quantity",
                "B3 Amount",
                "Ready Cargo Qty",
                "Ready Cargo Amount",
                "Invoiced Qty",
                "Invoiced Amount",
                "GI Qty",
                "GI Amount",
                "Total Qty",
                "Total Amount",
                "Created By",
                "Created Date",
                "Changed By",
                "Changed Date"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                ICell cell = header.CreateCell(i);

                cell.SetCellValue(headers[i]);

                cell.CellStyle = headerStyle;
            }

            rowIndex++;

            #endregion

            decimal initialQty = 0;
            decimal initialAmount = 0;
            decimal A1Qty = 0;
            decimal A1Amount = 0;
            decimal A2Qty = 0;
            decimal A2Amount = 0;
            decimal ylQty = 0;
            decimal ylAmount = 0;
            decimal B1Qty = 0;
            decimal B1Amount = 0;
            decimal B2Qty = 0;
            decimal B2Amount = 0;
            decimal B3Qty = 0;
            decimal B3Amount = 0;
            decimal rcQty = 0;
            decimal rcAmount = 0;
            decimal invQty = 0;
            decimal invAmount = 0;
            decimal giQty = 0;
            decimal giAmount = 0;
            decimal totalQty = 0;
            decimal totalAmount = 0;

            using (SqlConnection conn = new SqlConnection(DatabaseManager.Instance.GetConnectionDescriptor("NSP").ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("Sp_YellowLineandCYStock_DownloadDetail", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@INTAK_PERIOD", IntakPeriod);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            IRow row = sheet.CreateRow(rowIndex);

                            row.CreateCell(0).SetCellValue(ToDouble(dr["SEQ_NO"]));
                            row.GetCell(0).CellStyle = bodyStyle;

                            row.CreateCell(1).SetCellValue(dr["PART_NO"].ToString());
                            row.GetCell(1).CellStyle = bodyStyle;
                            row.CreateCell(2).SetCellValue(dr["PART_NAME"].ToString());
                            row.GetCell(2).CellStyle = bodyStyle;
                            row.CreateCell(3).SetCellValue(dr["SOURCE_TYPE"].ToString());
                            row.GetCell(3).CellStyle = bodyStyle;
                            row.CreateCell(4).SetCellValue(dr["PROD_PURPOSE_CD"].ToString());
                            row.GetCell(4).CellStyle = bodyStyle;

                            row.CreateCell(5).SetCellValue(ToDouble(dr["STANDARD_PRICE"]));
                            row.GetCell(5).CellStyle = numberStyle;

                            row.CreateCell(6).SetCellValue(ToDouble(dr["INITIAL_QTY"]));
                            row.GetCell(6).CellStyle = bodyStyle;
                            row.CreateCell(7).SetCellValue(ToDouble(dr["INITIAL_AMOUNT"]));
                            row.GetCell(7).CellStyle = numberStyle;

                            row.CreateCell(8).SetCellValue(ToDouble(dr["A1_QTY"]));
                            row.GetCell(8).CellStyle = bodyStyle;
                            row.CreateCell(9).SetCellValue(ToDouble(dr["A1_AMOUNT"]));
                            row.GetCell(9).CellStyle = numberStyle;

                            row.CreateCell(10).SetCellValue(ToDouble(dr["A2_QTY"]));
                            row.GetCell(10).CellStyle = bodyStyle;
                            row.CreateCell(11).SetCellValue(ToDouble(dr["A2_AMOUNT"]));
                            row.GetCell(11).CellStyle = numberStyle;

                            row.CreateCell(12).SetCellValue(ToDouble(dr["YL_QTY"]));
                            row.GetCell(12).CellStyle = bodyStyle;
                            row.CreateCell(13).SetCellValue(ToDouble(dr["YL_AMOUNT"]));
                            row.GetCell(13).CellStyle = numberStyle;

                            row.CreateCell(14).SetCellValue(ToDouble(dr["B1_QTY"]));
                            row.GetCell(14).CellStyle = bodyStyle;
                            row.CreateCell(15).SetCellValue(ToDouble(dr["B1_AMOUNT"]));
                            row.GetCell(15).CellStyle = numberStyle;

                            row.CreateCell(16).SetCellValue(ToDouble(dr["B2_QTY"]));
                            row.GetCell(16).CellStyle = bodyStyle;
                            row.CreateCell(17).SetCellValue(ToDouble(dr["B2_AMOUNT"]));
                            row.GetCell(17).CellStyle = numberStyle;

                            row.CreateCell(18).SetCellValue(ToDouble(dr["B3_QTY"]));
                            row.GetCell(18).CellStyle = bodyStyle;
                            row.CreateCell(19).SetCellValue(ToDouble(dr["B3_AMOUNT"]));
                            row.GetCell(19).CellStyle = numberStyle;

                            row.CreateCell(20).SetCellValue(ToDouble(dr["RC_QTY"]));
                            row.GetCell(20).CellStyle = bodyStyle;
                            row.CreateCell(21).SetCellValue(ToDouble(dr["RC_AMOUNT"]));
                            row.GetCell(21).CellStyle = numberStyle;

                            row.CreateCell(22).SetCellValue(ToDouble(dr["INV_QTY"]));
                            row.GetCell(22).CellStyle = bodyStyle;
                            row.CreateCell(23).SetCellValue(ToDouble(dr["INV_AMOUNT"]));
                            row.GetCell(23).CellStyle = numberStyle;

                            row.CreateCell(24).SetCellValue(ToDouble(dr["GI_QTY"]));
                            row.GetCell(24).CellStyle = bodyStyle;
                            row.CreateCell(25).SetCellValue(ToDouble(dr["GI_AMOUNT"]));
                            row.GetCell(25).CellStyle = numberStyle;

                            row.CreateCell(26).SetCellValue(ToDouble(dr["TOTAL_QTY"]));
                            row.GetCell(26).CellStyle = bodyStyle;
                            row.CreateCell(27).SetCellValue(ToDouble(dr["TOTAL_AMOUNT"]));
                            row.GetCell(27).CellStyle = numberStyle;

                            row.CreateCell(28).SetCellValue(dr["CREATED_BY"].ToString());
                            row.GetCell(28).CellStyle = bodyStyle;
                            row.CreateCell(29).SetCellValue(ToDateString(dr["CREATED_DT"], Constant.FormatDateTime));
                            row.GetCell(29).CellStyle = bodyStyle;
                            row.CreateCell(30).SetCellValue(dr["CHANGED_BY"].ToString());
                            row.GetCell(30).CellStyle = bodyStyle;
                            row.CreateCell(31).SetCellValue(ToDateString(dr["CHANGED_DT"], Constant.FormatDateTime));
                            row.GetCell(31).CellStyle = bodyStyle;

                            initialQty += Convert.ToDecimal(dr["INITIAL_QTY"]);
                            initialAmount += ToDecimal(dr["INITIAL_AMOUNT"]);
                            A1Qty += Convert.ToDecimal(dr["A1_QTY"]);
                            A1Amount += ToDecimal(dr["A1_AMOUNT"]);
                            A2Qty += Convert.ToDecimal(dr["A2_QTY"]);
                            A2Amount += ToDecimal(dr["A2_AMOUNT"]);
                            ylQty += ToDecimal(dr["YL_QTY"]);
                            ylAmount += ToDecimal(dr["YL_AMOUNT"]);
                            B1Qty += ToDecimal(dr["B1_QTY"]);
                            B1Amount += ToDecimal(dr["B1_AMOUNT"]);
                            B2Qty += ToDecimal(dr["B2_QTY"]);
                            B2Amount += ToDecimal(dr["B2_AMOUNT"]);
                            B3Qty += ToDecimal(dr["B3_QTY"]);
                            B3Amount += ToDecimal(dr["B3_AMOUNT"]);
                            rcQty += ToDecimal(dr["RC_QTY"]);
                            rcAmount += ToDecimal(dr["RC_AMOUNT"]);
                            invQty += ToDecimal(dr["INV_QTY"]);
                            invAmount += ToDecimal(dr["INV_AMOUNT"]);
                            giQty += ToDecimal(dr["GI_QTY"]);
                            giAmount += ToDecimal(dr["GI_AMOUNT"]);
                            totalQty += ToDecimal(dr["TOTAL_QTY"]);
                            totalAmount += ToDecimal(dr["TOTAL_AMOUNT"]);

                            rowIndex++;
                        }
                    }
                }
            }

            #region TOTAL ROW

            IRow totalRow = sheet.CreateRow(rowIndex);

            totalRow.CreateCell(5).SetCellValue("Total");
            totalRow.GetCell(5).CellStyle = totalStyle;

            //sheet.AddMergedRegion(
            //    new NPOI.SS.Util.CellRangeAddress(
            //        rowIndex,
            //        rowIndex,
            //        0,
            //        14
            //    )
            //);

            totalRow.CreateCell(6).SetCellValue((double)initialQty);
            totalRow.GetCell(6).CellStyle = totalStyle;
            totalRow.CreateCell(7).SetCellValue((double)initialAmount);
            totalRow.GetCell(7).CellStyle = numberStyleTotal;

            totalRow.CreateCell(8).SetCellValue((double)A1Qty);
            totalRow.GetCell(8).CellStyle = totalStyle;
            totalRow.CreateCell(9).SetCellValue((double)A1Amount);
            totalRow.GetCell(9).CellStyle = numberStyleTotal;
            totalRow.CreateCell(10).SetCellValue((double)A2Qty);
            totalRow.GetCell(10).CellStyle = totalStyle;
            totalRow.CreateCell(11).SetCellValue((double)A2Amount);
            totalRow.GetCell(11).CellStyle = numberStyleTotal;

            totalRow.CreateCell(12).SetCellValue((double)ylQty);
            totalRow.GetCell(12).CellStyle = totalStyle;
            totalRow.CreateCell(13).SetCellValue((double)ylAmount);
            totalRow.GetCell(13).CellStyle = numberStyleTotal;

            totalRow.CreateCell(14).SetCellValue((double)B1Qty);
            totalRow.GetCell(14).CellStyle = totalStyle;
            totalRow.CreateCell(15).SetCellValue((double)B1Amount);
            totalRow.GetCell(15).CellStyle = numberStyleTotal;
            totalRow.CreateCell(16).SetCellValue((double)B2Qty);
            totalRow.GetCell(16).CellStyle = totalStyle;
            totalRow.CreateCell(17).SetCellValue((double)B2Amount);
            totalRow.GetCell(17).CellStyle = numberStyleTotal;
            totalRow.CreateCell(18).SetCellValue((double)B3Qty);
            totalRow.GetCell(18).CellStyle = totalStyle;
            totalRow.CreateCell(19).SetCellValue((double)B3Amount);
            totalRow.GetCell(19).CellStyle = numberStyleTotal;

            totalRow.CreateCell(20).SetCellValue((double)rcQty);
            totalRow.GetCell(20).CellStyle = totalStyle;
            totalRow.CreateCell(21).SetCellValue((double)rcAmount);
            totalRow.GetCell(21).CellStyle = numberStyleTotal;

            totalRow.CreateCell(22).SetCellValue((double)invQty);
            totalRow.GetCell(22).CellStyle = totalStyle;
            totalRow.CreateCell(23).SetCellValue((double)invAmount);
            totalRow.GetCell(23).CellStyle = numberStyleTotal;

            totalRow.CreateCell(24).SetCellValue((double)giQty);
            totalRow.GetCell(24).CellStyle = totalStyle;
            totalRow.CreateCell(25).SetCellValue((double)giAmount);
            totalRow.GetCell(25).CellStyle = numberStyleTotal;

            totalRow.CreateCell(26).SetCellValue((double)totalQty);
            totalRow.GetCell(26).CellStyle = totalStyle;
            totalRow.CreateCell(27).SetCellValue((double)totalAmount);
            totalRow.GetCell(27).CellStyle = numberStyleTotal;

            #endregion

            #region WIDTH

            for (int i = 1; i <= 31; i++)
            {
                sheet.SetColumnWidth(i, 5000);
            }

            #endregion

            using (MemoryStream ms = new MemoryStream())
            {
                workbook.Write(ms);

                string fileName =
                    "YellowLineandCYStock_" +
                    DateTime.Now.ToString("yyyyMMddHHmmss") +
                    ".xlsx";

                return File(
                    ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
        }

        public static double ToDouble(object value)
        {
            return value == DBNull.Value || value == null
                ? 0
                : Convert.ToDouble(value);
        }

        public static decimal ToDecimal(object value)
        {
            return value == DBNull.Value || value == null
                ? 0
                : Convert.ToDecimal(value);
        }

        public static string ToStringValue(object value)
        {
            return value == DBNull.Value || value == null
                ? ""
                : value.ToString();
        }

        public static string ToDateString(object value, string format)
        {
            return value == DBNull.Value || value == null
                ? ""
                : Convert.ToDateTime(value).ToString(format);
        }

        public ActionResult DownloadWorksheet(string IntakPeriod)
        {
            string templatePath = Server.MapPath("~/Templates/Download/InventoryTaking/YellowLineandCYStock/YellowLineandCYStockDetail.xlsx");

            IWorkbook workbook;

            using (FileStream fs = new FileStream(templatePath, FileMode.Open, FileAccess.Read))
            {
                workbook = new XSSFWorkbook(fs);
            }

            ISheet sheet = workbook.GetSheetAt(0);

            IRow headerRow = sheet.GetRow(7);

            if (headerRow == null)
                headerRow = sheet.CreateRow(7);

            ICell dateCell = headerRow.GetCell(15);

            if (dateCell == null)
                dateCell = headerRow.CreateCell(15);

            dateCell.SetCellValue(
                DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")
            );

            IRow userRow = sheet.GetRow(8);

            if (userRow == null)
                userRow = sheet.CreateRow(8);

            ICell userCell = userRow.GetCell(15);

            if (userCell == null)
                userCell = userRow.CreateCell(15);

            userCell.SetCellValue(GetCurrentUsername());

            int templateRowIndex = 28;
            int rowIndex = templateRowIndex;

            IRow templateRow = sheet.GetRow(templateRowIndex);

            using (SqlConnection conn = new SqlConnection(DatabaseManager.Instance.GetConnectionDescriptor("NSP").ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("Sp_YellowLineandCYStock_DownloadWorksheet", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@INTAK_PERIOD", IntakPeriod);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int no = 1;

                        while (reader.Read())
                        {
                            IRow row;

                            if (rowIndex == templateRowIndex)
                            {
                                row = templateRow;
                            }
                            else
                            {
                                row = sheet.CreateRow(rowIndex);

                                row.Height = templateRow.Height;

                                for (int i = 0; i < templateRow.LastCellNum; i++)
                                {
                                    ICell templateCell = templateRow.GetCell(i);

                                    if (templateCell == null)
                                        continue;

                                    ICell cell = row.GetCell(i);

                                    if (cell == null)
                                        cell = row.CreateCell(i);

                                    cell.CellStyle = templateCell.CellStyle;
                                }

                                // B:C
                                sheet.AddMergedRegionUnsafe(
                                    new CellRangeAddress(
                                        rowIndex,
                                        rowIndex,
                                        1,
                                        2
                                    )
                                );

                                // Q:R
                                sheet.AddMergedRegionUnsafe(
                                    new CellRangeAddress(
                                        rowIndex,
                                        rowIndex,
                                        16,
                                        17
                                    )
                                );
                            }

                            // A = No
                            row.GetCell(0).SetCellValue(no);

                            // B:C = Part No
                            row.GetCell(1).SetCellValue(
                                reader["PART_NO"]?.ToString() ?? ""
                            );

                            // D = Part Name
                            row.GetCell(3).SetCellValue(
                                reader["PART_NAME"]?.ToString() ?? ""
                            );

                            // P = Pieces
                            double qty = 0;

                            if (reader["QTY"] != DBNull.Value)
                            {
                                qty = Convert.ToDouble(reader["QTY"]);
                            }

                            row.GetCell(15).SetCellValue(qty);

                            rowIndex++;
                            no++;
                        }
                    }
                }
            }

            using (MemoryStream ms = new MemoryStream())
            {
                workbook.Write(ms);

                workbook.Close();

                string fileName =
                    "Worksheet_" +
                    DateTime.Now.ToString("yyyyMMddHHmmss") +
                    ".xlsx";

                return File(
                    ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
        }

		public ActionResult DownloadHeader(string IntakPeriod, string fromDate)
		{
			IWorkbook workbook = new XSSFWorkbook();

			// HEADER STYLE
			ICellStyle headerStyle = workbook.CreateCellStyle();

			headerStyle.BorderTop = BorderStyle.Thin;
			headerStyle.BorderBottom = BorderStyle.Thin;
			headerStyle.BorderLeft = BorderStyle.Thin;
			headerStyle.BorderRight = BorderStyle.Thin;
			headerStyle.Alignment = HorizontalAlignment.Center;
			headerStyle.VerticalAlignment = VerticalAlignment.Center;
			headerStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
			headerStyle.FillPattern = FillPattern.SolidForeground;

			IFont headerFont = workbook.CreateFont();
			headerFont.IsBold = true;
			headerStyle.SetFont(headerFont);

			// TOTAL STYLE
			ICellStyle totalStyle = workbook.CreateCellStyle();

			totalStyle.BorderTop = BorderStyle.Thin;
			totalStyle.BorderBottom = BorderStyle.Thin;
			totalStyle.BorderLeft = BorderStyle.Thin;
			totalStyle.BorderRight = BorderStyle.Thin;
			totalStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
			totalStyle.FillPattern = FillPattern.SolidForeground;

			IFont totalFont = workbook.CreateFont();
			totalFont.IsBold = true;
			totalStyle.SetFont(totalFont);

			// NUMBER STYLE
			IDataFormat formatTotal = workbook.CreateDataFormat();

			ICellStyle numberStyleTotal = workbook.CreateCellStyle();
			numberStyleTotal.CloneStyleFrom(totalStyle);
			numberStyleTotal.DataFormat = formatTotal.GetFormat("#,##0");

			// BODY STYLE
			ICellStyle bodyStyle = workbook.CreateCellStyle();

			bodyStyle.BorderTop = BorderStyle.Thin;
			bodyStyle.BorderBottom = BorderStyle.Thin;
			bodyStyle.BorderLeft = BorderStyle.Thin;
			bodyStyle.BorderRight = BorderStyle.Thin;

			// NUMBER STYLE
			IDataFormat format = workbook.CreateDataFormat();

			ICellStyle numberStyle = workbook.CreateCellStyle();
			numberStyle.CloneStyleFrom(bodyStyle);
			numberStyle.DataFormat = format.GetFormat("#,##0");


			ISheet sheet = workbook.CreateSheet("Report");

			int rowIndex = 0;

			// TITLE
			string[] titles =
			{
				"Intak Period : " + IntakPeriod,
				"Date From : " + fromDate
			};

			IFont titleFont = workbook.CreateFont();
			titleFont.IsBold = true;
			titleFont.FontHeightInPoints = 12;

			ICellStyle titleStyle = workbook.CreateCellStyle();
			titleStyle.SetFont(titleFont);

			foreach (string item in titles)
			{
				IRow row = sheet.CreateRow(rowIndex);

				row.CreateCell(0).SetCellValue(item);
				row.GetCell(0).CellStyle = titleStyle;

				rowIndex++;
			}

			rowIndex += 2;

			#region HEADER

			IRow header = sheet.CreateRow(rowIndex);

			string[] headers =
			{
				"No",
				"Intak Period",
				"Date From",
				"Date To",
				"Intial Stock Quantity",
				"Intial Stock Amount",
				"Yellow Line Qty",
				"Yellow Line Amount",
				"Ready Cargo Qty",
				"Ready Cargo Amount",
				"Invoiced Qty",
				"Invoiced Amount",
				"GI Qty",
				"GI Amount",
				"Total Qty",
				"Total Amount",
				"Created By",
				"Created Date",
				"Changed By",
				"Changed Date"
			};

			for (int i = 0; i < headers.Length; i++)
			{
				ICell cell = header.CreateCell(i);

				cell.SetCellValue(headers[i]);

				cell.CellStyle = headerStyle;
			}

			rowIndex++;

			#endregion

			decimal initialQty = 0;
			decimal initialAmount = 0;
			decimal ylQty = 0;
			decimal ylAmount = 0;
			decimal rcQty = 0;
			decimal rcAmount = 0;
			decimal invQty = 0;
			decimal invAmount = 0;
			decimal giQty = 0;
			decimal giAmount = 0;
			decimal totalQty = 0;
			decimal totalAmount = 0;

			using (SqlConnection conn = new SqlConnection(DatabaseManager.Instance.GetConnectionDescriptor("NSP").ConnectionString))
			{
				conn.Open();

				using (SqlCommand cmd = new SqlCommand("Sp_YellowLineandCYStock_DownloadHeader", conn))
				{
					cmd.CommandType = CommandType.StoredProcedure;
					cmd.CommandTimeout = 0;

					cmd.Parameters.AddWithValue("@INTAK_PERIOD", IntakPeriod);
					cmd.Parameters.AddWithValue("@DATE_PARAM", fromDate);

					using (SqlDataReader dr = cmd.ExecuteReader())
					{
						while (dr.Read())
						{
							IRow row = sheet.CreateRow(rowIndex);

							row.CreateCell(0).SetCellValue(ToDouble(dr["SEQ_NO"]));
							row.GetCell(0).CellStyle = bodyStyle;

							row.CreateCell(1).SetCellValue(dr["INTAK_PERIOD"].ToString());
							row.GetCell(1).CellStyle = bodyStyle;
							row.CreateCell(2).SetCellValue(dr["DATE_FROM"].ToString());
							row.GetCell(2).CellStyle = bodyStyle;
							row.CreateCell(3).SetCellValue(dr["DATE_TO"].ToString());
							row.GetCell(3).CellStyle = bodyStyle;
							
                            row.CreateCell(4).SetCellValue(dr["INITIAL_QTY"].ToString());
							row.GetCell(4).CellStyle = bodyStyle;
							row.CreateCell(5).SetCellValue(dr["INITIAL_AMOUNT"].ToString());
							row.GetCell(5).CellStyle = numberStyle;

							row.CreateCell(6).SetCellValue(dr["YL_QTY"].ToString());
							row.GetCell(6).CellStyle = bodyStyle;
							row.CreateCell(7).SetCellValue(dr["YL_AMOUNT"].ToString());
							row.GetCell(7).CellStyle = numberStyle;

							row.CreateCell(8).SetCellValue(dr["RC_QTY"].ToString());
							row.GetCell(8).CellStyle = bodyStyle;
							row.CreateCell(9).SetCellValue(dr["RC_AMOUNT"].ToString());
							row.GetCell(9).CellStyle = numberStyle;

							row.CreateCell(10).SetCellValue(dr["INV_QTY"].ToString());
							row.GetCell(10).CellStyle = bodyStyle;
							row.CreateCell(11).SetCellValue(dr["INV_AMOUNT"].ToString());
							row.GetCell(11).CellStyle = numberStyle;

							row.CreateCell(12).SetCellValue(dr["GI_QTY"].ToString());
							row.GetCell(12).CellStyle = bodyStyle;
							row.CreateCell(13).SetCellValue(dr["GI_AMOUNT"].ToString());
							row.GetCell(13).CellStyle = numberStyle;

							row.CreateCell(14).SetCellValue(dr["TOTAL_QTY"].ToString());
							row.GetCell(14).CellStyle = bodyStyle;
							row.CreateCell(15).SetCellValue(dr["TOTAL_AMOUNT"].ToString());
							row.GetCell(15).CellStyle = numberStyle;

							row.CreateCell(16).SetCellValue(dr["CREATED_BY"].ToString());
							row.GetCell(16).CellStyle = bodyStyle;
							row.CreateCell(17).SetCellValue(ToDateString(dr["CREATED_DT"], Constant.FormatDateTime));
							row.GetCell(17).CellStyle = bodyStyle;
							row.CreateCell(18).SetCellValue(dr["CHANGED_BY"].ToString());
							row.GetCell(18).CellStyle = bodyStyle;
							row.CreateCell(19).SetCellValue(ToDateString(dr["CHANGED_DT"], Constant.FormatDateTime));
							row.GetCell(19).CellStyle = bodyStyle;

							//initialQty += Convert.ToDecimal(dr["INITIAL_QTY"]);
							//initialAmount += ToDecimal(dr["INITIAL_AMOUNT"]);
							//ylQty += ToDecimal(dr["YL_QTY"]);
							//ylAmount += ToDecimal(dr["YL_AMOUNT"]);
							//rcQty += ToDecimal(dr["RC_QTY"]);
							//rcAmount += ToDecimal(dr["RC_AMOUNT"]);
							//invQty += ToDecimal(dr["INV_QTY"]);
							//invAmount += ToDecimal(dr["INV_AMOUNT"]);
							//giQty += ToDecimal(dr["GI_QTY"]);
							//giAmount += ToDecimal(dr["GI_AMOUNT"]);
							//totalQty += ToDecimal(dr["TOTAL_QTY"]);
							//totalAmount += ToDecimal(dr["TOTAL_AMOUNT"]);

							rowIndex++;
						}
					}
				}
			}

            //#region TOTAL ROW

            //IRow totalRow = sheet.CreateRow(rowIndex);

            //totalRow.CreateCell(3).SetCellValue("Total");
            //totalRow.GetCell(3).CellStyle = totalStyle;

            //totalRow.CreateCell(4).SetCellValue((double)initialQty);
            //totalRow.GetCell(4).CellStyle = totalStyle;
            //totalRow.CreateCell(5).SetCellValue((double)initialAmount);
            //totalRow.GetCell(5).CellStyle = numberStyleTotal;

            //totalRow.CreateCell(6).SetCellValue((double)ylQty);
            //totalRow.GetCell(6).CellStyle = totalStyle;
            //totalRow.CreateCell(7).SetCellValue((double)ylAmount);
            //totalRow.GetCell(7).CellStyle = numberStyleTotal;

            //totalRow.CreateCell(8).SetCellValue((double)rcQty);
            //totalRow.GetCell(8).CellStyle = totalStyle;
            //totalRow.CreateCell(9).SetCellValue((double)rcAmount);
            //totalRow.GetCell(9).CellStyle = numberStyleTotal;

            //totalRow.CreateCell(10).SetCellValue((double)invQty);
            //totalRow.GetCell(10).CellStyle = totalStyle;
            //totalRow.CreateCell(11).SetCellValue((double)invAmount);
            //totalRow.GetCell(11).CellStyle = numberStyleTotal;

            //totalRow.CreateCell(12).SetCellValue((double)giQty);
            //totalRow.GetCell(12).CellStyle = totalStyle;
            //totalRow.CreateCell(13).SetCellValue((double)giAmount);
            //totalRow.GetCell(13).CellStyle = numberStyleTotal;

            //totalRow.CreateCell(14).SetCellValue((double)totalQty);
            //totalRow.GetCell(14).CellStyle = totalStyle;
            //totalRow.CreateCell(15).SetCellValue((double)totalAmount);
            //totalRow.GetCell(15).CellStyle = numberStyleTotal;

            //#endregion

            #region WIDTH

            for (int i = 1; i <= 31; i++)
			{
				sheet.SetColumnWidth(i, 5000);
			}

			#endregion

			using (MemoryStream ms = new MemoryStream())
			{
				workbook.Write(ms);

				string fileName =
					"YellowLineandCYStock_" +
					DateTime.Now.ToString("yyyyMMddHHmmss") +
					".xlsx";

				return File(
					ms.ToArray(),
					"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
					fileName
				);
			}
		}
	}
}