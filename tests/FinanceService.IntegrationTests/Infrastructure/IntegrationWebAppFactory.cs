using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace FinanceService.IntegrationTests.Infrastructure;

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
                ["Jwt:Issuer"] = "CurrencyExchange",
                ["Jwt:Audience"] = "CurrencyExchangeClients"
            });
        });
    }
}
