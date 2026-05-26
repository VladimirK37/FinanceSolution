using MediatR;
using UserService.Application.Common.Interfaces;

namespace UserService.Application.Auth.Commands.Logout;

/// <summary>Handles <see cref="LogoutCommand"/>.</summary>
public class LogoutCommandHandler(
    ITokenBlacklistRepository tokenBlacklistRepository,
    IRefreshTokenRepository refreshTokenRepository,
    ITokenService tokenService) : IRequestHandler<LogoutCommand>
{
    /// <inheritdoc />
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await tokenBlacklistRepository.RevokeAsync(
            request.Jti, request.AccessTokenExpiresAt, cancellationToken);

        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var hash = tokenService.HashRefreshToken(request.RefreshToken);
            await refreshTokenRepository.RevokeByTokenHashAsync(hash, cancellationToken);
        }
    }
}
