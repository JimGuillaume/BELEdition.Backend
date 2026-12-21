using Application.Models;

namespace Application.Common.Interfaces;

public interface IRoleRepository
{
    Task<RoleDto[]> GetRolesWithPermissionsAsync(CancellationToken ct = default);
    Task<RoleDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PermissionDto[]> GetAllPermissionsAsync(CancellationToken ct = default);
    Task SetPermissionsAsync(int roleId, string[] codes, CancellationToken ct = default);
}