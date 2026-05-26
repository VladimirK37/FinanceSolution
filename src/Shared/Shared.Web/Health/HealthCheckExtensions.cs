using Microsoft.Extensions.DependencyInjection;

namespace Shared.Web.Health;

/// <summary>Helpers for wiring up health checks shared across services.</summary>
public static class HealthCheckExtensions
{
    /// <summary>
    /// Registers a PostgreSQL health check tagged with <c>db</c> and <c>ready</c>.
    /// </summary>
    public static IServiceCollection AddPostgresHealthChecks(
        this IServiceCollection services,
        string connectionString,
        string name = "postgresql")
    {
        services.AddHealthChecks()
            .AddNpgSql(connectionString, name: name, tags: ["db", "ready"]);

        return services;
    }
}
