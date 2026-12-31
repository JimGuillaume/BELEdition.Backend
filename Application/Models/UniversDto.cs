namespace Application.Models;

// Élément de liste (encyclopédie, listes à cocher)
public sealed record UniversDto(
    string Id,
    string Nom,
    string? DescriptionSuccincte);