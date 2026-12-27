using Application.Common.Interfaces;
using FluentValidation;

namespace Application.Features.Scenes.Commands.UpdateScene;

public sealed class UpdateSceneCommandValidator : AbstractValidator<UpdateSceneCommand>
{
    public UpdateSceneCommandValidator(IChapitreRepository chapitreRepository)
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .Length(26);

        // Facultatif (scène libre) ; sinon le chapitre doit exister et ne pas être supprimé
        RuleFor(x => x.IdChapitre)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(26)
            .MustAsync(async (idChapitre, cancellationToken) =>
                await chapitreRepository.GetByIdAsync(idChapitre!, cancellationToken) is not null)
            .WithMessage("Le chapitre n'existe pas.")
            .When(x => x.IdChapitre is not null);

        // 0 = statut non renseigné
        RuleFor(x => x.IdStatut)
            .NotEmpty();

        RuleFor(x => x.Titre)
            .NotEmpty()
            .MaximumLength(255);

        // Vide autorisé : scène pas encore rédigée
        RuleFor(x => x.Contenu)
            .NotNull();

        RuleFor(x => x.Ordre)
            .GreaterThanOrEqualTo(0);
    }
}
