using System.Data;
using Application.Common.Interfaces;
using Application.Models;
using Dapper;

namespace Persistence.Repositories;

public sealed class RechercheRepository(IDbConnection connection) : IRechercheRepository
{
    // CHARINDEX plutôt que LIKE : %, _ et [ saisis par l'utilisateur restent des caractères ordinaires.
    // CI_AI : « evenement » retrouve « Événement ».
    private const string Sql = """
        WITH Elements AS (
            SELECT 'OEUVRE' AS Type, o.Id, o.Titre, o.Resume AS Description, o.Resume AS Detail,
                   CAST(NULL AS NVARCHAR(255)) AS IdOeuvre
            FROM Oeuvres o
            WHERE o.DateSuppression IS NULL AND (@ToutesLesOeuvres = 1 OR o.Id_Autheur = @IdUtilisateur)

            UNION ALL

            SELECT 'CHAPITRE', c.Id, c.Titre, c.Resume, o.Titre, o.Id
            FROM Chapitres c
            JOIN Oeuvres o ON o.Id = c.Id_Oeuvre
            WHERE c.DateSuppression IS NULL AND o.DateSuppression IS NULL
              AND (@ToutesLesOeuvres = 1 OR o.Id_Autheur = @IdUtilisateur)

            UNION ALL

            SELECT 'UNIVERS', u.Id, u.Nom, u.DescriptionSuccincte, u.DescriptionSuccincte, NULL
            FROM Univers u
            WHERE u.DateSuppression IS NULL AND u.Id_Auteur = @IdUtilisateur

            UNION ALL

            SELECT f.TypeFiche, f.Id, f.Nom, f.DescriptionSuccincte, f.DescriptionSuccincte, NULL
            FROM Fiches f
            WHERE f.DateSuppression IS NULL AND f.Id_Auteur = @IdUtilisateur
        ),
        Trouves AS (
            SELECT e.*,
                   CASE WHEN CHARINDEX(@Terme, e.Titre COLLATE Latin1_General_100_CI_AI) > 0
                        THEN 0 ELSE 1 END AS Priorite
            FROM Elements e
            WHERE CHARINDEX(@Terme, e.Titre COLLATE Latin1_General_100_CI_AI) > 0
               OR CHARINDEX(@Terme, e.Description COLLATE Latin1_General_100_CI_AI) > 0
        ),
        Classes AS (
            SELECT t.*, ROW_NUMBER() OVER (PARTITION BY t.Type ORDER BY t.Priorite, t.Titre, t.Id) AS Rang
            FROM Trouves t
        )
        SELECT Type, Id, Titre, Detail, IdOeuvre
        FROM Classes
        WHERE Rang <= @LimiteParType
        ORDER BY CASE Type
                     WHEN 'OEUVRE' THEN 0
                     WHEN 'CHAPITRE' THEN 1
                     WHEN 'UNIVERS' THEN 2
                     ELSE 3
                 END, Type, Rang
        """;

    public async Task<IReadOnlyList<ResultatRechercheDto>> RechercherAsync(
        string terme,
        string idUtilisateur,
        bool toutesLesOeuvres,
        int limiteParType,
        CancellationToken cancellationToken = default) =>
        (await connection.QueryAsync<ResultatRechercheDto>(new CommandDefinition(
            Sql,
            new
            {
                Terme = terme,
                IdUtilisateur = idUtilisateur,
                ToutesLesOeuvres = toutesLesOeuvres,
                LimiteParType = limiteParType
            },
            cancellationToken: cancellationToken))).AsList();
}
