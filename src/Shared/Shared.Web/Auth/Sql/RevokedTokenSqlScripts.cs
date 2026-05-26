namespace Shared.Web.Auth.Sql;

/// <summary>
/// SQL scripts used by <see cref="RevokedTokenStore"/>.
/// </summary>
internal static class RevokedTokenSqlScripts
{
    public const string IsRevoked =
        "SELECT 1 FROM revoked_token WHERE jti = @jti LIMIT 1";

    public const string Revoke =
        "INSERT INTO revoked_token (jti, expires_at) VALUES (@jti, @expires_at) ON CONFLICT (jti) DO NOTHING;";
}
