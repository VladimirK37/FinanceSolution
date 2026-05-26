using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Web.Auth;
using UserService.Api.Contracts;
using UserService.Application.Auth.Commands.Login;
using UserService.Application.Auth.Commands.Logout;
using UserService.Application.Auth.Commands.RefreshToken;
using UserService.Application.Auth.Commands.RegisterUser;

namespace UserService.Api.Controllers;

/// <summary>
/// HTTP endpoints for user registration and JWT-based authentication.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController(IMediator mediator, ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>Creates a new user account.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<RegisterUserResult>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken) =>
        Ok(await mediator.Send(
            new RegisterUserCommand(request.Name, request.Password, request.FavoriteCurrencies ?? []),
            cancellationToken));

    /// <summary>Authenticates a user and returns an access/refresh token pair.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResult>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new LoginCommand(request.Name, request.Password), cancellationToken));

    /// <summary>Exchanges a valid refresh token for a fresh token pair.</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<RefreshTokenResult>> Refresh(
        [FromBody] RefreshRequest request,
        CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new RefreshTokenCommand(request.RefreshToken), cancellationToken));

    /// <summary>Revokes the current access token and the supplied refresh token.</summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutRequest? request,
        CancellationToken cancellationToken)
    {
        var jti = currentUser.Jti;
        var expiresAt = currentUser.AccessTokenExpiresAt;

        if (string.IsNullOrEmpty(jti) || expiresAt is null)
            return BadRequest(new { message = "Invalid token." });

        await mediator.Send(new LogoutCommand(jti, expiresAt.Value, request?.RefreshToken), cancellationToken);
        return NoContent();
    }
}
