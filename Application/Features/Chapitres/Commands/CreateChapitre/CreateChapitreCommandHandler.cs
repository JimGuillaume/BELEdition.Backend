using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;
using Domain.Entities;

namespace Application.Features.Chapitres.Commands.CreateChapitre;

public sealed class CreateChapitreCommandHandler(
    IOeuvreRepository oeuvreRepository,
    IChapitreRepository chapitreRepository,
    ControleAcces controleAcces)
    : IRequestHandler<CreateChapitreCommand, ChapitreDto>
{
    public async Task<ChapitreDto> Handle(CreateChapitreCommand request, CancellationToken cancellationToken)
    {
        // Un chapitre ne peut être rattaché qu'à une oeuvre de l'utilisateur
        if (request.IdOeuvre is not null)
        {
            var oeuvre = await oeuvreRepository.GetByIdAsync(request.IdOeuvre, cancellationToken);
            controleAcces.VerifierGestion(oeuvre?.IdAuteur);
        }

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
