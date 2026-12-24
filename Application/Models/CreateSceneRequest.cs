namespace Application.Models;

// Corps de POST /api/scene (l'auteur vient du JWT)
// IdChapitre null = scène libre
public sealed record CreateSceneRequest(
    string? IdChapitre,
    byte IdStatut,
    string Titre,
    string? Resume,
    string Contenu,
    int Ordre);
