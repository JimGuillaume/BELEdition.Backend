using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Models;

namespace Application.Features.Statistiques.Queries.GetMesStatistiques;

public sealed class GetMesStatistiquesQueryHandler(
    IStatistiquesRepository statistiquesRepository, ControleAcces controleAcces)
    : IRequestHandler<GetMesStatistiquesQuery, StatistiquesDto>
{
    public Task<StatistiquesDto> Handle(GetMesStatistiquesQuery request, CancellationToken cancellationToken) =>
        statistiquesRepository.GetByAuteurIdAsync(controleAcces.IdUtilisateur, cancellationToken);
}
