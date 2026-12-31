using System.Data;
using Application.Common.Interfaces;
using Application.Common.Security;
using Application.Models;
using Dapper;

namespace Persistence.Repositories;

// Les éléments supprimés ensemble ont la même DateSuppression (voir les DeleteAsync des autres repositories).
// Elle est toujours comparée en SQL : relue puis renvoyée en paramètre, elle serait arrondie.
public sealed class CorbeilleRepository(IDbConnection connection) : ICorbeilleRepository
{
    public async Task<IReadOnlyList<ElementCorbeilleDto>> GetAllAsync(
        bool scenesSeulement, CancellationToken cancellationToken = default)
    {
        // LEFT JOIN sur Utilisateurs : les oeuvres, chapitres et scènes n'ont pas de FK vers leur auteur
        var query = new CommandDefinition(
            commandText: """
                         SELECT x.Type, x.Id, x.Titre, x.IdAuteur, u.Prenom + ' ' + u.Nom AS Auteur,
                                x.DateSuppression, x.ParentSupprime, x.NbChapitres, x.NbScenes, x.NbFiches
                         FROM (
                             SELECT 'OEUVRE' AS Type, o.Id, o.Titre, o.Id_Autheur AS IdAuteur, o.DateSuppression,
                                    CAST(NULL AS NVARCHAR(300)) AS ParentSupprime,
                                    (SELECT COUNT(*)
                                     FROM Chapitres c
                                     WHERE c.Id_Oeuvre = o.Id AND c.DateSuppression = o.DateSuppression) AS NbChapitres,
                                    (SELECT COUNT(*)
                                     FROM Scenes s
                                     JOIN Chapitres c ON c.Id = s.Id_Chapitre
                                     WHERE c.Id_Oeuvre = o.Id AND s.DateSuppression = o.DateSuppression) AS NbScenes,
                                    0 AS NbFiches
                             FROM Oeuvres o
                             WHERE o.DateSuppression IS NOT NULL

                             UNION ALL

                             SELECT 'CHAPITRE', c.Id, c.Titre, c.Id_Auteur, c.DateSuppression,
                                    o.Titre,
                                    0,
                                    (SELECT COUNT(*)
                                     FROM Scenes s
                                     WHERE s.Id_Chapitre = c.Id AND s.DateSuppression = c.DateSuppression),
                                    0
                             FROM Chapitres c
                             LEFT JOIN Oeuvres o ON o.Id = c.Id_Oeuvre AND o.DateSuppression IS NOT NULL
                             WHERE c.DateSuppression IS NOT NULL

                             UNION ALL

                             SELECT 'SCENE', s.Id, s.Titre, COALESCE(c.Id_Auteur, s.Id_Auteur), s.DateSuppression,
                                    CASE WHEN c.DateSuppression IS NOT NULL THEN c.Titre END,
                                    0, 0, 0
                             FROM Scenes s
                             LEFT JOIN Chapitres c ON c.Id = s.Id_Chapitre
                             WHERE s.DateSuppression IS NOT NULL

                             UNION ALL

                             SELECT 'UNIVERS', v.Id, v.Nom, v.Id_Auteur, v.DateSuppression,
                                    NULL,
                                    0, 0,
                                    (SELECT COUNT(*)
                                     FROM UniversFiches uf
                                     JOIN Fiches f ON f.Id = uf.Id_Fiche
                                     WHERE uf.Id_Univers = v.Id AND f.DateSuppression = v.DateSuppression)
                             FROM Univers v
                             WHERE v.DateSuppression IS NOT NULL

                             UNION ALL

                             SELECT 'FICHE', f.Id, f.Nom, f.Id_Auteur, f.DateSuppression,
                                    NULL,
                                    0, 0, 0
                             FROM Fiches f
                             WHERE f.DateSuppression IS NOT NULL
                         ) x
                         LEFT JOIN Utilisateurs u ON u.Id = x.IdAuteur
                         WHERE @ScenesSeulement = 0 OR x.Type = 'SCENE'
                         ORDER BY x.DateSuppression DESC, x.Titre
                         """,
            parameters: new
            {
                ScenesSeulement = scenesSeulement
            },
            cancellationToken: cancellationToken);

        var elements = await connection.QueryAsync<ElementCorbeilleDto>(query);

        return elements.AsList();
    }

