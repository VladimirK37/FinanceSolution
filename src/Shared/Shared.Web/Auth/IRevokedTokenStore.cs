namespace Shared.Web.Auth;

/// <summary>
/// Persistent store for revoked JWT identifiers (jti). Used to enforce
/// "logout" semantics on stateless tokens until they naturally expire.
/// </summary>
public interface IRevokedTokenStore
{
    /// <summary>Returns true when the supplied jti has been revoked.</summary>
    Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken);

    /// <summary>Marks the supplied jti as revoked until <paramref name="expiresAt"/>.</summary>
    Task RevokeAsync(string jti, DateTime expiresAt, CancellationToken cancellationToken);
}
