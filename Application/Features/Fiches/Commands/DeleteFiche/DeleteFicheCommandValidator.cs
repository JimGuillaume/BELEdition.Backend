using FluentValidation;

namespace Application.Features.Fiches.Commands.DeleteFiche;

public sealed class DeleteFicheCommandValidator : AbstractValidator<DeleteFicheCommand>
{
    public DeleteFicheCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
