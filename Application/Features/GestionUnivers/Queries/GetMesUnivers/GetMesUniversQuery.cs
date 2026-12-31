using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.GestionUnivers.Queries.GetMesUnivers;

// Univers de l'utilisateur connecté
public sealed record GetMesUniversQuery : IRequest<IReadOnlyList<UniversDto>>;
