using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Fiches.Queries.GetMesFiches;

public sealed class GetMesFichesQueryHandler(IFicheRepository ficheRepository, ControleAcces controleAcces)
    : IRequestHandler<GetMesFichesQuery, IReadOnlyList<FicheDto>>
{
    public async Task<IReadOnlyList<FicheDto>> Handle(GetMesFichesQuery request, CancellationToken cancellationToken)
    {
        var fiches = await ficheRepository.GetByAuteurIdAsync(
            controleAcces.IdUtilisateur, request.TypeFiche, cancellationToken);

        return fiches.ToDto().ToList();
    }
}
