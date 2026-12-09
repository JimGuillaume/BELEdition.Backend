namespace Application.Models;

// Corps de PUT /api/chapitre/{id} (l'Id vient de la route)
public sealed record UpdateChapitreRequest(
    string IdStatut,
    string Titre,
    string? Resume,
    string? Contenu,
    int Ordre);
