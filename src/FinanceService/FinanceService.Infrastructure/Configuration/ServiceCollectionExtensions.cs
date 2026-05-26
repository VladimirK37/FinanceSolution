using FinanceService.Application.Common.Interfaces;
using FinanceService.Infrastructure.Persistence;
using FinanceService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceService.Infrastructure.Configuration;

/// <summary>
/// DI registration helpers for the FinanceService infrastructure layer.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Registers EF Core and repositories.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<ICurrencyRatesRepository, CurrencyRatesRepository>();

        return services;
    }
}
