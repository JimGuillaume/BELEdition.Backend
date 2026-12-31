namespace Application.Models;

public sealed record ResultatRechercheDto(
    // OEUVRE, CHAPITRE, UNIVERS ou une des valeurs de TypesFiche
    string Type,
    string Id,
    string Titre,
    // Texte secondaire : résumé, description succincte, ou titre de l'oeuvre pour un chapitre
    string? Detail,
    // Renseigné uniquement pour un chapitre
    string? IdOeuvre);
