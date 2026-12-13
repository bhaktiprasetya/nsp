using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NSPBatch.NQCChildPartUpload;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;

namespace NSPBatch.NQCChildPartUpload
{
	class NQCChildPartUploadMain : CSTDBaseReport
	{
		private static readonly ILog log = LogManager.GetLogger(typeof(NQCChildPartUploadMain));
		public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
		{
			SqlConnection con = null;

			Dictionary<String, Object> result = new Dictionary<string, object>();

			String reportBatchName = "NQC Child Part Upload";
			String processSts = "";
			String typeUpload = "";

			try
			{
				con = CSTDDBUtil.GetNonPooledConnection;
				con.Open();
				CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "Start log", userId);

				string filePath = reportParameters[3];
				Console.WriteLine($"File path: {filePath}");
				Console.WriteLine($"File exists: {File.Exists(filePath)}");

				CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Check header file" }, "Check header file", userId);
				Console.WriteLine("Check header file");
				using (FileStream fs = File.Open(filePath, FileMode.Open, FileAccess.Read))
				{
					IWorkbook workbook = new XSSFWorkbook(fs);
					ISheet sheet = workbook.GetSheetAt(0);

					IRow row = sheet.GetRow(1);
					if (row != null)
					{
						if (row.LastCellNum != 41)
						{
							Console.WriteLine("Wrong Template");
							processSts = "1";
							CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Wrong Template" }, "Invalid Header", userId);
							CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);
							if (con != null)
							{
								CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
								con.Close();
							}
							return result;
						}
					}
				}

				using (FileStream fs = File.Open(filePath, FileMode.Open))
				{
					CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Insert data into temp" }, "Insert data into table temp", userId);
					using (SqlCommand cmdCleanup = con.CreateCommand())
					{
						cmdCleanup.CommandText = "DELETE FROM TB_T_CHILD_UPLOAD";
						int rowsDeleted = cmdCleanup.ExecuteNonQuery();
					}

					try
					{
						Console.WriteLine("Start proses Upload...");
						XSSFWorkbook xssfworkbook;
						try
						{
							xssfworkbook = new XSSFWorkbook(fs);
							ISheet sheet = xssfworkbook.GetSheetAt(0);

							DataTable data = new DataTable();
							data.Columns.Add("PROCESS_ID");
							data.Columns.Add("SEQ_NO");
							data.Columns.Add("SYSTEM");
							data.Columns.Add("PART_NO");
							data.Columns.Add("PART_NAME");
							data.Columns.Add("R_PLANT_CD");
							data.Columns.Add("SOURCE_CD");
							data.Columns.Add("PACK_MONTH");
							data.Columns.Add("N_VOLUME");
							for(var i = 1; i <= 31; i++)
							{
								data.Columns.Add("D" + i.ToString());
							}
							data.Columns.Add("CREATED_DT");
							data.Columns.Add("CREATED_BY");
							data.Columns.Add("CHANGED_DT");
							data.Columns.Add("CHANGED_BY");

							IRow crH = sheet.GetRow(0);
							typeUpload = !string.IsNullOrEmpty(crH.GetCell(1)?.ToString()) ? crH.GetCell(1).ToString() : null;
							if (string.IsNullOrEmpty(typeUpload))
							{
								processSts = "1";
								CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Upload Mode is Required" }, "Upload Mode", userId);
								CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);
								if (con != null)
								{
									CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
									con.Close();
								}
								return result;
							}

							IRow rowH = sheet.GetRow(1);
							for (int row = 3; row <= sheet.LastRowNum; row++)
							{
								IRow currentRow = sheet.GetRow(row);
								try
								{
									if (currentRow != null)
									{
										var hasData = false;
										for (var cellIndex = 0; cellIndex <= 37; cellIndex++)
										{
											if (!string.IsNullOrWhiteSpace(currentRow.GetCell(cellIndex)?.ToString()))
											{
												hasData = true;
												break;
											}
										}
										if (hasData)
										{
											try
											{
												DataRow dataRow = data.NewRow();
												dataRow["PROCESS_ID"] = processId;
												dataRow["SEQ_NO"] = row;
												dataRow["SYSTEM"] = !string.IsNullOrEmpty(currentRow.GetCell(0)?.ToString()) ? currentRow.GetCell(0).ToString() : null;
												dataRow["PART_NO"] = !string.IsNullOrEmpty(currentRow.GetCell(1)?.ToString()) ? currentRow.GetCell(1).ToString() : null;
												dataRow["PART_NAME"] = !string.IsNullOrEmpty(currentRow.GetCell(2)?.ToString()) ? currentRow.GetCell(2).ToString() : null;
												dataRow["R_PLANT_CD"] = !string.IsNullOrEmpty(currentRow.GetCell(3)?.ToString()) ? currentRow.GetCell(3).ToString() : null;
												dataRow["SOURCE_CD"] = !string.IsNullOrEmpty(currentRow.GetCell(4)?.ToString()) ? currentRow.GetCell(4).ToString() : null;
												dataRow["PACK_MONTH"] = !string.IsNullOrEmpty(currentRow.GetCell(5)?.ToString()) ? currentRow.GetCell(5).ToString() : null;
												var n_vol = !string.IsNullOrEmpty(currentRow.GetCell(6)?.ToString()) ? currentRow.GetCell(6).ToString() : null;
												dataRow["N_VOLUME"] = int.Parse(n_vol);
												var lastCol = 6;
												for (var i = 1; i <= 31; i++)
												{
													var day_qty = !string.IsNullOrEmpty(currentRow.GetCell(lastCol + i)?.ToString()) ? currentRow.GetCell(lastCol + i).ToString() : null;
													dataRow["D" + i.ToString()] = int.Parse(day_qty);
												}
												dataRow["CREATED_BY"] = userId;
												dataRow["CREATED_DT"] = DateTime.Now;
												dataRow["CHANGED_BY"] = null;
												dataRow["CHANGED_DT"] = null;

												data.Rows.Add(dataRow);
											}
											catch (Exception e)
											{
												Console.WriteLine($"Error Invalid Row Excel File: {e.Message.ToString()}");
												processSts = "2";
												CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { e.Message.ToString() }, "Invalid Get Row", userId);
												CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);
												if (con != null)
												{
													CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
													con.Close();
												}
												return result;
											}
										}
									}
								}
								catch { }
							}

