namespace Application.Models;

// Corps de PUT /api/fiche/{id} (l'Id vient de la route) ; le type n'est pas modifiable
// IdsUnivers : liste complète des univers cochés ; [] = tout délier, null = liaisons inchangées
public sealed record UpdateFicheRequest(
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    string? Usage,
    string? MoyenAcces,
    string? Temporalite,
    string? Cause,
    string? Effets,
    IReadOnlyList<string>? IdsUnivers);
