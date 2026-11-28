using Hangfire.Dashboard;
using Microsoft.AspNetCore.Authorization;

namespace SoulOfSeoul.WebApp.Authorization;

public sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        return httpContext?.User.Identity?.IsAuthenticated == true
            && (httpContext.User.IsInRole("admin") || httpContext.User.IsInRole("superAdmin"));
    }
}
