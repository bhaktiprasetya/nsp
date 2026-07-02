using Common.STD.Base;
using Common.STD.Util;
using IBatisNet.Common;
using IBatisNet.Common.Logging;
using IBatisNet.DataMapper;
using IBatisNet.DataMapper.Configuration.Statements;
using Microsoft.VisualBasic.Logging;
using NPOI.POIFS.Crypt.Dsig;
using NSPBatch.Common.Upload;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.YellowLineCYStockCalculation
{
    class YellowLineCYStockCalculationMain : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(YellowLineCYStockCalculationMain));
        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {
            SqlConnection con = null;

            SqlConnection spexcon = null;
            SqlConnection ifastcon = null;

            Dictionary<String, Object> result = new Dictionary<string, object>();

            String reportBatchName = "Yellow Line and CY Stock Calculation batch";
            String processSts = "";
            bool isError = false;
            try
            {
                con = CSTDDBUtil.GetNonPooledConnection;
                con.Open();

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { reportBatchName }, "Start log", userId);

                string paramfull = reportParameters[3];
                string company = reportParameters[4];

                string IntakPeriod = paramfull.Split(';')[0].ToString();

                if (company == "1000")
                    company = null;

                YellowLineCYStockCalculationDTO dto = new YellowLineCYStockCalculationDTO();

                #region datatable
                DataTable dtOra1 = new DataTable();

                dtOra1.Columns.Add("PROCESS_ID", typeof(long));
                dtOra1.Columns.Add("SEQ_NO", typeof(int));
                dtOra1.Columns.Add("PART_NO", typeof(string));
                dtOra1.Columns.Add("MEASUREMENT_UPDATE_DT", typeof(DateTime));
                dtOra1.Columns.Add("SHIPPING_DT", typeof(DateTime));
                dtOra1.Columns.Add("PICKING_CYCLE_NO", typeof(string));
                dtOra1.Columns.Add("PICKING_CYCLE_SERIAL_NO", typeof(string));
                dtOra1.Columns.Add("PICKING_QTY", typeof(int));
                dtOra1.Columns.Add("RC_FLAG", typeof(string));
                dtOra1.Columns.Add("SHIPPING_CASE_NO", typeof(string));
                dtOra1.Columns.Add("SHIPPING_CONTAINER_NO", typeof(string));
                dtOra1.Columns.Add("CREATED_DT", typeof(DateTime));
                dtOra1.Columns.Add("CREATED_BY", typeof(string));

                DataTable dtOraB = new DataTable();

                dtOraB.Columns.Add("PROCESS_ID", typeof(long));
                dtOraB.Columns.Add("SEQ_NO", typeof(int));
                dtOraB.Columns.Add("PART_NO", typeof(string));
                dtOraB.Columns.Add("MEASUREMENT_UPDATE_DT", typeof(DateTime));
                dtOraB.Columns.Add("SHIPPING_DT", typeof(DateTime));
                dtOraB.Columns.Add("PICKING_CYCLE_NO", typeof(string));
                dtOraB.Columns.Add("PICKING_CYCLE_SERIAL_NO", typeof(string));
                dtOraB.Columns.Add("PICKING_QTY", typeof(int));
                dtOraB.Columns.Add("RC_FLAG", typeof(string));
                dtOraB.Columns.Add("SHIPPING_CASE_NO", typeof(string));
                dtOraB.Columns.Add("SHIPPING_CONTAINER_NO", typeof(string));
                dtOraB.Columns.Add("ORIGINAL_DEST_CD", typeof(string));
                dtOraB.Columns.Add("ORDER_ITEM_NO", typeof(string));
                dtOraB.Columns.Add("CUSTOMER_ORDER_NO", typeof(string));
                dtOraB.Columns.Add("CREATED_DT", typeof(DateTime));
                dtOraB.Columns.Add("CREATED_BY", typeof(string));

                DataTable dtAreaA = new DataTable();

                dtAreaA.Columns.Add("PROCESS_ID", typeof(long));
                dtAreaA.Columns.Add("SEQ_NO", typeof(int));
                dtAreaA.Columns.Add("PART_NO", typeof(string));
                dtAreaA.Columns.Add("MEASUREMENT_UPDATE_DT", typeof(DateTime));
                dtAreaA.Columns.Add("SHIPPING_DT", typeof(DateTime));
                dtAreaA.Columns.Add("PICKING_CYCLE_NO", typeof(string));
                dtAreaA.Columns.Add("PICKING_CYCLE_SERIAL_NO", typeof(string));
                dtAreaA.Columns.Add("PICKING_QTY", typeof(int));
                dtAreaA.Columns.Add("SHIPPING_CASE_NO", typeof(string));
                dtAreaA.Columns.Add("SHIPPING_CONTAINER_NO", typeof(string));
                dtAreaA.Columns.Add("CREATED_DT", typeof(DateTime));
                dtAreaA.Columns.Add("CREATED_BY", typeof(string));

                DataTable dtAreaB = new DataTable();

                dtAreaB.Columns.Add("PROCESS_ID", typeof(long));
                dtAreaB.Columns.Add("SEQ_NO", typeof(int));
                dtAreaB.Columns.Add("SHIPPING_CONTAINER_NO", typeof(string));
                dtAreaB.Columns.Add("SHIPPING_CASE_NO", typeof(string));
                dtAreaB.Columns.Add("PART_NO", typeof(string));
                dtAreaB.Columns.Add("MEASUREMENT_UPDATE_DT", typeof(DateTime));
                dtAreaB.Columns.Add("INVOICE_NO", typeof(string));
                dtAreaB.Columns.Add("INVOICE_DT", typeof(DateTime));
                dtAreaB.Columns.Add("VANNING_DATE", typeof(DateTime));
                dtAreaB.Columns.Add("PART_QTY", typeof(int));
                dtAreaB.Columns.Add("CREATED_DT", typeof(DateTime));
                dtAreaB.Columns.Add("CREATED_BY", typeof(string));

                DataTable dtAreaBFilter = new DataTable();

                dtAreaBFilter.Columns.Add("PROCESS_ID", typeof(long));
                dtAreaBFilter.Columns.Add("SEQ_NO", typeof(int));
                dtAreaBFilter.Columns.Add("PART_NO", typeof(string));
                dtAreaBFilter.Columns.Add("ORIGINAL_DEST_CD", typeof(string));
                dtAreaBFilter.Columns.Add("ORDER_ITEM_NO", typeof(string));
                dtAreaBFilter.Columns.Add("CUSTOMER_ORDER_NO", typeof(string));
                dtAreaBFilter.Columns.Add("SHIPPING_CASE_NO", typeof(string));

                DataTable dtAreaC = new DataTable();

                dtAreaC.Columns.Add("PROCESS_ID", typeof(long));
                dtAreaC.Columns.Add("SEQ_NO", typeof(int));
                dtAreaC.Columns.Add("INVOICE_NO", typeof(string));
                dtAreaC.Columns.Add("INVOICE_DT", typeof(DateTime));
                dtAreaC.Columns.Add("SHIPPING_CONTAINER_NO", typeof(string));
                dtAreaC.Columns.Add("SHIPPING_CASE_NO", typeof(string));
                dtAreaC.Columns.Add("PART_NO", typeof(string));
                dtAreaC.Columns.Add("INVOICE_QTY", typeof(int));
                dtAreaC.Columns.Add("CREATED_DT", typeof(DateTime));
                dtAreaC.Columns.Add("CREATED_BY", typeof(string));

                DataTable dtGI = new DataTable();

                dtGI.Columns.Add("PROCESS_ID", typeof(long));
                dtGI.Columns.Add("SEQ_NO", typeof(int));
                dtGI.Columns.Add("INVOICE_NO", typeof(string));
                dtGI.Columns.Add("POSTING_DT", typeof(DateTime));
                dtGI.Columns.Add("MAT_DOC_NO", typeof(string));
                dtGI.Columns.Add("MAT_DOC_YEAR", typeof(string));
                dtGI.Columns.Add("TRANSACTION_TYPE", typeof(string));
                dtGI.Columns.Add("PART_NO", typeof(string));
                dtGI.Columns.Add("ITEM_QUANTITY", typeof(int));
                dtGI.Columns.Add("CREATED_DT", typeof(DateTime));
                dtGI.Columns.Add("CREATED_BY", typeof(string));

                DataTable dtMatVal = new DataTable();

                dtMatVal.Columns.Add("PROCESS_ID", typeof(long));
                dtMatVal.Columns.Add("SEQ_NO", typeof(int));
                dtMatVal.Columns.Add("PART_NO", typeof(string));
                dtMatVal.Columns.Add("PROD_PURPOSE_CD", typeof(string));
                dtMatVal.Columns.Add("SOURCE_TYPE", typeof(string));
                dtMatVal.Columns.Add("PLANT_CD", typeof(string));
                dtMatVal.Columns.Add("DELETION_FLAG", typeof(string));
                dtMatVal.Columns.Add("STANDARD_PRICE", typeof(decimal));
                dtMatVal.Columns.Add("CREATED_DT", typeof(DateTime));
                dtMatVal.Columns.Add("CREATED_BY", typeof(string));

                DataTable dtInitialQty = new DataTable();

                dtInitialQty.Columns.Add("PROCESS_ID", typeof(long));
                dtInitialQty.Columns.Add("SEQ_NO", typeof(int));
                dtInitialQty.Columns.Add("PART_NO", typeof(string));
                dtInitialQty.Columns.Add("PROD_PURPOSE_CD", typeof(string));
                dtInitialQty.Columns.Add("SOURCE_TYPE", typeof(string));
                dtInitialQty.Columns.Add("PLANT_CD", typeof(string));
                dtInitialQty.Columns.Add("PART_QTY", typeof(decimal));
                dtInitialQty.Columns.Add("CREATED_DT", typeof(DateTime));
                dtInitialQty.Columns.Add("CREATED_BY", typeof(string));

                DataTable dtIfastFilter = new DataTable();

                dtIfastFilter.Columns.Add("PROCESS_ID", typeof(long));
                dtIfastFilter.Columns.Add("SEQ_NO", typeof(int));
                dtIfastFilter.Columns.Add("PART_NO", typeof(string));
				dtIfastFilter.Columns.Add("PLANT_CD", typeof(string));
				dtIfastFilter.Columns.Add("SOURCE_TYPE", typeof(string));
				dtIfastFilter.Columns.Add("PROD_PURPOSE_CD", typeof(string));

				#endregion


				int seqNo = 1;
                int batchSize = 5000;


                //3. Get Data Range Intak
                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Range Intak" }, "Get Data Range", userId);
                dto.IntakPeriod = IntakPeriod;
                dto.ProcessId = Convert.ToInt32(processId);

                YellowLineCYStockCalculationDTO resultParamIntak = CSTDMapper.Instance().QueryForList<YellowLineCYStockCalculationDTO>("YellowLineCYStockCalculation.GetParameterIntak", dto).FirstOrDefault();

                if (resultParamIntak == null)
                {
                    isError = true;
                    processSts = "1";
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get data Binning from Surrounding" }, "Get Data Range", userId);
                    CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                }
                else
                {
                    dto.UserId = userId;
                    dto.DateFrom = resultParamIntak.DateFrom;
                    dto.DateTo = resultParamIntak.DateTo;
                    dto.DateFromRange = Convert.ToInt32(CSTDSystemMasterHelper.GetValue("YELLOW_LINE_CY_CAL", "COMMON_DATE_FROM_RANGE"));
                    dto.DateToRange = Convert.ToInt32(CSTDSystemMasterHelper.GetValue("YELLOW_LINE_CY_CAL", "COMMON_DATE_TO_RANGE"));
                    dto.ProdPurpose = CSTDSystemMasterHelper.GetValue("YELLOW_LINE_CY_CAL", "PROD_PURPOSE_CD_FILTER");
                    dto.PlantCd = CSTDSystemMasterHelper.GetValue("YELLOW_LINE_CY_CAL", "PLANT_CD_FILTER");
                    dto.SlocCd = CSTDSystemMasterHelper.GetValue("YELLOW_LINE_CY_CAL", "SLOC_CD_FILTER");
                    dto.SourceType = CSTDSystemMasterHelper.GetValue("YELLOW_LINE_CY_CAL", "SOURCE_TYPE_FILTER");
                    dto.MovementType = CSTDSystemMasterHelper.GetValue("YELLOW_LINE_CY_CAL", "MOVEMENT_TYPE_FILTER");

                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Range Intak" }, "Get Data Range", userId);
                }

                //4. Get data Packing Completion and Delivery Note from Surrounding
                if (!isError)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get data Packing Completion and Delivery Note from Surrounding" }, "Surrounding", userId);
                    try
                    {
                        CSTDMapper.Instance().Delete("YellowLineCYStockCalculation.DeleteTemp", null);

                        CSTDMapper.SurroundingInstance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculationOracle.GetSurrounding",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationDTO item =
                                (YellowLineCYStockCalculationDTO)obj;

                            dtOra1.Rows.Add(
                                processId,
                                seqNo++,
                                item.PART_NO,
                                item.MEASUREMENTS_UPDATE_DT,
                                item.SHIPPING_DT,
                                DBNull.Value,
                                DBNull.Value,
                                item.PART_QTY,
                                item.PROCESS_FLAG_RC01,
                                item.SHIPPING_CASE_NO,
                                item.SHIPPING_CONTAINER_NO,
                                DateTime.Now,
                                userId
                            );

                            if (dtOra1.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtOra1, con, "TB_T_1900_E01_E08");
                                dtOra1.Clear();
                            }
                        });

                        if (dtOra1.Rows.Count > 0)
                        {
                            BulkInsert(dtOra1, con, "TB_T_1900_E01_E08");
                            dtOra1.Clear();
                        }

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { " Succesfully Get data Packing Completion and Delivery Note from Surrounding" }, "Surrounding", userId);
                    }
                    catch (OracleException ex)
                    {
                        isError = true;
                        processSts = "2";
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get data Packing Completion and Delivery Note from Surrounding" }, "Surrounding", userId);

                        Exception rootEx = GetRootException(ex);

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { $"Oracle Error Code : {ex.Number}", ex.Message }, "Surrounding", userId);
                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    }
                    catch (Exception ex)
                    {
                        isError = true;
                        processSts = "2";
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get data Packing Completion and Delivery Note from Surrounding" }, "Surrounding", userId);

                        Exception rootEx = GetRootException(ex);
                        var msgError = rootEx.Message;
                        if (msgError.Contains("listener") || msgError.Contains("connection") || msgError.Contains("network"))
                        {
							msgError = "Connection failed to DB surrounding";
						}
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { msgError }, "Surrounding", userId);
                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    }
                }

                //5. Get Data All Area A
                if (!isError)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data All Area A" }, "Area A", userId);

                    try
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Area A1" }, "Area A1", userId);
                        seqNo = 1;

                        CSTDMapper.Instance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculation.GetDataAreaA1",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtAreaA.Rows.Add(
                                processId,
                                seqNo++,
                                item.PART_NO,
                                item.MEASUREMENT_UPDATE_DT,
                                item.SHIPPING_DT,
                                DBNull.Value,
                                DBNull.Value,
                                item.PICKING_QTY,
                                item.SHIPPING_CASE_NO,
                                item.SHIPPING_CONTAINER_NO,
                                DateTime.Now,
                                userId
                            );

                            if (dtAreaA.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtAreaA, con, "TB_T_1900_IN_AREA_A1");
                                dtAreaA.Clear();
                            }
                        });

                        if (dtAreaA.Rows.Count > 0)
                        {
                            BulkInsert(dtAreaA, con, "TB_T_1900_IN_AREA_A1");
                            dtAreaA.Clear();
                        }
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Area A1" }, "Area A1", userId);

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Area A2" }, "Area A2", userId);
                        seqNo = 1;

                        CSTDMapper.Instance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculation.GetDataAreaA2",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtAreaA.Rows.Add(
                                processId,
                                seqNo++,
                                item.PART_NO,
                                item.MEASUREMENT_UPDATE_DT,
                                item.SHIPPING_DT,
                                DBNull.Value,
                                DBNull.Value,
                                item.PICKING_QTY,
                                item.SHIPPING_CASE_NO,
                                item.SHIPPING_CONTAINER_NO,
                                DateTime.Now,
                                userId
                            );

                            if (dtAreaA.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtAreaA, con, "TB_T_1900_IN_AREA_A2");
                                dtAreaA.Clear();
                            }
                        });

                        if (dtAreaA.Rows.Count > 0)
                        {
                            BulkInsert(dtAreaA, con, "TB_T_1900_IN_AREA_A2");
                            dtAreaA.Clear();
                        }
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Area A2" }, "Area A2", userId);

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data All Area A" }, "Area A", userId);
                    }
                    catch (Exception ex)
                    {
                        isError = true;
                        processSts = "2";
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get Data All Area A" }, "Area A", userId);

                        Exception rootEx = GetRootException(ex);
						var msgError = rootEx.Message;
						if (msgError.Contains("listener") || msgError.Contains("connection") || msgError.Contains("network"))
						{
							msgError = "Connection failed to DB NSP";
						}

						CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { msgError }, "Area A", userId);
                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    }

                }

                //6. Get Data All Area B
                if (!isError)
                {
                    try
                    {
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Area BC" }, "Area BC", userId);
                        seqNo = 1;

                        CSTDMapper.SurroundingInstance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculationOracle.GetSurroundingAreaBC",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationDTO item =
                                (YellowLineCYStockCalculationDTO)obj;

                            dtOraB.Rows.Add(
                                processId,
                                seqNo++,
                                item.PART_NO,
                                item.MEASUREMENTS_UPDATE_DT,
                                item.SHIPPING_DT,
                                DBNull.Value,
                                DBNull.Value,
                                item.PART_QTY,
                                item.PROCESS_FLAG_RC01,
                                item.SHIPPING_CASE_NO,
                                item.SHIPPING_CONTAINER_NO,
                                item.ORIGINAL_DEST_CD,
                                item.ORDER_ITEM_NO,
                                item.CUSTOMER_ORDER_NO,
                                DateTime.Now,
                                userId
                            );

                            if (dtOraB.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtOraB, con, "TB_T_DATUM_BC");
                                dtOraB.Clear();
                            }
                        });

                        if (dtOraB.Rows.Count > 0)
                        {
                            BulkInsert(dtOraB, con, "TB_T_DATUM_BC");
                            dtOraB.Clear();
                        }

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Area BC" }, "Area BC", userId);

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data All Area B" }, "Area B", userId);

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Area B1" }, "Area B1", userId);
                        seqNo = 1;

                        CSTDMapper.Instance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculation.GetDataAreaB1",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtAreaB.Rows.Add(
                                processId,
                                seqNo++,
                                item.SHIPPING_CONTAINER_NO,
                                item.SHIPPING_CASE_NO,
                                item.PART_NO,
                                item.MEASUREMENT_UPDATE_DT,
                                DBNull.Value,
                                DBNull.Value,
                                DBNull.Value,
                                item.PICKING_QTY,
                                DateTime.Now,
                                userId
                            );

                            if (dtAreaB.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtAreaB, con, "TB_T_1900_IN_AREA_B1");
                                dtAreaB.Clear();
                            }
                        });

                        if (dtAreaB.Rows.Count > 0)
                        {
                            BulkInsert(dtAreaB, con, "TB_T_1900_IN_AREA_B1");
                            dtAreaB.Clear();
                        }

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Area B1" }, "Area B1", userId);
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Area B2" }, "Area B2", userId);
                        seqNo = 1;

                        spexcon = CSTDDBUtil.GetSpexConnection;
                        spexcon.Open();

                        CSTDMapper.SpexInstance().Delete("YellowLineCYStockCalculationSpex.DeleteTemp", null);

                        CSTDMapper.Instance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculation.GetDataFilterAreaB",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationDTO item =
                                (YellowLineCYStockCalculationDTO)obj;

                            dtAreaBFilter.Rows.Add(
                                processId,
                                seqNo++,
                                item.PART_NO,
                                item.ORIGINAL_DEST_CD,
                                item.ORDER_ITEM_NO,
                                item.CUSTOMER_ORDER_NO,
                                item.SHIPPING_CASE_NO
                            );

                            if (dtAreaBFilter.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtAreaBFilter, spexcon, "spex.TMP_FILTER_BC");
                                dtAreaBFilter.Clear();
                            }
                        });

                        if (dtAreaBFilter.Rows.Count > 0)
                        {
                            BulkInsert(dtAreaBFilter, spexcon, "spex.TMP_FILTER_BC");
                            dtAreaBFilter.Clear();
                        }

                        spexcon.Close();
                        spexcon.Dispose();

                        seqNo = 1;

                        CSTDMapper.SpexInstance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculationSpex.GetDataAreaB2",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtAreaB.Rows.Add(
                                processId,
                                seqNo++,
                                item.SHIPPING_CONTAINER_NO,
                                item.SHIPPING_CASE_NO,
                                item.PART_NO,
                                DBNull.Value,
                                DBNull.Value,
                                DBNull.Value,
                                DBNull.Value,
                                item.PICKING_QTY,
                                DateTime.Now,
                                userId
                            );

                            if (dtAreaB.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtAreaB, con, "TB_T_1900_IN_AREA_B2");
                                dtAreaB.Clear();
                            }
                        });

                        if (dtAreaB.Rows.Count > 0)
                        {
                            BulkInsert(dtAreaB, con, "TB_T_1900_IN_AREA_B2");
                            dtAreaB.Clear();
                        }

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Area B2" }, "Area B2", userId);
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Area B3" }, "Area B", userId);
                        seqNo = 1;

                        CSTDMapper.SpexInstance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculationSpex.GetDataAreaB3",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtAreaB.Rows.Add(
                                processId,
                                seqNo++,
                                item.SHIPPING_CONTAINER_NO,
                                item.SHIPPING_CASE_NO,
                                item.PART_NO,
                                item.MEASUREMENT_UPDATE_DT,
                                item.INVOICE_NO,
                                item.INVOICE_DT,
                                item.VANNING_DATE,
                                item.PICKING_QTY,
                                DateTime.Now,
                                userId
                            );

                            if (dtAreaB.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtAreaB, con, "TB_T_1900_IN_AREA_B3");
                                dtAreaB.Clear();
                            }
                        });

                        if (dtAreaB.Rows.Count > 0)
                        {
                            BulkInsert(dtAreaB, con, "TB_T_1900_IN_AREA_B3");
                            dtAreaB.Clear();
                        }
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Area B3" }, "Area B3", userId);

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data All Area B" }, "Area B", userId);
                    }
                    catch (Exception ex)
                    {
                        isError = true;
                        processSts = "2";
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get Data All Area B" }, "Area B", userId);

                        Exception rootEx = GetRootException(ex);
						var msgError = rootEx.Message;
						if (msgError.Contains("listener") || msgError.Contains("connection") || msgError.Contains("network"))
						{
							msgError = "Connection failed to DB spex";
						}
						CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { msgError }, "Area B", userId);
                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    }

                }

                //7. Get Data All Area C
                if (!isError)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data All Area C" }, "Area C", userId);

                    try
                    {
                        seqNo = 1;

                        CSTDMapper.SpexInstance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculationSpex.GetDataAreaC",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtAreaC.Rows.Add(
                                processId,
                                seqNo++,
                                item.INVOICE_NO,
                                DBNull.Value,
                                item.SHIPPING_CONTAINER_NO,
                                item.SHIPPING_CASE_NO,
                                item.PART_NO,
                                item.PICKING_QTY,
                                DateTime.Now,
                                userId
                            );

                            if (dtAreaC.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtAreaC, con, "TB_T_1900_IN_AREA_C");
                                dtAreaC.Clear();
                            }
                        });

                        if (dtAreaC.Rows.Count > 0)
                        {
                            BulkInsert(dtAreaC, con, "TB_T_1900_IN_AREA_C");
                            dtAreaC.Clear();
                        }

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data All Area C" }, "Area C", userId);
                    }
                    catch (Exception ex)
                    {
                        isError = true;
                        processSts = "2";
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get Data All Area C" }, "Area C", userId);

                        Exception rootEx = GetRootException(ex);
						var msgError = rootEx.Message;
						if (msgError.Contains("listener") || msgError.Contains("connection") || msgError.Contains("network"))
						{
							msgError = "Connection failed to DB spex";
						}
						CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { msgError }, "Area C", userId);
                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    }

                }

                //8.Get Data GI
                if (!isError)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data GI" }, "Data GI", userId);

                    try
                    {
                        seqNo = 1;

                        ifastcon = CSTDDBUtil.GetIfastConnection;
                        ifastcon.Open();

                        CSTDMapper.IfastInstance().Delete("YellowLineCYStockCalculationIfast.DeleteTemp", null);

                        CSTDMapper.Instance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculation.GetDataFilterIfast",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationDTO item =
                                (YellowLineCYStockCalculationDTO)obj;

                            dtIfastFilter.Rows.Add(
                                processId,
                                seqNo++,
                                item.PART_NO,
                                item.PLANT_CD,
                                item.SOURCE_TYPE,
                                item.PROD_PURPOSE_CD
                            );

                            if (dtIfastFilter.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtIfastFilter, ifastcon, "TMP_NSP_FILTER_PART");
                                dtIfastFilter.Clear();
                            }
                        });

                        if (dtIfastFilter.Rows.Count > 0)
                        {
                            BulkInsert(dtIfastFilter, ifastcon, "TMP_NSP_FILTER_PART");
                            dtIfastFilter.Clear();
                        }

                        ifastcon.Close();
                        ifastcon.Dispose();

                        seqNo = 1;
                        var batchSizeGI = 50000;

                        CSTDMapper.IfastInstance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculationIfast.GetDataGI",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtGI.Rows.Add(
                                processId,
                                seqNo++,
                                item.INVOICE_NO,
                                item.POSTING_DT,
                                item.MAT_DOC_NO,
                                item.MAT_DOC_YEAR,
                                item.TRANSACTION_TYPE,
                                item.PART_NO,
                                item.ITEM_QUANTITY,
                                DateTime.Now,
                                userId
                            );

                            if (dtGI.Rows.Count >= batchSizeGI)
                            {
                                BulkInsert(dtGI, con, "TB_T_1900_GI", 50000);
                                dtGI.Clear();
                            }
                        });

                        if (dtGI.Rows.Count > 0)
                        {
                            BulkInsert(dtGI, con, "TB_T_1900_GI", 50000);
                            dtGI.Clear();
                        }

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data GI" }, "Data GI", userId);
                    }
                    catch (Exception ex)
                    {
                        isError = true;
                        processSts = "2";
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get Data GI" }, "Data GI", userId);

                        Exception rootEx = GetRootException(ex);
						var msgError = rootEx.Message;
						if (msgError.Contains("listener") || msgError.Contains("connection") || msgError.Contains("network"))
						{
							msgError = "Connection failed to DB ifast";
						}
						CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { msgError }, "Data GI", userId);
                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    }

                }

                //9.1 Get Data Material Price
                if (!isError)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Material Price" }, "Data Material Price", userId);

                    try
                    {
                        seqNo = 1;

                        CSTDMapper.IfastInstance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculationIfast.GetDataMatVal",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtMatVal.Rows.Add(
                                processId,
                                seqNo++,
                                item.PART_NO,
                                item.PROD_PURPOSE_CD,
                                item.SOURCE_TYPE,
                                item.PLANT_CD,
                                item.DELETION_FLAG,
                                item.STANDARD_PRICE,
                                DateTime.Now,
                                userId
                            );

                            if (dtMatVal.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtMatVal, con, "TB_T_MATERIAL_VALUATION");
                                dtMatVal.Clear();
                            }
                        });

                        if (dtMatVal.Rows.Count > 0)
                        {
                            BulkInsert(dtMatVal, con, "TB_T_MATERIAL_VALUATION");
                            dtMatVal.Clear();
                        }

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Material Price" }, "Data Material Price", userId);
                    }
                    catch (Exception ex)
                    {
                        isError = true;
                        processSts = "2";
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get Data Material Price" }, "Data Material Price", userId);

                        Exception rootEx = GetRootException(ex);
						var msgError = rootEx.Message;
						if (msgError.Contains("listener") || msgError.Contains("connection") || msgError.Contains("network"))
						{
							msgError = "Connection failed to DB ifast";
						}
						CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { msgError }, "Data Material Price", userId);
                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    }

                }

                //9.2 Get Data Initial Qty
                if (!isError)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Get Data Initial Qty" }, "Data Initial Qty", userId);

                    try
                    {
                        seqNo = 1;

                        CSTDMapper.IfastInstance().QueryWithRowDelegate(
                        "YellowLineCYStockCalculationIfast.GetDataInitialQty",
                        dto,
                        delegate (
                            object obj,
                            object parameterObject,
                            IList list)
                        {
                            YellowLineCYStockCalculationMainDTO item =
                                (YellowLineCYStockCalculationMainDTO)obj;

                            dtInitialQty.Rows.Add(
                                processId,
                                seqNo++,
                                item.PART_NO,
                                item.PROD_PURPOSE_CD,
                                item.SOURCE_TYPE,
                                item.PLANT_CD,
                                item.PART_QTY,
                                DateTime.Now,
                                userId
                            );

                            if (dtInitialQty.Rows.Count >= batchSize)
                            {
                                BulkInsert(dtInitialQty, con, "TB_T_INITIAL_QTY");
                                dtInitialQty.Clear();
                            }
                        });

                        if (dtInitialQty.Rows.Count > 0)
                        {
                            BulkInsert(dtInitialQty, con, "TB_T_INITIAL_QTY");
                            dtInitialQty.Clear();
                        }

                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013I", new String[] { "Succesfully Get Data Initial Qty" }, "Data Initial Qty", userId);
                    }
                    catch (Exception ex)
                    {
                        isError = true;
                        processSts = "2";
                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { "Error Get Data Initial Qty" }, "Data Initial Qty", userId);

                        Exception rootEx = GetRootException(ex);
						var msgError = rootEx.Message;
						if (msgError.Contains("listener") || msgError.Contains("connection") || msgError.Contains("network"))
						{
							msgError = "Connection failed to DB ifast";
						}
						CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { msgError }, "Data Initial Qty", userId);
                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    }

                }

                //10
                if (!isError)
                {
                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD002I", new String[] { "Calculate Data Yellow Line and CY Stock" }, "Calculate Data Yellow Line and CY Stock", userId);

                    CSTDMapper.Instance().QueryForList<string>("YellowLineCYStockCalculation.ExecCalculation", dto);
                }
            }
            catch (Exception e)
            {
                log.Error("", e);
                processSts = "2";
                Console.WriteLine(e.Message);

                Exception rootEx = GetRootException(e);

                CSTDDBLogUtil.CreateLogDetail(con, processId, "MNSPSTD013E", new String[] { rootEx.Message }, "", userId);
            }
            finally
            {
                if (con != null)
                {
                    //CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, processSts, "");
                    con.Close();
                    con.Dispose();
                }
            }
            return result;
        }

        private static void BulkInsert( DataTable dt, SqlConnection sqlCon, string destinationTable, int batchSize = 5000)
        {
            using (SqlBulkCopy bulk =
                new SqlBulkCopy(sqlCon))
            {
                bulk.DestinationTableName = destinationTable;

                bulk.BatchSize = batchSize;

                bulk.WriteToServer(dt);
            }
        }

        private static Exception GetRootException(Exception ex)
        {
            while (ex.InnerException != null)
            {
                ex = ex.InnerException;
            }

            return ex;
        }
    }
}
