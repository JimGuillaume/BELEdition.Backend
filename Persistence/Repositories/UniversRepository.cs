using System.Data;
using Application.Common.Interfaces;
using Dapper;
using Domain.Entities;

namespace Persistence.Repositories;

public sealed class UniversRepository(IDbConnection connection) : IUniversRepository
{
    private const string Select = """
        SELECT u.Id, u.Id_Auteur AS IdAuteur, u.Nom, u.DescriptionSuccincte,
               u.DescriptionDetaillee,
               u.DateCreation, u.DateModification, u.DateSuppression
        FROM Univers u
        """;

    public async Task<Univers?> GetByIdAsync(string id, CancellationToken cancellationToken = default) =>
        await connection.QueryFirstOrDefaultAsync<Univers>(new CommandDefinition(
            Select + " WHERE u.Id = @Id AND u.DateSuppression IS NULL",
            new { Id = id }, cancellationToken: cancellationToken));

    public async Task<IReadOnlyList<Univers>> GetByAuteurIdAsync(
        string idAuteur, CancellationToken cancellationToken = default) =>
        (await connection.QueryAsync<Univers>(new CommandDefinition(
            Select + """

            WHERE u.Id_Auteur = @IdAuteur AND u.DateSuppression IS NULL
            ORDER BY u.Nom
            """,
            new { IdAuteur = idAuteur }, cancellationToken: cancellationToken))).AsList();

    public async Task<IReadOnlyList<Univers>> GetByFicheIdAsync(
        string idFiche, CancellationToken cancellationToken = default) =>
        (await connection.QueryAsync<Univers>(new CommandDefinition(
            Select + """

            JOIN UniversFiches uf ON uf.Id_Univers = u.Id
            WHERE uf.Id_Fiche = @IdFiche AND u.DateSuppression IS NULL
            ORDER BY u.Nom
            """,
            new { IdFiche = idFiche }, cancellationToken: cancellationToken))).AsList();

    public async Task<int> CompterAsync(
        IReadOnlyCollection<string> ids, string idAuteur, CancellationToken cancellationToken = default) =>
        await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT COUNT(*) FROM Univers
            WHERE Id IN @Ids AND Id_Auteur = @IdAuteur AND DateSuppression IS NULL
            """,
            new { Ids = ids, IdAuteur = idAuteur }, cancellationToken: cancellationToken));

    public async Task AddAsync(
        Univers univers, IReadOnlyCollection<string> idsFiches, CancellationToken cancellationToken = default)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO Univers
                (Id, Id_Auteur, Nom, DescriptionSuccincte,
                DescriptionDetaillee, DateCreation)
            VALUES
                (@Id, @IdAuteur, @Nom, @DescriptionSuccincte,
                @DescriptionDetaillee, @DateCreation)
            """,
            univers, tx, cancellationToken: cancellationToken));

        await RemplacerLiaisonsAsync(univers, idsFiches, tx, cancellationToken);

        tx.Commit();
    }

    public async Task<bool> UpdateAsync(
        Univers univers, IReadOnlyCollection<string>? idsFiches, CancellationToken cancellationToken = default)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        var modifie = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE Univers
            SET Nom = @Nom,
                DescriptionSuccincte = @DescriptionSuccincte,
                DescriptionDetaillee = @DescriptionDetaillee,
                DateModification = @DateModification
            WHERE Id = @Id AND DateSuppression IS NULL
            """,
            univers, tx, cancellationToken: cancellationToken)) > 0;

        // Sans Commit, la transaction est annulée à la sortie
        if (!modifie) return false;

        if (idsFiches is not null)
        {
            await RemplacerLiaisonsAsync(univers, idsFiches, tx, cancellationToken);
        }

        tx.Commit();

        return true;
    }

    // Les lignes de UniversFiches sont conservées pour la restauration. L'univers et ses fiches
    // reçoivent la même DateSuppression, ce qui permettra de les restaurer ensemble.
    public async Task<bool> DeleteAsync(
        string id, DateTime dateSuppression, bool supprimerFiches, CancellationToken cancellationToken = default)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        var parametres = new { Id = id, DateSuppression = dateSuppression };

        var supprime = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE Univers
            SET DateSuppression = @DateSuppression
            WHERE Id = @Id AND DateSuppression IS NULL
            """,
            parametres, tx, cancellationToken: cancellationToken)) > 0;

        if (!supprime) return false;

        if (supprimerFiches)
        {
            // Une fiche présente dans un autre univers actif est conservée
            await connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE Fiches
                SET DateSuppression = @DateSuppression
                WHERE DateSuppression IS NULL
                  AND Id IN (SELECT Id_Fiche FROM UniversFiches WHERE Id_Univers = @Id)
                  AND NOT EXISTS (
                      SELECT 1
                      FROM UniversFiches autre
                      JOIN Univers u ON u.Id = autre.Id_Univers
                      WHERE autre.Id_Fiche = Fiches.Id AND u.Id <> @Id AND u.DateSuppression IS NULL)
                """,
                parametres, tx, cancellationToken: cancellationToken));
        }

        tx.Commit();

        return true;
    }

    // Aligne les liaisons sur la liste reçue. Celles vers des fiches de la corbeille sont conservées :
    // le client ne les voit pas, et une restauration doit les retrouver.
    private async Task RemplacerLiaisonsAsync(
        Univers univers, IReadOnlyCollection<string> idsFiches, IDbTransaction tx, CancellationToken cancellationToken)
    {
        var parametres = new { univers.Id, univers.IdAuteur, Ids = idsFiches };

        await connection.ExecuteAsync(new CommandDefinition(
            """
            DELETE FROM UniversFiches
            WHERE Id_Univers = @Id
              AND Id_Fiche NOT IN @Ids
              AND Id_Fiche IN (SELECT Id FROM Fiches WHERE DateSuppression IS NULL)
            """,
            parametres, tx, cancellationToken: cancellationToken));

        if (idsFiches.Count == 0) return;

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO UniversFiches (Id_Univers, Id_Fiche)
            SELECT @Id, x.Id
            FROM Fiches x
            WHERE x.Id IN @Ids AND x.Id_Auteur = @IdAuteur AND x.DateSuppression IS NULL
              AND NOT EXISTS (SELECT 1 FROM UniversFiches uf WHERE uf.Id_Univers = @Id AND uf.Id_Fiche = x.Id)
            """,
            parametres, tx, cancellationToken: cancellationToken));
    }
}
