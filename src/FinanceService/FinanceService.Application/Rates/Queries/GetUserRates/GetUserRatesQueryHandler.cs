using FinanceService.Application.Common.Interfaces;
using FinanceService.Application.Common.Models;
using MediatR;

namespace FinanceService.Application.Rates.Queries.GetUserRates;

/// <summary>Handles <see cref="GetUserRatesQuery"/>.</summary>
public class GetUserRatesQueryHandler(ICurrencyRatesRepository currencyRatesRepository)
    : IRequestHandler<GetUserRatesQuery, IReadOnlyList<UserRateDto>>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<UserRateDto>> Handle(
        GetUserRatesQuery request,
        CancellationToken cancellationToken)
    {
        var rates = await currencyRatesRepository.GetFavoriteRatesByUserIdAsync(
            request.UserId, cancellationToken);

        return rates.Select(r => new UserRateDto(r.Name, r.Rate)).ToList();
    }
}
