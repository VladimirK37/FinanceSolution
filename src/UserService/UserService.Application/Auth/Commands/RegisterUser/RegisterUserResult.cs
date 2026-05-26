namespace UserService.Application.Auth.Commands.RegisterUser;

/// <summary>
/// Result of the <see cref="RegisterUserCommand"/>.
/// </summary>
/// <param name="UserId">Generated identifier of the new user.</param>
/// <param name="Name">User name (unique).</param>
public record RegisterUserResult(int UserId, string Name);
