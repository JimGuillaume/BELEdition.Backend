using FluentValidation;

namespace Application.Features.Chapitres.Commands.DeleteChapitre;

public sealed class DeleteChapitreCommandValidator : AbstractValidator<DeleteChapitreCommand>
{
    public DeleteChapitreCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);
    }
}
