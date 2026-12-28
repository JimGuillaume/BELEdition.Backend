using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Fiches.Queries.GetFiche;

// Retourne null si la fiche est absente ou supprimée
public sealed record GetFicheQuery(string Id) : IRequest<FicheDetailDto?>;
