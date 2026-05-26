using FluentValidation;

namespace UserService.Application.Auth.Commands.RegisterUser;

/// <summary>FluentValidation rules for <see cref="RegisterUserCommand"/>.</summary>
public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
        RuleForEach(x => x.FavoriteCurrencies).NotEmpty().MaximumLength(50);
    }
}
