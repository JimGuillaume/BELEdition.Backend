using FluentMigrator;

namespace Persistence.Migrations;

// Scène libre : chapitre facultatif, auteur enregistré pour retrouver ses scènes
[Migration(202612241800)]
public class SceneLibre : Migration
{
    public override void Up()
    {
        // La FK et l'index dépendent de la colonne : on les recrée autour de la modification
        Delete.ForeignKey("FK_Scenes_Chapitres").OnTable("Scenes");
        Delete.Index("IX_Scenes_Id_Chapitre").OnTable("Scenes");

        Alter.Column("Id_Chapitre").OnTable("Scenes").AsString().Nullable();

        Create.ForeignKey("FK_Scenes_Chapitres")
            .FromTable("Scenes").ForeignColumn("Id_Chapitre")
            .ToTable("Chapitres").PrimaryColumn("Id");
        Create.Index("IX_Scenes_Id_Chapitre")
            .OnTable("Scenes")
            .OnColumn("Id_Chapitre").Ascending();

        // Nullable : l'auteur des scènes existantes n'est pas connu
        Alter.Table("Scenes").AddColumn("Id_Auteur").AsString().Nullable();
        Create.Index("IX_Scenes_Id_Auteur")
            .OnTable("Scenes")
            .OnColumn("Id_Auteur").Ascending();
    }

    // Échoue s'il reste des scènes libres : à rattacher ou supprimer avant
    public override void Down()
    {
        Delete.ForeignKey("FK_Scenes_Chapitres").OnTable("Scenes");
        Delete.Index("IX_Scenes_Id_Chapitre").OnTable("Scenes");

        Alter.Column("Id_Chapitre").OnTable("Scenes").AsString().NotNullable();

        Create.ForeignKey("FK_Scenes_Chapitres")
            .FromTable("Scenes").ForeignColumn("Id_Chapitre")
            .ToTable("Chapitres").PrimaryColumn("Id");
        Create.Index("IX_Scenes_Id_Chapitre")
            .OnTable("Scenes")
            .OnColumn("Id_Chapitre").Ascending();

        Delete.Index("IX_Scenes_Id_Auteur").OnTable("Scenes");
        Delete.Column("Id_Auteur").FromTable("Scenes");
    }
}
