using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Chapitres.Commands.UpdateChapitre;

public sealed class UpdateChapitreCommandHandler(
    IOeuvreRepository oeuvreRepository,
    IChapitreRepository chapitreRepository,
    ControleAcces controleAcces)
    : IRequestHandler<UpdateChapitreCommand, ChapitreDto?>
{
    public async Task<ChapitreDto?> Handle(UpdateChapitreCommand request, CancellationToken cancellationToken)
    {
        var chapitre = await chapitreRepository.GetByIdAsync(request.Id, cancellationToken);
        if (chapitre is null)
        {
            return null;
        }

        controleAcces.VerifierGestion(chapitre.IdAuteur);

        // Déplacement : l'oeuvre de destination doit aussi être à l'utilisateur
        if (request.IdOeuvre is not null && request.IdOeuvre != chapitre.IdOeuvre)
        {
            var oeuvre = await oeuvreRepository.GetByIdAsync(request.IdOeuvre, cancellationToken);
            controleAcces.VerifierGestion(oeuvre?.IdAuteur);
        }

        chapitre.IdOeuvre = request.IdOeuvre;
        chapitre.IdStatut = request.IdStatut;
        chapitre.Titre = request.Titre;
        chapitre.Resume = request.Resume;
        chapitre.Contenu = request.Contenu;
        chapitre.Ordre = request.Ordre;
        chapitre.DateModification = DateTime.UtcNow;

        // false si supprimé entre la lecture et l'écriture
        var updated = await chapitreRepository.UpdateAsync(chapitre, cancellationToken);

        return updated ? chapitre.ToDto() : null;
    }
}
