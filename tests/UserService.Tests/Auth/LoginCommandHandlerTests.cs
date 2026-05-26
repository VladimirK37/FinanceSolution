using FluentAssertions;
using Moq;
using UserService.Application.Auth.Commands.Login;
using UserService.Application.Common.Interfaces;
using UserService.Application.Common.Models;
using UserService.Domain.Entities;

namespace UserService.Tests.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<ITokenService> _tokenService = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();

    public LoginCommandHandlerTests()
    {
        _tokenService.Setup(t => t.RefreshTokenExpirationDays).Returns(7);
    }

    [Fact]
    public async Task Handle_ReturnsToken_WhenCredentialsValid()
    {
        var user = new User { Id = 5, Name = "alice", PasswordHash = "hash" };
        _userRepository.Setup(r => r.GetByNameAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify("password", "hash")).Returns(true);
        _tokenService.Setup(t => t.GenerateTokenPair(user))
            .Returns(new TokenPair("access", "jti", DateTime.UtcNow.AddMinutes(15)));
        _tokenService.Setup(t => t.GenerateRefreshToken()).Returns("refresh-plain");
        _tokenService.Setup(t => t.HashRefreshToken("refresh-plain")).Returns("refresh-hash");

        var handler = new LoginCommandHandler(
            _userRepository.Object,
            _passwordHasher.Object,
            _tokenService.Object,
            _refreshTokenRepository.Object);

        var result = await handler.Handle(new LoginCommand("alice", "password"), CancellationToken.None);

        result.AccessToken.Should().Be("access");
        result.RefreshToken.Should().Be("refresh-plain");
        _refreshTokenRepository.Verify(
            r => r.AddAsync(5, "refresh-hash", It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Throws_WhenCredentialsInvalid()
    {
        _userRepository.Setup(r => r.GetByNameAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var handler = new LoginCommandHandler(
            _userRepository.Object,
            _passwordHasher.Object,
            _tokenService.Object,
            _refreshTokenRepository.Object);

        var act = () => handler.Handle(new LoginCommand("alice", "wrong"), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
