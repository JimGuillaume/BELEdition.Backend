using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Models;

namespace Application.Features.Recherche.Queries.Rechercher;

public sealed class RechercherQueryHandler(IRechercheRepository rechercheRepository, ControleAcces controleAcces)
    : IRequestHandler<RechercherQuery, IReadOnlyList<ResultatRechercheDto>>
{
    private const int LimiteParType = 20;

    public async Task<IReadOnlyList<ResultatRechercheDto>> Handle(
        RechercherQuery request, CancellationToken cancellationToken) =>
        await rechercheRepository.RechercherAsync(
            request.Terme!.Trim(), // non vide : garanti par le validateur
            controleAcces.IdUtilisateur,
            controleAcces.LitToutesLesOeuvres,
            LimiteParType,
            cancellationToken);
}
