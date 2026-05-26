namespace UserService.Api.Contracts;

/// <summary>
/// Payload for the <c>POST /api/auth/register</c> endpoint.
/// </summary>
/// <param name="Name">Unique user name.</param>
/// <param name="Password">Plain-text password (will be hashed server-side).</param>
/// <param name="FavoriteCurrencies">Optional list of ISO currency codes to subscribe to.</param>
public record RegisterRequest(string Name, string Password, IReadOnlyList<string>? FavoriteCurrencies);
