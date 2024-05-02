using Hangfire.RecurringJobExtensions;
using Hangfire.Server;

namespace NSPJob.Job
{
    public class FileArchivingAndPurging : IRecurringJob
    {
        public void Execute(PerformContext context)
        {
            throw new NotImplementedException();
        }
    }
}
