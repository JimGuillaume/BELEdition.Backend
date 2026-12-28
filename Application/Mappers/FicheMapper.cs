using Application.Models;
using Domain.Entities;

namespace Application.Mappers;

public static class FicheMapper
{
    public static FicheDto ToDto(this Fiche fiche) => new(
        fiche.Id,
        fiche.TypeFiche,
        fiche.Nom,
        fiche.DescriptionSuccincte);

    public static IEnumerable<FicheDto> ToDto(this IEnumerable<Fiche> fiches)
        => fiches.Select(ToDto);

    public static FicheDetailDto ToDetailDto(this Fiche fiche, IEnumerable<Univers> univers) => new(
        fiche.Id,
        fiche.IdAuteur,
        fiche.TypeFiche,
        fiche.Nom,
        fiche.DescriptionSuccincte,
        fiche.DescriptionDetaillee,
        fiche.Usage,
        fiche.MoyenAcces,
        fiche.Temporalite,
        fiche.Cause,
        fiche.Effets,
        fiche.DateCreation,
        fiche.DateModification,
        univers.ToDto().ToList());
}
