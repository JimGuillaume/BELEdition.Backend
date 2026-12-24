using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Scenes.Queries.GetScenesLibres;

// Scènes de l'auteur rattachées à aucun chapitre
public sealed record GetScenesLibresQuery(string IdAuteur) : IRequest<IReadOnlyList<SceneDto>>;
