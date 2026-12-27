using FluentMigrator;

namespace Persistence.Migrations;

[Migration(202612241200)]
public class AjoutScene : Migration
{
    public override void Up()
    {
        // Id_Statut : pas de FK tant que la table Statut n'existe pas
        Create.Table("Scenes")
            .WithColumn("Id").AsString().PrimaryKey()
            .WithColumn("Id_Chapitre").AsString().NotNullable()
                .ForeignKey("FK_Scenes_Chapitres", "Chapitres", "Id")
            .WithColumn("Id_Statut").AsByte().NotNullable()
            .WithColumn("Titre").AsString(255).NotNullable()
            .WithColumn("Resume").AsString(int.MaxValue).Nullable()
            .WithColumn("Contenu").AsString(int.MaxValue).NotNullable()
            .WithColumn("Ordre").AsInt32().NotNullable()
            .WithColumn("NbMots").AsInt32().NotNullable()
            .WithColumn("DateCreation").AsDateTime2().NotNullable()
                .WithDefaultValue(RawSql.Insert("SYSUTCDATETIME()"))
            .WithColumn("DateModification").AsDateTime2().Nullable()
            .WithColumn("DateSuppression").AsDateTime2().Nullable();

        Create.Index("IX_Scenes_Id_Chapitre")
            .OnTable("Scenes")
            .OnColumn("Id_Chapitre").Ascending();
    }

    public override void Down()
    {
        Delete.Table("Scenes");
    }
}
