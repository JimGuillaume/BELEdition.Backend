using System.Data;
using Application.Common.Interfaces;
using Dapper;
using Microsoft.Extensions.DependencyInjection;

namespace Persistence.Seeds;

// Données de test, à n'exécuter qu'en développement. Idempotent : n'insère que les lignes absentes.
public static class DevelopmentSeeder
{
    // Ids fixes pour pouvoir tester GET /api/oeuvres/{id}
    public const string OeuvreId1 = "01JD0000000000000000000001";
    public const string OeuvreId2 = "01JD0000000000000000000002";
    public const string OeuvreId3 = "01JD0000000000000000000003";
    public const string OeuvreSupprimeeId = "01JD0000000000000000000004";

    // Placeholders tant que les tables Auteur / Type / Status n'existent pas
    private const string AuteurId = "01JD00000000000000000000A1";
    private const string AuteurId1 = "01JD00000000000000000000A2";
    private const string AuteurId2 = "01JD00000000000000000000A3";
    private const string AuteurId3 = "01JD00000000000000000000A4";
    private const string TypeId = "01JD00000000000000000000T1";
    private const string StatusId = "01JD00000000000000000000S1";

    // Administrateur de développement : vrai mot de passe pour tester les endpoints protégés.
    // Développement uniquement (le seeder ne tourne qu'en environnement Development).
    public const string AdminId = "01JD00000000000000000000AD";
    public const string AdminEmail = "admin@beledition.com";
    public const string AdminMotDePasse = "AdminBelEdition2026";

    public static async Task<IServiceProvider> SeedDevelopmentDataAsync(
        this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var connection = scope.ServiceProvider.GetRequiredService<IDbConnection>();

        var now = DateTime.UtcNow;

        var oeuvres = new[]
        {
            new
            {
                Id = OeuvreId1,
                Titre = "Les Ombres de Bruxelles",
                Resume = (string?)"Un polar haletant dans les ruelles de la capitale.",
                CouverturePremiere = (string?)"https://picsum.photos/seed/oeuvre1/400/600",
                CouvertureQuatrieme = (string?)"https://picsum.photos/seed/oeuvre1b/400/600",
                DateCreation = now,
                DateSuppression = (DateTime?)null,
            },
            new
            {
                Id = OeuvreId2,
                Titre = "Le Jardin des Mots",
                Resume = (string?)"Recueil de poèmes sur le passage des saisons.",
                CouverturePremiere = (string?)"https://picsum.photos/seed/oeuvre2/400/600",
                CouvertureQuatrieme = (string?)null,
                DateCreation = now,
                DateSuppression = (DateTime?)null,
            },
            new
            {
                Id = OeuvreId3,
                Titre = "Sans Couverture",
                Resume = (string?)null,
                CouverturePremiere = (string?)null,
                CouvertureQuatrieme = (string?)null,
                DateCreation = now,
                DateSuppression = (DateTime?)null,
            },
            new
            {
                Id = OeuvreSupprimeeId,
                Titre = "Oeuvre Supprimée",
                Resume = (string?)"Soft delete : ne devrait pas être retournée.",
                CouverturePremiere = (string?)null,
                CouvertureQuatrieme = (string?)null,
                DateCreation = now,
                DateSuppression = (DateTime?)now,
            },
        };

        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM Oeuvres WHERE Id = @Id)
                INSERT INTO Oeuvres
                    (Id, Titre, Resume, CouverturePremiere, CouvertureQuatrieme,
                     DateCreation, DateSuppression, Id_Autheur, Id_Type, Id_Status)
                VALUES
                    (@Id, @Titre, @Resume, @CouverturePremiere, @CouvertureQuatrieme,
                     @DateCreation, @DateSuppression, @AuteurId, @TypeId, @StatusId)
            """;

        foreach (var oeuvre in oeuvres)
        {
            await connection.ExecuteAsync(new CommandDefinition(sql, new
            {
                oeuvre.Id,
                oeuvre.Titre,
                oeuvre.Resume,
                oeuvre.CouverturePremiere,
                oeuvre.CouvertureQuatrieme,
                oeuvre.DateCreation,
                oeuvre.DateSuppression,
                AuteurId,
                TypeId,
                StatusId,
            }, cancellationToken: cancellationToken));
        }

        var users = new[]
{
            new
            {
                Id = AuteurId,
                Nom = "Dupont",
                Prenom = "Jean",
                Email = "jean.dupont@example.com",
                EstActif = true,
                EstSuspendu = false,
                DateSuppression = (DateTime?)null,
            },
            new
            {
                Id = AuteurId1,
                Nom = "Durand",
                Prenom = "Marie",
                Email = "marie.durand@example.com",
                EstActif = true,
                EstSuspendu = false,
                DateSuppression = (DateTime?)null,
            },
            new
            {
                Id = AuteurId2,
                Nom = "Durand",
                Prenom = "Marielle",
                Email = "marielle.durand@example.com",
                EstActif = true,
                EstSuspendu = false,
                DateSuppression = (DateTime?)null,
            },
            new
            {
                Id = AuteurId3,
                Nom = "Martin",
                Prenom = "Luc",
                Email = "luc.martin@example.com",
                EstActif = false,
                EstSuspendu = false,
                DateSuppression = (DateTime?)now,
            },
        };

        const string sql1 = """
    IF NOT EXISTS (SELECT 1 FROM Utilisateurs WHERE Id = @Id)
        INSERT INTO Utilisateurs
            (Id, Nom, Prenom, Email, MotDePasseHash, EstActif, EstSuspendu, DateCreation, DateSuppression)
        VALUES
            (@Id, @Nom, @Prenom, @Email, @MotDePasseHash, @EstActif, @EstSuspendu, @DateCreation, @DateSuppression)
    """;

        foreach (var user in users)
        {
            connection.Execute(sql1, new
            {
                user.Id,
                user.Nom,
                user.Prenom,
                user.Email,
                MotDePasseHash = "SEED_PLACEHOLDER_HASH",
                user.EstActif,
                user.EstSuspendu,
                DateCreation = now,
                user.DateSuppression,
            });
        }

        // --- Administrateur ---
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        await connection.ExecuteAsync(new CommandDefinition("""
            IF NOT EXISTS (SELECT 1 FROM Utilisateurs WHERE Id = @Id)
                INSERT INTO Utilisateurs
                    (Id, Nom, Prenom, Email, MotDePasseHash, EstActif, EstSuspendu, DateCreation)
                VALUES
                    (@Id, 'Admin', 'BELEdition', @Email, @MotDePasseHash, 1, 0, @DateCreation)
            """, new
            {
                Id = AdminId,
                Email = AdminEmail,
                MotDePasseHash = hasher.Hash(AdminMotDePasse),
                DateCreation = now,
            }, cancellationToken: cancellationToken));

        // --- Rôles : admin = Administrateur, utilisateurs de test = Auteur ---
        const string sqlRole = """
            INSERT INTO UtilisateurRoles (UtilisateurId, RoleId)
            SELECT @UserId, r.Id FROM Roles r
            WHERE r.Libelle = @Role
              AND NOT EXISTS (SELECT 1 FROM UtilisateurRoles ur
                              WHERE ur.UtilisateurId = @UserId AND ur.RoleId = r.Id)
            """;

        await connection.ExecuteAsync(new CommandDefinition(sqlRole,
            new { UserId = AdminId, Role = "Administrateur" }, cancellationToken: cancellationToken));

        foreach (var user in users)
            await connection.ExecuteAsync(new CommandDefinition(sqlRole,
                new { UserId = user.Id, Role = "Auteur" }, cancellationToken: cancellationToken));

        return services;
    }
}
