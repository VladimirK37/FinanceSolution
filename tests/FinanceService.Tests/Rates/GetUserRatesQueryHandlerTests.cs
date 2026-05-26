using FinanceService.Application.Common.Interfaces;
using FinanceService.Application.Common.Models;
using FinanceService.Application.Rates.Queries.GetUserRates;
using FluentAssertions;
using Moq;

namespace FinanceService.Tests.Rates;

public class GetUserRatesQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsMappedRates()
    {
        var repository = new Mock<ICurrencyRatesRepository>();
        repository.Setup(r => r.GetFavoriteRatesByUserIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CurrencyRateDto>
            {
                new("USD", 92.5m),
                new("EUR", 100.1m)
            });

        var handler = new GetUserRatesQueryHandler(repository.Object);
        var result = await handler.Handle(new GetUserRatesQuery(10), CancellationToken.None);

        result.Should().HaveCount(2);
        result[0].Name.Should().Be("USD");
        result[0].Rate.Should().Be(92.5m);
        result[1].Name.Should().Be("EUR");
    }

    [Fact]
    public async Task Handle_ReturnsEmpty_WhenNoFavorites()
    {
        var repository = new Mock<ICurrencyRatesRepository>();
        repository.Setup(r => r.GetFavoriteRatesByUserIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<CurrencyRateDto>());

        var handler = new GetUserRatesQueryHandler(repository.Object);
        var result = await handler.Handle(new GetUserRatesQuery(1), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