							using (var connection = CSTDDBUtil.GetNonPooledConnection)
							{
								connection.Open();
								CSTDDBUtil.ExecuteBulkInsert(data, connection, "TB_T_CHILD_UPLOAD");
							}
						}
						catch (Exception e)
						{
							Console.WriteLine($"Error Invalid Excel File: {e.Message.ToString()}");
							processSts = "2";
							CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { e.Message.ToString() }, "Invalid Get Excel", userId);
							CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);
							if (con != null)
							{
								CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
								con.Close();
							}
							return result;
						}
						Console.WriteLine("Proses upload selesai");
					}
					catch (Exception uploadEx)
					{
						Console.WriteLine($"Error saat upload: {uploadEx.Message}");
						if (uploadEx.InnerException != null)
						{
							Console.WriteLine($"Detail error: {uploadEx.InnerException.Message}");
						}

						processSts = "2";
						CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { uploadEx.Message.ToString() }, "Error Upload", userId);
						CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);
						if (con != null)
						{
							CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
							con.Close();
						}
						return result;
					}

					string isResult = "";
					using (SqlCommand cmdCheck = con.CreateCommand())
					{
						cmdCheck.CommandText = "sp_NQCChildPart_Upload";
						cmdCheck.CommandType = CommandType.StoredProcedure;

						cmdCheck.Parameters.AddWithValue("@PID", processId);
						cmdCheck.Parameters.AddWithValue("@USERID", userId);
						cmdCheck.Parameters.AddWithValue("@TypeUpload", typeUpload);

						using (SqlDataReader reader = cmdCheck.ExecuteReader())
						{
							while (reader.Read())
							{
								isResult = reader["Result"].ToString();
							}
						}
					}

					if (isResult == "Success")
					{
						processSts = "0";
					}
					else
					{
						processSts = "1";
					}
				}

				//CSTDDBLogUtil.CreateLogDetail(con, processId, "MCSTSTD039I", new String[] { reportBatchName }, "End Log", userId);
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
