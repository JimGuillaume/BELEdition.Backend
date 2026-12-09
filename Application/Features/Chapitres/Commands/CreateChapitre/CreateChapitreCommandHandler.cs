using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;
using Application.Models;
using Domain.Entities;

namespace Application.Features.Chapitres.Commands.CreateChapitre;

public sealed class CreateChapitreCommandHandler(IChapitreRepository chapitreRepository)
    : IRequestHandler<CreateChapitreCommand, ChapitreDto>
{
    public async Task<ChapitreDto> Handle(CreateChapitreCommand request, CancellationToken cancellationToken)
    {
        var chapitre = new Chapitre
        {
            IdOeuvre = request.IdOeuvre,
            IdAuteur = request.IdAuteur,
            IdStatut = request.IdStatut,
            Titre = request.Titre,
            Resume = request.Resume,
            Contenu = request.Contenu,
            Ordre = request.Ordre,
            DateCreation = DateTime.UtcNow,
        };

        await chapitreRepository.AddAsync(chapitre, cancellationToken);

        return chapitre.ToDto();
    }
}
