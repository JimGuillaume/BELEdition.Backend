using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Common.Validation;
using Application.Mappers;
using Application.Models;
using Domain.Entities;

namespace Application.Features.Fiches.Commands.CreateFiche;

public sealed class CreateFicheCommandHandler(
    IFicheRepository ficheRepository,
    IUniversRepository universRepository,
    ControleAcces controleAcces)
    : IRequestHandler<CreateFicheCommand, FicheDetailDto>
{
    public async Task<FicheDetailDto> Handle(CreateFicheCommand request, CancellationToken cancellationToken)
    {
        // L'auteur est l'utilisateur connecté, jamais une valeur envoyée par le client
        var idAuteur = controleAcces.IdUtilisateur;
        controleAcces.VerifierGestion(idAuteur);

        var idsUnivers = (request.IdsUnivers ?? []).Distinct().ToList();
        await universRepository.ExigerUniversDeAsync(idsUnivers, idAuteur, cancellationToken);

        var fiche = new Fiche
        {
            IdAuteur = idAuteur,
            TypeFiche = request.TypeFiche,
            Nom = request.Nom,
            DescriptionSuccincte = request.DescriptionSuccincte,
            DescriptionDetaillee = request.DescriptionDetaillee,
            Usage = request.Usage,
            MoyenAcces = request.MoyenAcces,
            Temporalite = request.Temporalite,
            Cause = request.Cause,
            Effets = request.Effets,
            DateCreation = DateTime.UtcNow,
        };
        ReglesEncyclopedie.ExigerAttributsDuType(fiche);

        await ficheRepository.AddAsync(fiche, idsUnivers, cancellationToken);

        return fiche.ToDetailDto(await universRepository.GetByFicheIdAsync(fiche.Id, cancellationToken));
    }
}
