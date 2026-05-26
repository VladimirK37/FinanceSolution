using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Shared.Web.Exceptions;

namespace Shared.Web;

/// <summary>
/// Extensions for wiring up shared web infrastructure (exception handling,
/// health endpoints) in any ASP.NET Core service.
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>Registers the global exception handler and ProblemDetails.</summary>
    public static IServiceCollection AddSharedWeb(this IServiceCollection services) =>
        services.AddExceptionHandler<GlobalExceptionHandler>()
            .AddProblemDetails();

    /// <summary>Activates the global exception handler middleware.</summary>
    public static WebApplication UseSharedWeb(this WebApplication app)
    {
        app.UseExceptionHandler();
        return app;
    }

    /// <summary>
    /// Maps the default <c>/health/live</c> and <c>/health/ready</c> endpoints.
    /// </summary>
    public static WebApplication MapDefaultHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
        app.MapHealthChecks("/health/ready", new() { Predicate = check => check.Tags.Contains("ready") });
        return app;
    }
}
