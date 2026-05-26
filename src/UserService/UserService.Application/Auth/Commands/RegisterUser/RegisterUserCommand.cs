using MediatR;

namespace UserService.Application.Auth.Commands.RegisterUser;

/// <summary>
/// Creates a new user with an optional initial set of favorite currencies.
/// </summary>
/// <param name="Name">Unique user name.</param>
/// <param name="Password">Plain-text password (hashed by the handler).</param>
/// <param name="FavoriteCurrencies">ISO currency codes to subscribe to.</param>
public record RegisterUserCommand(string Name, string Password, IReadOnlyList<string> FavoriteCurrencies)
    : IRequest<RegisterUserResult>;
