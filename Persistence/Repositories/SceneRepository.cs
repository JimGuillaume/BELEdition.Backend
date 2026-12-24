using System.Data;
using Application.Common.Interfaces;
using Dapper;
using Domain.Entities;

namespace Persistence.Repositories;

public sealed class SceneRepository(IDbConnection connection) : ISceneRepository
{
    public async Task<Scene?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var query = new CommandDefinition(
            commandText: """
                         SELECT Id, Id_Chapitre AS IdChapitre, Id_Auteur AS IdAuteur, Id_Statut AS IdStatut,
                                Titre, Resume, Contenu, Ordre, NbMots,
                                DateCreation, DateModification, DateSuppression
                         FROM Scenes
                         WHERE Id = @Id AND DateSuppression IS NULL
                         """,
            parameters: new
            {
                Id = id
            },
            cancellationToken: cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<Scene>(query);
    }

    public async Task<IReadOnlyList<Scene>> GetByChapitreIdAsync(
        string idChapitre, CancellationToken cancellationToken = default)
    {
        var query = new CommandDefinition(
            commandText: """
                         SELECT Id, Id_Chapitre AS IdChapitre, Id_Auteur AS IdAuteur, Id_Statut AS IdStatut,
                                Titre, Resume, Contenu, Ordre, NbMots,
                                DateCreation, DateModification, DateSuppression
                         FROM Scenes
                         WHERE Id_Chapitre = @IdChapitre AND DateSuppression IS NULL
                         ORDER BY Ordre, DateCreation
                         """,
            parameters: new
            {
                IdChapitre = idChapitre
            },
            cancellationToken: cancellationToken);

        var scenes = await connection.QueryAsync<Scene>(query);

        return scenes.AsList();
    }

    public async Task<IReadOnlyList<Scene>> GetLibresByAuteurIdAsync(
        string idAuteur, CancellationToken cancellationToken = default)
    {
        var query = new CommandDefinition(
            commandText: """
                         SELECT Id, Id_Chapitre AS IdChapitre, Id_Auteur AS IdAuteur, Id_Statut AS IdStatut,
                                Titre, Resume, Contenu, Ordre, NbMots,
                                DateCreation, DateModification, DateSuppression
                         FROM Scenes
                         WHERE Id_Auteur = @IdAuteur AND Id_Chapitre IS NULL AND DateSuppression IS NULL
                         ORDER BY COALESCE(DateModification, DateCreation) DESC
                         """,
            parameters: new
            {
                IdAuteur = idAuteur
            },
            cancellationToken: cancellationToken);

        var scenes = await connection.QueryAsync<Scene>(query);

        return scenes.AsList();
    }

    public async Task AddAsync(Scene scene, CancellationToken cancellationToken = default)
    {
        var command = new CommandDefinition(
            commandText: """
                         INSERT INTO Scenes
                             (Id, Id_Chapitre, Id_Auteur, Id_Statut, Titre, Resume, Contenu, Ordre, NbMots, DateCreation)
                         VALUES
                             (@Id, @IdChapitre, @IdAuteur, @IdStatut, @Titre, @Resume, @Contenu, @Ordre, @NbMots, @DateCreation)
                         """,
            parameters: new
            {
                scene.Id,
                scene.IdChapitre,
                scene.IdAuteur,
                scene.IdStatut,
                scene.Titre,
                scene.Resume,
                scene.Contenu,
                scene.Ordre,
                scene.NbMots,
                scene.DateCreation
            },
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }

    public async Task<bool> UpdateAsync(Scene scene, CancellationToken cancellationToken = default)
    {
        var command = new CommandDefinition(
            commandText: """
                         UPDATE Scenes
                         SET Id_Chapitre = @IdChapitre,
                             Id_Statut = @IdStatut,
                             Titre = @Titre,
                             Resume = @Resume,
                             Contenu = @Contenu,
                             Ordre = @Ordre,
                             NbMots = @NbMots,
                             DateModification = @DateModification
                         WHERE Id = @Id AND DateSuppression IS NULL
                         """,
            parameters: new
            {
                scene.Id,
                scene.IdChapitre,
                scene.IdStatut,
                scene.Titre,
                scene.Resume,
                scene.Contenu,
                scene.Ordre,
                scene.NbMots,
                scene.DateModification
            },
            cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<bool> DeleteAsync(string id, DateTime dateSuppression, CancellationToken cancellationToken = default)
    {
        var command = new CommandDefinition(
            commandText: """
                         UPDATE Scenes
                         SET DateSuppression = @DateSuppression
                         WHERE Id = @Id AND DateSuppression IS NULL
                         """,
            parameters: new
            {
                Id = id,
                DateSuppression = dateSuppression
            },
            cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }
}
