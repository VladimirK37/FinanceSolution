using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using UserService.Application.Common.Interfaces;
using UserService.Infrastructure.Persistence;
using UserService.Infrastructure.Persistence.Sql;

namespace UserService.Infrastructure.Repositories;

/// <summary>
/// PostgreSQL-backed implementation of <see cref="IRefreshTokenRepository"/>.
/// Uses the EF Core <see cref="AppDbContext"/> connection but raw ADO.NET
/// commands to keep refresh-token operations cheap and explicit.
/// </summary>
public class RefreshTokenRepository(AppDbContext dbContext) : IRefreshTokenRepository
{
    /// <inheritdoc />
    public Task AddAsync(int userId, string tokenHash, DateTime expiresAt, CancellationToken cancellationToken) =>
        ExecuteAsync(RefreshTokenSqlScripts.Insert, cancellationToken, command =>
        {
            AddParam(command, "user_id", userId);
            AddParam(command, "token_hash", tokenHash);
            AddParam(command, "expires_at", expiresAt.ToUniversalTime());
        });

    /// <inheritdoc />
    public async Task<int?> GetUserIdByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = RefreshTokenSqlScripts.SelectUserIdByHash;
        AddParam(command, "token_hash", tokenHash);
        AddParam(command, "now", DateTime.UtcNow);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? null : Convert.ToInt32(result);
    }

    /// <inheritdoc />
    public Task RevokeByTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        ExecuteAsync(RefreshTokenSqlScripts.RevokeByHash, cancellationToken, command =>
        {
            AddParam(command, "token_hash", tokenHash);
            AddParam(command, "now", DateTime.UtcNow);
        });

    /// <inheritdoc />
    public Task RevokeAllForUserAsync(int userId, CancellationToken cancellationToken) =>
        ExecuteAsync(RefreshTokenSqlScripts.RevokeAllForUser, cancellationToken, command =>
        {
            AddParam(command, "user_id", userId);
            AddParam(command, "now", DateTime.UtcNow);
        });

    private async Task ExecuteAsync(
        string sql,
        CancellationToken cancellationToken,
        Action<DbCommand> configure)
    {
        var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        configure(command);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connection = dbContext.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static void AddParam(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
