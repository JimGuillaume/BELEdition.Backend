namespace Application.Models;

// Corps de PUT /api/univers/{id} (l'Id vient de la route)
// IdsFiches : liste complète des fiches cochées ; [] = tout délier, null = liaisons inchangées
public sealed record UpdateUniversRequest(
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    IReadOnlyList<string>? IdsFiches);
