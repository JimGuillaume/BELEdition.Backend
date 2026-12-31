using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace Application.Common.Validation;

// Règles communes à l'inscription et à la modification du profil.
// Longueurs = colonnes de la table Utilisateurs.
public static class ReglesUtilisateur
{
    public static IRuleBuilderOptions<T, string> NomValide<T>(this IRuleBuilder<T, string> regle) =>
        regle.NotEmpty().MaximumLength(100);

    // Même contrôle que User.SetEmail, qui lèverait sinon une ArgumentException (500)
    public static IRuleBuilderOptions<T, string> EmailValide<T>(this IRuleBuilder<T, string> regle) =>
        regle
            .NotEmpty()
            .MaximumLength(255)
            .Must(email => new EmailAddressAttribute().IsValid(email))
            .WithMessage("L'adresse e-mail n'est pas valide.");
}
