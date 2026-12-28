namespace Application.Models;

// Élément de liste (encyclopédie, fiches d'un univers)
public sealed record FicheDto(
    string Id,
    string TypeFiche,
    string Nom,
    string? DescriptionSuccincte);
