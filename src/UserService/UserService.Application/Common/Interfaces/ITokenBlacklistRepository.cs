namespace UserService.Application.Common.Interfaces;

/// <summary>
/// Application-layer abstraction over the access-token blacklist. Backed by
/// the shared <c>revoked_token</c> table.
/// </summary>
public interface ITokenBlacklistRepository
{
    /// <summary>Returns <c>true</c> when the supplied <c>jti</c> is blacklisted.</summary>
    Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken);

    /// <summary>Adds the supplied <c>jti</c> to the blacklist until <paramref name="expiresAt"/>.</summary>
    Task RevokeAsync(string jti, DateTime expiresAt, CancellationToken cancellationToken);
}
