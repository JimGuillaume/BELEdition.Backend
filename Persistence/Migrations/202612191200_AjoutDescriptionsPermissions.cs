using FluentMigrator;

namespace Persistence.Migrations;

[Migration(202612191200)]
public class AjoutDescriptionsPermissions : Migration
{
    public override void Up() => Execute.Sql("""
        UPDATE Permissions SET Description = CASE Code
          WHEN 'UTILISATEUR_GERER'   THEN N'Gérer les utilisateurs'
          WHEN 'ROLE_GERER'          THEN N'Gérer les rôles et permissions'
          WHEN 'PAIEMENT_CONSULTER'  THEN N'Consulter les paiements'
          WHEN 'CORBEILLE_RESTAURER' THEN N'Restaurer des éléments de la corbeille'
          WHEN 'OEUVRE_GERER'        THEN N'Gérer ses propres œuvres'
          WHEN 'OEUVRE_LIRE_TOUTES'  THEN N'Lire les œuvres de tous les auteurs'
          WHEN 'REMARQUE_CREER'      THEN N'Ajouter des remarques'
          WHEN 'SCENE_GERER_TOUTES'  THEN N'Gérer les scènes de tous les auteurs'
          ELSE Description END;
        """);

    public override void Down() => Execute.Sql("UPDATE Permissions SET Description = NULL;");
}