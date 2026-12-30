using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Models;

namespace Application.Features.Corbeille.Queries.GetCorbeille;

public sealed class GetCorbeilleQueryHandler(ICorbeilleRepository corbeilleRepository, ControleAcces controleAcces)
    : IRequestHandler<GetCorbeilleQuery, IReadOnlyList<ElementCorbeilleDto>>
{
    public Task<IReadOnlyList<ElementCorbeilleDto>> Handle(
        GetCorbeilleQuery request, CancellationToken cancellationToken)
    {
        controleAcces.VerifierCorbeille();

        return corbeilleRepository.GetAllAsync(
            scenesSeulement: !controleAcces.RestaureTout, cancellationToken);
    }
}
