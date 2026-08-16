using Hangfire.Dashboard;
using TagerAI.BLL.Extensions;

namespace TagerAI.API.Authorization
{
    public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            return httpContext.User?.Identity?.IsAuthenticated == true
                && httpContext.User.IsAdmin();
        }
    }
}
