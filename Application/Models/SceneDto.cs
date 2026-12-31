namespace Application.Models;

public sealed record SceneDto(
    string Id,
    string? IdChapitre,
    byte IdStatut,
    string Titre,
    string? Resume,
    string Contenu,
    int Ordre,
    int NbMots,
    DateTime DateCreation,
    DateTime? DateModification);
