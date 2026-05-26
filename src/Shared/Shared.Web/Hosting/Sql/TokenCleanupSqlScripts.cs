namespace Shared.Web.Hosting.Sql;

/// <summary>
/// SQL scripts used by <see cref="ExpiredTokenCleanupService"/>.
/// </summary>
internal static class TokenCleanupSqlScripts
{
    public const string DeleteExpiredTokens = """
        DELETE FROM revoked_token WHERE expires_at < @now;
        DELETE FROM refresh_token WHERE expires_at < @now;
        """;
}
