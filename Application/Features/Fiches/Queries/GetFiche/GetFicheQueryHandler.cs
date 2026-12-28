using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Fiches.Queries.GetFiche;

public sealed class GetFicheQueryHandler(
    IFicheRepository ficheRepository,
    IUniversRepository universRepository,
    ControleAcces controleAcces)
    : IRequestHandler<GetFicheQuery, FicheDetailDto?>
{
    public async Task<FicheDetailDto?> Handle(GetFicheQuery request, CancellationToken cancellationToken)
    {
        var fiche = await ficheRepository.GetByIdAsync(request.Id, cancellationToken);
        if (fiche is null)
        {
            return null;
        }

        controleAcces.VerifierLecture(fiche.IdAuteur);

        return fiche.ToDetailDto(await universRepository.GetByFicheIdAsync(fiche.Id, cancellationToken));
    }
}
