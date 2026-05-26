using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Web.Hosting;

namespace UserService.IntegrationTests.Infrastructure;

public class IntegrationWebAppFactory(PostgresFixture postgresFixture) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = postgresFixture.ConnectionString,
                ["Jwt:Secret"] = "IntegrationTestSecret_Minimum32CharactersLong!",
                ["Jwt:AllowDevelopmentSecret"] = "true",
                ["Jwt:AccessTokenExpirationMinutes"] = "15",
                ["Jwt:RefreshTokenExpirationDays"] = "7"
            });
        });

        builder.ConfigureServices(services =>
        {
            var cleanupDescriptors = services
                .Where(d => d.ImplementationType == typeof(ExpiredTokenCleanupService))
                .ToList();
            foreach (var descriptor in cleanupDescriptors)
                services.Remove(descriptor);
        });
    }
}
