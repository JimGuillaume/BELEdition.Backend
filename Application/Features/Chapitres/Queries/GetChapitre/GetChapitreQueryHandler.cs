using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Chapitres.Queries.GetChapitre;

public sealed class GetChapitreQueryHandler(IChapitreRepository chapitreRepository)
    : IRequestHandler<GetChapitreQuery, ChapitreDto?>
{
    public async Task<ChapitreDto?> Handle(GetChapitreQuery request, CancellationToken cancellationToken)
    {
        var chapitre = await chapitreRepository.GetByIdAsync(request.Id, cancellationToken);

        return chapitre?.ToDto();
    }
}
