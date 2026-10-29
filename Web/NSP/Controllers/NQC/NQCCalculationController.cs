using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.NQC.NQCCalculation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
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
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "COMP_CD", ColumnHeader = "COMP_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "DOCK_CD", ColumnHeader = "DOCK_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "R_PLANT_CD", ColumnHeader = "R_PLANT_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "SUPPLIER", ColumnHeader = "SUPPLIER" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "SUPPLIER_NAME", ColumnHeader = "SUPPLIER_NAME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "PACK_MONTH", ColumnHeader = "PACK_MONTH" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "PART_NO", ColumnHeader = "PART_NO" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "PART_NAME", ColumnHeader = "PART_NAME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "CAR_CD", ColumnHeader = "CAR_CD" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "N_VOLUME", ColumnHeader = "N_VOLUME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "N_1_VOLUME", ColumnHeader = "N_1_VOLUME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "N_2_VOLUME", ColumnHeader = "N_2_VOLUME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "N_3_VOLUME", ColumnHeader = "N_3_VOLUME" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "SEND_FLAG_TO_IPPCS", ColumnHeader = "SEND_FLAG_TO_IPPCS" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "CREATED_BY", ColumnHeader = "CREATED_BY" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "CREATED_DT_STR", ColumnHeader = "CREATED_DT" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "CHANGED_BY", ColumnHeader = "CHANGED_BY" });
			dcIPPCS.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "CHANGED_DT_STR", ColumnHeader = "CHANGED_DT" });

			dcNQC.Header.StartRow = 2;
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "PNO", ColumnHeader = "PNO" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "MATCHING_KEY_DOCK", ColumnHeader = "MATCHING_KEY_DOCK" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "SOURCE_CD", ColumnHeader = "SOURCE_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "SS_NO", ColumnHeader = "SS_NO" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "CAR_FAMILY_CD", ColumnHeader = "CAR_FAMILY_CD" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "DAILY_QTY_START_DT", ColumnHeader = "DAILY_QTY_START_DT" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "QTY_DAY_M1", ColumnHeader = "QTY_DAY_M1" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "QTY_DAY_M2", ColumnHeader = "QTY_DAY_M2" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "QTY_DAY_M3", ColumnHeader = "QTY_DAY_M3" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "SEND_TO_NQC", ColumnHeader = "SEND_TO_NQC" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "CREATED_BY", ColumnHeader = "CREATED_BY" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "CREATED_DT", ColumnHeader = "CREATED_DT" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "CHANGED_BY", ColumnHeader = "CHANGED_BY" });
			dcNQC.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "CHANGED_DT", ColumnHeader = "CHANGED_DT" });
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

				bool IsvalidSupplier = true;
				if (IsvalidSupplier == false)
				{
					if (param.SYSTEM == "IPPCS")
					{
						IList<NQCCalculationIPPCS> Result = new List<NQCCalculationIPPCS>();
						ViewData["Data"] = Result;
						ViewData["Paging"] = new PagingModel(0, page, pageSize);
						return PartialView("_NQCCalculationGridIPPCS");
					}
					else if (param.SYSTEM == "NQC")
					{
						IList<NQCCalculationNQC> Result = new List<NQCCalculationNQC>();
						ViewData["Data"] = Result;
						ViewData["Paging"] = new PagingModel(0, page, pageSize);
						return PartialView("_NQCCalculationGridNQC");
					}
				}
				else
				{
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
			return View();
		}

		public ActionResult Download(NQCCalculationSearch param)
		{

			try
			{
				User currentUser = Lookup.Get<User>();
				string UserName = currentUser.Username;
				string Company = currentUser.Company.Id;

				IWorkbook wb = null;

				if (param.SYSTEM == "IPPCS")
				{
					StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcIPPCS);
					dynamic args = new
					{
						param.PACK_MONTH,
						param.SYSTEM,
						param.SUPPLIER,
						param.COMP_CD,
						param.DOCK_CD,
						param.PART_NO
					};
					wb = download.Download("Download/NQC/NQCCalculation/NQCCalculation_IPPCS.xlsx", "NQC/NQCCalculation/Search", true, args);
				}
				else if (param.SYSTEM == "NQC")
				{
					StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dcNQC);
					dynamic args = new
					{
						param.DAILY_QTY_START_DT,
						param.SYSTEM,
						param.PNO,
						param.CAR_FAMILY_CD,
						param.MATCHING_KEY_DOCK
					};
					wb = download.Download("Download/NQC/NQCCalculation/NQCCalculation_NQC.xlsx", "NQC/NQCCalculation/Search", true, args);
				}

				return CreateResponse(wb, string.Format("NQCCalculation_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
			}
			catch (Exception ex)
			{

				return ShowErrorMessages(ex.Message);
			}
		}

		private ActionResult CreateResponse(IWorkbook wb, string output)
		{
			using (var exportData = new MemoryStream())
			{
				wb.Write(exportData);
				byte[] bytes = exportData.ToArray();
				wb.Close();
				Response.AppendHeader("Set-Cookie", "fileDownload=true; path=/");
				return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", output);
			}
		}

		public ActionResult Calculate()
		{
			var parameter = Request.Form["PACK_MONTH"].ToString() + ";" + Request.Form["SYSTEM"].ToString();

			return RegisterODB("NQC02", LookupRepository.Instance.GetFunctionName("NQC02"), "NQCCalculation", parameter);
		}

		public ActionResult Send()
		{
			var parameter = Request.Form["PACK_MONTH"].ToString() + ";" + Request.Form["SYSTEM"].ToString();

			return RegisterODB("NQC02", LookupRepository.Instance.GetFunctionName("NQC02"), "NQCCalculation", parameter);
		}

		[HttpPost]
		[ValidateJsonAntiForgeryToken]
		[ValidateExtraPayload]
		public ActionResult SaveEditIPPCS(NQCCalculationIPPCS obj)
		{
			if (ModelState.IsValid)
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
						return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { result[0].MSG }));
					}
				}
				catch (Exception ex)
				{

					return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
				}

			}
			else
			{
				return ShowErrorMessages();
			}
		}

		[HttpPost]
		[ValidateJsonAntiForgeryToken]
		[ValidateExtraPayload]
		public ActionResult SaveEditNQC(NQCCalculationNQC obj)
		{
			if (ModelState.IsValid)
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
						return ShowInfoMessages(MessageRepository.Instance.getTextMessage("MNSPSTD013E", new object[] { result[0].MSG }));
					}

				}
				catch (Exception ex)
				{

					return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPSTD019E", new object[] { ex.Message }));
				}

			}
			else
			{
				return ShowErrorMessages();
			}
		}
	}
}