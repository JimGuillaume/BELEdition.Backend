namespace Application.Common.Interfaces;

// Utilisateur connecté (JWT de la requête en cours)
public interface IUtilisateurCourant
{
    // Null si non connecté
    string? Id { get; }

    bool APermission(string permission);
}
