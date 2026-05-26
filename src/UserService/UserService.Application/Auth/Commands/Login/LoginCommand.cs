using MediatR;

namespace UserService.Application.Auth.Commands.Login;

/// <summary>
/// Authenticates a user and issues a new access/refresh token pair.
/// </summary>
/// <param name="Name">User name.</param>
/// <param name="Password">Plain-text password.</param>
public record LoginCommand(string Name, string Password) : IRequest<LoginResult>;
