using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;

namespace NSPBatch.ProductionScheduleUpload
{
	class ProductionScheduleUploadMain : CSTDBaseReport
	{
		private static readonly ILog log = LogManager.GetLogger(typeof(ProductionScheduleUploadMain));
		public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
		{
			SqlConnection con = null;

			Dictionary<String, Object> result = new Dictionary<string, object>();

			String reportBatchName = "Production Schedule Upload";
			String processSts = "";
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
						if (row.LastCellNum != 40)
						{
							Console.WriteLine("Wrong Template");
							processSts = "1";
							CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Please fill in the header based on template only up to column AN." }, "Invalid Header", userId);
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
						cmdCleanup.CommandText = "DELETE FROM TB_T_PROD_SCHEDULE";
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
							data.Columns.Add("PART_NO");
							data.Columns.Add("PART_NAME");
							data.Columns.Add("PROD_MONTH");
							data.Columns.Add("PLANT_CD");
							data.Columns.Add("SOURCE_TYPE");
							data.Columns.Add("PROD_PURPOSE_CD");
							data.Columns.Add("SLOC_CD");
							data.Columns.Add("TOTAL_ORDER");
							data.Columns.Add("TOTAL_QUANTITY");
							data.Columns.Add("DAY");
							data.Columns.Add("QUANTITY_DAY");
							data.Columns.Add("CREATED_DT");
							data.Columns.Add("CREATED_BY");
							data.Columns.Add("CHANGED_DT");
							data.Columns.Add("CHANGED_BY");

							IRow rowH = sheet.GetRow(1);
							for (int row = 2; row <= sheet.LastRowNum; row++)
							{
								IRow currentRow = sheet.GetRow(row);
								try
								{
									if (currentRow != null)
									{
										var hasData = false;
										for (var cellIndex = 0; cellIndex <= 39; cellIndex++)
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
												DateTime start = DateTime.MinValue;
												DateTime end = DateTime.MinValue;
												var hasStartDate = false;
												for (var dateColumn = 9; dateColumn <= 39; dateColumn++)
												{
													DateTime headerDate;
													if (TryGetDateValue(rowH.GetCell(dateColumn), out headerDate))
													{
														if (!hasStartDate)
														{
															start = headerDate.Date;
															hasStartDate = true;
														}
														end = headerDate.Date;
													}
												}
												if (!hasStartDate)
												{
													throw new InvalidDataException("No valid date was found in the schedule date headers.");
												}

												while (start <= end)
												{
													DataRow dataRow = data.NewRow();
													dataRow["PROCESS_ID"] = processId;
													dataRow["SEQ_NO"] = row.ToString();
													dataRow["PART_NO"] = !string.IsNullOrEmpty(currentRow.GetCell(0)?.ToString()) ? currentRow.GetCell(0).ToString() : null;
													dataRow["PART_NAME"] = !string.IsNullOrEmpty(currentRow.GetCell(1)?.ToString()) ? currentRow.GetCell(1).ToString() : null;
													dataRow["PROD_MONTH"] = !string.IsNullOrEmpty(currentRow.GetCell(2)?.ToString()) ? currentRow.GetCell(2).ToString() : null;
													dataRow["PLANT_CD"] = !string.IsNullOrEmpty(currentRow.GetCell(3)?.ToString()) ? currentRow.GetCell(3).ToString() : null;
													dataRow["SOURCE_TYPE"] = !string.IsNullOrEmpty(currentRow.GetCell(4)?.ToString()) ? currentRow.GetCell(4).ToString() : null;
													dataRow["PROD_PURPOSE_CD"] = !string.IsNullOrEmpty(currentRow.GetCell(5)?.ToString()) ? currentRow.GetCell(5).ToString() : null;
													dataRow["SLOC_CD"] = !string.IsNullOrEmpty(currentRow.GetCell(6)?.ToString()) ? currentRow.GetCell(6).ToString() : null;
													dataRow["TOTAL_ORDER"] = !string.IsNullOrEmpty(currentRow.GetCell(7)?.ToString()) ? currentRow.GetCell(7).ToString() : null;
													dataRow["TOTAL_QUANTITY"] = !string.IsNullOrEmpty(currentRow.GetCell(8)?.ToString()) ? currentRow.GetCell(8).ToString() : null;
													dataRow["DAY"] = start.ToString("yyyy-MM-dd");
													var qtyDay = "0";
													for (var r = 9; r <= 39; r++)
													{
														DateTime dayHeader;
														if (TryGetDateValue(rowH.GetCell(r), out dayHeader))
														{
															if (start.Date == dayHeader.Date)
															{
																qtyDay = !string.IsNullOrEmpty(currentRow.GetCell(r)?.ToString()) ? currentRow.GetCell(r).ToString() : "0";
																break;
															}
														}
													}
													dataRow["QUANTITY_DAY"] = qtyDay;
													dataRow["CREATED_BY"] = userId;
													dataRow["CREATED_DT"] = DateTime.Now;
													dataRow["CHANGED_BY"] = null;
													dataRow["CHANGED_DT"] = null;

													start = start.AddDays(1);
													data.Rows.Add(dataRow);
												}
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
								CSTDDBUtil.ExecuteBulkInsert(data, connection, "TB_T_PROD_SCHEDULE");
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
						cmdCheck.CommandText = "sp_ProductionSchedule_Upload";
						cmdCheck.CommandType = CommandType.StoredProcedure;

						cmdCheck.Parameters.AddWithValue("@PID", processId);
						cmdCheck.Parameters.AddWithValue("@USERID", userId);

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

		private static bool TryGetDateValue(ICell cell, out DateTime date)
		{
			date = DateTime.MinValue;
			if (cell == null)
			{
				return false;
			}

			var cellType = cell.CellType;
			if (cellType == CellType.Formula)
			{
				cellType = cell.CachedFormulaResultType;
			}

			if (cellType == CellType.Numeric)
			{
				date = DateUtil.GetJavaDate(cell.NumericCellValue).Date;
				return true;
			}

			var text = cell.ToString();
			return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
				|| DateTime.TryParse(text, out date);
		}
	}
}
