using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;

namespace Shared.Web.Auth;

/// <summary>
/// Short-circuits authenticated requests whose JWT <c>jti</c> has been revoked.
/// </summary>
public class RevokedTokenMiddleware(RequestDelegate next)
{
    /// <summary>ASP.NET Core middleware entry point.</summary>
    public async Task InvokeAsync(HttpContext context, IRevokedTokenStore revokedTokenStore)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var jti = context.User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            if (!string.IsNullOrEmpty(jti) &&
                await revokedTokenStore.IsRevokedAsync(jti, context.RequestAborted))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "Token has been revoked." });
                return;
            }
        }

        await next(context);
    }
}
