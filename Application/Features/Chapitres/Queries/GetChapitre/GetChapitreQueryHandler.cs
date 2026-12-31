using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Chapitres.Queries.GetChapitre;

public sealed class GetChapitreQueryHandler(IChapitreRepository chapitreRepository, ControleAcces controleAcces)
    : IRequestHandler<GetChapitreQuery, ChapitreDto?>
{
    public async Task<ChapitreDto?> Handle(GetChapitreQuery request, CancellationToken cancellationToken)
    {
        var chapitre = await chapitreRepository.GetByIdAsync(request.Id, cancellationToken);

        if (chapitre is null)
        {
            return null;
        }

        controleAcces.VerifierLecture(chapitre.IdAuteur);

        return chapitre.ToDto();
    }
}
