using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Scenes.Queries.GetScene;

// Retourne null si la scène est absente ou supprimée
public sealed record GetSceneQuery(string Id) : IRequest<SceneDto?>;
