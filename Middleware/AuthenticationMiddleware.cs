using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace UserManagementAPI.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Simple token validation logic for the exercise
            var authHeader = context.Request.Headers["Authorization"].ToString();
            
            // Allow swagger to pass through so we can still view the OpenAPI UI
            if (context.Request.Path.StartsWithSegments("/openapi") || context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }
            
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ") || authHeader.Substring(7) != "valid-token")
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync("{\"error\": \"Unauthorized: Invalid or missing token.\"}");
                return; // Short-circuit the pipeline
            }

            await _next(context);
        }
    }
}
