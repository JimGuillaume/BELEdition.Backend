using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Common.Security;

namespace Application.Features.Users.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler(IUserRepository users, IPasswordHasher hasher, IJwtTokenGenerator jwt)
    : IRequestHandler<ChangePasswordCommand, ChangePasswordResult>
{
    public async Task<ChangePasswordResult> Handle(ChangePasswordCommand r, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(r.UserId, ct);
        if (user is null || user.EstSupprime) return ChangePasswordResult.Introuvable();
        if (user.MotDePasseHash is null) return ChangePasswordResult.PasDeMotDePasse();

        // Même verrou que la connexion : sinon cet endpoint permettrait de deviner le mot de passe sans limite.
        // Vérifié AVANT Verify : UpdateTentativesEchouees() lève une exception si déjà verrouillé.
        if (user.VerrouilleJusqua > DateTime.UtcNow) return ChangePasswordResult.Verrouille();

        if (hasher.Verify(user.MotDePasseHash, r.MotDePasseActuel ?? "") == PasswordCheck.Echec)
        {
            user.UpdateTentativesEchouees();
            await users.UpdateAsync(user, ct);
            return user.VerrouilleJusqua > DateTime.UtcNow
                ? ChangePasswordResult.Verrouille()
                : ChangePasswordResult.MauvaisMotDePasse();
        }

        var erreur = PasswordPolicy.Valider(r.NouveauMotDePasse);
        if (erreur is not null) return ChangePasswordResult.Invalide(erreur);
        if (r.NouveauMotDePasse == r.MotDePasseActuel)
            return ChangePasswordResult.Invalide("Le nouveau mot de passe doit être différent de l'actuel.");

        // Nouveau SecurityStamp : tous les JWT émis avant ce changement deviennent invalides.
        user.UpdatePassword(hasher.Hash(r.NouveauMotDePasse));
        await users.UpdateAsync(user, ct);

        // Nouveau JWT pour la session en cours, qui reste connectée.
        return ChangePasswordResult.Ok(jwt.Generate(user));
    }
}
