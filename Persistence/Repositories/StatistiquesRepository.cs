using System.Data;
using Application.Common.Interfaces;
using Application.Common.Security;
using Application.Models;
using Dapper;

namespace Persistence.Repositories;

public sealed class StatistiquesRepository(IDbConnection connection) : IStatistiquesRepository
{
    public async Task<StatistiquesDto> GetByAuteurIdAsync(
        string idAuteur, CancellationToken cancellationToken = default)
    {
        // Une scène rattachée appartient à l'auteur du chapitre (elle a pu être créée par un éditeur,
        // ou avant l'ajout de Id_Auteur) ; une scène libre, à son propre auteur.
        var query = new CommandDefinition(
            commandText: """
                         SELECT o.Nb AS NbOeuvres, c.Nb AS NbChapitres, s.Nb AS NbScenes, s.Mots AS NbMots
                         FROM (SELECT COUNT(*) AS Nb
                               FROM Oeuvres
                               WHERE Id_Autheur = @IdAuteur AND DateSuppression IS NULL) o
                         CROSS JOIN (SELECT COUNT(*) AS Nb
                                     FROM Chapitres
                                     WHERE Id_Auteur = @IdAuteur AND DateSuppression IS NULL) c
                         CROSS JOIN (SELECT COUNT(*) AS Nb, COALESCE(SUM(sc.NbMots), 0) AS Mots
                                     FROM Scenes sc
                                     LEFT JOIN Chapitres ch ON ch.Id = sc.Id_Chapitre
                                     WHERE sc.DateSuppression IS NULL
                                       AND (ch.Id_Auteur = @IdAuteur
                                            OR (sc.Id_Chapitre IS NULL AND sc.Id_Auteur = @IdAuteur))) s
                         """,
            parameters: new
            {
                IdAuteur = idAuteur
            },
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<StatistiquesDto>(query);
    }

    public async Task<StatistiquesGlobalesDto> GetGlobalesAsync(
        DateTime actifsDepuis, DateTime activiteDepuis, CancellationToken cancellationToken = default)
    {
        // 3 résultats en un seul aller-retour : totaux, corbeille, activité par mois
        var query = new CommandDefinition(
            commandText: """
                         WITH Auteurs AS (
                             SELECT u.Id, u.EstSuspendu
                             FROM Utilisateurs u
                             JOIN UtilisateurRoles ur ON ur.UtilisateurId = u.Id
                             JOIN Roles r ON r.Id = ur.RoleId
                             WHERE r.Libelle = @RoleAuteur AND u.DateSuppression IS NULL)
                         SELECT (SELECT COUNT(*) FROM Auteurs) AS NbAuteurs,
                                (SELECT COUNT(*) FROM Auteurs WHERE EstSuspendu = 1) AS NbAuteursSuspendus,
                                (SELECT COUNT(*)
                                 FROM Auteurs a
                                 WHERE EXISTS (SELECT 1
                                               FROM Scenes s
                                               WHERE s.Id_Auteur = a.Id
                                                 AND s.DateSuppression IS NULL
                                                 AND COALESCE(s.DateModification, s.DateCreation) >= @ActifsDepuis)
                                ) AS NbAuteursActifs,
                                (SELECT COUNT(*) FROM Oeuvres WHERE DateSuppression IS NULL) AS NbOeuvres,
                                (SELECT COALESCE(SUM(NbMots), 0) FROM Scenes WHERE DateSuppression IS NULL) AS NbMots;

                         SELECT (SELECT COUNT(*) FROM Oeuvres WHERE DateSuppression IS NOT NULL) AS NbOeuvres,
                                (SELECT COUNT(*) FROM Chapitres WHERE DateSuppression IS NOT NULL) AS NbChapitres,
                                (SELECT COUNT(*) FROM Scenes WHERE DateSuppression IS NOT NULL) AS NbScenes,
                                (SELECT COUNT(*) FROM Univers WHERE DateSuppression IS NOT NULL) AS NbUnivers,
                                (SELECT COUNT(*) FROM Fiches WHERE DateSuppression IS NOT NULL) AS NbFiches;

                         SELECT YEAR(x.DateCreation) AS Annee, MONTH(x.DateCreation) AS Mois,
                                SUM(x.Inscription) AS NbInscriptions, SUM(x.Oeuvre) AS NbOeuvres
                         FROM (SELECT u.DateCreation, 1 AS Inscription, 0 AS Oeuvre
                               FROM Utilisateurs u
                               JOIN UtilisateurRoles ur ON ur.UtilisateurId = u.Id
                               JOIN Roles r ON r.Id = ur.RoleId
                               WHERE r.Libelle = @RoleAuteur AND u.DateSuppression IS NULL
                               UNION ALL
                               SELECT o.DateCreation, 0, 1
                               FROM Oeuvres o
                               WHERE o.DateSuppression IS NULL) x
                         WHERE x.DateCreation >= @ActiviteDepuis
                         GROUP BY YEAR(x.DateCreation), MONTH(x.DateCreation);
                         """,
            parameters: new
            {
                RoleAuteur = Roles.Auteur,
                ActifsDepuis = actifsDepuis,
                ActiviteDepuis = activiteDepuis
            },
            cancellationToken: cancellationToken);

        using var resultats = await connection.QueryMultipleAsync(query);

        var totaux = await resultats.ReadSingleAsync<TotauxDto>();
        var corbeille = await resultats.ReadSingleAsync<CorbeilleDto>();
        var activite = await resultats.ReadAsync<ActiviteMoisDto>();

        return new StatistiquesGlobalesDto(totaux, corbeille, activite.AsList());
    }
}
