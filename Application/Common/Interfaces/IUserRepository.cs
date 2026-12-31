using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<User[]> GetAllAsync(CancellationToken ct = default);
    Task<User[]> GetAllActiveAsync(CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByEidHashAsync(string eidHash, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, string[] roles, CancellationToken ct = default);
    Task UpdateAsync(User user, CancellationToken ct = default);
    Task<string[]> GetPermissionsAsync(string userId, CancellationToken ct = default);
    //Task<string[]> GetAllPermissionCodesAsync(CancellationToken ct = default);
    Task<string[]> GetRolesAsync(string userId, CancellationToken ct = default);
    // true si l'utilisateur est le seul administrateur encore actif (ni suspendu, ni supprimé)
    Task<bool> EstDernierAdministrateurAsync(string userId, CancellationToken ct = default);
    Task<string[]> GetAllRolesAsync(CancellationToken ct = default);
    Task SetRolesAsync(User user, string[] roles, CancellationToken ct = default);
    Task<Dictionary<string, string>> GetRoleParUtilisateurAsync(CancellationToken ct = default);
}