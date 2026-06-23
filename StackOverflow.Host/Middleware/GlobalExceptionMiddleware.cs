using FluentValidation;
namespace StackOverflow.StackOverflow.Host.Middlewarre;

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
            _logger.LogError(ex,
                "Unhandled exception. Path: {Path}, Method: {Method}",
                context.Request.Path,
                context.Request.Method);

            context.Response.ContentType = "application/json";

            var (statusCode, message) = ex switch
            {
                UnauthorizedAccessException => (401, "You are not authorized to perform this action."),
                KeyNotFoundException => (404, "The requested resource was not found."),
                ValidationException ve => (400, string.Join(", ", ve.Errors.Select(e => e.ErrorMessage))),
                _ => (500, "An unexpected error occurred. Please try again later.")
            };

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(new
            {
                statusCode,
                message,
                traceId = context.TraceIdentifier
            });
        }
    }
}