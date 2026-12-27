using System.Net;
using System.Text.Json;

namespace dotnet_business_api.Middleware;

/// <summary>
/// Global Exception Handling Middleware (Chain of Responsibility Pattern):
/// Catches all unhandled API exceptions, logs structured stack traces to Serilog, and returns safe JSON responses.
/// </summary>

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    // Constructor: ASP.NET Core automatically injects the next middleware and logger
    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Pass the request to the next step (e.g., Controller)
            await _next(context);
        }
        catch (Exception ex)
        {
            // 1. Log the exact error into Console & logs/*.txt file
            _logger.LogError(ex, "Unhandled API Error on {Method} {Path}",
                context.Request.Method, context.Request.Path);

            // 2. Return a clean, safe JSON response to React frontend
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var errorResponse = new
            {
                statusCode = context.Response.StatusCode,
                message = "An unexpected server error occurred. Please check logs for details.",
                error = ex.Message
            };

            var json = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(json);
        }
    }
}
