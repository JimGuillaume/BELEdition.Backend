using Application.Common.Validation;
using FluentValidation;

namespace Application.Features.Users.Commands.RegisterUser;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Nom).NomValide();
        RuleFor(x => x.Prenom).NomValide();
        RuleFor(x => x.Email).EmailValide();
    }
}
