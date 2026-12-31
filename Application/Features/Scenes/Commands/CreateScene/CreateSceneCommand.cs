using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Scenes.Commands.CreateScene;

public sealed record CreateSceneCommand(
    string? IdChapitre,
    string IdAuteur,
    byte IdStatut,
    string Titre,
    string? Resume,
    string Contenu,
    int Ordre) : IRequest<SceneDto>;
