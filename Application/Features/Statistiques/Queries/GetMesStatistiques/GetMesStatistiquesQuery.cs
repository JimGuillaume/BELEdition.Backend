using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Statistiques.Queries.GetMesStatistiques;

// Totaux de l'utilisateur connecté
public sealed record GetMesStatistiquesQuery : IRequest<StatistiquesDto>;
