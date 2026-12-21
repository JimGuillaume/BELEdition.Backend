using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Chapitres.Commands.UpdateChapitre;

public sealed class UpdateChapitreCommandHandler(IChapitreRepository chapitreRepository)
    : IRequestHandler<UpdateChapitreCommand, ChapitreDto?>
{
    public async Task<ChapitreDto?> Handle(UpdateChapitreCommand request, CancellationToken cancellationToken)
    {
        var chapitre = await chapitreRepository.GetByIdAsync(request.Id, cancellationToken);
        if (chapitre is null)
        {
            return null;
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
