namespace Shared.Web.Auth;

/// <summary>
/// Strongly-typed JWT bearer configuration bound from the <c>Jwt</c>
/// configuration section.
/// </summary>
public class JwtOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Jwt";

    /// <summary>JWT issuer (<c>iss</c> claim).</summary>
    public string Issuer { get; set; } = "CurrencyExchange";

    /// <summary>JWT audience (<c>aud</c> claim).</summary>
    public string Audience { get; set; } = "CurrencyExchangeClients";

    /// <summary>HMAC SHA-256 signing secret. Must be at least 32 chars in non-dev environments.</summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>Access token lifetime in minutes.</summary>
    public int AccessTokenExpirationMinutes { get; set; } = 15;

    /// <summary>Refresh token lifetime in days.</summary>
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
