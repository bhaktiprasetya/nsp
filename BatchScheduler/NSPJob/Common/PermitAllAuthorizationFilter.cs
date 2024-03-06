using Hangfire.Dashboard;

namespace NSPJob.Common
{
    public class PermitAllAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            return true;
        }
    }
}
