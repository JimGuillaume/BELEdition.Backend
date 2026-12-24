using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Chapitres.Queries.GetChapitresByOeuvreId;

public sealed class GetChapitresByOeuvreIdQueryHandler(
    IOeuvreRepository oeuvreRepository,
    IChapitreRepository chapitreRepository,
    ControleAcces controleAcces)
    : IRequestHandler<GetChapitresByOeuvreIdQuery, IReadOnlyList<ChapitreDto>?>
{
    public async Task<IReadOnlyList<ChapitreDto>?> Handle(
        GetChapitresByOeuvreIdQuery request, CancellationToken cancellationToken)
    {
        // Distingue "oeuvre inconnue" (404) de "oeuvre sans chapitre" ([])
        var oeuvre = await oeuvreRepository.GetByIdAsync(request.OeuvreId, cancellationToken);
        if (oeuvre is null)
        {
            return null;
        }

        controleAcces.VerifierLecture(oeuvre.IdAuteur);

        var chapitres = await chapitreRepository.GetByOeuvreIdAsync(request.OeuvreId, cancellationToken);

        return chapitres.ToDto().ToList();
    }
}
