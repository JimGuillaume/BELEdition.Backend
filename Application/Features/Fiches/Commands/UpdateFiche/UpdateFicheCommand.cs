using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Fiches.Commands.UpdateFiche;

// Retourne null si la fiche est absente ou supprimée
// IdsUnivers null = liaisons inchangées
public sealed record UpdateFicheCommand(
    string Id,
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    string? Usage,
    string? MoyenAcces,
    string? Temporalite,
    string? Cause,
    string? Effets,
    IReadOnlyList<string>? IdsUnivers) : IRequest<FicheDetailDto?>;
