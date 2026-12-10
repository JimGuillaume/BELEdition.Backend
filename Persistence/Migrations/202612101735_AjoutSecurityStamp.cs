using FluentMigrator;

namespace Persistence.Migrations;

[Migration(202612101735)]
public class AjoutSecurityStamp : Migration
{
    public override void Up() => Execute.Sql("""
        ALTER TABLE Utilisateurs ADD SecurityStamp NVARCHAR(64) NOT NULL
            CONSTRAINT DF_Utilisateurs_SecurityStamp DEFAULT (CONVERT(NVARCHAR(64), NEWID()));
        """);

    public override void Down() => Execute.Sql("""
        ALTER TABLE Utilisateurs DROP CONSTRAINT DF_Utilisateurs_SecurityStamp;
        ALTER TABLE Utilisateurs DROP COLUMN SecurityStamp;
        """);
}
