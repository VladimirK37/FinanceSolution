namespace UserService.Application.Common.Interfaces;

/// <summary>
/// Storage abstraction for opaque refresh tokens. Tokens are stored as
/// deterministic hashes (never in plain text).
/// </summary>
public interface IRefreshTokenRepository
{
    /// <summary>Persists a new refresh token hash for the specified user.</summary>
    Task AddAsync(int userId, string tokenHash, DateTime expiresAt, CancellationToken cancellationToken);

    /// <summary>Returns the user id bound to the token hash, or <c>null</c> when it is missing/revoked/expired.</summary>
    Task<int?> GetUserIdByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>Marks a single refresh token as revoked.</summary>
    Task RevokeByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>Revokes every active refresh token issued to the user.</summary>
    Task RevokeAllForUserAsync(int userId, CancellationToken cancellationToken);
}
