using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Util;
using System.Data.SqlClient;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Dapper;
using NSPJob.Models.InterfaceDeliveryNoteASNtoSurrounding;
using System.Diagnostics;
using System.Transactions;

namespace NSPJob.Job
{
    public class InterfaceDeliveryNoteASNtoSurrounding : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        private string UserId = "Scheduler";
        private string FunctionId = "ASN10";
        private string ModuleId = "AS";
        private string ProcessName = "Interface Delivery Note ASN to Surrounding";
        private string JobType = "";
        int ErrorFlag = 0;
        private string ErrorMessage = "";
        int _chunkRowLimit = 4000;

        static string Dir = AppDomain.CurrentDomain.BaseDirectory + @"\Sql\";

        public InterfaceDeliveryNoteASNtoSurrounding(IConfiguration configuration)
        {
            _configuration = configuration;
            rscConnString = _configuration.GetConnectionString("NSP");
        }

        [SkipConcurrentExecution(5)]
        [SkipWhenPreviousJobIsRunning]
        public void Execute(PerformContext context)
        {
            Log.Info(context, "Worker running at:" + DateTimeOffset.Now);//# context.WriteLine("Worker running at:" + DateTimeOffset.Now);

            #region Do Stuff
            isJobSuccess = true;
            JobType = context.GetJobData<String>("JobType");

            try
            {
                Task task = ProcessData(context);
                task.Wait();
            }
            catch (Exception ex)
            {
                Log.Error(context, ex, "Error occured while execute sp!");
                isJobSuccess = false;
            }
            #endregion

            Log.Info(context, "Worker ended for SP: " + DateTimeOffset.Now);

            if (!isJobSuccess)
            {
                throw new JobFailedException("Job Failed");
            }
        }

        protected async Task ProcessData(PerformContext context)
        {
            int processId = 0;
            try
            {
                OracleConnection Connection = null;
                OracleTransaction Transaction = null;

                SqlConnection Connection2 = null;
                SqlTransaction Transaction2 = null;

                try
                {
                    processId = DBLogger.WriteLogHeader(context, ModuleId, FunctionId, UserId);
                    Log.Info(context, "Process Id : " + processId.ToString());
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Start Log" }, "Start Log", UserId);
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Get ASN from NSP" }, "Get ASN", UserId);

                    Connection = new OracleConnection(_configuration.GetConnectionString("DPV"));
                    Connection.Open();

                    Connection2 = new SqlConnection(_configuration.GetConnectionString("NSP"));
                    Connection2.Open();

                    Transaction = Connection.BeginTransaction();
                    Transaction2 = Connection2.BeginTransaction();

                    List<DVPtable> ListDVP = GetDVPData();
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { "Successfully Get ASN from NSP" }, "Get ASN", UserId);

                    if (ListDVP.Count() == 0)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { "Data not found" }, "Error ASN", UserId);
                    }
                    else if (ListDVP.Count > 0)
                    {
                        for (int i = 0; i < ListDVP.Count(); i++)
                        {
                            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Insert {i + 1} records to Table in DVP" }, "Insert ASN", UserId);
                            InsertDVP(ListDVP[i], Connection, Connection2, context, processId, i, Transaction2, Transaction);
                            DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Successfully Insert to TB_R_SUPPLIER_ASN in DVP" }, "Insert ASN", UserId);
                        }
                    }

