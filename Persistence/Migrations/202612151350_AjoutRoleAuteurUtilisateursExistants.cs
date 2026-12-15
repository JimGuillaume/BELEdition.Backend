using FluentMigrator;

namespace Persistence.Migrations;

// Les utilisateurs qui existaient avant l'ajout des rôles reçoivent le rôle Auteur.
[Migration(202612151350)]
public class AjoutRoleAuteurUtilisateursExistants : Migration
{
    public override void Up() => Execute.Sql("""
        INSERT INTO UtilisateurRoles (UtilisateurId, RoleId)
        SELECT u.Id, r.Id
        FROM Utilisateurs u
        CROSS JOIN Roles r
        WHERE r.Libelle = 'Auteur'
          AND NOT EXISTS (SELECT 1 FROM UtilisateurRoles ur WHERE ur.UtilisateurId = u.Id);
        """);

    public override void Down() { }
}
