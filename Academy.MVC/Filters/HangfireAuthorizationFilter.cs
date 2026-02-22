using Hangfire.Dashboard;
using System.Diagnostics.CodeAnalysis;

namespace Academy.MVC.Filters
{
    public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize([NotNull] DashboardContext context)
        {
            return true;
        }
    }

}
