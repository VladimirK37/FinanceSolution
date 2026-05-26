using Microsoft.Extensions.Configuration;
using Npgsql;
using Shared.Web.Auth.Sql;

namespace Shared.Web.Auth;

/// <summary>
/// PostgreSQL-backed implementation of <see cref="IRevokedTokenStore"/>.
/// Resolves the connection string lazily from <see cref="IConfiguration"/>
/// so tests can override it via in-memory configuration.
/// </summary>
public class RevokedTokenStore(IConfiguration configuration) : IRevokedTokenStore
{
    /// <inheritdoc />
    public async Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(GetConnectionString());
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(RevokedTokenSqlScripts.IsRevoked, connection);
        command.Parameters.AddWithValue("jti", jti);
        return await command.ExecuteScalarAsync(cancellationToken) is not null;
    }

    /// <inheritdoc />
    public async Task RevokeAsync(string jti, DateTime expiresAt, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(GetConnectionString());
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(RevokedTokenSqlScripts.Revoke, connection);
        command.Parameters.AddWithValue("jti", jti);
        command.Parameters.AddWithValue("expires_at", expiresAt.ToUniversalTime());
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private string GetConnectionString() =>
        configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException("Connection string 'Default' is required.");
}
