using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Scenes.Commands.UpdateScene;

// Retourne null si la scène est absente ou supprimée
public sealed record UpdateSceneCommand(
    string Id,
    string? IdChapitre,
    byte IdStatut,
    string Titre,
    string? Resume,
    string Contenu,
    int Ordre) : IRequest<SceneDto?>;
