using FluentValidation;

namespace UserService.Application.Auth.Commands.RefreshToken;

/// <summary>FluentValidation rules for <see cref="RefreshTokenCommand"/>.</summary>
public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator() =>
        RuleFor(x => x.RefreshToken).NotEmpty();
}
