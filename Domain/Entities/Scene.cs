using Domain.Common;

namespace Domain.Entities;

public class Scene : AuditableEntity
{
    // Null = scène libre, pas encore rattachée à un chapitre
    public string? IdChapitre { get; set; }

    // Null = scène créée avant l'ajout de cette colonne
    public string? IdAuteur { get; set; }

    public required byte IdStatut { get; set; }

    public required string Titre { get; set; }

    public string? Resume { get; set; }

    // HTML assaini ; vide autorisé (scène pas encore rédigée)
    public required string Contenu { get; set; }

    // Position de la scène dans le chapitre
    public int Ordre { get; set; }

    // Calculé à partir de Contenu
    public int NbMots { get; set; }
}
