using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Chapitres.Queries.GetChapitresByOeuvreId;

public sealed record GetChapitresByOeuvreIdQuery(string OeuvreId) : IRequest<IReadOnlyList<ChapitreDto>>;
