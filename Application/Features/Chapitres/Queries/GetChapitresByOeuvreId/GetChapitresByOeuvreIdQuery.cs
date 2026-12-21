using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Chapitres.Queries.GetChapitresByOeuvreId;

// Retourne null si l'oeuvre est absente ou supprimée
public sealed record GetChapitresByOeuvreIdQuery(string OeuvreId) : IRequest<IReadOnlyList<ChapitreDto>?>;
