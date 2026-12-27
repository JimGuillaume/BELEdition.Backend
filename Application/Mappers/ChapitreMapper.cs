using Application.Models;
using Domain.Entities;

namespace Application.Mappers;

public static class ChapitreMapper
{
    public static ChapitreDto ToDto(this Chapitre chapitre) => new(
        chapitre.Id,
        chapitre.IdOeuvre,
        chapitre.IdAuteur,
        chapitre.IdStatut,
        chapitre.Titre,
        chapitre.Resume,
        chapitre.Contenu,
        chapitre.Ordre,
        chapitre.DateCreation,
        chapitre.DateModification);

    public static IEnumerable<ChapitreDto> ToDto(this IEnumerable<Chapitre> chapitres)
        => chapitres.Select(ToDto);
}
