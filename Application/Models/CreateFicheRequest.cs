namespace Application.Models;

// Corps de POST /api/fiche ; IdsUnivers prérempli quand la fiche est créée depuis une page univers
public sealed record CreateFicheRequest(
    string TypeFiche,
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    string? Usage,
    string? MoyenAcces,
    string? Temporalite,
    string? Cause,
    string? Effets,
    IReadOnlyList<string>? IdsUnivers);
