using Application.Common.Interfaces;
using Application.Common.Messaging;

namespace Application.Features.Scenes.Commands.DeleteScene;

public sealed class DeleteSceneCommandHandler(ISceneRepository sceneRepository)
    : IRequestHandler<DeleteSceneCommand, bool>
{
    public async Task<bool> Handle(DeleteSceneCommand request, CancellationToken cancellationToken)
    {
        return await sceneRepository.DeleteAsync(request.Id, DateTime.UtcNow, cancellationToken);
    }
}
