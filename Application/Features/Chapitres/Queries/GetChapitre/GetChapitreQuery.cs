using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Chapitres.Queries.GetChapitre;

// Retourne null si le chapitre est absent ou supprimé
public sealed record GetChapitreQuery(string Id) : IRequest<ChapitreDto?>;
