namespace Application.Common.Security;

// Règles de mot de passe partagées par l'inscription et le changement de mot de passe.
// Mêmes règles que le schéma zod `motDePasse` côté frontend.
public static class PasswordPolicy
{
    public const int LongueurMin = 12;

    public static string? Valider(string? mdp)
    {
        if (string.IsNullOrEmpty(mdp) || mdp.Length < LongueurMin)
            return $"Le mot de passe doit contenir au moins {LongueurMin} caractères.";
        if (!mdp.Any(char.IsUpper) || !mdp.Any(char.IsLower) || !mdp.Any(char.IsDigit))
            return "Le mot de passe doit contenir une majuscule, une minuscule et un chiffre.";
        return null;
    }
}
