namespace Shared.Web.Auth;

/// <summary>
/// Provides typed access to the authenticated user's JWT claims for the
/// current HTTP request.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>Numeric user identifier from the <c>sub</c> claim, if present.</summary>
    int? UserId { get; }

    /// <summary>Access token identifier (<c>jti</c> claim).</summary>
    string? Jti { get; }

    /// <summary>Access token expiration (<c>exp</c> claim), in UTC.</summary>
    DateTime? AccessTokenExpiresAt { get; }

    /// <summary>True when the current request carries a valid bearer token.</summary>
    bool IsAuthenticated { get; }
}
