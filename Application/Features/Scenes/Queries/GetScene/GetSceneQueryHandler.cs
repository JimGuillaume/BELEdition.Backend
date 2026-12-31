using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Scenes.Queries.GetScene;

public sealed class GetSceneQueryHandler(ISceneRepository sceneRepository, ControleAcces controleAcces)
    : IRequestHandler<GetSceneQuery, SceneDto?>
{
    public async Task<SceneDto?> Handle(GetSceneQuery request, CancellationToken cancellationToken)
    {
        var scene = await sceneRepository.GetByIdAsync(request.Id, cancellationToken);

        if (scene is null)
        {
            return null;
        }

        await controleAcces.VerifierLectureAsync(scene, cancellationToken);

        return scene.ToDto();
    }
}
