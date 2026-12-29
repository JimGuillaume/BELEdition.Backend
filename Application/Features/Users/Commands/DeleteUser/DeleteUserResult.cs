namespace Application.Features.Users.Commands.DeleteUser;

public enum DeleteUserStatus { Ok, Introuvable, DernierAdministrateur }

public sealed record DeleteUserResult(DeleteUserStatus Status, string? Erreur = null)
{
    public static DeleteUserResult Ok() => new(DeleteUserStatus.Ok);
    public static DeleteUserResult Introuvable() => new(DeleteUserStatus.Introuvable);
    public static DeleteUserResult DernierAdministrateur() =>
        new(DeleteUserStatus.DernierAdministrateur, "Le dernier administrateur ne peut pas être supprimé.");
}
