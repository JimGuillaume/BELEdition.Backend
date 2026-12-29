using Application.Common.Interfaces;
using Application.Common.Security;
using Dapper;
using Domain.Entities;
using System.Data;

public sealed class UserRepository(IDbConnection connection) : IUserRepository
{
    private const string SelectActive = "SELECT * FROM Utilisateurs WHERE DateSuppression IS NULL";

    public Task<User?> GetByIdAsync(string id, CancellationToken ct = default) =>
        connection.QueryFirstOrDefaultAsync<User>(new CommandDefinition(
            $"SELECT * FROM Utilisateurs WHERE Id = @id", new { id }, cancellationToken: ct));
    public async Task<User[]> GetAllAsync(CancellationToken ct = default) =>
       (await connection.QueryAsync<User>(new CommandDefinition(
           $"SELECT * FROM Utilisateurs", cancellationToken: ct))).ToArray();
    public async Task<User[]> GetAllActiveAsync(CancellationToken ct = default) =>
       (await connection.QueryAsync<User>(new CommandDefinition(
           SelectActive, cancellationToken: ct))).ToArray();

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        connection.QueryFirstOrDefaultAsync<User>(new CommandDefinition(
            $"{SelectActive} AND Email = @email", new { email = email.Trim().ToLowerInvariant() }, cancellationToken: ct));

    public Task<User?> GetByEidHashAsync(string eidHash, CancellationToken ct = default) =>
        connection.QueryFirstOrDefaultAsync<User>(new CommandDefinition(
            $"{SelectActive} AND EidIdentifiantHash = @eidHash", new { eidHash }, cancellationToken: ct));

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
        connection.ExecuteScalarAsync<bool>(new CommandDefinition(
            "SELECT CASE WHEN EXISTS (SELECT 1 FROM Utilisateurs WHERE Email = @email) THEN 1 ELSE 0 END",
            new { email = email.Trim().ToLowerInvariant() }, cancellationToken: ct));

    public async Task AddAsync(User user, string[] roles, CancellationToken ct = default)
    {
        if (roles.Length == 0) throw new ArgumentException("Au moins un rôle est requis.", nameof(roles));

        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        await connection.ExecuteAsync(new CommandDefinition("""
        INSERT INTO Utilisateurs (Id, Nom, Prenom, Email, MotDePasseHash, EidIdentifiantHash,
            EstActif, EstSuspendu, TentativesEchouees, VerrouilleJusqua, DateCreation, SecurityStamp)
        VALUES (@Id, @Nom, @Prenom, @Email, @MotDePasseHash, @EidIdentifiantHash,
            @EstActif, @EstSuspendu, @TentativesEchouees, @VerrouilleJusqua, @DateCreation, @SecurityStamp)
        """, user, tx, cancellationToken: ct));

        var inserted = await connection.ExecuteAsync(new CommandDefinition("""
        INSERT INTO UtilisateurRoles (UtilisateurId, RoleId)
        SELECT @UserId, r.Id FROM Roles r WHERE r.Libelle IN @Roles
        """, new { UserId = user.Id, Roles = roles.Distinct().ToArray() }, tx, cancellationToken: ct));

        // A role name missing from the Roles table → rollback (tx disposed without Commit)
        if (inserted != roles.Distinct().Count())
            throw new InvalidOperationException("Rôle inconnu : " + string.Join(", ", roles));

        tx.Commit();
    }

    public Task UpdateAsync(User user, CancellationToken ct = default) =>
        connection.ExecuteAsync(new CommandDefinition("""
            UPDATE Utilisateurs SET Nom=@Nom, Prenom=@Prenom, Email=@Email, MotDePasseHash=@MotDePasseHash,
                EidIdentifiantHash=@EidIdentifiantHash, EstActif=@EstActif, EstSuspendu=@EstSuspendu,
                TentativesEchouees=@TentativesEchouees, VerrouilleJusqua=@VerrouilleJusqua,
                DateSuppression=@DateSuppression, SecurityStamp=@SecurityStamp, DateModification=SYSUTCDATETIME()
            WHERE Id=@Id
            """, user, cancellationToken: ct));

