using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;
using Application.Common.Text;
using Application.Mappers;
using Application.Models;
using Domain.Entities;

namespace Application.Features.Scenes.Commands.CreateScene;

public sealed class CreateSceneCommandHandler(
    ISceneRepository sceneRepository, ControleAcces controleAcces, INettoyeurHtml nettoyeurHtml)
    : IRequestHandler<CreateSceneCommand, SceneDto>
{
    public async Task<SceneDto> Handle(CreateSceneCommand request, CancellationToken cancellationToken)
    {
        await controleAcces.VerifierPlacementSceneAsync(request.IdChapitre, cancellationToken);

        var contenu = nettoyeurHtml.Nettoyer(request.Contenu);

        var scene = new Scene
        {
            IdChapitre = request.IdChapitre,
            IdAuteur = request.IdAuteur,
            IdStatut = request.IdStatut,
            Titre = request.Titre,
            Resume = request.Resume,
            Contenu = contenu,
            Ordre = request.Ordre,
            NbMots = CompteurMots.Compter(contenu),
            DateCreation = DateTime.UtcNow,
        };

        await sceneRepository.AddAsync(scene, cancellationToken);

        return scene.ToDto();
    }
}
