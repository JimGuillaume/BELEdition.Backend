using Application.Models;
using Domain.Entities;

namespace Application.Mappers;

public static class UniversMapper
{
    public static UniversDto ToDto(this Univers univers) => new(
        univers.Id,
        univers.Nom,
        univers.DescriptionSuccincte);

    public static IEnumerable<UniversDto> ToDto(this IEnumerable<Univers> univers)
        => univers.Select(ToDto);

    public static UniversDetailDto ToDetailDto(this Univers univers, IEnumerable<Fiche> fiches) => new(
        univers.Id,
        univers.IdAuteur,
        univers.Nom,
        univers.DescriptionSuccincte,
        univers.DescriptionDetaillee,
        univers.DateCreation,
        univers.DateModification,
        fiches.ToDto().ToList());
}
