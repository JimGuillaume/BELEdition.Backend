using System.Data;
using Application.Common.Interfaces;
using Dapper;
using Domain.Entities;

namespace Persistence.Repositories;

public sealed class FicheRepository(IDbConnection connection) : IFicheRepository
{
    private const string Select = """
        SELECT f.Id, f.Id_Auteur AS IdAuteur, f.TypeFiche, f.Nom,
               f.DescriptionSuccincte, f.DescriptionDetaillee, f.Usage, f.MoyenAcces,
               f.Temporalite, f.Cause, f.Effets,
               f.DateCreation, f.DateModification, f.DateSuppression
        FROM Fiches f
        """;

    public async Task<Fiche?> GetByIdAsync(string id, CancellationToken cancellationToken = default) =>
        await connection.QueryFirstOrDefaultAsync<Fiche>(new CommandDefinition(
            Select + " WHERE f.Id = @Id AND f.DateSuppression IS NULL",
            new { Id = id }, cancellationToken: cancellationToken));

    public async Task<IReadOnlyList<Fiche>> GetByAuteurIdAsync(
        string idAuteur, string? typeFiche, CancellationToken cancellationToken = default) =>
        (await connection.QueryAsync<Fiche>(new CommandDefinition(
            Select + """

            WHERE f.Id_Auteur = @IdAuteur AND f.DateSuppression IS NULL
              AND (@TypeFiche IS NULL OR f.TypeFiche = @TypeFiche)
            ORDER BY f.Nom
            """,
            new { IdAuteur = idAuteur, TypeFiche = typeFiche }, cancellationToken: cancellationToken))).AsList();

    public async Task<IReadOnlyList<Fiche>> GetByUniversIdAsync(
        string idUnivers, CancellationToken cancellationToken = default) =>
        (await connection.QueryAsync<Fiche>(new CommandDefinition(
            Select + """

            JOIN UniversFiches uf ON uf.Id_Fiche = f.Id
            WHERE uf.Id_Univers = @IdUnivers AND f.DateSuppression IS NULL
            ORDER BY f.Nom
            """,
            new { IdUnivers = idUnivers }, cancellationToken: cancellationToken))).AsList();

    public async Task<int> CompterAsync(
        IReadOnlyCollection<string> ids, string idAuteur, CancellationToken cancellationToken = default) =>
        await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT COUNT(*) FROM Fiches
            WHERE Id IN @Ids AND Id_Auteur = @IdAuteur AND DateSuppression IS NULL
            """,
            new { Ids = ids, IdAuteur = idAuteur }, cancellationToken: cancellationToken));

    public async Task AddAsync(
        Fiche fiche, IReadOnlyCollection<string> idsUnivers, CancellationToken cancellationToken = default)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO Fiches
                (Id, Id_Auteur, TypeFiche, Nom,
                DescriptionSuccincte, DescriptionDetaillee, Usage, MoyenAcces,
                Temporalite, Cause, Effets, DateCreation)
            VALUES
                (@Id, @IdAuteur, @TypeFiche, @Nom,
                @DescriptionSuccincte, @DescriptionDetaillee, @Usage, @MoyenAcces,
                @Temporalite, @Cause, @Effets, @DateCreation)
            """,
            fiche, tx, cancellationToken: cancellationToken));

        await RemplacerLiaisonsAsync(fiche, idsUnivers, tx, cancellationToken);

        tx.Commit();
    }

    public async Task<bool> UpdateAsync(
        Fiche fiche, IReadOnlyCollection<string>? idsUnivers, CancellationToken cancellationToken = default)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        var modifie = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE Fiches
            SET Nom = @Nom,
                DescriptionSuccincte = @DescriptionSuccincte,
                DescriptionDetaillee = @DescriptionDetaillee,
                Usage = @Usage,
                MoyenAcces = @MoyenAcces,
                Temporalite = @Temporalite,
                Cause = @Cause,
                Effets = @Effets,
                DateModification = @DateModification
            WHERE Id = @Id AND DateSuppression IS NULL
            """,
            fiche, tx, cancellationToken: cancellationToken)) > 0;

        // Sans Commit, la transaction est annulée à la sortie
        if (!modifie) return false;

        if (idsUnivers is not null)
        {
            await RemplacerLiaisonsAsync(fiche, idsUnivers, tx, cancellationToken);
        }

        tx.Commit();

        return true;
    }

    // Les lignes de UniversFiches sont conservées pour la restauration
    public async Task<bool> DeleteAsync(
        string id, DateTime dateSuppression, CancellationToken cancellationToken = default) =>
        await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE Fiches
            SET DateSuppression = @DateSuppression
            WHERE Id = @Id AND DateSuppression IS NULL
            """,
            new { Id = id, DateSuppression = dateSuppression }, cancellationToken: cancellationToken)) > 0;

    // Aligne les liaisons sur la liste reçue. Celles vers des univers de la corbeille sont conservées :
    // le client ne les voit pas, et une restauration doit les retrouver.
    private async Task RemplacerLiaisonsAsync(
        Fiche fiche, IReadOnlyCollection<string> idsUnivers, IDbTransaction tx, CancellationToken cancellationToken)
    {
        var parametres = new { fiche.Id, fiche.IdAuteur, Ids = idsUnivers };

        await connection.ExecuteAsync(new CommandDefinition(
            """
            DELETE FROM UniversFiches
            WHERE Id_Fiche = @Id
              AND Id_Univers NOT IN @Ids
              AND Id_Univers IN (SELECT Id FROM Univers WHERE DateSuppression IS NULL)
            """,
            parametres, tx, cancellationToken: cancellationToken));

        if (idsUnivers.Count == 0) return;

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO UniversFiches (Id_Fiche, Id_Univers)
            SELECT @Id, x.Id
            FROM Univers x
            WHERE x.Id IN @Ids AND x.Id_Auteur = @IdAuteur AND x.DateSuppression IS NULL
              AND NOT EXISTS (SELECT 1 FROM UniversFiches uf WHERE uf.Id_Fiche = @Id AND uf.Id_Univers = x.Id)
            """,
            parametres, tx, cancellationToken: cancellationToken));
    }
}
