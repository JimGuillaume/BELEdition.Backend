using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Common.Validation;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Fiches.Commands.UpdateFiche;

public sealed class UpdateFicheCommandHandler(
    IFicheRepository ficheRepository,
    IUniversRepository universRepository,
    ControleAcces controleAcces)
    : IRequestHandler<UpdateFicheCommand, FicheDetailDto?>
{
    public async Task<FicheDetailDto?> Handle(UpdateFicheCommand request, CancellationToken cancellationToken)
    {
        var fiche = await ficheRepository.GetByIdAsync(request.Id, cancellationToken);
        if (fiche is null)
        {
            return null;
        }

        controleAcces.VerifierGestion(fiche.IdAuteur);

        var idsUnivers = request.IdsUnivers?.Distinct().ToList();
        if (idsUnivers is not null)
        {
            await universRepository.ExigerUniversDeAsync(idsUnivers, fiche.IdAuteur, cancellationToken);
        }

        fiche.Nom = request.Nom;
        fiche.DescriptionSuccincte = request.DescriptionSuccincte;
        fiche.DescriptionDetaillee = request.DescriptionDetaillee;
        fiche.Usage = request.Usage;
        fiche.MoyenAcces = request.MoyenAcces;
        fiche.Temporalite = request.Temporalite;
        fiche.Cause = request.Cause;
        fiche.Effets = request.Effets;
        fiche.DateModification = DateTime.UtcNow;
        ReglesEncyclopedie.ExigerAttributsDuType(fiche);

        // false si supprimée entre la lecture et l'écriture
        if (!await ficheRepository.UpdateAsync(fiche, idsUnivers, cancellationToken))
        {
            return null;
        }

        return fiche.ToDetailDto(await universRepository.GetByFicheIdAsync(fiche.Id, cancellationToken));
    }
}
