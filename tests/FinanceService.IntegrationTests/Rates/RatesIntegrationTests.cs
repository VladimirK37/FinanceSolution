using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FinanceService.Application.Common.Models;
using FinanceService.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shared.Web.Auth;
using UserService.Domain.Entities;
using UserService.Infrastructure.Security;

namespace FinanceService.IntegrationTests.Rates;

public class RatesIntegrationTests : IClassFixture<PostgresFixture>
{
    private readonly HttpClient _client;
    private readonly PostgresFixture _postgresFixture;

    public RatesIntegrationTests(PostgresFixture postgresFixture)
    {
        _postgresFixture = postgresFixture;
        var factory = new IntegrationWebAppFactory(postgresFixture);
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetRates_ReturnsUserFavorites()
    {
        var factory = new IntegrationWebAppFactory(_postgresFixture);
        var userId = await _postgresFixture.GetFinanceUserIdAsync();

        using var scope = factory.Services.CreateScope();
        var jwtOptions = scope.ServiceProvider.GetRequiredService<JwtOptions>();
        var tokenService = new JwtTokenService(Options.Create(jwtOptions));
        var token = tokenService.GenerateTokenPair(new User
        {
            Id = userId,
            Name = "finance_user",
            PasswordHash = "hash"
        }).AccessToken;

        var request = new HttpRequestMessage(HttpMethod.Get, "/api/rates");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var rates = await response.Content.ReadFromJsonAsync<List<UserRateDto>>();
        rates.Should().HaveCount(2);
        rates!.Select(r => r.Name).Should().BeEquivalentTo(["USD", "EUR"]);
    }

    [Fact]
    public async Task GetRates_ReturnsUnauthorized_WithoutToken()
    {
        var response = await _client.GetAsync("/api/rates");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
