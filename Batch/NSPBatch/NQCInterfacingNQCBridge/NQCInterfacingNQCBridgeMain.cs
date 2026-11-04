using Common.STD.Base;
using Common.STD.Util;
using Dapper;
using IBatisNet.Common.Logging;
using IBatisNet.DataMapper.Configuration.Sql;
using Microsoft.Office.Interop.Excel;
using NPOI.SS.Formula.Functions;
using NSPBatch.NQCInterfacingNQCBridge;
using NSPBatch.StockInquiry;
using OfficeOpenXml;
using Report.Util;
using System;
using System.Collections.Generic;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.NQCInterfacingNQCBridge
{
	class NQCInterfacingNQCBridgeMain : CSTDBaseReport
	{
		private static readonly ILog log = LogManager.GetLogger(typeof(NQCInterfacingNQCBridgeMain));
		public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
		{
			SqlConnection con = null;

			Dictionary<String, Object> result = new Dictionary<string, object>();

			String reportBatchName = "NQC Interfacing to NQC Bridge";
			String processSts = "";
			try
			{
				con = CSTDDBUtil.GetNonPooledConnection;
				con.Open();
				CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "Start log", userId);

				string fn = $"{reportBatchName.Replace(" ", "_")}_{DateTime.Now:yyyyMMddhhmmss}.xlsx";
				string prodMonth = reportParameters[3];
				Console.WriteLine($"Parameter: {prodMonth}");

				var p = new DynamicParameters();
				p.Add("@PROD_MONTH", prodMonth);
				p.Add("@PROCESS_ID", processId);
				p.Add("@USERID", userId);
				//var data = con.Query<dynamic>("sp_NQCInterfacing_NQCBridge", p).ToList();
				var data = con.Query<dynamic>("sp_NQCInterfacing_NQCBridge '" + prodMonth + "', '" + processId + "', '" + userId + "'", null).ToList();
				var isResult = data[0].Result;
				Console.WriteLine($"Result SP: {isResult}");
				if (isResult == "Success")
				{
					processSts = "0";
					CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Create file excel" }, "Create file excel", userId);

					string pathDownload = "";
					string ftpServer = "";
					string ftpUser = "";
					string ftpPass = "";
					string pathReceiveFtp = "";
					string dbServerHub = "";
					string dbUserHub = "";
					string dbPassHub = "";
					string dbNameHub = "";
					var config = con.Query<dynamic>("SELECT INTERFACE_NAME,FILE_ID,FTP,USERNAME_FTP,PASSWORD_FTP,DB_SERVER,USERNAME_DB_SERVER,PASSWORD_DB_SERVER,DB_NAME,PATH_TEMP_DB,PATH_RECEIVE_FTP FROM TB_M_INTERFACE_FILE WHERE INTERFACE_NAME = 'INTERFACING_NQC'", null).ToList();
					if (config.Count > 0)
					{
						pathDownload = config[0].PATH_TEMP_DB;
						ftpServer = config[0].FTP;
						ftpUser = config[0].USERNAME_FTP;
						ftpPass = config[0].PASSWORD_FTP;
						pathReceiveFtp = config[0].PATH_RECEIVE_FTP;
						dbServerHub = config[0].DB_SERVER;
						dbUserHub = config[0].USERNAME_DB_SERVER;
						dbPassHub = config[0].PASSWORD_DB_SERVER;
						dbNameHub = config[0].DB_NAME;
					}

					string FullPath = System.IO.Path.Combine(pathDownload, fn);
					ExcelPackage.License.SetNonCommercialOrganization("NSPBatch");
					using (ExcelPackage pck = new ExcelPackage())
					{
						ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");

						var headerColumns = new string[] { "Data ID","Nqc Cd","Record Cd","User Cd","Car Family Cd","Ss No","Basic","Pno","Part Sfx","Source Cd","Matching Key Dock","Prod Routing","Final Routing","Routing Attribute","Id Line","Hikiate Id Line","Dst","Parts Ord Condition","Shipping Parts Flag","Ownership Company","Representative Pno Flag","Off Option Cd","Prod Plan Type","Nqc Company Cd","Ied Flag","Unit Sts Cd","Unit Line Cd","Free Area Dummy","Daily Qty Start Dt","Daily Qty Range","Sign 01","Qty Day  Day  01","Sign 02","Qty Day  02","Sign 03","Qty Day  03","Sign 04","Qty Day  04","Sign 05","Qty Day  05","Sign 06","Qty Day  06","Sign 07","Qty Day  07","Sign 08","Qty Day  08","Sign 09","Qty Day  09","Sign 10","Qty Day  10","Sign 11","Qty Day  11","Sign 12","Qty Day  12","Sign 13","Qty Day  13","Sign 14","Qty Day  14","Sign 15","Qty Day  15","Sign 16","Qty Day  16","Sign 17","Qty Day  17","Sign 18","Qty Day  18","Sign 19","Qty Day  19","Sign 20","Qty Day  20","Sign 21","Qty Day  21","Sign 22","Qty Day  22","Sign 23","Qty Day  23","Sign 24","Qty Day  24","Sign 25","Qty Day  25","Sign 26","Qty Day  26","Sign 27","Qty Day  27","Sign 28","Qty Day  28","Sign 29","Qty Day  29","Sign 30","Qty Day  30","Sign 31","Qty Day  31","Cycle Flag","Ttl Qty Day  Start Dt","Ttl Qty Day  Range","Sign M1","Qty Day  M1","Sign M2","Qty Day  M2","Sign M3","Qty Day  M3","Packing Plant Cd","Integrated Car Family Cd","Dummy","Termination Cd","Usage Cd","Filtered Cd","Dock Cd Assgnmt Flag","Version","Created By","Created Date","Changed By","Changed Date" };
						for (int col = 0; col < headerColumns.Count(); col++)
						{
							ws.Cells[1, col + 1].Value = headerColumns[col];
						}

						var row = 0;
						foreach (var r in data)
						{
							ws.Cells[row + 2, 1].Value = r.DATA_ID;
							ws.Cells[row + 2, 2].Value = r.NQC_CD;
							ws.Cells[row + 2, 3].Value = r.RECORD_CD;
							ws.Cells[row + 2, 4].Value = r.USER_CD;
							ws.Cells[row + 2, 5].Value = r.CAR_FAMILY_CD;
							ws.Cells[row + 2, 6].Value = r.SS_NO;
							ws.Cells[row + 2, 7].Value = r.BASIC;
							ws.Cells[row + 2, 8].Value = r.PNO;
							ws.Cells[row + 2, 9].Value = r.PART_SFX;
							ws.Cells[row + 2, 10].Value = r.SOURCE_CD;
							ws.Cells[row + 2, 11].Value = r.MATCHING_KEY_DOCK;
							ws.Cells[row + 2, 12].Value = r.PROD_ROUTING;
							ws.Cells[row + 2, 13].Value = r.FINAL_ROUTING;
							ws.Cells[row + 2, 14].Value = r.ROUTING_ATTRIBUTE;
							ws.Cells[row + 2, 15].Value = r.ID_LINE;
							ws.Cells[row + 2, 16].Value = r.HIKIATE_ID_LINE;
							ws.Cells[row + 2, 17].Value = r.DST;
							ws.Cells[row + 2, 18].Value = r.PARTS_ORD_CONDITION;
							ws.Cells[row + 2, 19].Value = r.SHIPPING_PARTS_FLAG;
							ws.Cells[row + 2, 20].Value = r.OWNERSHIP_COMPANY;
							ws.Cells[row + 2, 21].Value = r.REPRESENTATIVE_PNO_FLAG;
							ws.Cells[row + 2, 22].Value = r.OFF_OPTION_CD;
							ws.Cells[row + 2, 23].Value = r.PROD_PLAN_TYPE;
							ws.Cells[row + 2, 24].Value = r.NQC_COMPANY_CD;
							ws.Cells[row + 2, 25].Value = r.IED_FLAG;
							ws.Cells[row + 2, 26].Value = r.UNIT_STS_CD;
							ws.Cells[row + 2, 27].Value = r.UNIT_LINE_CD;
							ws.Cells[row + 2, 28].Value = r.FREE_AREA_DUMMY;
							ws.Cells[row + 2, 29].Value = r.DAILY_QTY_START_DT;
							ws.Cells[row + 2, 30].Value = r.DAILY_QTY_RANGE;
							ws.Cells[row + 2, 31].Value = r.SIGN_01;
							ws.Cells[row + 2, 32].Value = r.QTY_DAY_01;
							ws.Cells[row + 2, 33].Value = r.SIGN_02;
							ws.Cells[row + 2, 34].Value = r.QTY_DAY_02;
							ws.Cells[row + 2, 35].Value = r.SIGN_03;
							ws.Cells[row + 2, 36].Value = r.QTY_DAY_03;
							ws.Cells[row + 2, 37].Value = r.SIGN_04;
							ws.Cells[row + 2, 38].Value = r.QTY_DAY_04;
							ws.Cells[row + 2, 39].Value = r.SIGN_05;
							ws.Cells[row + 2, 40].Value = r.QTY_DAY_05;
							ws.Cells[row + 2, 41].Value = r.SIGN_06;
							ws.Cells[row + 2, 42].Value = r.QTY_DAY_06;
							ws.Cells[row + 2, 43].Value = r.SIGN_07;
							ws.Cells[row + 2, 44].Value = r.QTY_DAY_07;
							ws.Cells[row + 2, 45].Value = r.SIGN_08;
							ws.Cells[row + 2, 46].Value = r.QTY_DAY_08;
							ws.Cells[row + 2, 47].Value = r.SIGN_09;
							ws.Cells[row + 2, 48].Value = r.QTY_DAY_09;
							ws.Cells[row + 2, 49].Value = r.SIGN_10;
							ws.Cells[row + 2, 50].Value = r.QTY_DAY_10;
							ws.Cells[row + 2, 51].Value = r.SIGN_11;
							ws.Cells[row + 2, 52].Value = r.QTY_DAY_11;
							ws.Cells[row + 2, 53].Value = r.SIGN_12;
							ws.Cells[row + 2, 54].Value = r.QTY_DAY_12;
							ws.Cells[row + 2, 55].Value = r.SIGN_13;
							ws.Cells[row + 2, 56].Value = r.QTY_DAY_13;
							ws.Cells[row + 2, 57].Value = r.SIGN_14;
							ws.Cells[row + 2, 58].Value = r.QTY_DAY_14;
							ws.Cells[row + 2, 59].Value = r.SIGN_15;
							ws.Cells[row + 2, 60].Value = r.QTY_DAY_15;
							ws.Cells[row + 2, 61].Value = r.SIGN_16;
							ws.Cells[row + 2, 62].Value = r.QTY_DAY_16;
							ws.Cells[row + 2, 63].Value = r.SIGN_17;
							ws.Cells[row + 2, 64].Value = r.QTY_DAY_17;
							ws.Cells[row + 2, 65].Value = r.SIGN_18;
							ws.Cells[row + 2, 66].Value = r.QTY_DAY_18;
							ws.Cells[row + 2, 67].Value = r.SIGN_19;
							ws.Cells[row + 2, 68].Value = r.QTY_DAY_19;
							ws.Cells[row + 2, 69].Value = r.SIGN_20;
							ws.Cells[row + 2, 70].Value = r.QTY_DAY_20;
							ws.Cells[row + 2, 71].Value = r.SIGN_21;
							ws.Cells[row + 2, 72].Value = r.QTY_DAY_21;
							ws.Cells[row + 2, 73].Value = r.SIGN_22;
							ws.Cells[row + 2, 74].Value = r.QTY_DAY_22;
							ws.Cells[row + 2, 75].Value = r.SIGN_23;
							ws.Cells[row + 2, 76].Value = r.QTY_DAY_23;
							ws.Cells[row + 2, 77].Value = r.SIGN_24;
							ws.Cells[row + 2, 78].Value = r.QTY_DAY_24;
							ws.Cells[row + 2, 79].Value = r.SIGN_25;
							ws.Cells[row + 2, 80].Value = r.QTY_DAY_25;
							ws.Cells[row + 2, 81].Value = r.SIGN_26;
							ws.Cells[row + 2, 82].Value = r.QTY_DAY_26;
							ws.Cells[row + 2, 83].Value = r.SIGN_27;
							ws.Cells[row + 2, 84].Value = r.QTY_DAY_27;
							ws.Cells[row + 2, 85].Value = r.SIGN_28;
							ws.Cells[row + 2, 86].Value = r.QTY_DAY_28;
							ws.Cells[row + 2, 87].Value = r.SIGN_29;
							ws.Cells[row + 2, 88].Value = r.QTY_DAY_29;
							ws.Cells[row + 2, 89].Value = r.SIGN_30;
							ws.Cells[row + 2, 90].Value = r.QTY_DAY_30;
							ws.Cells[row + 2, 91].Value = r.SIGN_31;
							ws.Cells[row + 2, 92].Value = r.QTY_DAY_31;
							ws.Cells[row + 2, 93].Value = r.CYCLE_FLAG;
							ws.Cells[row + 2, 94].Value = r.TTL_QTY_DAY_START_DT;
							ws.Cells[row + 2, 95].Value = r.TTL_QTY_DAY_RANGE;
							ws.Cells[row + 2, 96].Value = r.SIGN_M1;
							ws.Cells[row + 2, 97].Value = r.QTY_DAY_M1;
							ws.Cells[row + 2, 98].Value = r.SIGN_M2;
							ws.Cells[row + 2, 99].Value = r.QTY_DAY_M2;
							ws.Cells[row + 2, 100].Value = r.SIGN_M3;
							ws.Cells[row + 2, 101].Value = r.QTY_DAY_M3;
							ws.Cells[row + 2, 102].Value = r.PACKING_PLANT_CD;
							ws.Cells[row + 2, 103].Value = r.INTEGRATED_CAR_FAMILY_CD;
							ws.Cells[row + 2, 104].Value = r.DUMMY;
							ws.Cells[row + 2, 105].Value = r.TERMINATION_CD;
							ws.Cells[row + 2, 106].Value = r.USAGE_CD;
							ws.Cells[row + 2, 107].Value = r.FILTERED_CD;
							ws.Cells[row + 2, 108].Value = r.DOCK_CD_ASSGNMT_FLAG;
							ws.Cells[row + 2, 109].Value = r.VERSION;
							ws.Cells[row + 2, 110].Value = r.CREATED_BY;
							ws.Cells[row + 2, 111].Value = Convert.ToDateTime(r.CREATED_DT).ToString("dd/MM/yyyy hh:mm:ss");
							ws.Cells[row + 2, 112].Value = r.CHANGED_BY;
							ws.Cells[row + 2, 113].Value = (r.CHANGED_DT != null) ? Convert.ToDateTime(r.CHANGED_DT).ToString("dd/MM/yyyy hh:mm:ss") : "";

							row++;
						}

						// AutoFit columns
						ws.Cells[ws.Dimension.Address].AutoFitColumns();

						// Save the Excel file
						FileInfo fi = new FileInfo(FullPath);
						pck.SaveAs(fi);
					}

					if (File.Exists(FullPath))
					{
						CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Send File excel to APP Server Datahub" }, "Send File excel to APP Server Datahub", userId);
						try
						{
							ftp ftp = new ftp(ftpServer, ftpUser, ftpPass);
							ftp.upload(pathReceiveFtp + "/" + fn, FullPath);

							var conStringHub = "Server=" + dbServerHub + ";Database=" + dbNameHub + ";User ID=" + dbUserHub + ";Password=" + dbPassHub + ";";
							//Console.WriteLine($"DATAHUB : {conStringHub}");
							using (SqlConnection conHub = new SqlConnection(conStringHub))
							{
								conHub.Open();

								var pLog = new DynamicParameters();
								pLog.Add("@USER_ID", userId);
								var insertLogH = @"DECLARE @PROCESS_ID BIGINT;
								INSERT INTO [nqc].TB_R_LOG_H (FUNCTION_ID,MODULE_ID,START_DT,END_DT,PROCESS_STS,USER_ID,READ_FLAG,REMARK)
								VALUES ('NQCUpload','NQC001',GETDATE(),GETDATE(),4,@USER_ID,'','');
								SET @PROCESS_ID = @@IDENTITY;
								SELECT @PROCESS_ID PID;";
								var logH = conHub.Query<dynamic>(insertLogH, pLog).ToList();
								var pId = logH[0].PID;

								var par1 = prodMonth.Substring(6, 2) + "." + prodMonth.Substring(4, 2) + "." + prodMonth.Substring(0, 4);
								var paramHub = "NQCUpload#:#" + userId + "#:#" + pId + "#:#" + par1 + "#:#2";
								var pHub = new DynamicParameters();
								pHub.Add("@QUEUE_NO", pId);
								pHub.Add("@PROJECT_CODE", "NQC");
								pHub.Add("@BATCH_ID", "NQCUpload");
								pHub.Add("@REQUEST_ID", "SendNQC");
								pHub.Add("@REQUEST_DATE", DateTime.Now);
								pHub.Add("@REQUEST_BY", userId);
								pHub.Add("@SUPPORT_ID", null);
								pHub.Add("@PARAMETER", paramHub);
								conHub.Execute("INSERT INTO nqc.TB_R_BATCH_QUEUE (QUEUE_NO,PROJECT_CODE,BATCH_ID,REQUEST_ID,REQUEST_DATE,REQUEST_BY,SUPPORT_ID,PARAMETER) VALUES (@QUEUE_NO,@PROJECT_CODE,@BATCH_ID,@REQUEST_ID,@REQUEST_DATE,@REQUEST_BY,@SUPPORT_ID,@PARAMETER)", pHub);
							}
						}
						catch (WebException ex)
						{
							string errorMessage = ((FtpWebResponse)ex.Response).StatusDescription;
							CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { errorMessage }, "", userId);
							processSts = "2";
						}
					}
				}
				else
				{
					processSts = "1";
				}

				CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);
			}
			catch (Exception e)
			{
				log.Error("", e);
				processSts = "2";
				Console.WriteLine($"Error detail: {e.Message}");
				if (e.InnerException != null)
				{
					Console.WriteLine($"Inner error: {e.InnerException.Message}");
				}
				CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { e.Message }, "", userId);
			}
			finally
			{
				if (con != null)
				{
					CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
					con.Close();
				}
			}
			return result;
		}
	}
}
