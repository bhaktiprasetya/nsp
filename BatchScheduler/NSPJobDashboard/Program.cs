using Hangfire;
using Hangfire.Console;
using Hangfire.SqlServer;
using HangfireBasicAuthenticationFilter;
using Serilog;
using System;

var builder = WebApplication.CreateBuilder(args);

var config = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", true)
        .Build();
Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(config).CreateLogger();

builder.Host.UseSerilog();
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHangfire(configuration => configuration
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
                DisableGlobalLocks = true
            })
             )
            ;


var app = builder.Build();

app.UseHangfireDashboard("", new DashboardOptions
{
    Authorization = new[] { 
        new HangfireCustomBasicAuthenticationFilter{
                    User = config.GetSection("DashboardAuthc:UserName").Value,
                    Pass = config.GetSection("DashboardAuthc:Password").Value
                }
            }

}); ;
app.MapHangfireDashboard();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();