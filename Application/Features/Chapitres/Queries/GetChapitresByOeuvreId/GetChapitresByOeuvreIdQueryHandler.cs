using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Chapitres.Queries.GetChapitresByOeuvreId;

public sealed class GetChapitresByOeuvreIdQueryHandler(IChapitreRepository chapitreRepository)
    : IRequestHandler<GetChapitresByOeuvreIdQuery, IReadOnlyList<ChapitreDto>>
{
    public async Task<IReadOnlyList<ChapitreDto>> Handle(
        GetChapitresByOeuvreIdQuery request, CancellationToken cancellationToken)
    {
        var chapitres = await chapitreRepository.GetByOeuvreIdAsync(request.OeuvreId, cancellationToken);

        return chapitres.ToDto().ToList();
    }
}
