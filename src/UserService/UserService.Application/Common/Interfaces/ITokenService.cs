using UserService.Application.Common.Models;
using UserService.Domain.Entities;

namespace UserService.Application.Common.Interfaces;

/// <summary>
/// Issues and hashes JWT access tokens and opaque refresh tokens.
/// </summary>
public interface ITokenService
{
    /// <summary>Generates a signed JWT access token for the specified user.</summary>
    TokenPair GenerateTokenPair(User user);

    /// <summary>Generates a cryptographically strong opaque refresh token.</summary>
    string GenerateRefreshToken();

    /// <summary>Returns a deterministic hash of the refresh token suitable for storage.</summary>
    string HashRefreshToken(string refreshToken);

    /// <summary>Configured refresh token lifetime in days.</summary>
    int RefreshTokenExpirationDays { get; }
}
