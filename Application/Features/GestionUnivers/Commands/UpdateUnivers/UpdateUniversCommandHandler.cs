using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Common.Validation;
using Application.Mappers;
using Application.Models;

namespace Application.Features.GestionUnivers.Commands.UpdateUnivers;

public sealed class UpdateUniversCommandHandler(
    IUniversRepository universRepository,
    IFicheRepository ficheRepository,
    ControleAcces controleAcces)
    : IRequestHandler<UpdateUniversCommand, UniversDetailDto?>
{
    public async Task<UniversDetailDto?> Handle(UpdateUniversCommand request, CancellationToken cancellationToken)
    {
        var univers = await universRepository.GetByIdAsync(request.Id, cancellationToken);
        if (univers is null)
        {
            return null;
        }

        controleAcces.VerifierGestion(univers.IdAuteur);

        var idsFiches = request.IdsFiches?.Distinct().ToList();
        if (idsFiches is not null)
        {
            await ficheRepository.ExigerFichesDeAsync(idsFiches, univers.IdAuteur, cancellationToken);
        }

        univers.Nom = request.Nom;
        univers.DescriptionSuccincte = request.DescriptionSuccincte;
        univers.DescriptionDetaillee = request.DescriptionDetaillee;
        univers.DateModification = DateTime.UtcNow;

        // false si supprimé entre la lecture et l'écriture
        if (!await universRepository.UpdateAsync(univers, idsFiches, cancellationToken))
        {
            return null;
        }

        return univers.ToDetailDto(await ficheRepository.GetByUniversIdAsync(univers.Id, cancellationToken));
    }
}
