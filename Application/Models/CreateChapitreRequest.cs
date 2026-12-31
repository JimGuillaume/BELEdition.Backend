namespace Application.Models;

// Corps de POST /api/chapitre (l'auteur vient du JWT)
public sealed record CreateChapitreRequest(
    string? IdOeuvre,
    string IdStatut,
    string Titre,
    string? Resume,
    string? Contenu,
    int Ordre);
