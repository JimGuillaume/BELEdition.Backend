namespace Application.Models;

public sealed record OeuvreDto(
    string Id,
    string Titre,
    string? Resume,
    string? CouverturePremiere,
    string? CouvertureQuatrieme,
    int NbMots,
    DateTime DateCreation,
    DateTime? DateModification);
