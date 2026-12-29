using Domain.Common;

namespace Domain.Entities;

public class Chapitre : AuditableEntity
{
    // Null = chapitre pas encore rattaché à une oeuvre
    public string? IdOeuvre { get; set; }

    public required string IdAuteur { get; set; }

    public required string IdStatut { get; set; }

    public required string Titre { get; set; }

    public string? Resume { get; set; }

    // Texte hors scène : texte brut, à échapper à l'affichage
    public string? Contenu { get; set; }

    // Position du chapitre dans l'oeuvre
    public int Ordre { get; set; }
}
