namespace Application.Models;

// Corps de POST /api/univers
public sealed record CreateUniversRequest(
    string Nom,
    string? DescriptionSuccincte,
    string? DescriptionDetaillee,
    IReadOnlyList<string>? IdsFiches);
