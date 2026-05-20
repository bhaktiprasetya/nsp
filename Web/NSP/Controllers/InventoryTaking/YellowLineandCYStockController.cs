using NPOI.SS.UserModel;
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
                "Part Number",
                "Part Name",
                "ST",
                "PP",
                "Std Price",
                "Initial Qty",
                "Initial Amount",
                "YL Qty",
                "YL Amount",
                "RC Qty",
                "RC Amount",
                "INV Qty",
                "INV Amount",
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

                            row.CreateCell(0).SetCellValue(dr["PART_NO"].ToString());
                            row.GetCell(0).CellStyle = bodyStyle;
                            row.CreateCell(1).SetCellValue(dr["PART_NAME"].ToString());
                            row.GetCell(1).CellStyle = bodyStyle;
                            row.CreateCell(2).SetCellValue(dr["SOURCE_TYPE"].ToString());
                            row.GetCell(2).CellStyle = bodyStyle;
                            row.CreateCell(3).SetCellValue(dr["PROD_PURPOSE_CD"].ToString());
                            row.GetCell(3).CellStyle = bodyStyle;

                            row.CreateCell(4).SetCellValue(ToDouble(dr["STANDARD_PRICE"]));
                            row.GetCell(4).CellStyle = numberStyle;

                            row.CreateCell(5).SetCellValue(ToDouble(dr["INITIAL_QTY"]));
                            row.GetCell(5).CellStyle = bodyStyle;
                            row.CreateCell(6).SetCellValue(ToDouble(dr["INITIAL_AMOUNT"]));
                            row.GetCell(6).CellStyle = numberStyle;

                            row.CreateCell(7).SetCellValue(ToDouble(dr["YL_QTY"]));
                            row.GetCell(7).CellStyle = bodyStyle;
                            row.CreateCell(8).SetCellValue(ToDouble(dr["YL_AMOUNT"]));
                            row.GetCell(8).CellStyle = numberStyle;

                            row.CreateCell(9).SetCellValue(ToDouble(dr["RC_QTY"]));
                            row.GetCell(9).CellStyle = bodyStyle;
                            row.CreateCell(10).SetCellValue(ToDouble(dr["RC_AMOUNT"]));
                            row.GetCell(10).CellStyle = numberStyle;

                            row.CreateCell(11).SetCellValue(ToDouble(dr["INV_QTY"]));
                            row.GetCell(11).CellStyle = bodyStyle;
                            row.CreateCell(12).SetCellValue(ToDouble(dr["INV_AMOUNT"]));
                            row.GetCell(12).CellStyle = numberStyle;

                            row.CreateCell(13).SetCellValue(ToDouble(dr["GI_QTY"]));
                            row.GetCell(13).CellStyle = bodyStyle;
                            row.CreateCell(14).SetCellValue(ToDouble(dr["GI_AMOUNT"]));
                            row.GetCell(14).CellStyle = numberStyle;

                            row.CreateCell(15).SetCellValue(ToDouble(dr["TOTAL_QTY"]));
                            row.GetCell(15).CellStyle = bodyStyle;
                            row.CreateCell(16).SetCellValue(ToDouble(dr["TOTAL_AMOUNT"]));
                            row.GetCell(16).CellStyle = numberStyle;

                            row.CreateCell(17).SetCellValue(dr["CREATED_BY"].ToString());
                            row.GetCell(17).CellStyle = bodyStyle;
                            row.CreateCell(18).SetCellValue(ToDateString(dr["CREATED_DT"], Constant.FormatDateTime));
                            row.GetCell(18).CellStyle = bodyStyle;
                            row.CreateCell(19).SetCellValue(dr["CHANGED_BY"].ToString());
                            row.GetCell(19).CellStyle = bodyStyle;
                            row.CreateCell(20).SetCellValue(ToDateString(dr["CHANGED_DT"], Constant.FormatDateTime));
                            row.GetCell(20).CellStyle = bodyStyle;

                            initialQty += Convert.ToDecimal(dr["INITIAL_QTY"]);
                            initialAmount += ToDecimal(dr["INITIAL_AMOUNT"]);
                            ylQty += ToDecimal(dr["YL_QTY"]);
                            ylAmount += ToDecimal(dr["YL_AMOUNT"]);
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

            totalRow.CreateCell(4).SetCellValue("Total");
            totalRow.GetCell(4).CellStyle = totalStyle;

            //sheet.AddMergedRegion(
            //    new NPOI.SS.Util.CellRangeAddress(
            //        rowIndex,
            //        rowIndex,
            //        0,
            //        14
            //    )
            //);

            totalRow.CreateCell(5).SetCellValue((double)initialQty);
            totalRow.GetCell(5).CellStyle = totalStyle;
            totalRow.CreateCell(6).SetCellValue((double)initialAmount);
            totalRow.GetCell(6).CellStyle = numberStyleTotal;
            totalRow.CreateCell(7).SetCellValue((double)ylQty);
            totalRow.GetCell(7).CellStyle = totalStyle;
            totalRow.CreateCell(8).SetCellValue((double)ylAmount);
            totalRow.GetCell(8).CellStyle = numberStyleTotal;
            totalRow.CreateCell(9).SetCellValue((double)rcQty);
            totalRow.GetCell(9).CellStyle = totalStyle;
            totalRow.CreateCell(10).SetCellValue((double)rcAmount);
            totalRow.GetCell(10).CellStyle = numberStyleTotal;
            totalRow.CreateCell(11).SetCellValue((double)invQty);
            totalRow.GetCell(11).CellStyle = totalStyle;
            totalRow.CreateCell(12).SetCellValue((double)invAmount);
            totalRow.GetCell(12).CellStyle = numberStyleTotal;
            totalRow.CreateCell(13).SetCellValue((double)giQty);
            totalRow.GetCell(13).CellStyle = totalStyle;
            totalRow.CreateCell(14).SetCellValue((double)giAmount);
            totalRow.GetCell(14).CellStyle = numberStyleTotal;

            totalRow.CreateCell(15).SetCellValue((double)totalQty);
            totalRow.GetCell(15).CellStyle = totalStyle;
            totalRow.CreateCell(16).SetCellValue((double)totalAmount);
            totalRow.GetCell(16).CellStyle = numberStyleTotal;

            #endregion

            #region WIDTH

            for (int i = 0; i <= 20; i++)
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

    }
}