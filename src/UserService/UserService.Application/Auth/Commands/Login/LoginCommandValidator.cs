using FluentValidation;

namespace UserService.Application.Auth.Commands.Login;

/// <summary>FluentValidation rules for <see cref="LoginCommand"/>.</summary>
public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}
