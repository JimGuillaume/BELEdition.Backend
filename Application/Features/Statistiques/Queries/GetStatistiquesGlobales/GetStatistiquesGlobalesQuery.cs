using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Statistiques.Queries.GetStatistiquesGlobales;

// Statistiques de toute la plateforme (back-office)
public sealed record GetStatistiquesGlobalesQuery : IRequest<StatistiquesGlobalesDto>;
