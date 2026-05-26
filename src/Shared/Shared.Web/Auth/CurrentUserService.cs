using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Shared.Web.Auth;

/// <summary>
/// Extracts user information from the current <see cref="HttpContext"/> JWT claims.
/// Resilient to <c>MapInboundClaims</c> being enabled or disabled.
/// </summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    /// <inheritdoc />
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    /// <inheritdoc />
    public int? UserId
    {
        get
        {
            var raw = FindClaim(JwtRegisteredClaimNames.Sub, ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : null;
        }
    }

    /// <inheritdoc />
    public string? Jti => FindClaim(JwtRegisteredClaimNames.Jti, "jti");

    /// <inheritdoc />
    public DateTime? AccessTokenExpiresAt
    {
        get
        {
            var raw = FindClaim(JwtRegisteredClaimNames.Exp, "exp");
            return long.TryParse(raw, out var unix)
                ? DateTimeOffset.FromUnixTimeSeconds(unix).UtcDateTime
                : null;
        }
    }

    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    private string? FindClaim(params string[] names)
    {
        if (User is null) return null;
        foreach (var name in names)
        {
            var value = User.FindFirstValue(name);
            if (!string.IsNullOrEmpty(value)) return value;
        }
        return null;
    }
}
