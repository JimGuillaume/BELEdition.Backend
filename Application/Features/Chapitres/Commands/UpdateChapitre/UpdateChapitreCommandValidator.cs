using FluentValidation;

namespace Application.Features.Chapitres.Commands.UpdateChapitre;

public sealed class UpdateChapitreCommandValidator : AbstractValidator<UpdateChapitreCommand>
{
    public UpdateChapitreCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);

        RuleFor(x => x.IdStatut)
            .NotEmpty()
            .Length(26);

        RuleFor(x => x.Titre)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.Ordre)
            .GreaterThanOrEqualTo(0);
    }
}
