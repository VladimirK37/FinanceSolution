using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Shared.Web.Hosting.Sql;

namespace Shared.Web.Hosting;

/// <summary>
/// Background service that periodically removes expired revoked-token and
/// refresh-token rows from PostgreSQL.
/// </summary>
public class ExpiredTokenCleanupService(
    string connectionString,
    ILogger<ExpiredTokenCleanupService> logger) : BackgroundService
{
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(6);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Token cleanup failed");
            }

            await Task.Delay(CleanupInterval, stoppingToken);
        }
    }

    private async Task CleanupAsync(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(TokenCleanupSqlScripts.DeleteExpiredTokens, connection);
        command.Parameters.AddWithValue("now", DateTime.UtcNow);

        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        logger.LogInformation("Token cleanup completed, rows affected: {Count}", affected);
    }
}
