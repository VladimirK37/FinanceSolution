using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using UserService.Application.Auth.Commands.Login;
using UserService.Application.Auth.Commands.RegisterUser;
using UserService.IntegrationTests.Infrastructure;

namespace UserService.IntegrationTests.Auth;

public class AuthIntegrationTests : IClassFixture<PostgresFixture>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(PostgresFixture postgresFixture)
    {
        var factory = new IntegrationWebAppFactory(postgresFixture);
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_Login_Logout_Flow_Works()
    {
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "integration_user",
            password = "password123",
            favoriteCurrencies = new[] { "USD", "EUR" }
        });

        registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var registered = await registerResponse.Content.ReadFromJsonAsync<RegisterUserResult>();
        registered!.Name.Should().Be("integration_user");

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            name = "integration_user",
            password = "password123"
        });

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResult>();
        login!.AccessToken.Should().NotBeNullOrWhiteSpace();
        login.RefreshToken.Should().NotBeNullOrWhiteSpace();

        var authorized = new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout");
        authorized.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
        authorized.Content = JsonContent.Create(new { refreshToken = login.RefreshToken });

        var logoutResponse = await _client.SendAsync(authorized);
        logoutResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Register_ReturnsProblemDetails_WhenFavoriteCurrencyMissing()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "missing_fav_user",
            password = "password123",
            favoriteCurrencies = new[] { "XXX" }
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("missingCurrencies");
    }
}
