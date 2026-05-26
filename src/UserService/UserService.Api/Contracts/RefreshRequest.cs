namespace UserService.Api.Contracts;

/// <summary>
/// Payload for the <c>POST /api/auth/refresh</c> endpoint.
/// </summary>
/// <param name="RefreshToken">A previously issued refresh token.</param>
public record RefreshRequest(string RefreshToken);
