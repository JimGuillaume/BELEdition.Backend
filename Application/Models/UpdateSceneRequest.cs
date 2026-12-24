namespace Application.Models;

// Corps de PUT /api/scene/{id} (l'Id vient de la route)
// Changer IdChapitre déplace la scène vers un autre chapitre
public sealed record UpdateSceneRequest(
    string IdChapitre,
    byte IdStatut,
    string Titre,
    string? Resume,
    string Contenu,
    int Ordre);
