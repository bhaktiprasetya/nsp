using Dapper;
using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using NSPJob.Common;
using NSPJob.Model.CommonStockUpdate;
using NSPJob.Models.GetIppcsDataPlanningJob;
using NSPJob.Util;
using System.Data;
using System.Data.SqlClient;

namespace NSPJob.Job
{
    public class CommonStockUpdateJob : IRecurringJob
    {
        private readonly IConfiguration _configuration;
        private string rscConnString;
        private bool isJobSuccess = true;
        public CommonStockUpdateJob(IConfiguration configuration)
        {
            _configuration = configuration;
            rscConnString = _configuration.GetConnectionString("rsc_connection");
        }

        [SkipConcurrentExecution(5)]
        [SkipWhenPreviousJobIsRunning]
        public void Execute(PerformContext context)
        {
            Log.Info(context, "Worker running at:" + DateTimeOffset.Now);//# context.WriteLine("Worker running at:" + DateTimeOffset.Now);
            #region Do Stuff
            isJobSuccess = true;
            try
            {
                using (IDbConnection connection = new SqlConnection(rscConnString))
                {
                    connection.Open();
                    var systemMasters = connection.Query<SystemMaster>("select SYSTEM_CD, SYSTEM_VALUE FROM TB_M_SYSTEM WHERE SYSTEM_TYPE ='COMMON_STOCK_UPDATE_PROCESS'");
                    List<Task> listTasks = new List<Task>();
                    foreach (var sys in systemMasters)
                    {
                        var data = sys.SYSTEM_VALUE.Split('|');
                        string plant = data[0];
                        string dock = data[1];
                        Log.Info(context, $"Hello from {plant}, {dock}");
                        Task task = ProcessData(context, plant, dock);
                        listTasks.Add(task);
                    }
                    connection.Close();
                    connection.Dispose();
                    foreach (Task t in listTasks)
                    {
                        t.Wait();
                    }
                    Log.Info(context, "Connection : " + connection.State);
                    
                    Log.Info(context, "Connection : " + connection.State);
                }

            }
            catch (Exception ex)
            {
                Log.Error(context, ex, "Error occured while execute sp!");
                isJobSuccess= false;

            }

            #endregion

            Log.Info(context, "Worker ended for SP: " + DateTimeOffset.Now);
            if (!isJobSuccess )
            {
                throw new JobFailedException("Job Failed");
            }
        }

        protected async Task ProcessData(PerformContext context, string plantCd, String dockCd)
        {
            while (true)
            {
                try
                {
                    using (IDbConnection connection = new SqlConnection(rscConnString))
                    {
                        connection.Open();
                        try
                        {
                            //Log.Info($"Start processing data for Plant Code: {plantCd}, Dock Code: {dockCd}");

                            var p = new DynamicParameters();
                            p.Add("@RET", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                            p.Add("@PLANT_CD_P", plantCd);
                            p.Add("@DOCK_CD_P", dockCd);
                            await connection.ExecuteAsync("dbo.SP_NSP3_000_COMMON_STOCK_UPDATE", p, commandType: CommandType.StoredProcedure, commandTimeout: 3600);
                            var b = p.Get<Int32>("@RET");
                            //Log.Info($"Finish processing {b} data for Plant Code: {plantCd}, Dock Code: {dockCd}");

                            if (b != 0)
                            {
                                isJobSuccess = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            //Log.Error(context, ex, "Error occured while execute stored Proccedure!");
                            Log.Error(ex, "Error occured while execute stored Proccedure!");

                            isJobSuccess = false;
                        }
                        connection.Close();
                        connection.Dispose();
                    }
                } 
                catch (Exception ex)
                {
                    Log.Error(ex, "Error occured while execute Job!");
                }
                await Task.Delay(50);
            }
        }

    }
}