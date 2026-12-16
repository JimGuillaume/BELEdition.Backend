namespace Application.Features.Users.Commands.ChangePassword;

public enum ChangePasswordStatus { Ok, Introuvable, PasDeMotDePasse, MauvaisMotDePasse, Invalide, Verrouille }

public sealed record ChangePasswordResult(ChangePasswordStatus Status, string? Token = null, string? Erreur = null)
{
    public static ChangePasswordResult Ok(string token) => new(ChangePasswordStatus.Ok, token);
    public static ChangePasswordResult Introuvable() => new(ChangePasswordStatus.Introuvable);
    public static ChangePasswordResult PasDeMotDePasse() =>
        new(ChangePasswordStatus.PasDeMotDePasse, Erreur: "Ce compte se connecte avec itsme : il n'a pas de mot de passe.");
    public static ChangePasswordResult MauvaisMotDePasse() =>
        new(ChangePasswordStatus.MauvaisMotDePasse, Erreur: "Le mot de passe actuel est incorrect.");
    public static ChangePasswordResult Invalide(string erreur) => new(ChangePasswordStatus.Invalide, Erreur: erreur);
    public static ChangePasswordResult Verrouille() =>
        new(ChangePasswordStatus.Verrouille, Erreur: "Trop de tentatives : compte temporairement verrouillé.");
}
