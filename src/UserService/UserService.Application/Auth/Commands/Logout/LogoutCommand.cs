using MediatR;

namespace UserService.Application.Auth.Commands.Logout;

/// <summary>
/// Revokes the current access token (by jti) and optionally the supplied refresh token.
/// </summary>
/// <param name="Jti">Access token identifier extracted from the JWT.</param>
/// <param name="AccessTokenExpiresAt">Expiration timestamp of the access token (UTC).</param>
/// <param name="RefreshToken">Optional refresh token to revoke.</param>
public record LogoutCommand(string Jti, DateTime AccessTokenExpiresAt, string? RefreshToken) : IRequest;
