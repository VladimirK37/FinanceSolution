namespace UserService.Application.Common.Models;

/// <summary>
/// Pair containing a signed JWT access token and its identifier (jti).
/// </summary>
/// <param name="AccessToken">Signed JWT access token.</param>
/// <param name="Jti">Unique token identifier used for revocation.</param>
/// <param name="AccessTokenExpiresAt">Access token expiration timestamp (UTC).</param>
public record TokenPair(string AccessToken, string Jti, DateTime AccessTokenExpiresAt);