    public async Task<string[]> GetPermissionsAsync(string userId, CancellationToken ct = default) =>
    (await connection.QueryAsync<string>(new CommandDefinition("""
        SELECT DISTINCT p.Code
        FROM UtilisateurRoles ur
        JOIN RolePermissions rp ON rp.RoleId = ur.RoleId
        JOIN Permissions p      ON p.Id = rp.PermissionId
        WHERE ur.UtilisateurId = @userId
        """, new { userId }, cancellationToken: ct))).ToArray();

    public async Task<string[]> GetAllPermissionCodesAsync(CancellationToken ct = default) =>
        (await connection.QueryAsync<string>(new CommandDefinition(
            "SELECT Code FROM Permissions ORDER BY Code", cancellationToken: ct))).ToArray();

    public async Task<string[]> GetRolesAsync(string userId, CancellationToken ct = default) =>
        (await connection.QueryAsync<string>(new CommandDefinition("""
        SELECT r.Libelle
        FROM UtilisateurRoles ur
        JOIN Roles r ON r.Id = ur.RoleId
        WHERE ur.UtilisateurId = @userId
        ORDER BY r.Libelle
        """, new { userId }, cancellationToken: ct))).ToArray();

    public async Task<bool> EstDernierAdministrateurAsync(string userId, CancellationToken ct = default)
    {
        var administrateurs = (await connection.QueryAsync<string>(new CommandDefinition("""
            SELECT u.Id
            FROM Utilisateurs u
            JOIN UtilisateurRoles ur ON ur.UtilisateurId = u.Id
            JOIN Roles r ON r.Id = ur.RoleId
            WHERE r.Libelle = @Role AND u.EstActif = 1 AND u.EstSuspendu = 0 AND u.DateSuppression IS NULL
            """, new { Role = Roles.Administrateur }, cancellationToken: ct))).AsList();

        return administrateurs.Count == 1 && administrateurs[0] == userId;
    }

    public async Task<string[]> GetAllRolesAsync(CancellationToken ct = default) =>
        (await connection.QueryAsync<string>(new CommandDefinition(
            "SELECT Libelle FROM Roles ORDER BY Libelle", cancellationToken: ct))).ToArray();

    // Replaces all of the user's roles and saves user.SecurityStamp in one transaction.
    public async Task SetRolesAsync(User user, string[] roles, CancellationToken ct = default)
    {
        var distinct = roles.Distinct().ToArray();
        if (distinct.Length == 0) throw new ArgumentException("Au moins un rôle est requis.", nameof(roles));

        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM UtilisateurRoles WHERE UtilisateurId = @Id",
            new { user.Id }, tx, cancellationToken: ct));

        var inserted = await connection.ExecuteAsync(new CommandDefinition("""
        INSERT INTO UtilisateurRoles (UtilisateurId, RoleId)
        SELECT @UserId, r.Id FROM Roles r WHERE r.Libelle IN @Roles
        """, new { UserId = user.Id, Roles = distinct }, tx, cancellationToken: ct));

        // A role name missing from the Roles table → rollback (tx disposed without Commit)
        if (inserted != distinct.Length)
            throw new InvalidOperationException("Rôle inconnu : " + string.Join(", ", distinct));

        await connection.ExecuteAsync(new CommandDefinition("""
        UPDATE Utilisateurs SET SecurityStamp = @SecurityStamp, DateModification = SYSUTCDATETIME()
        WHERE Id = @Id
        """, new { user.Id, user.SecurityStamp }, tx, cancellationToken: ct));

        tx.Commit();
    }

    public async Task<Dictionary<string, string>> GetRoleParUtilisateurAsync(CancellationToken ct = default)
    {
        var rows = await connection.QueryAsync<(string UtilisateurId, string Libelle)>(new CommandDefinition("""
        SELECT ur.UtilisateurId, r.Libelle
        FROM UtilisateurRoles ur
        JOIN Roles r ON r.Id = ur.RoleId
        """, cancellationToken: ct));

        return rows.GroupBy(x => x.UtilisateurId).ToDictionary(g => g.Key, g => g.First().Libelle);
    }
}