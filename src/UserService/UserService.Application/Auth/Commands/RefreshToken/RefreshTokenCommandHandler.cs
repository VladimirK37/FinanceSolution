using MediatR;
using UserService.Application.Common.Interfaces;

namespace UserService.Application.Auth.Commands.RefreshToken;

/// <summary>Handles <see cref="RefreshTokenCommand"/>.</summary>
public class RefreshTokenCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IUserRepository userRepository,
    ITokenService tokenService) : IRequestHandler<RefreshTokenCommand, RefreshTokenResult>
{
    /// <inheritdoc />
    public async Task<RefreshTokenResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var hash = tokenService.HashRefreshToken(request.RefreshToken);
        var userId = await refreshTokenRepository.GetUserIdByTokenHashAsync(hash, cancellationToken);
        if (userId is null)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        var user = await userRepository.GetByIdAsync(userId.Value, cancellationToken);
        if (user is null)
            throw new UnauthorizedAccessException("User not found.");

        await refreshTokenRepository.RevokeByTokenHashAsync(hash, cancellationToken);

        var tokenPair = tokenService.GenerateTokenPair(user);
        var newRefreshToken = tokenService.GenerateRefreshToken();
        var newHash = tokenService.HashRefreshToken(newRefreshToken);
        var refreshExpires = DateTime.UtcNow.AddDays(tokenService.RefreshTokenExpirationDays);

        await refreshTokenRepository.AddAsync(user.Id, newHash, refreshExpires, cancellationToken);

        return new RefreshTokenResult(
            tokenPair.AccessToken,
            newRefreshToken,
            tokenPair.AccessTokenExpiresAt,
            refreshExpires);
    }
}
