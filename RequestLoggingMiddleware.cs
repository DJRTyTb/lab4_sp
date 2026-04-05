using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace GreenswampRazorPages
{
    public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Запрос: {Method} {Path} в {Time}",
                    context.Request.Method,
                    context.Request.Path,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            await next(context);
        }
    }
}