using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.NQC.NQCCalculation;
using NSP.Models.NQC.ProductionSchedule;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.NQC
{
	[RoutePrefix("NQC/NQCCalculation")]
	[Route("{action=index}")]
	public class NQCCalculationController : BaseController
	{
		public const String _NQCCalculation = "/NQC/NQCCalculation/";
		public const String _Search = _NQCCalculation + "Search";
		public const String _Download = _NQCCalculation + "Download";
		public const String _Clear = _NQCCalculation + "Clear";
		public const string _Calculate = _NQCCalculation + "Calculate";
		public const string _Send = _NQCCalculation + "Send";
		public const String _SaveEditIPPCS = _NQCCalculation + "SaveEditIPPCS";
		public const String _SaveEditNQC = _NQCCalculation + "SaveEditNQC";
		public const string _Upload = _NQCCalculation + "Upload";
		public const string _DownloadTemplate = _NQCCalculation + "DownloadTemplate";
		private DownloadConfig dcIPPCS = new DownloadConfig();
		private DownloadConfig dcNQC = new DownloadConfig();
		protected override void Startup()
		{
			Settings.Title = "NQC Calculation Retrieval";
			bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
			if (IsValidReferer == false)
			{
				throw new RefererException();
			}
		}

		public NQCCalculationController()
		{
			dcIPPCS.Header.StartRow = 2;
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "D_ID", ColumnHeader = "D_ID" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "VERS", ColumnHeader = "VERS" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "REV_NO", ColumnHeader = "REV_NO" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "COMP_CD", ColumnHeader = "COMP_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "R_PLANT_CD", ColumnHeader = "R_PLANT_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "DOCK_CD", ColumnHeader = "DOCK_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "SUPPLIER_CD", ColumnHeader = "SUPPLIER_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "S_PLANT_CD", ColumnHeader = "S_PLANT_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "SHIP_CD", ColumnHeader = "SHIP_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "ORD_TYPE", ColumnHeader = "ORD_TYPE" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "PACK_MONTH", ColumnHeader = "PACK_MONTH" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "CAR_CD", ColumnHeader = "CAR_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "REX_CD", ColumnHeader = "REX_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "SRC", ColumnHeader = "SRC" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "PART_NO", ColumnHeader = "PART_NO" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "ORDER_TYPE", ColumnHeader = "ORDER_TYPE" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "ORDER_LOT_SZ", ColumnHeader = "ORDER_LOT_SZ" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "KANBAN_NUMBER", ColumnHeader = "KANBAN_NUMBER" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "N_VOLUME", ColumnHeader = "N_VOLUME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 20, ColumnDbField = "AICO_CEPT", ColumnHeader = "AICO_CEPT" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 21, ColumnDbField = "N_1_VOLUME", ColumnHeader = "N_1_VOLUME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 22, ColumnDbField = "AICO_CEPT1", ColumnHeader = "AICO_CEPT1" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 23, ColumnDbField = "N_2_VOLUME", ColumnHeader = "N_2_VOLUME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 24, ColumnDbField = "AICO_CEPT2", ColumnHeader = "AICO_CEPT2" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 25, ColumnDbField = "N_3_VOLUME", ColumnHeader = "N_3_VOLUME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 26, ColumnDbField = "AICO_CEPT3", ColumnHeader = "AICO_CEPT3" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 27, ColumnDbField = "N_D01", ColumnHeader = "N_D01" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 28, ColumnDbField = "N_D02", ColumnHeader = "N_D02" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 29, ColumnDbField = "N_D03", ColumnHeader = "N_D03" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 30, ColumnDbField = "N_D04", ColumnHeader = "N_D04" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 31, ColumnDbField = "N_D05", ColumnHeader = "N_D05" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 32, ColumnDbField = "N_D06", ColumnHeader = "N_D06" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 33, ColumnDbField = "N_D07", ColumnHeader = "N_D07" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 34, ColumnDbField = "N_D08", ColumnHeader = "N_D08" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 35, ColumnDbField = "N_D09", ColumnHeader = "N_D09" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 36, ColumnDbField = "N_D10", ColumnHeader = "N_D10" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 37, ColumnDbField = "N_D11", ColumnHeader = "N_D11" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 38, ColumnDbField = "N_D12", ColumnHeader = "N_D12" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 39, ColumnDbField = "N_D13", ColumnHeader = "N_D13" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 40, ColumnDbField = "N_D14", ColumnHeader = "N_D14" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 41, ColumnDbField = "N_D15", ColumnHeader = "N_D15" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 42, ColumnDbField = "N_D16", ColumnHeader = "N_D16" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 43, ColumnDbField = "N_D17", ColumnHeader = "N_D17" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 44, ColumnDbField = "N_D18", ColumnHeader = "N_D18" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 45, ColumnDbField = "N_D19", ColumnHeader = "N_D19" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 46, ColumnDbField = "N_D20", ColumnHeader = "N_D20" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 47, ColumnDbField = "N_D21", ColumnHeader = "N_D21" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 48, ColumnDbField = "N_D22", ColumnHeader = "N_D22" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 49, ColumnDbField = "N_D23", ColumnHeader = "N_D23" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 50, ColumnDbField = "N_D24", ColumnHeader = "N_D24" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 51, ColumnDbField = "N_D25", ColumnHeader = "N_D25" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 52, ColumnDbField = "N_D26", ColumnHeader = "N_D26" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 53, ColumnDbField = "N_D27", ColumnHeader = "N_D27" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 54, ColumnDbField = "N_D28", ColumnHeader = "N_D28" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 55, ColumnDbField = "N_D29", ColumnHeader = "N_D29" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 56, ColumnDbField = "N_D30", ColumnHeader = "N_D30" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 57, ColumnDbField = "N_D31", ColumnHeader = "N_D31" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 58, ColumnDbField = "N_1_D01", ColumnHeader = "N_1_D01" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 59, ColumnDbField = "N_1_D02", ColumnHeader = "N_1_D02" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 60, ColumnDbField = "N_1_D03", ColumnHeader = "N_1_D03" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 61, ColumnDbField = "N_1_D04", ColumnHeader = "N_1_D04" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 62, ColumnDbField = "N_1_D05", ColumnHeader = "N_1_D05" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 63, ColumnDbField = "N_1_D06", ColumnHeader = "N_1_D06" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 64, ColumnDbField = "N_1_D07", ColumnHeader = "N_1_D07" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 65, ColumnDbField = "N_1_D08", ColumnHeader = "N_1_D08" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 66, ColumnDbField = "N_1_D09", ColumnHeader = "N_1_D09" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 67, ColumnDbField = "N_1_D10", ColumnHeader = "N_1_D10" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 68, ColumnDbField = "N_1_D11", ColumnHeader = "N_1_D11" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 69, ColumnDbField = "N_1_D12", ColumnHeader = "N_1_D12" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 70, ColumnDbField = "N_1_D13", ColumnHeader = "N_1_D13" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 71, ColumnDbField = "N_1_D14", ColumnHeader = "N_1_D14" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 72, ColumnDbField = "N_1_D15", ColumnHeader = "N_1_D15" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 73, ColumnDbField = "N_1_D16", ColumnHeader = "N_1_D16" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 74, ColumnDbField = "N_1_D17", ColumnHeader = "N_1_D17" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 75, ColumnDbField = "N_1_D18", ColumnHeader = "N_1_D18" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 76, ColumnDbField = "N_1_D19", ColumnHeader = "N_1_D19" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 77, ColumnDbField = "N_1_D20", ColumnHeader = "N_1_D20" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 78, ColumnDbField = "N_1_D21", ColumnHeader = "N_1_D21" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 79, ColumnDbField = "N_1_D22", ColumnHeader = "N_1_D22" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 80, ColumnDbField = "N_1_D23", ColumnHeader = "N_1_D23" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 81, ColumnDbField = "N_1_D24", ColumnHeader = "N_1_D24" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 82, ColumnDbField = "N_1_D25", ColumnHeader = "N_1_D25" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 83, ColumnDbField = "N_1_D26", ColumnHeader = "N_1_D26" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 84, ColumnDbField = "N_1_D27", ColumnHeader = "N_1_D27" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 85, ColumnDbField = "N_1_D28", ColumnHeader = "N_1_D28" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 86, ColumnDbField = "N_1_D29", ColumnHeader = "N_1_D29" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 87, ColumnDbField = "N_1_D30", ColumnHeader = "N_1_D30" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 88, ColumnDbField = "N_1_D31", ColumnHeader = "N_1_D31" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 89, ColumnDbField = "SYSTEM_DATE_STR", ColumnHeader = "SYSTEM_DATE" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 90, ColumnDbField = "SERIES", ColumnHeader = "SERIES" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 91, ColumnDbField = "LIFE_CYCLE", ColumnHeader = "LIFE_CYCLE" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 92, ColumnDbField = "B_A_SIGN", ColumnHeader = "B_A_SIGN" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 93, ColumnDbField = "B_A_QUANTITY", ColumnHeader = "B_A_QUANTITY" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 94, ColumnDbField = "R_U_PREVIOUS", ColumnHeader = "R_U_PREVIOUS" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 95, ColumnDbField = "R_U_PRESENT", ColumnHeader = "R_U_PRESENT" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 96, ColumnDbField = "SUPPLIER_NAME", ColumnHeader = "SUPPLIER_NAME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 97, ColumnDbField = "PART_NAME", ColumnHeader = "PART_NAME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 98, ColumnDbField = "DUMMY", ColumnHeader = "DUMMY" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 99, ColumnDbField = "TERM", ColumnHeader = "TERM" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 100, ColumnDbField = "SEND_FLAG_TO_IPPCS", ColumnHeader = "SEND_FLAG_TO_IPPCS" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 101, ColumnDbField = "CREATED_DT_STR", ColumnHeader = "CREATED_DT" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 102, ColumnDbField = "CREATED_BY", ColumnHeader = "CREATED_BY" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 103, ColumnDbField = "CHANGED_DT_STR", ColumnHeader = "CHANGED_DT" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 104, ColumnDbField = "CHANGED_BY", ColumnHeader = "CHANGED_BY" });

			dcNQC.Header.StartRow = 2;
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "DATA_ID", ColumnHeader = "DATA_ID" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "NQC_CD", ColumnHeader = "NQC_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "RECORD_CD", ColumnHeader = "RECORD_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "USER_CD", ColumnHeader = "USER_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "CAR_FAMILY_CD", ColumnHeader = "CAR_FAMILY_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "SS_NO", ColumnHeader = "SS_NO" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "BASIC", ColumnHeader = "BASIC" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "PNO", ColumnHeader = "PNO" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "PART_SFX", ColumnHeader = "PART_SFX" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "SOURCE_CD", ColumnHeader = "SOURCE_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "MATCHING_KEY_DOCK", ColumnHeader = "MATCHING_KEY_DOCK" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "PROD_ROUTING", ColumnHeader = "PROD_ROUTING" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "FINAL_ROUTING", ColumnHeader = "FINAL_ROUTING" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "ROUTING_ATTRIBUTE", ColumnHeader = "ROUTING_ATTRIBUTE" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "ID_LINE", ColumnHeader = "ID_LINE" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "HIKIATE_ID_LINE", ColumnHeader = "HIKIATE_ID_LINE" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "DST", ColumnHeader = "DST" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "PARTS_ORD_CONDITION", ColumnHeader = "PARTS_ORD_CONDITION" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "SHIPPING_PARTS_FLAG", ColumnHeader = "SHIPPING_PARTS_FLAG" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 20, ColumnDbField = "OWNERSHIP_COMPANY", ColumnHeader = "OWNERSHIP_COMPANY" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 21, ColumnDbField = "REPRESENTATIVE_PNO_FLAG", ColumnHeader = "REPRESENTATIVE_PNO_FLAG" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 22, ColumnDbField = "OFF_OPTION_CD", ColumnHeader = "OFF_OPTION_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 23, ColumnDbField = "PROD_PLAN_TYPE", ColumnHeader = "PROD_PLAN_TYPE" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 24, ColumnDbField = "NQC_COMPANY_CD", ColumnHeader = "NQC_COMPANY_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 25, ColumnDbField = "IED_FLAG", ColumnHeader = "IED_FLAG" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 26, ColumnDbField = "UNIT_STS_CD", ColumnHeader = "UNIT_STS_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 27, ColumnDbField = "UNIT_LINE_CD", ColumnHeader = "UNIT_LINE_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 28, ColumnDbField = "FREE_AREA_DUMMY", ColumnHeader = "FREE_AREA_DUMMY" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 29, ColumnDbField = "DAILY_QTY_START_DT", ColumnHeader = "DAILY_QTY_START_DT" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 30, ColumnDbField = "DAILY_QTY_RANGE", ColumnHeader = "DAILY_QTY_RANGE" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 31, ColumnDbField = "SIGN_01", ColumnHeader = "SIGN_01" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 32, ColumnDbField = "QTY_DAY_01", ColumnHeader = "QTY_DAY_01" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 33, ColumnDbField = "SIGN_02", ColumnHeader = "SIGN_02" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 34, ColumnDbField = "QTY_DAY_02", ColumnHeader = "QTY_DAY_02" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 35, ColumnDbField = "SIGN_03", ColumnHeader = "SIGN_03" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 36, ColumnDbField = "QTY_DAY_03", ColumnHeader = "QTY_DAY_03" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 37, ColumnDbField = "SIGN_04", ColumnHeader = "SIGN_04" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 38, ColumnDbField = "QTY_DAY_04", ColumnHeader = "QTY_DAY_04" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 39, ColumnDbField = "SIGN_05", ColumnHeader = "SIGN_05" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 40, ColumnDbField = "QTY_DAY_05", ColumnHeader = "QTY_DAY_05" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 41, ColumnDbField = "SIGN_06", ColumnHeader = "SIGN_06" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 42, ColumnDbField = "QTY_DAY_06", ColumnHeader = "QTY_DAY_06" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 43, ColumnDbField = "SIGN_07", ColumnHeader = "SIGN_07" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 44, ColumnDbField = "QTY_DAY_07", ColumnHeader = "QTY_DAY_07" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 45, ColumnDbField = "SIGN_08", ColumnHeader = "SIGN_08" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 46, ColumnDbField = "QTY_DAY_08", ColumnHeader = "QTY_DAY_08" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 47, ColumnDbField = "SIGN_09", ColumnHeader = "SIGN_09" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 48, ColumnDbField = "QTY_DAY_09", ColumnHeader = "QTY_DAY_09" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 49, ColumnDbField = "SIGN_10", ColumnHeader = "SIGN_10" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 50, ColumnDbField = "QTY_DAY_10", ColumnHeader = "QTY_DAY_10" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 51, ColumnDbField = "SIGN_11", ColumnHeader = "SIGN_11" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 52, ColumnDbField = "QTY_DAY_11", ColumnHeader = "QTY_DAY_11" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 53, ColumnDbField = "SIGN_12", ColumnHeader = "SIGN_12" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 54, ColumnDbField = "QTY_DAY_12", ColumnHeader = "QTY_DAY_12" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 55, ColumnDbField = "SIGN_13", ColumnHeader = "SIGN_13" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 56, ColumnDbField = "QTY_DAY_13", ColumnHeader = "QTY_DAY_13" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 57, ColumnDbField = "SIGN_14", ColumnHeader = "SIGN_14" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 58, ColumnDbField = "QTY_DAY_14", ColumnHeader = "QTY_DAY_14" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 59, ColumnDbField = "SIGN_15", ColumnHeader = "SIGN_15" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 60, ColumnDbField = "QTY_DAY_15", ColumnHeader = "QTY_DAY_15" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 61, ColumnDbField = "SIGN_16", ColumnHeader = "SIGN_16" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 62, ColumnDbField = "QTY_DAY_16", ColumnHeader = "QTY_DAY_16" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 63, ColumnDbField = "SIGN_17", ColumnHeader = "SIGN_17" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 64, ColumnDbField = "QTY_DAY_17", ColumnHeader = "QTY_DAY_17" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 65, ColumnDbField = "SIGN_18", ColumnHeader = "SIGN_18" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 66, ColumnDbField = "QTY_DAY_18", ColumnHeader = "QTY_DAY_18" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 67, ColumnDbField = "SIGN_19", ColumnHeader = "SIGN_19" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 68, ColumnDbField = "QTY_DAY_19", ColumnHeader = "QTY_DAY_19" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 69, ColumnDbField = "SIGN_20", ColumnHeader = "SIGN_20" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 70, ColumnDbField = "QTY_DAY_20", ColumnHeader = "QTY_DAY_20" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 71, ColumnDbField = "SIGN_21", ColumnHeader = "SIGN_21" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 72, ColumnDbField = "QTY_DAY_21", ColumnHeader = "QTY_DAY_21" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 73, ColumnDbField = "SIGN_22", ColumnHeader = "SIGN_22" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 74, ColumnDbField = "QTY_DAY_22", ColumnHeader = "QTY_DAY_22" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 75, ColumnDbField = "SIGN_23", ColumnHeader = "SIGN_23" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 76, ColumnDbField = "QTY_DAY_23", ColumnHeader = "QTY_DAY_23" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 77, ColumnDbField = "SIGN_24", ColumnHeader = "SIGN_24" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 78, ColumnDbField = "QTY_DAY_24", ColumnHeader = "QTY_DAY_24" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 79, ColumnDbField = "SIGN_25", ColumnHeader = "SIGN_25" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 80, ColumnDbField = "QTY_DAY_25", ColumnHeader = "QTY_DAY_25" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 81, ColumnDbField = "SIGN_26", ColumnHeader = "SIGN_26" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 82, ColumnDbField = "QTY_DAY_26", ColumnHeader = "QTY_DAY_26" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 83, ColumnDbField = "SIGN_27", ColumnHeader = "SIGN_27" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 84, ColumnDbField = "QTY_DAY_27", ColumnHeader = "QTY_DAY_27" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 85, ColumnDbField = "SIGN_28", ColumnHeader = "SIGN_28" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 86, ColumnDbField = "QTY_DAY_28", ColumnHeader = "QTY_DAY_28" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 87, ColumnDbField = "SIGN_29", ColumnHeader = "SIGN_29" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 88, ColumnDbField = "QTY_DAY_29", ColumnHeader = "QTY_DAY_29" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 89, ColumnDbField = "SIGN_30", ColumnHeader = "SIGN_30" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 90, ColumnDbField = "QTY_DAY_30", ColumnHeader = "QTY_DAY_30" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 91, ColumnDbField = "SIGN_31", ColumnHeader = "SIGN_31" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 92, ColumnDbField = "QTY_DAY_31", ColumnHeader = "QTY_DAY_31" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 93, ColumnDbField = "CYCLE_FLAG", ColumnHeader = "CYCLE_FLAG" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 94, ColumnDbField = "TTL_QTY_DAY_START_DT", ColumnHeader = "TTL_QTY_DAY_START_DT" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 95, ColumnDbField = "TTL_QTY_DAY_RANGE", ColumnHeader = "TTL_QTY_DAY_RANGE" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 96, ColumnDbField = "SIGN_M1", ColumnHeader = "SIGN_M1" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 97, ColumnDbField = "QTY_DAY_M1", ColumnHeader = "QTY_DAY_M1" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 98, ColumnDbField = "SIGN_M2", ColumnHeader = "SIGN_M2" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 99, ColumnDbField = "QTY_DAY_M2", ColumnHeader = "QTY_DAY_M2" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 100, ColumnDbField = "SIGN_M3", ColumnHeader = "SIGN_M3" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 101, ColumnDbField = "QTY_DAY_M3", ColumnHeader = "QTY_DAY_M3" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 102, ColumnDbField = "PACKING_PLANT_CD", ColumnHeader = "PACKING_PLANT_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 103, ColumnDbField = "INTEGRATED_CAR_FAMILY_CD", ColumnHeader = "INTEGRATED_CAR_FAMILY_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 104, ColumnDbField = "DUMMY", ColumnHeader = "DUMMY" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 105, ColumnDbField = "TERMINATION_CD", ColumnHeader = "TERMINATION_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 106, ColumnDbField = "USAGE_CD", ColumnHeader = "USAGE_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 107, ColumnDbField = "FILTERED_CD", ColumnHeader = "FILTERED_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 108, ColumnDbField = "DOCK_CD_ASSGNMT_FLAG", ColumnHeader = "DOCK_CD_ASSGNMT_FLAG" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 109, ColumnDbField = "VERSION", ColumnHeader = "VERSION" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 110, ColumnDbField = "SEND_FLAG_TO_NQC", ColumnHeader = "SEND_FLAG_TO_NQC" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 111, ColumnDbField = "CREATED_BY", ColumnHeader = "CREATED_BY" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 112, ColumnDbField = "CREATED_DT_STR", ColumnHeader = "CREATED_DT" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 113, ColumnDbField = "CHANGED_BY", ColumnHeader = "CHANGED_BY" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 114, ColumnDbField = "CHANGED_DT_STR", ColumnHeader = "CHANGED_DT" });
		}

		[HttpPost]
		[ValidateJsonAntiForgeryToken]
		[ValidateExtraPayload]
		[SanitizeInput]
		public ActionResult Search(NQCCalculationSearch param)
		{
			int page = param.CurrentPage, pageSize = param.RowsPerPage;
			if (ModelState.IsValid)
			{
				User currentUser = Lookup.Get<User>();
				string UserName = currentUser.Username;
				string Company = currentUser.Company.Id;

				if (param.SYSTEM == "IPPCS")
				{
					List<NQCCalculationIPPCS> data = NQCCalculationRepository.Instance.SearchIPPCS(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

					ViewData["Data"] = data;
					int count = NQCCalculationRepository.Instance.CountIPPCS(param);
					ViewData["Paging"] = new PagingModel(count, page, pageSize);

					ViewData["CommonDate"] = Constant.FormatDate;
					ViewData["CommonDateTime"] = Constant.FormatDateTime;

					return PartialView("_NQCCalculationGridIPPCS");
				}
				else if (param.SYSTEM == "NQC")
				{
					List<NQCCalculationNQC> data = NQCCalculationRepository.Instance.SearchNQC(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

					ViewData["Data"] = data;
					int count = NQCCalculationRepository.Instance.CountNQC(param);
					ViewData["Paging"] = new PagingModel(count, page, pageSize);

					ViewData["CommonDate"] = Constant.FormatDate;
					ViewData["CommonDateTime"] = Constant.FormatDateTime;

					return PartialView("_NQCCalculationGridNQC");
				}

				return null;
			}
			else
			{
				return ShowErrorMessages();

			}
		}

		public ActionResult Clear()
		{
			ViewBag.Title = "NQC Calculation Retrieval";
			return View("~/Views/NQC/NQCCalculation/NQCCalculation.cshtml");
		}

		public ActionResult Download(NQCCalculationSearch param)
		{

			try
			{
				IWorkbook wb = null;
				string output;

				if (param.SYSTEM == "IPPCS")
				{
					var rows = NQCCalculationRepository.Instance.SearchIPPCS(param, 1, long.MaxValue);
					wb = BuildWorkbookFromTemplate(rows, dcIPPCS, "~/Templates/Download/NQC/NQCCalculation/NQCCalculation_IPPCS.xlsx");
					output = string.Format("NQCCalculation_IPPCS_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now);
				}
				else if (param.SYSTEM == "NQC")
				{
					var rows = NQCCalculationRepository.Instance.SearchNQC(param, 1, long.MaxValue);
					wb = BuildWorkbookFromTemplate(rows, dcNQC, "~/Templates/Download/NQC/NQCCalculation/NQCCalculation_NQC.xlsx");
					output = string.Format("NQCCalculation_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now);
				}
				else
				{
					return ShowErrorMessages("Invalid system selected.");
				}

				return CreateResponse(wb, output);
				
			}
			catch (Exception ex)
			{

				return ShowErrorMessages(ex.Message);
			}
		}

		private IWorkbook BuildWorkbookFromTemplate<T>(IList<T> data, DownloadConfig config, string templateVirtualPath)
		{
			string templatePath = HttpContext.Server.MapPath(templateVirtualPath);
			using (var templateStream = System.IO.File.OpenRead(templatePath))
			{
				var workbook = new XSSFWorkbook(templateStream);
				try
				{
				if (workbook.NumberOfSheets == 0)
				{
					throw new InvalidOperationException("The download template does not contain a worksheet.");
				}

				ISheet sheet = workbook.GetSheetAt(0);
				int firstDataRowIndex = Math.Max(config.Header.StartRow - 1, 0);
				IRow templateDataRow = sheet.GetRow(firstDataRowIndex);
				if (templateDataRow == null)
				{
					throw new InvalidOperationException("The download template is missing its formatted data row.");
				}

				var columns = config.Detail
					.OrderBy(detail => detail.ColumnNo)
					.Select(detail => new
					{
						ColumnIndex = detail.ColumnNo - 1,
						Property = typeof(T).GetProperty(detail.ColumnDbField)
					})
					.ToList();

				var missingProperty = config.Detail.FirstOrDefault(detail => typeof(T).GetProperty(detail.ColumnDbField) == null);
				if (missingProperty != null)
				{
					throw new InvalidOperationException("Download model is missing field " + missingProperty.ColumnDbField + ".");
				}

				for (int dataIndex = 0; dataIndex < data.Count; dataIndex++)
				{
					int rowIndex = firstDataRowIndex + dataIndex;
					IRow row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
					foreach (var column in columns)
					{
						ICell cell = row.GetCell(column.ColumnIndex) ?? row.CreateCell(column.ColumnIndex);
						if (rowIndex != firstDataRowIndex)
						{
							ICell templateCell = templateDataRow.GetCell(column.ColumnIndex);
							if (templateCell != null)
							{
								cell.CellStyle = templateCell.CellStyle;
							}
						}

						object value = column.Property.GetValue(data[dataIndex], null);
						cell.SetCellValue(value == null ? string.Empty : Convert.ToString(value, CultureInfo.InvariantCulture));
					}
				}

				return workbook;
				}
				catch
				{
					workbook.Close();
					throw;
				}
			}
		}

		private ActionResult CreateResponse(IWorkbook wb, string output)
		{
			byte[] generatedWorkbook;
			try
			{
				using (var exportData = new MemoryStream())
				{
					wb.Write(exportData);
					generatedWorkbook = exportData.ToArray();
				}
			}
			finally
			{
				wb?.Close();
			}

			byte[] bytes;
			using (var workbookStream = new MemoryStream())
			{
				workbookStream.Write(generatedWorkbook, 0, generatedWorkbook.Length);
				workbookStream.Position = 0;
				RestoreTemplateTheme(workbookStream, output.StartsWith("NQCCalculation_IPPCS_", StringComparison.Ordinal)
					? "~/Templates/Download/NQC/NQCCalculation/NQCCalculation_IPPCS.xlsx"
					: "~/Templates/Download/NQC/NQCCalculation/NQCCalculation_NQC.xlsx");
				bytes = workbookStream.ToArray();
			}

			Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
			return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", output);
		}

		private void RestoreTemplateTheme(MemoryStream workbookStream, string templateVirtualPath)
		{
			string templatePath = HttpContext.Server.MapPath(templateVirtualPath);
			using (var templateFile = System.IO.File.OpenRead(templatePath))
			using (var templateArchive = new ZipArchive(templateFile, ZipArchiveMode.Read))
			{
				ZipArchiveEntry templateTheme = templateArchive.GetEntry("xl/theme/theme1.xml");
				if (templateTheme == null)
				{
					return;
				}

				using (var themeContent = new MemoryStream())
				{
					using (Stream themeStream = templateTheme.Open())
					{
						themeStream.CopyTo(themeContent);
					}

					workbookStream.Position = 0;
					using (var workbookArchive = new ZipArchive(workbookStream, ZipArchiveMode.Update, true))
					{
						ZipArchiveEntry generatedTheme = workbookArchive.GetEntry("xl/theme/theme1.xml");
						generatedTheme?.Delete();
						ZipArchiveEntry restoredTheme = workbookArchive.CreateEntry("xl/theme/theme1.xml", CompressionLevel.Optimal);
						themeContent.Position = 0;
						using (Stream restoredThemeStream = restoredTheme.Open())
						{
							themeContent.CopyTo(restoredThemeStream);
						}
					}
				}
			}

			workbookStream.Position = 0;
		}

		public ActionResult Calculate()
		{
			var parameter = Request.Form["PACK_MONTH"].ToString() + ";" + Request.Form["SYSTEM"].ToString();

			return RegisterODB("NQC03", LookupRepository.Instance.GetFunctionName("NQC03"), "NQCCalculation", parameter);
		}

		public ActionResult Send()
		{
			if (Request.Form["SYSTEM"].ToString() == "IPPCS")
			{
				return RegisterODB("NQC02", LookupRepository.Instance.GetFunctionName("NQC02"), "NQCSynchronization", Request.Form["PACK_MONTH"].ToString()); 
			}

			return RegisterODB("NQC05", LookupRepository.Instance.GetFunctionName("NQC05"), "NQCInterfacingNQCBridge", Request.Form["PACK_MONTH"].ToString());
		}

		[HttpPost]
		[ValidateJsonAntiForgeryToken]
		[ValidateExtraPayload]
		public ActionResult SaveEditIPPCS(NQCCalculationIPPCS obj)
		{
			try
			{
				var result = NQCCalculationRepository.Instance.SaveEditIPPCS(obj, GetCurrentUsername());
				if (result[0].MSG == "Success")
				{
					return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));
				}
				else
				{
					return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "The Dock Code " + obj.DOCK_CD + " and Car Code " + obj.CAR_CD + " is not registered in Part Dock Mapping. Please enter a valid value" }));
				}
			}
			catch (Exception ex)
			{

				return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
			}
		}

		[HttpPost]
		[ValidateJsonAntiForgeryToken]
		[ValidateExtraPayload]
		public ActionResult SaveEditNQC(NQCCalculationNQC obj)
		{
			try
			{
				var result = NQCCalculationRepository.Instance.SaveEditNQC(obj, GetCurrentUsername());
				if (result[0].MSG == "Success")
				{
					return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD007I", new object[] { "Saving data" }));
				}
				else
				{
					return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "The Dock Code " + obj.MATCHING_KEY_DOCK + " and Car Code " + obj.CAR_FAMILY_CD + " is not registered in Part Dock Mapping. Please enter a valid value" }));
				}

			}
			catch (Exception ex)
			{

				return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
			}
		}

		public ActionResult DownloadTemplate()
		{
			String templateName = "NQCChildPartUpload.xlsx";
			string fullName = Path.Combine(HostingEnvironment.MapPath("~/Templates/Upload/NQC"), templateName);
			if (!System.IO.File.Exists(fullName))
			{
				return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { "[" + fullName + "]" }));

			}

			byte[] fileBytes = GetFile(fullName);
			return File(
				fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, templateName);
		}

		public ActionResult Upload()
		{
			string fileName;
			SystemMaster SysMaster = SystemMasterRepository.Instance.Search("COMMON", "UPLOAD_DIR");
			if (SysMaster == null)
			{
				return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { "System Master is not found with [COMMON,UPLOAD_DIR]" }));
			}

			if (!Directory.Exists(SysMaster.SYSTEM_VALUE))
			{
				return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { SysMaster.SYSTEM_VALUE + " file does not exist" }));
			}

			string UploadFolder = SysMaster.SYSTEM_VALUE;

			var file = Request.Files[0];

			fileName = Path.GetFileName(file.FileName);
			var newFileName = Path.GetFileNameWithoutExtension(file.FileName) + "_" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
			if (fileName.ToString().ToUpper().Contains(".XLSX").Equals(false))
			{
				return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPASN005E"));
			}

			var path = Path.Combine(UploadFolder, newFileName + ".xlsx");

			file.SaveAs(path);

			return RegisterODB("NQC06", LookupRepository.Instance.GetFunctionName("NQC06"), "NQCChildPartUpload", path);
		}
	}
}
