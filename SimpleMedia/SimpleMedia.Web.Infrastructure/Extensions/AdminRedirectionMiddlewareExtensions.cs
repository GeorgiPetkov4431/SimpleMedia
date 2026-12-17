using Microsoft.AspNetCore.Builder;
using SimpleMedia.Web.Infrastructure.Middlewares;

namespace SimpleMedia.Web.Infrastructure.Extensions
{
    public static class AdminRedirectionMiddlewareExtensions
    {
        public static IApplicationBuilder UseAdminHomePageRedirection(this IApplicationBuilder app, string adminHomePagePath)
        {
            app.UseMiddleware<AdminRedirectionMiddleware>(adminHomePagePath);

            return app;
        }
    }
}
