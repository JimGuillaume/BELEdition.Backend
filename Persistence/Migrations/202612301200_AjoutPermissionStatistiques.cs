using FluentMigrator;

namespace Persistence.Migrations;

// Tableau de bord du back-office : réservé au rôle Administrateur
[Migration(202612301200)]
public class AjoutPermissionStatistiques : Migration
{
    public override void Up() => Execute.Sql("""
        INSERT INTO Permissions (Code, Description)
        VALUES ('STATISTIQUES_CONSULTER', N'Consulter le tableau de bord statistique');

        INSERT INTO RolePermissions (RoleId, PermissionId)
        SELECT r.Id, p.Id
        FROM Roles r
        JOIN Permissions p ON p.Code = 'STATISTIQUES_CONSULTER'
        WHERE r.Libelle = 'Administrateur';
        """);

    // RolePermissions suit par suppression en cascade
    public override void Down() =>
        Execute.Sql("DELETE FROM Permissions WHERE Code = 'STATISTIQUES_CONSULTER';");
}