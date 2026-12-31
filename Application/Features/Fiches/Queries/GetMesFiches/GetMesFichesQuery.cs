using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Fiches.Queries.GetMesFiches;

// Fiches de l'utilisateur connecté ; TypeFiche null = tous les types
public sealed record GetMesFichesQuery(string? TypeFiche) : IRequest<IReadOnlyList<FicheDto>>;
