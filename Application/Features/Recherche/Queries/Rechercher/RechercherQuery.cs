using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Recherche.Queries.Rechercher;

// Recherche globale dans ce que l'utilisateur connecté peut lister
public sealed record RechercherQuery(string? Terme) : IRequest<IReadOnlyList<ResultatRechercheDto>>;
