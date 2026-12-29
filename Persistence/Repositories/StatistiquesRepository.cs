using System.Data;
using Application.Common.Interfaces;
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
}
