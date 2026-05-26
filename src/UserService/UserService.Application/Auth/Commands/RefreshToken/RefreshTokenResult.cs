namespace UserService.Application.Auth.Commands.RefreshToken;

/// <summary>
/// Result of the <see cref="RefreshTokenCommand"/>: a rotated access/refresh
/// token pair with their expiration timestamps.
/// </summary>
public record RefreshTokenResult(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    DateTime RefreshTokenExpiresAt);
