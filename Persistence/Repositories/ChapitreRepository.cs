using System.Data;
using Application.Common.Interfaces;
using Dapper;
using Domain.Entities;

namespace Persistence.Repositories;

public sealed class ChapitreRepository(IDbConnection connection) : IChapitreRepository
{
    public async Task<Chapitre?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var query = new CommandDefinition(
            commandText: """
                         SELECT Id, Id_Oeuvre AS IdOeuvre, Id_Auteur AS IdAuteur, Id_Statut AS IdStatut,
                                Titre, Resume, Contenu, Ordre,
                                DateCreation, DateModification, DateSuppression
                         FROM Chapitres
                         WHERE Id = @Id AND DateSuppression IS NULL
                         """,
            parameters: new
            {
                Id = id
            },
            cancellationToken: cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<Chapitre>(query);
    }

    public async Task<IReadOnlyList<Chapitre>> GetByOeuvreIdAsync(
        string idOeuvre, CancellationToken cancellationToken = default)
    {
        var query = new CommandDefinition(
            commandText: """
                         SELECT Id, Id_Oeuvre AS IdOeuvre, Id_Auteur AS IdAuteur, Id_Statut AS IdStatut,
                                Titre, Resume, Contenu, Ordre,
                                DateCreation, DateModification, DateSuppression
                         FROM Chapitres
                         WHERE Id_Oeuvre = @IdOeuvre AND DateSuppression IS NULL
                         ORDER BY Ordre, DateCreation
                         """,
            parameters: new
            {
                IdOeuvre = idOeuvre
            },
            cancellationToken: cancellationToken);

        var chapitres = await connection.QueryAsync<Chapitre>(query);

        return chapitres.AsList();
    }

    public async Task AddAsync(Chapitre chapitre, CancellationToken cancellationToken = default)
    {
        var command = new CommandDefinition(
            commandText: """
                         INSERT INTO Chapitres
                             (Id, Id_Oeuvre, Id_Auteur, Id_Statut, Titre, Resume, Contenu, Ordre, DateCreation)
                         VALUES
                             (@Id, @IdOeuvre, @IdAuteur, @IdStatut, @Titre, @Resume, @Contenu, @Ordre, @DateCreation)
                         """,
            parameters: new
            {
                chapitre.Id,
                chapitre.IdOeuvre,
                chapitre.IdAuteur,
                chapitre.IdStatut,
                chapitre.Titre,
                chapitre.Resume,
                chapitre.Contenu,
                chapitre.Ordre,
                chapitre.DateCreation
            },
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }

    public async Task<bool> UpdateAsync(Chapitre chapitre, CancellationToken cancellationToken = default)
    {
        var command = new CommandDefinition(
            commandText: """
                         UPDATE Chapitres
                         SET Id_Oeuvre = @IdOeuvre,
                             Id_Statut = @IdStatut,
                             Titre = @Titre,
                             Resume = @Resume,
                             Contenu = @Contenu,
                             Ordre = @Ordre,
                             DateModification = @DateModification
                         WHERE Id = @Id AND DateSuppression IS NULL
                         """,
            parameters: new
            {
                chapitre.Id,
                chapitre.IdOeuvre,
                chapitre.IdStatut,
                chapitre.Titre,
                chapitre.Resume,
                chapitre.Contenu,
                chapitre.Ordre,
                chapitre.DateModification
            },
            cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<bool> DeleteAsync(string id, DateTime dateSuppression, CancellationToken cancellationToken = default)
    {
        // Chapitre + ses scènes dans une seule transaction : tout ou rien
        var command = new CommandDefinition(
            commandText: """
                         BEGIN TRY
                             BEGIN TRANSACTION;

                             UPDATE Chapitres
                             SET DateSuppression = @DateSuppression
                             WHERE Id = @Id AND DateSuppression IS NULL;

                             DECLARE @ChapitresSupprimes INT = @@ROWCOUNT;

                             IF @ChapitresSupprimes > 0
                                 UPDATE Scenes
                                 SET DateSuppression = @DateSuppression
                                 WHERE Id_Chapitre = @Id AND DateSuppression IS NULL;

                             COMMIT TRANSACTION;

                             SELECT @ChapitresSupprimes;
                         END TRY
                         BEGIN CATCH
                             IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                             THROW;
                         END CATCH
                         """,
            parameters: new
            {
                Id = id,
                DateSuppression = dateSuppression
            },
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command) > 0;
    }
}
