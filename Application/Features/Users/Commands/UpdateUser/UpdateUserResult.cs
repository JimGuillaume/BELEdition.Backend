using Application.Models;

namespace Application.Features.Users.Commands.UpdateUser;

public enum UpdateUserStatus { Ok, Introuvable, EmailPris, DernierAdministrateur }

public sealed record UpdateUserResult(UpdateUserStatus Status, UserDto? User = null, string? Erreur = null)
{
    public static UpdateUserResult Ok(UserDto user) => new(UpdateUserStatus.Ok, user);
    public static UpdateUserResult Introuvable() => new(UpdateUserStatus.Introuvable);
    public static UpdateUserResult EmailPris() =>
        new(UpdateUserStatus.EmailPris, Erreur: "Un compte existe déjà avec cette adresse e-mail.");
    public static UpdateUserResult DernierAdministrateur() =>
        new(UpdateUserStatus.DernierAdministrateur,
            Erreur: "Le dernier administrateur ne peut pas être suspendu ni désactivé.");
}
