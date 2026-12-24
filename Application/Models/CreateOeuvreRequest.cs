namespace Application.Models;

// Corps de POST /api/oeuvre (l'auteur vient du JWT)
public sealed record CreateOeuvreRequest(
    string Titre,
    string? Resume,
    string? CouverturePremiere,
    string? CouvertureQuatrieme,
    string IdType,
    string IdStatus);
