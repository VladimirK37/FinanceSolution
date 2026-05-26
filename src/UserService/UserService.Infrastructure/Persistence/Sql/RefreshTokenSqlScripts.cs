namespace UserService.Infrastructure.Persistence.Sql;

/// <summary>
/// SQL scripts used by <see cref="Repositories.RefreshTokenRepository"/>.
/// Centralized here to keep the repository readable and to allow
/// search/lint tooling to operate on raw SQL.
/// </summary>
internal static class RefreshTokenSqlScripts
{
    public const string Insert = """
        INSERT INTO refresh_token (user_id, token_hash, expires_at)
        VALUES (@user_id, @token_hash, @expires_at);
        """;

    public const string SelectUserIdByHash = """
        SELECT user_id FROM refresh_token
        WHERE token_hash = @token_hash
          AND revoked_at IS NULL
          AND expires_at > @now
        LIMIT 1;
        """;

    public const string RevokeByHash = """
        UPDATE refresh_token
        SET revoked_at = @now
        WHERE token_hash = @token_hash AND revoked_at IS NULL;
        """;

    public const string RevokeAllForUser = """
        UPDATE refresh_token
        SET revoked_at = @now
        WHERE user_id = @user_id AND revoked_at IS NULL;
        """;
}
