using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Shared.Web;
using Shared.Web.Auth;
using Shared.Web.Health;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSharedWeb();
builder.Services.AddSharedJwtAuthentication(builder.Configuration, mapInboundClaims: false);
builder.Services.AddRevokedTokenStore();
builder.Services.AddPostgresHealthChecks(
    builder.Configuration.GetConnectionString("Default")!);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("api", limiter =>
    {
        limiter.PermitLimit = 100;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
});

builder.Services.AddAuthorization();
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseSharedWeb();
app.UseRateLimiter();
app.UseAuthentication();
app.UseRevokedTokenValidation();
app.UseAuthorization();

app.MapReverseProxy().RequireRateLimiting("api");
app.MapDefaultHealthChecks();

app.Run();

/// <summary>Marker type for integration testing scenarios.</summary>
public partial class Program;
