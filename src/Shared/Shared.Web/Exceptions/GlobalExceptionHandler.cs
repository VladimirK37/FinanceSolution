using System.Diagnostics;
using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Shared.Web.Exceptions;

/// <summary>
/// Global exception handler that maps known exception types to RFC 7807
/// ProblemDetails responses and logs unhandled ones.
/// </summary>
public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, extensions) = MapException(exception);

        if (statusCode >= (int)HttpStatusCode.InternalServerError)
            logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
        else
            logger.LogWarning(exception, "Handled exception: {Message}", exception.Message);

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = environment.IsDevelopment() ? exception.Message : GetSafeDetail(exception, statusCode),
            Instance = httpContext.Request.Path,
            Extensions =
            {
                ["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier
            }
        };

        foreach (var (key, value) in extensions)
            problem.Extensions[key] = value;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }

    private static (int StatusCode, string Title, Dictionary<string, object?> Extensions) MapException(Exception exception) =>
        exception switch
        {
            ValidationException validation => (
                (int)HttpStatusCode.BadRequest,
                "Validation failed",
                new Dictionary<string, object?>
                {
                    ["errors"] = validation.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                }),
            UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, "Unauthorized", []),
            KeyNotFoundException => ((int)HttpStatusCode.NotFound, "Not found", []),
            BusinessException business => ((int)business.StatusCode, business.Message, business.Extensions),
            InvalidOperationException invalid => (
                (int)HttpStatusCode.Conflict,
                "Conflict",
                new Dictionary<string, object?> { ["message"] = invalid.Message }),
            _ => ((int)HttpStatusCode.InternalServerError, "Internal server error", [])
        };

    private static string? GetSafeDetail(Exception exception, int statusCode) =>
        statusCode < (int)HttpStatusCode.InternalServerError ? exception.Message : null;
}
