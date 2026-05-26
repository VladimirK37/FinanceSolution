using FinanceService.Application.Common.Models;
using MediatR;

namespace FinanceService.Application.Rates.Queries.GetUserRates;

/// <summary>
/// Returns currency rates for the user's favorite currencies.
/// </summary>
/// <param name="UserId">Identifier of the user requesting the rates.</param>
public record GetUserRatesQuery(int UserId) : IRequest<IReadOnlyList<UserRateDto>>;
