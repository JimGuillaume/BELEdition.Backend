using FluentMigrator;

namespace Persistence.Migrations;

[Migration(202612261500)]
public class AjoutUniversFiches : Migration
{
    public override void Up()
    {
        // Id en 26 (longueur d'un ULID) : deux nvarchar(255) dans la clé de UniversFiches
        // dépasseraient les 900 octets autorisés
        Create.Table("Univers")
            .WithColumn("Id").AsString(26).PrimaryKey()
            .WithColumn("Id_Auteur").AsString().NotNullable()
                .ForeignKey("FK_Univers_Utilisateurs", "Utilisateurs", "Id")
            .WithColumn("Nom").AsString(255).NotNullable()
            .WithColumn("DescriptionSuccincte").AsString(500).Nullable()
            .WithColumn("DescriptionDetaillee").AsString(int.MaxValue).Nullable()
            .WithColumn("DateCreation").AsDateTime2().NotNullable()
                .WithDefaultValue(RawSql.Insert("SYSUTCDATETIME()"))
            .WithColumn("DateModification").AsDateTime2().Nullable()
            .WithColumn("DateSuppression").AsDateTime2().Nullable();

        Create.Index("IX_Univers_Id_Auteur")
            .OnTable("Univers")
            .OnColumn("Id_Auteur").Ascending();

        Create.Table("Fiches")
            .WithColumn("Id").AsString(26).PrimaryKey()
            .WithColumn("Id_Auteur").AsString().NotNullable()
                .ForeignKey("FK_Fiches_Utilisateurs", "Utilisateurs", "Id")
            .WithColumn("TypeFiche").AsString(20).NotNullable()
            .WithColumn("Nom").AsString(255).NotNullable()
            .WithColumn("DescriptionSuccincte").AsString(500).Nullable()
            .WithColumn("DescriptionDetaillee").AsString(int.MaxValue).Nullable()
            .WithColumn("Usage").AsString(1000).Nullable()
            .WithColumn("MoyenAcces").AsString(1000).Nullable()
            .WithColumn("Temporalite").AsString(1000).Nullable()
            .WithColumn("Cause").AsString(1000).Nullable()
            .WithColumn("Effets").AsString(1000).Nullable()
            .WithColumn("DateCreation").AsDateTime2().NotNullable()
                .WithDefaultValue(RawSql.Insert("SYSUTCDATETIME()"))
            .WithColumn("DateModification").AsDateTime2().Nullable()
            .WithColumn("DateSuppression").AsDateTime2().Nullable();

        Execute.Sql("""
            ALTER TABLE Fiches ADD CONSTRAINT CK_Fiches_TypeFiche
            CHECK (TypeFiche IN ('PERSONNAGE', 'OBJET', 'LIEU', 'EVENEMENT'));
            """);

        Create.Index("IX_Fiches_Id_Auteur")
            .OnTable("Fiches")
            .OnColumn("Id_Auteur").Ascending();

        // Même longueur que Univers.Id et Fiches.Id, exigée par les clés étrangères
        Create.Table("UniversFiches")
            .WithColumn("Id_Univers").AsString(26).PrimaryKey()
                .ForeignKey("FK_UniversFiches_Univers", "Univers", "Id")
            .WithColumn("Id_Fiche").AsString(26).PrimaryKey()
                .ForeignKey("FK_UniversFiches_Fiches", "Fiches", "Id");

        // La clé primaire couvre univers -> fiches ; ceci couvre fiche -> univers
        Create.Index("IX_UniversFiches_Id_Fiche")
            .OnTable("UniversFiches")
            .OnColumn("Id_Fiche").Ascending();
    }

    public override void Down()
    {
        Delete.Table("UniversFiches");
        Delete.Table("Fiches");
        Delete.Table("Univers");
    }
}