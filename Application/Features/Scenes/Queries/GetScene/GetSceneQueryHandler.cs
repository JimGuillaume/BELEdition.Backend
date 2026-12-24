using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Scenes.Queries.GetScene;

public sealed class GetSceneQueryHandler(ISceneRepository sceneRepository)
    : IRequestHandler<GetSceneQuery, SceneDto?>
{
    public async Task<SceneDto?> Handle(GetSceneQuery request, CancellationToken cancellationToken)
    {
        var scene = await sceneRepository.GetByIdAsync(request.Id, cancellationToken);

        return scene?.ToDto();
    }
}
