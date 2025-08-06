using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace SchedulerSystem.API.Authentication
{
    public class ApiKeyMiddleware
    {
        private const string API_KEY_NAME = "X-API-KEY";
        private readonly RequestDelegate _next;
        private readonly string _apiKey;

        public ApiKeyMiddleware(RequestDelegate next, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _next = next;
            _apiKey = configuration["ApiKey"];
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(API_KEY_NAME, out var extractedApiKey) || 
                string.IsNullOrEmpty(_apiKey) || !_apiKey.Equals(extractedApiKey))
            {
                context.Response.StatusCode = 401; // Unauthorized
                await context.Response.WriteAsync("Unauthorized access.");
                return;
            }

            await _next(context);
        }
    }
}