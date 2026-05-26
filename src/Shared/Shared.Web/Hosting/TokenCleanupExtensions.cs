using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Shared.Web.Hosting;

/// <summary>
/// DI helpers for the <see cref="ExpiredTokenCleanupService"/> background job.
/// </summary>
public static class TokenCleanupExtensions
{
    /// <summary>
    /// Registers the cleanup background service. No-ops when the
    /// <c>Default</c> connection string is missing.
    /// </summary>
    public static IServiceCollection AddExpiredTokenCleanup(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
            return services;

        services.AddHostedService(sp =>
            new ExpiredTokenCleanupService(
                connectionString,
                sp.GetRequiredService<ILogger<ExpiredTokenCleanupService>>()));

        return services;
    }
}
