using Hangfire.Common;
using Hangfire.Console;
using Hangfire.Server;
using Hangfire.States;

namespace NSPJob.Common
{
    public class SkipConcurrentExecutionAttribute : JobFilterAttribute, IServerFilter, IElectStateFilter
    {
        private readonly int _timeoutSeconds;
        private const string DistributedLock = "DistributedLock";

        public SkipConcurrentExecutionAttribute(int timeOutSeconds)
        {
            if (timeOutSeconds < 0) throw new ArgumentException("Timeout argument value should be greater that zero.");
            this._timeoutSeconds = timeOutSeconds;
        }

        public void OnPerformed(PerformedContext filterContext)
        {
            if (!filterContext.Items.ContainsKey(DistributedLock))
                throw new InvalidOperationException("Can not release a distributed lock: it was not acquired.");

            var distributedLock = (IDisposable)filterContext.Items[DistributedLock];
            distributedLock?.Dispose();
        }



        public void OnPerforming(PerformingContext filterContext)
        {
            filterContext.WriteLine("Job Started");

            var resource = String.Format(
                               "{0}.{1}",
                              filterContext.BackgroundJob.Job.Type.FullName,
                              filterContext.BackgroundJob.Job.Method.Name);

            var timeOut = TimeSpan.FromSeconds(_timeoutSeconds);

            filterContext.WriteLine($"Waiting for running jobs to complete. (timeout: {_timeoutSeconds})");

            try
            {
                var distributedLock = filterContext.Connection.AcquireDistributedLock(resource, timeOut);
                filterContext.Items[DistributedLock] = distributedLock;
            }
            catch (Exception ex)
            {
                filterContext.WriteLine(ex);
                filterContext.WriteLine("Another job is already running, aborted.");
                filterContext.Canceled = true;
            }

        }

        public void OnStateElection(ElectStateContext context)
        {
            //if (context.CandidateState as FailedState != null)
            //{

            //}
        }
    }
}
