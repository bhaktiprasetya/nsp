using NPOI.SS.UserModel;
using NSP.Common;
using NSP.Common.ExceptionHandler;
using NSP.Common.Validation;
using NSP.Controllers.Common;
using NSP.Models.Common;
using NSP.Models.NQC.ProductionSchedule;
using NSP.Models.NQC.ProductionSchedule;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.NQC
{
	[RoutePrefix("NQC/ProductionSchedule")]
	[Route("{action=index}")]
	public class ProductionScheduleController : BaseController
	{
		public const String _ProductionSchedule = "/NQC/ProductionSchedule/";
		public const String _Search = _ProductionSchedule + "Search";
		public const String _Download = _ProductionSchedule + "Download";
		public const String _Clear = _ProductionSchedule + "Clear";
		public const string _Upload = _ProductionSchedule + "Upload";
		public const string _DownloadTemplate = _ProductionSchedule + "DownloadTemplate";
		private DownloadConfig dc = new DownloadConfig();
		protected override void Startup()
		{
			Settings.Title = "Production Schedule Maintenance";
			bool IsValidReferer = FunctionIDRepository.Instance.CheckValidUrl(Request.Headers["Referer"]); ;
			if (IsValidReferer == false)
			{
				throw new RefererException();
			}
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

			return RegisterODB("NQC01", LookupRepository.Instance.GetFunctionName("NQC01"), "ProductionScheduleUpload", path);
		}

		public ActionResult DownloadTemplate(string type)
		{
			String templateName = "ProductionScheduleUpload.xlsx";
			string fullName = Path.Combine(HostingEnvironment.MapPath("~/Templates/Upload/NQC"), templateName);
			if (!System.IO.File.Exists(fullName))
			{
				return ShowErrorMessages(MessageRepository.Instance.getTextMessage("MNSPOD001E", new object[] { "[" + fullName + "]" }));

			}

			byte[] fileBytes = GetFile(fullName);
			return File(
				fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, templateName);
		}

		public ProductionScheduleController()
		{
			dc.Header.StartRow = 2;
			dc.Detail.Add(new DetailConfig { ColumnNo = 1, ColumnDbField = "SEQ_NO", ColumnHeader = "SEQ_NO" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 2, ColumnDbField = "PART_NO", ColumnHeader = "PART_NO" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 3, ColumnDbField = "PART_NAME", ColumnHeader = "PART_NAME" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 4, ColumnDbField = "PROD_MONTH", ColumnHeader = "PROD_MONTH" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 5, ColumnDbField = "PLANT_CD", ColumnHeader = "PLANT_CD" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 6, ColumnDbField = "SOURCE_TYPE", ColumnHeader = "SOURCE_TYPE" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 7, ColumnDbField = "PROD_PURPOSE_CD", ColumnHeader = "PROD_PURPOSE_CD" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 8, ColumnDbField = "SLOC_CD", ColumnHeader = "SLOC_CD" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 9, ColumnDbField = "TOTAL_ORDER", ColumnHeader = "TOTAL_ORDER" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 10, ColumnDbField = "TOTAL_QUANTITY", ColumnHeader = "TOTAL_QUANTITY" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 11, ColumnDbField = "D1", ColumnHeader = "D1" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 12, ColumnDbField = "D2", ColumnHeader = "D2" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 13, ColumnDbField = "D3", ColumnHeader = "D3" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 14, ColumnDbField = "D4", ColumnHeader = "D4" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 15, ColumnDbField = "D5", ColumnHeader = "D5" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 16, ColumnDbField = "D6", ColumnHeader = "D6" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 17, ColumnDbField = "D7", ColumnHeader = "D7" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 18, ColumnDbField = "D8", ColumnHeader = "D8" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 19, ColumnDbField = "D9", ColumnHeader = "D9" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 20, ColumnDbField = "D10", ColumnHeader = "D10" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 21, ColumnDbField = "D11", ColumnHeader = "D11" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 22, ColumnDbField = "D12", ColumnHeader = "D12" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 23, ColumnDbField = "D13", ColumnHeader = "D13" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 24, ColumnDbField = "D14", ColumnHeader = "D14" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 25, ColumnDbField = "D15", ColumnHeader = "D15" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 26, ColumnDbField = "D16", ColumnHeader = "D16" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 27, ColumnDbField = "D17", ColumnHeader = "D17" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 28, ColumnDbField = "D18", ColumnHeader = "D18" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 29, ColumnDbField = "D19", ColumnHeader = "D19" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 30, ColumnDbField = "D20", ColumnHeader = "D20" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 31, ColumnDbField = "D21", ColumnHeader = "D21" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 32, ColumnDbField = "D22", ColumnHeader = "D22" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 33, ColumnDbField = "D23", ColumnHeader = "D23" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 34, ColumnDbField = "D24", ColumnHeader = "D24" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 35, ColumnDbField = "D25", ColumnHeader = "D25" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 36, ColumnDbField = "D26", ColumnHeader = "D26" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 37, ColumnDbField = "D27", ColumnHeader = "D27" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 38, ColumnDbField = "D28", ColumnHeader = "D28" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 39, ColumnDbField = "D29", ColumnHeader = "D29" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 40, ColumnDbField = "D30", ColumnHeader = "D30" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 41, ColumnDbField = "D31", ColumnHeader = "D31" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 42, ColumnDbField = "CREATED_BY", ColumnHeader = "CREATED_BY" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 43, ColumnDbField = "CREATED_DT_STR", ColumnHeader = "CREATED_DT" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 44, ColumnDbField = "CHANGED_BY", ColumnHeader = "CHANGED_BY" });
			dc.Detail.Add(new DetailConfig { ColumnNo = 45, ColumnDbField = "CHANGED_DT_STR", ColumnHeader = "CHANGED_DT" });
		}

		[HttpPost]
		[ValidateJsonAntiForgeryToken]
		[ValidateExtraPayload]
		[SanitizeInput]
		public ActionResult Search(ProductionScheduleSearch param)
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
					IList<ProductionSchedule> Result = new List<ProductionSchedule>();
					ViewData["Data"] = Result;
					ViewData["Paging"] = new PagingModel(0, page, pageSize);
					return PartialView("_ProductionScheduleGrid");
				}
				else
				{
					List<ProductionSchedule> data = ProductionScheduleRepository.Instance.Search(param, (((page - 1) * pageSize) + 1), (page * pageSize)).ToList();

					ViewData["Data"] = data;
					int count = ProductionScheduleRepository.Instance.Count(param);
					ViewData["Paging"] = new PagingModel(count, page, pageSize);

					ViewData["CommonDate"] = Constant.FormatDate;
					ViewData["CommonDateTime"] = Constant.FormatDateTime;

					return PartialView("_ProductionScheduleGrid");
				}
			}
			else
			{
				return ShowErrorMessages();

			}
		}

		public ActionResult Clear()
		{
			return View("~/Views/NQC/ProductionSchedule/ProductionSchedule.cshtml");
		}

		public ActionResult Download(ProductionScheduleSearch param)
		{

			try
			{
				User currentUser = Lookup.Get<User>();
				string UserName = currentUser.Username;
				string Company = currentUser.Company.Id;

				StreamingXlsxDownloadProcessor download = new StreamingXlsxDownloadProcessor(dc);
				dynamic args = new
				{
					param.PROD_MONTH,
					param.PLANT_CD
				};
				IWorkbook wb = download.Download("Download/NQC/ProductionSchedule/ProductionSchedule.xlsx", "NQC/ProductionSchedule/Search", true, args);
				return CreateResponse(wb, string.Format("ProductionSchedule_{0:yyyyMMddHHmmss}.xlsx", DateTime.Now));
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
	}
}