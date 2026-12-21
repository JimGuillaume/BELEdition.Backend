namespace Application.Features.Users.Commands.UpdateUserRoles;

public enum UpdateUserRolesStatus { Ok, Introuvable, Invalide }

public sealed record UpdateUserRolesResult(UpdateUserRolesStatus Status, string[]? Roles = null, string? Erreur = null)
{
    public static UpdateUserRolesResult Ok(string[] roles) => new(UpdateUserRolesStatus.Ok, roles);
    public static UpdateUserRolesResult Introuvable() => new(UpdateUserRolesStatus.Introuvable);
    public static UpdateUserRolesResult Invalide(string erreur) => new(UpdateUserRolesStatus.Invalide, Erreur: erreur);
}