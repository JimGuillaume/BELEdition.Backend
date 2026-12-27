using Application.Models;
using Domain.Entities;

namespace Application.Mappers;

public static class SceneMapper
{
    public static SceneDto ToDto(this Scene scene) => new(
        scene.Id,
        scene.IdChapitre,
        scene.IdStatut,
        scene.Titre,
        scene.Resume,
        scene.Contenu,
        scene.Ordre,
        scene.NbMots,
        scene.DateCreation,
        scene.DateModification);

    public static IEnumerable<SceneDto> ToDto(this IEnumerable<Scene> scenes)
        => scenes.Select(ToDto);
}
