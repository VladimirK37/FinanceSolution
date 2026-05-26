using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Shared.Web.Auth;

/// <summary>
/// Centralized DI/middleware helpers for JWT bearer authentication used by
/// all services in the solution.
/// </summary>
public static class JwtAuthenticationExtensions
{
    /// <summary>
    /// Configures JWT bearer authentication with the shared <see cref="JwtOptions"/>
    /// and validates issuer/audience/lifetime/signing key.
    /// </summary>
    public static IServiceCollection AddSharedJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        bool mapInboundClaims = true)
    {
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        ValidateJwtOptions(jwtOptions, configuration);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = mapInboundClaims;

                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                };

                if (!mapInboundClaims)
                    parameters.NameClaimType = JwtRegisteredClaimNames.Sub;

                options.TokenValidationParameters = parameters;
            });

        services.AddSingleton(jwtOptions);
        return services;
    }

    /// <summary>Registers the PostgreSQL-backed <see cref="IRevokedTokenStore"/>.</summary>
    public static IServiceCollection AddRevokedTokenStore(this IServiceCollection services)
    {
        services.AddSingleton<IRevokedTokenStore, RevokedTokenStore>();
        return services;
    }

    /// <summary>Registers <see cref="ICurrentUserService"/> and its dependencies.</summary>
    public static IServiceCollection AddCurrentUserService(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        return services;
    }

    /// <summary>Adds the <see cref="RevokedTokenMiddleware"/> to the pipeline.</summary>
    public static IApplicationBuilder UseRevokedTokenValidation(this IApplicationBuilder app) =>
        app.UseMiddleware<RevokedTokenMiddleware>();

    private static void ValidateJwtOptions(JwtOptions options, IConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(options.Secret))
        {
            throw new InvalidOperationException(
                "JWT secret is not configured. Set Jwt:Secret or environment variable Jwt__Secret.");
        }

        if (options.Secret.Length < 32 &&
            !configuration.GetValue<bool>("Jwt:AllowDevelopmentSecret"))
        {
            throw new InvalidOperationException("JWT secret must be at least 32 characters in non-development environments.");
        }
    }
}
