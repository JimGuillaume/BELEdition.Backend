using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Oeuvres.Queries.GetAllOeuvres;

public sealed class GetAllOeuvresQueryHandler(IOeuvreRepository oeuvreRepository, ControleAcces controleAcces)
    : IRequestHandler<GetAllOeuvresQuery, IReadOnlyList<OeuvreDto>>
{
    public async Task<IReadOnlyList<OeuvreDto>> Handle(
        GetAllOeuvresQuery request, CancellationToken cancellationToken)
    {
        var oeuvres = controleAcces.LitToutesLesOeuvres
            ? await oeuvreRepository.GetAllAsync(cancellationToken)
            : await oeuvreRepository.GetByAuteurIdAsync(controleAcces.IdUtilisateur, cancellationToken);

        return oeuvres.ToDto().ToList();
    }
}
