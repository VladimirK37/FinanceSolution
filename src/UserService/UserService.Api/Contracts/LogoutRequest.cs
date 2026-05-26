namespace UserService.Api.Contracts;

/// <summary>
/// Payload for the <c>POST /api/auth/logout</c> endpoint.
/// </summary>
/// <param name="RefreshToken">Optional refresh token to invalidate together with the access token.</param>
public record LogoutRequest(string? RefreshToken);
