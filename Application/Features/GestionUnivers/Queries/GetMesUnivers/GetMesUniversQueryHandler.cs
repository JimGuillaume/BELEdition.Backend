using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.GestionUnivers.Queries.GetMesUnivers;

public sealed class GetMesUniversQueryHandler(IUniversRepository universRepository, ControleAcces controleAcces)
    : IRequestHandler<GetMesUniversQuery, IReadOnlyList<UniversDto>>
{
    public async Task<IReadOnlyList<UniversDto>> Handle(
        GetMesUniversQuery request, CancellationToken cancellationToken)
    {
        var univers = await universRepository.GetByAuteurIdAsync(controleAcces.IdUtilisateur, cancellationToken);

        return univers.ToDto().ToList();
    }
}
