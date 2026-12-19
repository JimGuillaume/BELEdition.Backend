using Application.Common.Interfaces;
using Application.Models;
using Dapper;
using System.Data;

public sealed class RoleRepository(IDbConnection connection) : IRoleRepository
{
    private const string SelectRoles = """
        SELECT r.Id, r.Libelle, p.Code
        FROM Roles r
        LEFT JOIN RolePermissions rp ON rp.RoleId = r.Id
        LEFT JOIN Permissions p      ON p.Id = rp.PermissionId
        """;

    private static RoleDto[] Grouper(IEnumerable<(int Id, string Libelle, string? Code)> rows) =>
        rows.GroupBy(x => (x.Id, x.Libelle))
            .Select(g => new RoleDto(g.Key.Id, g.Key.Libelle,
                g.Where(x => x.Code != null).Select(x => x.Code!).ToArray()))
            .ToArray();

    public async Task<RoleDto[]> GetRolesWithPermissionsAsync(CancellationToken ct = default) =>
        Grouper(await connection.QueryAsync<(int, string, string?)>(new CommandDefinition(
            SelectRoles + " ORDER BY r.Id, p.Code", cancellationToken: ct)));

    public async Task<RoleDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Grouper(await connection.QueryAsync<(int, string, string?)>(new CommandDefinition(
            SelectRoles + " WHERE r.Id = @id ORDER BY p.Code", new { id }, cancellationToken: ct)))
        .FirstOrDefault();

    public async Task<PermissionDto[]> GetAllPermissionsAsync(CancellationToken ct = default) =>
        (await connection.QueryAsync<PermissionDto>(new CommandDefinition(
            "SELECT Code, Description FROM Permissions ORDER BY Code", cancellationToken: ct))).ToArray();

    // Remplace toutes les permissions du rôle en une transaction.
    public async Task SetPermissionsAsync(int roleId, string[] codes, CancellationToken ct = default)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
        using var tx = connection.BeginTransaction();

        await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM RolePermissions WHERE RoleId = @roleId", new { roleId }, tx, cancellationToken: ct));

        if (codes.Length > 0)
            await connection.ExecuteAsync(new CommandDefinition("""
                INSERT INTO RolePermissions (RoleId, PermissionId)
                SELECT @roleId, p.Id FROM Permissions p WHERE p.Code IN @codes
                """, new { roleId, codes }, tx, cancellationToken: ct));

        tx.Commit();
    }
}