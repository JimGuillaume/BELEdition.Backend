using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;

namespace Application.Features.Scenes.Commands.DeleteScene;

public sealed class DeleteSceneCommandHandler(ISceneRepository sceneRepository, ControleAcces controleAcces)
    : IRequestHandler<DeleteSceneCommand, bool>
{
    public async Task<bool> Handle(DeleteSceneCommand request, CancellationToken cancellationToken)
    {
        var scene = await sceneRepository.GetByIdAsync(request.Id, cancellationToken);
        if (scene is null)
        {
            return false;
        }

        await controleAcces.VerifierGestionAsync(scene, cancellationToken);

        return await sceneRepository.DeleteAsync(request.Id, DateTime.UtcNow, cancellationToken);
    }
}
