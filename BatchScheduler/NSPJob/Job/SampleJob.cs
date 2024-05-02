using Hangfire.Console;
using Hangfire.RecurringJobExtensions;
using Hangfire.Server;

namespace NSPJob.Job
{
    public class SampleJob : IRecurringJob
    {
        public void Execute(PerformContext context)
        {
            context.SetJobData("NewIntVal", 99);

            /* */

            var newIntVal = context.GetJobData<int>("NewIntVal");

            context.WriteLine($"NewIntVal:{newIntVal}");

            context.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")} MyJob1 Running ...");
        }
    }
}
