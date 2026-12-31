namespace Application.Models;

public sealed record UniversDetailDto(
    string Id,
    string IdAuteur,
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    DateTime DateCreation,
    DateTime? DateModification,
    IReadOnlyList<FicheDto> Fiches);
