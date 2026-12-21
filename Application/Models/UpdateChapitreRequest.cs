namespace Application.Models;

// Corps de PUT /api/chapitre/{id} (l'Id vient de la route)
// IdOeuvre null = chapitre détaché de son oeuvre
public sealed record UpdateChapitreRequest(
    string? IdOeuvre,
    string IdStatut,
    string Titre,
    string? Resume,
    string? Contenu,
    int Ordre);
