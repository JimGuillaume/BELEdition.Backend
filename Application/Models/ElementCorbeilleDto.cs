namespace Application.Models;

// Élément supprimé, restaurable depuis la corbeille du back-office
public sealed record ElementCorbeilleDto(
    // Voir TypesCorbeille
    string Type,
    string Id,
    string Titre,
    string? IdAuteur,
    // Null si le compte de l'auteur est introuvable
    string? Auteur,
    DateTime DateSuppression,
    // Oeuvre ou chapitre parent encore dans la corbeille : à restaurer d'abord. Null = restaurable.
    string? ParentSupprime,
    // Supprimés en même temps que l'élément, donc restaurés avec lui
    int NbChapitres,
    int NbScenes,
    int NbFiches
    );
