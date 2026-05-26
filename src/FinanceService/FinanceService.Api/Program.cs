using FinanceService.Application.Configuration;
using FinanceService.Infrastructure.Configuration;
using Microsoft.OpenApi.Models;
using Shared.Web;
using Shared.Web.Auth;
using Shared.Web.Health;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSharedWeb();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSharedJwtAuthentication(builder.Configuration, mapInboundClaims: false);
builder.Services.AddCurrentUserService();
builder.Services.AddRevokedTokenStore();
builder.Services.AddPostgresHealthChecks(
    builder.Configuration.GetConnectionString("Default")!);

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Finance Service API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Введите JWT-токен.",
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
