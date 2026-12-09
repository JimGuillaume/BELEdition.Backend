namespace Application.Models;

public sealed record ChapitreDto(
    string Id,
    string? IdOeuvre,
    string IdAuteur,
    string IdStatut,
    string Titre,
    string? Resume,
    string? Contenu,
    int Ordre,
    DateTime DateCreation,
    DateTime? DateModification);
