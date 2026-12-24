using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Scenes.Queries.GetScenesByChapitreId;

// Retourne null si le chapitre est absent ou supprimé
public sealed record GetScenesByChapitreIdQuery(string ChapitreId) : IRequest<IReadOnlyList<SceneDto>?>;
