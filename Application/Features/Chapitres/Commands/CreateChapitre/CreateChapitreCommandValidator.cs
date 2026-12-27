using Application.Common.Interfaces;
using FluentValidation;

namespace Application.Features.Chapitres.Commands.CreateChapitre;

public sealed class CreateChapitreCommandValidator : AbstractValidator<CreateChapitreCommand>
{
    public CreateChapitreCommandValidator(IOeuvreRepository oeuvreRepository)
    {
        // Oeuvre optionnelle, mais doit exister (et ne pas être supprimée) si renseignée
        RuleFor(x => x.IdOeuvre)
            .Length(26)
            .MustAsync(async (idOeuvre, cancellationToken) =>
                await oeuvreRepository.GetByIdAsync(idOeuvre!, cancellationToken) is not null)
            .WithMessage("L'oeuvre n'existe pas.")
            .When(x => x.IdOeuvre is not null);

        RuleFor(x => x.IdAuteur)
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