    public async Task<string?> GetParentSupprimeAsync(
        string type, string id, CancellationToken cancellationToken = default)
    {
        var sql = type switch
        {
            TypesCorbeille.Chapitre => """
                SELECT o.Titre
                FROM Chapitres c
                JOIN Oeuvres o ON o.Id = c.Id_Oeuvre
                WHERE c.Id = @Id AND c.DateSuppression IS NOT NULL AND o.DateSuppression IS NOT NULL
                """,
            TypesCorbeille.Scene => """
                SELECT c.Titre
                FROM Scenes s
                JOIN Chapitres c ON c.Id = s.Id_Chapitre
                WHERE s.Id = @Id AND s.DateSuppression IS NOT NULL AND c.DateSuppression IS NOT NULL
                """,
            // Une oeuvre, un univers ou une fiche se consulte sans parent
            _ => null,
        };

        if (sql is null) return null;

        return await connection.QueryFirstOrDefaultAsync<string>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<bool> RestaurerAsync(string type, string id, CancellationToken cancellationToken = default)
    {
        // L'élément lui-même en dernier : ses enfants sont retrouvés grâce à sa DateSuppression
        string[] requetes = type switch
        {
            TypesCorbeille.Oeuvre =>
            [
                """
                UPDATE Scenes
                SET DateSuppression = NULL
                WHERE Id_Chapitre IN (SELECT Id FROM Chapitres WHERE Id_Oeuvre = @Id)
                  AND DateSuppression = (SELECT DateSuppression FROM Oeuvres WHERE Id = @Id)
                """,
                """
                UPDATE Chapitres
                SET DateSuppression = NULL
                WHERE Id_Oeuvre = @Id
                  AND DateSuppression = (SELECT DateSuppression FROM Oeuvres WHERE Id = @Id)
                """,
                "UPDATE Oeuvres SET DateSuppression = NULL WHERE Id = @Id AND DateSuppression IS NOT NULL",
            ],
            TypesCorbeille.Chapitre =>
            [
                """
                UPDATE Scenes
                SET DateSuppression = NULL
                WHERE Id_Chapitre = @Id
                  AND DateSuppression = (SELECT DateSuppression FROM Chapitres WHERE Id = @Id)
                """,
                "UPDATE Chapitres SET DateSuppression = NULL WHERE Id = @Id AND DateSuppression IS NOT NULL",
            ],
            TypesCorbeille.Scene =>
            [
                "UPDATE Scenes SET DateSuppression = NULL WHERE Id = @Id AND DateSuppression IS NOT NULL",
            ],
            TypesCorbeille.Univers =>
            [
                """
                UPDATE Fiches
                SET DateSuppression = NULL
                WHERE Id IN (SELECT Id_Fiche FROM UniversFiches WHERE Id_Univers = @Id)
                  AND DateSuppression = (SELECT DateSuppression FROM Univers WHERE Id = @Id)
                """,
                "UPDATE Univers SET DateSuppression = NULL WHERE Id = @Id AND DateSuppression IS NOT NULL",
            ],
            TypesCorbeille.Fiche =>
            [
                "UPDATE Fiches SET DateSuppression = NULL WHERE Id = @Id AND DateSuppression IS NOT NULL",
            ],
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Type d'élément inconnu."),
        };

        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        var restaures = 0;
        foreach (var sql in requetes)
        {
            restaures = await connection.ExecuteAsync(
                new CommandDefinition(sql, new { Id = id }, tx, cancellationToken: cancellationToken));
        }

        tx.Commit();

        // Résultat de la dernière requête : l'élément demandé
        return restaures > 0;
    }
}
