using FluentAssertions;
using Moq;
using Shared.Web.Exceptions;
using UserService.Application.Auth.Commands.RegisterUser;
using UserService.Application.Common.Interfaces;
using UserService.Domain.Entities;

namespace UserService.Tests.Auth;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<ICurrencyLookup> _currencyLookup = new();

    [Fact]
    public async Task Handle_CreatesUser_WhenNameIsUnique()
    {
        _userRepository.Setup(r => r.ExistsAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _currencyLookup.Setup(c => c.GetMissingCurrencyCodesAsync(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<string>());
        _passwordHasher.Setup(h => h.Hash("password")).Returns("hashed");
        _userRepository.Setup(r => r.CreateAsync(It.IsAny<User>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new RegisterUserCommandHandler(_userRepository.Object, _passwordHasher.Object, _currencyLookup.Object);
        var result = await handler.Handle(new RegisterUserCommand("alice", "password", ["USD"]), CancellationToken.None);

        result.UserId.Should().Be(1);
        result.Name.Should().Be("alice");
    }

    [Fact]
    public async Task Handle_Throws_WhenUserExists()
    {
        _userRepository.Setup(r => r.ExistsAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new RegisterUserCommandHandler(_userRepository.Object, _passwordHasher.Object, _currencyLookup.Object);
        var act = () => handler.Handle(new RegisterUserCommand("alice", "password", []), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Handle_ThrowsBusinessException_WhenFavoritesMissing()
    {
        _userRepository.Setup(r => r.ExistsAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _currencyLookup.Setup(c => c.GetMissingCurrencyCodesAsync(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { "XXX" });

        var handler = new RegisterUserCommandHandler(_userRepository.Object, _passwordHasher.Object, _currencyLookup.Object);
        var act = () => handler.Handle(new RegisterUserCommand("alice", "password", ["XXX"]), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessException>();
    }
}
