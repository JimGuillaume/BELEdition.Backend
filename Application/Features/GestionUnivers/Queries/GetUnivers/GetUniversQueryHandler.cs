using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.GestionUnivers.Queries.GetUnivers;

public sealed class GetUniversQueryHandler(
    IUniversRepository universRepository,
    IFicheRepository ficheRepository,
    ControleAcces controleAcces)
    : IRequestHandler<GetUniversQuery, UniversDetailDto?>
{
    public async Task<UniversDetailDto?> Handle(GetUniversQuery request, CancellationToken cancellationToken)
    {
        var univers = await universRepository.GetByIdAsync(request.Id, cancellationToken);
        if (univers is null)
        {
            return null;
        }

        controleAcces.VerifierLecture(univers.IdAuteur);

        return univers.ToDetailDto(await ficheRepository.GetByUniversIdAsync(univers.Id, cancellationToken));
    }
}
