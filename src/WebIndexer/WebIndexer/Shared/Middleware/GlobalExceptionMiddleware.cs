using System.Net;
using System.Text.Json;
using WebIndexer.Shared.Models;

namespace WebIndexer.Shared.Middleware;

/// <summary>
/// Global exception handling middleware for consistent error responses
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected exception occurred - this should not happen in a well-designed system");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (response, statusCode) = exception switch
        {
            ArgumentException => (CreateErrorResponse("Invalid argument", exception.Message), HttpStatusCode.BadRequest),
            UnauthorizedAccessException => (CreateErrorResponse("Unauthorized access", "You don't have permission to perform this action"), HttpStatusCode.Unauthorized),
            NotImplementedException => (CreateErrorResponse("Feature not implemented", "This feature is not yet available"), HttpStatusCode.NotImplemented),
            TimeoutException => (CreateErrorResponse("Request timeout", "The request took too long to process"), HttpStatusCode.RequestTimeout),
            _ => (CreateErrorResponse("Internal server error", "An unexpected error occurred"), HttpStatusCode.InternalServerError)
        };

        context.Response.StatusCode = (int)statusCode;

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }

    private static ApiResponse CreateErrorResponse(string message, string detail)
    {
        return new ApiResponse
        {
            IsSuccess = false,
            Message = message,
            Errors = new List<string> { detail },
            Timestamp = DateTime.UtcNow
        };
    }
}
