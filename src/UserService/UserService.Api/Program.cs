using Microsoft.OpenApi.Models;
using Shared.Web;
using Shared.Web.Auth;
using Shared.Web.Health;
using Shared.Web.Hosting;
using UserService.Application.Configuration;
using UserService.Infrastructure.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSharedWeb();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSharedJwtAuthentication(builder.Configuration, mapInboundClaims: false);
builder.Services.AddCurrentUserService();
builder.Services.AddPostgresHealthChecks(
    builder.Configuration.GetConnectionString("Default")!);
builder.Services.AddExpiredTokenCleanup(builder.Configuration);

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "User Service API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseSharedWeb();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseRevokedTokenValidation();
app.UseAuthorization();
app.MapControllers();
app.MapDefaultHealthChecks();

app.Run();

/// <summary>Marker type required by <see cref="Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory{TEntryPoint}"/>.</summary>
public partial class Program;
