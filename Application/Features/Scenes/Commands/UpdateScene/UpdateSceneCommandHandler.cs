using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Common.Text;
using Application.Mappers;
using Application.Models;

namespace Application.Features.Scenes.Commands.UpdateScene;

public sealed class UpdateSceneCommandHandler(
    ISceneRepository sceneRepository, ControleAcces controleAcces, INettoyeurHtml nettoyeurHtml)
    : IRequestHandler<UpdateSceneCommand, SceneDto?>
{
    public async Task<SceneDto?> Handle(UpdateSceneCommand request, CancellationToken cancellationToken)
    {
        var scene = await sceneRepository.GetByIdAsync(request.Id, cancellationToken);
        if (scene is null)
        {
            return null;
        }

        await controleAcces.VerifierGestionAsync(scene, cancellationToken);

        // Déplacement : le chapitre de destination doit aussi être accessible
        if (request.IdChapitre != scene.IdChapitre)
        {
            await controleAcces.VerifierPlacementSceneAsync(request.IdChapitre, cancellationToken);
        }

        var contenu = nettoyeurHtml.Nettoyer(request.Contenu);

        scene.IdChapitre = request.IdChapitre;
        scene.IdStatut = request.IdStatut;
        scene.Titre = request.Titre;
        scene.Resume = request.Resume;
        scene.Contenu = contenu;
        scene.Ordre = request.Ordre;
        scene.NbMots = CompteurMots.Compter(contenu);
        scene.DateModification = DateTime.UtcNow;

        // false si supprimée entre la lecture et l'écriture
        var updated = await sceneRepository.UpdateAsync(scene, cancellationToken);

        return updated ? scene.ToDto() : null;
    }
}
