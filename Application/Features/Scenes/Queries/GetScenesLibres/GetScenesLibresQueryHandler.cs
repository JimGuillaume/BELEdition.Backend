using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Scenes.Queries.GetScenesLibres;

public sealed class GetScenesLibresQueryHandler(ISceneRepository sceneRepository)
    : IRequestHandler<GetScenesLibresQuery, IReadOnlyList<SceneDto>>
{
    public async Task<IReadOnlyList<SceneDto>> Handle(
        GetScenesLibresQuery request, CancellationToken cancellationToken)
    {
        var scenes = await sceneRepository.GetLibresByAuteurIdAsync(request.IdAuteur, cancellationToken);

        return scenes.ToDto().ToList();
    }
}
