using FluentMigrator;

namespace Persistence.Migrations;

[Migration(202612091200)]
public class AjoutChapitre : Migration
{
    public override void Up()
    {
        // Id_Auteur / Id_Statut : pas de FK tant que les tables Utilisateur / Statut n'existent pas
        Create.Table("Chapitres")
            .WithColumn("Id").AsString().PrimaryKey()
            .WithColumn("Id_Oeuvre").AsString().Nullable()
                .ForeignKey("FK_Chapitres_Oeuvres", "Oeuvres", "Id")
            .WithColumn("Id_Auteur").AsString().NotNullable()
            .WithColumn("Id_Statut").AsString().NotNullable()
            .WithColumn("Titre").AsString(255).NotNullable()
            .WithColumn("Resume").AsString(int.MaxValue).Nullable()
            .WithColumn("Contenu").AsString(int.MaxValue).Nullable()
            .WithColumn("Ordre").AsInt32().NotNullable()
            .WithColumn("DateCreation").AsDateTime2().NotNullable()
                .WithDefaultValue(RawSql.Insert("SYSUTCDATETIME()"))
            .WithColumn("DateModification").AsDateTime2().Nullable()
            .WithColumn("DateSuppression").AsDateTime2().Nullable();

        Create.Index("IX_Chapitres_Id_Oeuvre")
            .OnTable("Chapitres")
            .OnColumn("Id_Oeuvre").Ascending();
    }

    public override void Down()
    {
        Delete.Table("Chapitres");
    }
}
