using MediatR;
using UserService.Application.Common.Interfaces;

namespace UserService.Application.Auth.Commands.Login;

/// <summary>Handles <see cref="LoginCommand"/>.</summary>
public class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository) : IRequestHandler<LoginCommand, LoginResult>
{
    /// <inheritdoc />
    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByNameAsync(request.Name, cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        var tokenPair = tokenService.GenerateTokenPair(user);
        var refreshToken = tokenService.GenerateRefreshToken();
        var refreshHash = tokenService.HashRefreshToken(refreshToken);
        var refreshExpires = DateTime.UtcNow.AddDays(tokenService.RefreshTokenExpirationDays);

        await refreshTokenRepository.AddAsync(user.Id, refreshHash, refreshExpires, cancellationToken);

        return new LoginResult(
            tokenPair.AccessToken,
            refreshToken,
            tokenPair.AccessTokenExpiresAt,
            refreshExpires);
    }
}
