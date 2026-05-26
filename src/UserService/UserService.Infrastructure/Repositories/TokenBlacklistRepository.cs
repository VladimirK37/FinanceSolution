using Shared.Web.Auth;
using UserService.Application.Common.Interfaces;

namespace UserService.Infrastructure.Repositories;

/// <summary>
/// Adapter mapping <see cref="ITokenBlacklistRepository"/> calls to the
/// shared <see cref="IRevokedTokenStore"/>.
/// </summary>
public class TokenBlacklistRepository(IRevokedTokenStore revokedTokenStore) : ITokenBlacklistRepository
{
    /// <inheritdoc />
    public Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken) =>
        revokedTokenStore.IsRevokedAsync(jti, cancellationToken);

    /// <inheritdoc />
    public Task RevokeAsync(string jti, DateTime expiresAt, CancellationToken cancellationToken) =>
        revokedTokenStore.RevokeAsync(jti, expiresAt, cancellationToken);
}
