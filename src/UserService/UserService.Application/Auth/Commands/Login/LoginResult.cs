namespace UserService.Application.Auth.Commands.Login;

/// <summary>
/// Result of the <see cref="LoginCommand"/>: a freshly issued access/refresh
/// token pair with their expiration timestamps.
/// </summary>
public record LoginResult(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    DateTime RefreshTokenExpiresAt);
