using FluentValidation;

namespace Application.Features.Users.Commands.RegisterUser;

public sealed class RegisterWithEidCommandValidator : AbstractValidator<RegisterWithEidCommand>
{
    public RegisterWithEidCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("L'adresse e-mail est obligatoire.")
            .EmailAddress().WithMessage("Adresse e-mail invalide.")
            .MaximumLength(255).WithMessage("L'adresse e-mail est trop longue.");
    }
}
