namespace Application.Models;

public sealed record FicheDetailDto(
    string Id,
    string IdAuteur,
    string TypeFiche,
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    string? Usage,
    string? MoyenAcces,
    string? Temporalite,
    string? Cause,
    string? Effets,
    DateTime DateCreation,
    DateTime? DateModification,
    IReadOnlyList<UniversDto> Univers);
