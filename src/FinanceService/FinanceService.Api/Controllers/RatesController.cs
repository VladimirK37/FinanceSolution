using FinanceService.Application.Common.Models;
using FinanceService.Application.Rates.Queries.GetUserRates;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Web.Auth;

namespace FinanceService.Api.Controllers;

/// <summary>HTTP endpoints for currency rate queries scoped to the current user.</summary>
[ApiController]
[Route("api/rates")]
[Authorize]
public class RatesController(IMediator mediator, ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>Returns rates for the authenticated user's favorite currencies.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserRateDto>>> GetUserRates(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return Unauthorized(new { message = "Invalid user id in token." });

        var rates = await mediator.Send(new GetUserRatesQuery(currentUser.UserId.Value), cancellationToken);
        return Ok(rates);
    }
}
