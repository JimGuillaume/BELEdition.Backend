using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Scenes.Queries.GetScenesByChapitreId;

public sealed class GetScenesByChapitreIdQueryHandler(
    IChapitreRepository chapitreRepository,
    ISceneRepository sceneRepository,
    ControleAcces controleAcces)
    : IRequestHandler<GetScenesByChapitreIdQuery, IReadOnlyList<SceneDto>?>
{
    public async Task<IReadOnlyList<SceneDto>?> Handle(
        GetScenesByChapitreIdQuery request, CancellationToken cancellationToken)
    {
        // Distingue "chapitre inconnu" (404) de "chapitre sans scène" ([])
        var chapitre = await chapitreRepository.GetByIdAsync(request.ChapitreId, cancellationToken);
        if (chapitre is null)
        {
            return null;
        }

        controleAcces.VerifierLectureScenes(chapitre);

        var scenes = await sceneRepository.GetByChapitreIdAsync(request.ChapitreId, cancellationToken);

        return scenes.ToDto().ToList();
    }
}
