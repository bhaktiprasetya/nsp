using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NSPBatch.NQCCalculation
{
	class NQCCalculationMain : CSTDBaseReport
	{
		private static readonly ILog log = LogManager.GetLogger(typeof(NQCCalculationMain));
		public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
		{
			SqlConnection con = null;

			Dictionary<String, Object> result = new Dictionary<string, object>();

			String reportBatchName = "NQC Calculation Batch";
			String processSts = "";
			try
			{
				con = CSTDDBUtil.GetNonPooledConnection;
				con.Open();
				CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "Start log", userId);

				string param = reportParameters[3];
				string prodMonth = param.Split(';')[0];
				string system = param.Split(';')[1];
				Console.WriteLine($"Parameter : {prodMonth + " - " + system}");

				CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Get data Part List from IFAST" }, "Get data Part List from IFAST", userId);
				string parentProdPurposeCd = CSTDSystemMasterHelper.GetValue("NCS_CALCULATION", "PARENT_PROD_PURPOSE_CD");
				string parentSourceType = CSTDSystemMasterHelper.GetValue("NCS_CALCULATION", "PARENT_SOURCE_TYPE");
				string parentPlantCd = CSTDSystemMasterHelper.GetValue("NCS_CALCULATION", "PARENT_PLANT_CD");
				string sourceType = CSTDSystemMasterHelper.GetValue("NCS_CALCULATION", "SOURCE_TYPE");

				DataTable data = new DataTable();
				data.Columns.Add("MAT_NO");
				data.Columns.Add("PROD_PURPOSE_CD");
				data.Columns.Add("SOURCE_TYPE");
				data.Columns.Add("PLANT_CD");
				data.Columns.Add("SLOC_CD");
				data.Columns.Add("PARENT_MAT_NO");
				data.Columns.Add("PARENT_PROD_PURPOSE_CD");
				data.Columns.Add("PARENT_SOURCE_TYPE");
				data.Columns.Add("PARENT_PLANT_CD");
				data.Columns.Add("PART_COLOR_SFX");
				data.Columns.Add("DOCK_CD");
				data.Columns.Add("PROD_MONTH");
				data.Columns.Add("CREATED_BY");
				data.Columns.Add("CREATED_DT");
				data.Columns.Add("CHANGE_BY");
				data.Columns.Add("CHANGE_DT");

				using (var conIfast = CSTDDBUtil.GetIfastConnection)
				{
					conIfast.Open();
					using (SqlCommand cmd = conIfast.CreateCommand())
					{
						cmd.CommandText = @"SELECT A.MAT_NO, A.PROD_PURPOSE_CD, A.SOURCE_TYPE, A.PLANT_CD, A.SLOC_CD, A.PARENT_MAT_NO, A.PARENT_PROD_PURPOSE_CD, A.PARENT_SOURCE_TYPE, A.PARENT_PLANT_CD, A.PART_COLOR_SFX, A.DOCK_CD, A.PROD_MONTH
						FROM TB_M_PART_LIST A WITH (NOLOCK)
						WHERE A.PARENT_PROD_PURPOSE_CD IN (SELECT Item FROM fn_Split_String(@PARENT_PROD_PURPOSE_CD, ';'))
							AND A.PARENT_SOURCE_TYPE IN (SELECT Item FROM fn_Split_String(@PARENT_SOURCE_TYPE, ';'))
							AND A.PARENT_PLANT_CD IN (SELECT Item FROM fn_Split_String(@PARENT_PLANT_CD, ';'))
							AND A.SOURCE_TYPE IN (SELECT Item FROM fn_Split_String(@SOURCE_TYPE, ';'))
							AND A.PROD_MONTH = @PROD_MONTH";
						cmd.CommandType = CommandType.Text;
						cmd.CommandTimeout = 3600;

						cmd.Parameters.AddWithValue("@PARENT_PROD_PURPOSE_CD", parentProdPurposeCd);
						cmd.Parameters.AddWithValue("@PARENT_SOURCE_TYPE", parentSourceType);
						cmd.Parameters.AddWithValue("@PARENT_PLANT_CD", parentPlantCd);
						cmd.Parameters.AddWithValue("@SOURCE_TYPE", sourceType);
						cmd.Parameters.AddWithValue("@PROD_MONTH", prodMonth);

						using (SqlDataReader reader = cmd.ExecuteReader())
						{
							while (reader.Read())
							{
								DataRow dataRow = data.NewRow();
								dataRow["MAT_NO"] = reader["MAT_NO"].ToString();
								dataRow["PROD_PURPOSE_CD"] = reader["PROD_PURPOSE_CD"].ToString();
								dataRow["SOURCE_TYPE"] = reader["SOURCE_TYPE"].ToString();
								dataRow["PLANT_CD"] = reader["PLANT_CD"].ToString();
								dataRow["SLOC_CD"] = reader["SLOC_CD"].ToString();
								dataRow["PARENT_MAT_NO"] = reader["PARENT_MAT_NO"].ToString();
								dataRow["PARENT_PROD_PURPOSE_CD"] = reader["PARENT_PROD_PURPOSE_CD"].ToString();
								dataRow["PARENT_SOURCE_TYPE"] = reader["PARENT_SOURCE_TYPE"].ToString();
								dataRow["PARENT_PLANT_CD"] = reader["PARENT_PLANT_CD"].ToString();
								dataRow["PART_COLOR_SFX"] = reader["PART_COLOR_SFX"].ToString();
								dataRow["DOCK_CD"] = reader["DOCK_CD"].ToString();
								dataRow["PROD_MONTH"] = reader["PROD_MONTH"].ToString();
								dataRow["CREATED_BY"] = "NCS-CALC";
								dataRow["CREATED_DT"] = DateTime.Now;
								dataRow["CHANGE_BY"] = null;
								dataRow["CHANGE_DT"] = null;
								data.Rows.Add(dataRow);
							}
						}
					}
				}

				using (SqlCommand cmdCleanup = con.CreateCommand())
				{
					cmdCleanup.CommandText = "DELETE FROM TB_T_PART_LIST";
					int rowsDeleted = cmdCleanup.ExecuteNonQuery();
				}

				using (var connection = CSTDDBUtil.GetNonPooledConnection)
				{
					connection.Open();
					CSTDDBUtil.ExecuteBulkInsert(data, connection, "TB_T_PART_LIST");
				}

				string isResult = "";
				using (SqlCommand cmdCheck = con.CreateCommand())
				{
					cmdCheck.CommandText = "sp_NQC_Calculation_Batch";
					cmdCheck.CommandType = CommandType.StoredProcedure;

					cmdCheck.Parameters.AddWithValue("@PROD_MONTH", prodMonth);
					cmdCheck.Parameters.AddWithValue("@SYSTEM", system);
					cmdCheck.Parameters.AddWithValue("@PROCESS_ID", processId);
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
