using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Corbeille.Queries.GetCorbeille;

// Tous les éléments supprimés avec CORBEILLE_RESTAURER, sinon seulement les scènes
public sealed record GetCorbeilleQuery : IRequest<IReadOnlyList<ElementCorbeilleDto>>;
