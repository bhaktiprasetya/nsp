using Hangfire;
using Hangfire.Console;
using Hangfire.RecurringJobExtensions;
using Hangfire.Server;
using Hangfire.SqlServer;
using HangfireBasicAuthenticationFilter;
using NSPJob.Common;
using NSPJob.Job;
using Serilog;
using System;
using System.Configuration;

public class Program
{
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
       Host.CreateDefaultBuilder(args)
           .ConfigureLogging(logging =>
           {
               logging.ClearProviders();
               logging.AddConsole();
               logging.AddEventLog();
           }).ConfigureWebHostDefaults(builder =>
           {
               builder.Configure(app =>
               {
                   var config = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json")
                        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", true)
                        .Build();
                   ConfigurationHelper.Initialize(config);
                   app.UseHangfireDashboard("", new DashboardOptions
                   {
                       Authorization = new[] { 
        new HangfireCustomBasicAuthenticationFilter{
                    User = config.GetSection("DashboardAuthc:UserName").Value,
                    Pass = config.GetSection("DashboardAuthc:Password").Value
                }
            }

                   });

                   

                   app.UseStaticFiles();

                   app.UseAuthorization();
                   app.UseRouting();

                   app.UseEndpoints(endpoints =>
                   {
                       endpoints.MapControllers();

                   });
               });
           })
           // Essential to run this as a window service
           .UseWindowsService()
           
           .ConfigureServices(configureServices);

    private static void configureServices(HostBuilderContext context, IServiceCollection services)
    {
        var config = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", true)
        .Build();
        Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(config).CreateLogger();
        
        services.AddLogging();
        services.AddHangfire(configuration => configuration
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSerilogLogProvider()
            //.UseColouredConsoleLogProvider()
            .UseConsole()
            .UseFilter(new AutomaticRetryAttribute { Attempts = 0 })
            .UseSqlServerStorage(config.GetConnectionString("Default"), new SqlServerStorageOptions
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true,
                
            })
             .UseRecurringJob("JobConfig.json"))
            ;
        services.AddRazorPages();
        services.AddHangfireServer();

        
    }
}



