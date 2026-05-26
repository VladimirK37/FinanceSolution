using System.Net;
using MediatR;
using Shared.Web.Exceptions;
using UserService.Application.Common.Interfaces;
using UserService.Domain.Entities;

namespace UserService.Application.Auth.Commands.RegisterUser;

/// <summary>Handles <see cref="RegisterUserCommand"/>.</summary>
public class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ICurrencyLookup currencyLookup) : IRequestHandler<RegisterUserCommand, RegisterUserResult>
{
    /// <inheritdoc />
    public async Task<RegisterUserResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsAsync(request.Name, cancellationToken))
            throw new InvalidOperationException("User with this name already exists.");

        var normalizedFavorites = NormalizeCurrencyCodes(request.FavoriteCurrencies);

        if (normalizedFavorites.Count > 0)
        {
            var missing = await currencyLookup.GetMissingCurrencyCodesAsync(
                normalizedFavorites, cancellationToken);

            if (missing.Count > 0)
            {
                throw new BusinessException(
                    HttpStatusCode.BadRequest,
                    "One or more favorite currencies were not found.",
                    new Dictionary<string, object?> { ["missingCurrencies"] = missing });
            }
        }

        var user = new User
        {
            Name = request.Name,
            PasswordHash = passwordHasher.Hash(request.Password)
        };

        var userId = await userRepository.CreateAsync(user, normalizedFavorites, cancellationToken);
        return new RegisterUserResult(userId, user.Name);
    }

    private static IReadOnlyList<string> NormalizeCurrencyCodes(IReadOnlyList<string> codes) =>
        codes.Select(code => code.Trim().ToUpperInvariant())
             .Where(code => code.Length > 0)
             .Distinct()
             .ToList();
}
