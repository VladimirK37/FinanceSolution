using MediatR;

namespace UserService.Application.Auth.Commands.RefreshToken;

/// <summary>
/// Exchanges a valid refresh token for a new access/refresh token pair.
/// </summary>
/// <param name="RefreshToken">Currently valid refresh token.</param>
public record RefreshTokenCommand(string RefreshToken) : IRequest<RefreshTokenResult>;
