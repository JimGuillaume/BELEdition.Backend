using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.GestionUnivers.Commands.UpdateUnivers;

// Retourne null si l'univers est absent ou supprimé
// IdsFiches null = liaisons inchangées
public sealed record UpdateUniversCommand(
    string Id,
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    IReadOnlyList<string>? IdsFiches) : IRequest<UniversDetailDto?>;
