using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.GestionUnivers.Queries.GetUnivers;

// Retourne null si l'univers est absent ou supprimé
public sealed record GetUniversQuery(string Id) : IRequest<UniversDetailDto?>;
