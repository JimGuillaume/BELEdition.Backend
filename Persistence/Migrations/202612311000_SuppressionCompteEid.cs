using FluentMigrator;

namespace Persistence.Migrations;

// Supprimer un compte efface son identifiant e-ID : sans mot de passe, l'ancienne contrainte refusait l'UPDATE
[Migration(202612311000)]
public class SuppressionCompteEid : Migration
{
    public override void Up() => Execute.Sql("""
        ALTER TABLE Utilisateurs DROP CONSTRAINT CK_Utilisateurs_Auth;
        ALTER TABLE Utilisateurs ADD CONSTRAINT CK_Utilisateurs_Auth
            CHECK (MotDePasseHash IS NOT NULL OR EidIdentifiantHash IS NOT NULL OR DateSuppression IS NOT NULL);
        """);

    // NOCHECK : des comptes e-ID ont pu être supprimés entre-temps
    public override void Down() => Execute.Sql("""
        ALTER TABLE Utilisateurs DROP CONSTRAINT CK_Utilisateurs_Auth;
        ALTER TABLE Utilisateurs WITH NOCHECK ADD CONSTRAINT CK_Utilisateurs_Auth
            CHECK (MotDePasseHash IS NOT NULL OR EidIdentifiantHash IS NOT NULL);
        """);
}
