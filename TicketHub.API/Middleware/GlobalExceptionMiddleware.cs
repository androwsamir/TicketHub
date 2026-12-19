using System.Net;
using System.Security.Authentication;

namespace TicketHub.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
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
            var statusCode = ex switch
            {
                AuthenticationException =>
                    (int)HttpStatusCode.Unauthorized,

                UnauthorizedAccessException =>
                    (int)HttpStatusCode.Forbidden,

                KeyNotFoundException =>
                    (int)HttpStatusCode.NotFound,

                InvalidOperationException =>
                    (int)HttpStatusCode.BadRequest,

                _ =>
                    (int)HttpStatusCode.InternalServerError
            };

            if (statusCode >= 500)
            {
                _logger.LogError(ex, "An unexpected error occurred.");
            }
            else
            {
                _logger.LogWarning(
                    "Request failed with status code {StatusCode}: {Message}",
                    statusCode,
                    ex.Message);
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var message = statusCode == 500
                ? "An unexpected error occurred."
                : ex.Message;

            await context.Response.WriteAsJsonAsync(new
            {
                StatusCode = statusCode,
                Message = message
            });
        }
    }
}