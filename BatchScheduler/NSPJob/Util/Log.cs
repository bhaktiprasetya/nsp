using Hangfire.Console;
using Hangfire.Server;

namespace NSPJob.Util
{
    public class Log
    {
        public static void Info(string msg, params object[] args)
        {
            Serilog.Log.Information(msg, args);
            //Console.WriteLine(msg, args);
        }

        public static void Info(PerformContext context, string msg)
        {
            Serilog.Log.Information(msg);
            context.WriteLine(msg);
        }

        public static void Error(Exception ex, string msg, params object[] args)
        {
            Serilog.Log.Error(ex, msg, args);
            //Console.WriteLine(msg, args);
        }

        public static void Error(PerformContext context, Exception ex, string msg)
        {
            Serilog.Log.Error(ex, msg);
            context.WriteLine(msg + ": " + ex.ToString());
        }
    }


}