using Application.Common.Validation;
using FluentValidation;

namespace Application.Features.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Nom).NomValide();
        RuleFor(x => x.Prenom).NomValide();
        RuleFor(x => x.Email).EmailValide();
    }
}
