using FluentMigrator;

[Migration(202612151320)]
public class AjoutRolesPermissions : Migration
{
    public override void Up()
    {
        Create.Table("Roles")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()
            .WithColumn("Libelle").AsString(50).NotNullable().Unique();

        Create.Table("Permissions")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()
            .WithColumn("Code").AsString(100).NotNullable().Unique()
            .WithColumn("Description").AsString(255).Nullable();

        Create.Table("UtilisateurRoles")
            .WithColumn("UtilisateurId").AsString().PrimaryKey().ForeignKey("Utilisateurs", "Id")
            .WithColumn("RoleId").AsInt32().PrimaryKey().ForeignKey("Roles", "Id");

        Create.Table("RolePermissions")
            .WithColumn("RoleId").AsInt32().PrimaryKey().ForeignKey("Roles", "Id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("PermissionId").AsInt32().PrimaryKey().ForeignKey("Permissions", "Id").OnDelete(System.Data.Rule.Cascade);

        Execute.Sql("""
            INSERT INTO Roles (Libelle) VALUES ('Administrateur'), ('Personnel d''édition'), ('Auteur');
            INSERT INTO Permissions (Code) VALUES
              ('UTILISATEUR_GERER'), ('ROLE_GERER'), ('PAIEMENT_CONSULTER'), ('CORBEILLE_RESTAURER'),
              ('OEUVRE_GERER'), ('OEUVRE_LIRE_TOUTES'), ('REMARQUE_CREER'), ('SCENE_GERER_TOUTES');

            INSERT INTO RolePermissions (RoleId, PermissionId)
            SELECT r.Id, p.Id FROM Roles r JOIN Permissions p ON
                 (r.Libelle = 'Administrateur')
              OR (r.Libelle = 'Personnel d''édition' AND p.Code IN ('OEUVRE_LIRE_TOUTES','REMARQUE_CREER','SCENE_GERER_TOUTES'))
              OR (r.Libelle = 'Auteur' AND p.Code IN ('OEUVRE_GERER'));
            """);
    }

    public override void Down()
    {
        Delete.Table("RolePermissions"); Delete.Table("UtilisateurRoles");
        Delete.Table("Permissions"); Delete.Table("Roles");
    }
}