                    Transaction.Commit();
                    Transaction2.Commit();
                }
                catch (Exception ex)
                {
                    ErrorFlag = 2;
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { ex.Message }, "Error ASN", UserId);

                    if (Transaction != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback ASN", UserId);
                        Transaction.Rollback();
                    }

                    if (Transaction2 != null)
                    {
                        DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Transaction Rollback" }, "Rollback ASN", UserId);
                        Transaction2.Rollback();
                    }
                }
                finally
                {
                    if (Connection != null)
                    {
                        Connection.Close();
                        Connection.Dispose();
                    }

                    if (Connection2 != null)
                    {
                        Connection2.Close();
                        Connection2.Dispose();
                    }
                }

                if (ErrorFlag == 0)
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD004I", new String[] { ProcessName }, "End Process", UserId);
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "0");
                }
                else
                {
                    DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                    DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
                }
            }
            catch (Exception e)
            {
                isJobSuccess = false;
                Log.Info(context, "ERROR CATCH :" + e.Message);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { e.Message }, "Error Catch", UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD003I", new String[] { ProcessName }, "End Process", UserId);
                DBLogger.WriteLogFinish(context, processId, UserId, ProcessName, "2");
            }
        }

        public List<DVPtable> GetDVPData()
        {
            string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDeliveryNoteASNtoSurrounding/GetASN.sql"));

            using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("NSP")))
            {
                connection.Open();
                List<DVPtable> result = new List<DVPtable>();
                result = connection.Query<DVPtable>(sql, commandType: CommandType.Text).ToList();
                connection.Close();

                return result;
            }
        }

        public string InsertDVP(DVPtable param, OracleConnection Connection, SqlConnection Connection2, PerformContext context, int processId, int i, SqlTransaction Transaction2, OracleTransaction Transaction = null)
        {
            string ErrorMessage = "";
            try
            {
                string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDeliveryNoteASNtoSurrounding/InsertDVP.sql"));

                string res = Connection.ExecuteScalar<string>(sql, new
                {
                    DEPOT_CD = param.DEPOT_CD,
                    SUPPLIER_CD = param.SUPPLIER_CD,
                    SUPPLIER_NAME = param.SUPPLIER_NAME,
                    FACTORY_CD = param.FACTORY_CD,
                    PO_NO = param.PO_NO,
                    PO_ITEM_NO = param.PO_ITEM_NO,
                    MAKER_CD = param.MAKER_CD,
                    PO_PART_NO = param.PO_PART_NO,
                    PART_NAME = param.PART_NAME,
                    SUPPLIER_PART_NO = param.SUPPLIER_PART_NO,
                    PO_QTY = param.PO_QTY,
                    PO_DT = param.PO_DT,
                    DELIVERY_DT = param.DELIVERY_DT,
                    PO_TRANSPORTATION_CD = param.PO_TRANSPORTATION_CD,
                    DELIVERY_UNIT = param.DELIVERY_UNIT,
                    KANBAN_CYCLE = param.KANBAN_CYCLE,
                    RECEIVING_AREA_CD = param.RECEIVING_AREA_CD,
                    RECEIVING_CONTAINER_BOX_CD = param.RECEIVING_CONTAINER_BOX_CD,
                    LOCATION_NO = param.LOCATION_NO,
                    PALLETIZE_CD = param.PALLETIZE_CD,
                    SUPPLIER_INVOICE_NO = param.SUPPLIER_INVOICE_NO,
                    ADJUSTED_DELIVERY_DT = param.ADJUSTED_DELIVERY_DT,
                    ADJUSTED_DELIVERY_QTY = param.ADJUSTED_DELIVERY_QTY,
                    SUPPLIER_INVOICE_ISSUE_DT = param.SUPPLIER_INVOICE_ISSUE_DT,
                    RECEIVING_CASE_NO = param.RECEIVING_CASE_NO,
                    DEALER_CD = param.DEALER_CD,
                    DIST_COLUMN = param.DIST_COLUMN,
                    DELIVERY_PART_NO = param.DELIVERY_PART_NO,
                    CREATED_DT = param.CREATED_DT,
                    CREATED_BY = param.CREATED_BY,
                    UPDATED_DT = DateTime.Now.ToString("yyyy-MM-dd")
                }, Transaction);

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Mandatory Checking {i + 1} records to Table in DVP" }, "Insert ASN", UserId);
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Length and Data Type Validation {i + 1} records to Table in DVP" }, "Insert ASN", UserId);
                UpdateSendFlag(param, Connection2, context, processId, i, Transaction2);
            }

            catch (Exception ex)
            {
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { ex.Message }, "Error ASN", UserId);
                ErrorMessage = ex.Message;
            }

            return ErrorMessage;
        }

        public string UpdateSendFlag(DVPtable param, SqlConnection Connection2, PerformContext context, int processId, int i, SqlTransaction Transaction2 = null)
        {
            string ErrorMessage = "";

            try
            {
                string sql = System.IO.File.ReadAllText(System.IO.Path.Combine(Dir + "InterfaceDeliveryNoteASNtoSurrounding/UpdateASN.sql"));

                string res = Connection2.ExecuteScalar<string>(sql, new
                {
                    SUPPLIER_CD = param.SUPPLIER_CD,
                    FACTORY_CD = param.FACTORY_CD,
                    PO_DT = param.PO_DT,
                    SUPPLIER_INVOICE_NO = param.SUPPLIER_INVOICE_NO
                }, Transaction2);

                DBLogger.WriteLogDetail(context, processId, "MNSPSTD002I", new String[] { $"Update Send Flag {i + 1} records to Table in DVP" }, "Insert ASN", UserId);
            }
            catch (Exception ex)
            {
                DBLogger.WriteLogDetail(context, processId, "MNSPSTD013E", new String[] { ex.Message }, "Error ASN", UserId);
                ErrorMessage = ex.Message;
            }

            return ErrorMessage;
        }

    }
}
