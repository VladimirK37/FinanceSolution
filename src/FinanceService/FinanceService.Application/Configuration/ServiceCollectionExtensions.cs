using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceService.Application.Configuration;

/// <summary>
/// DI registration helpers for the FinanceService application layer.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Registers MediatR handlers from this assembly.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
}
