namespace UserService.Api.Contracts;

/// <summary>
/// Payload for the <c>POST /api/auth/login</c> endpoint.
/// </summary>
/// <param name="Name">User name.</param>
/// <param name="Password">Plain-text password.</param>
public record LoginRequest(string Name, string Password);
