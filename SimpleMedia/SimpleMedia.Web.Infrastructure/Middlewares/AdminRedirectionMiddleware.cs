using Microsoft.AspNetCore.Http;
using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Web.Infrastructure.Middlewares
{
    public class AdminRedirectionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _redirectPath;

        public AdminRedirectionMiddleware(RequestDelegate next, string redirectPath)
        {
            this._next = next;
            this._redirectPath = redirectPath;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path == ApplicationHomePagePath)
            {
                bool isAuthenticated = context.User?.Identity?.IsAuthenticated ?? false;
                if (isAuthenticated && context.User!.IsInRole(AdminRoleName))
                {

                    context.Response.Redirect(this._redirectPath);
                    return;
                }
            }

            await _next(context);
        }
    }
}
