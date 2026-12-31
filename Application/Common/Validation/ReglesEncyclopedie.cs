using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Common.Validation;

// Règles qui dépendent des données en base, donc vérifiées par les handlers.
// Chaque méthode Exiger* lève une ValidationException (400) si la règle n'est pas respectée.
public static class ReglesEncyclopedie
{
    // Dapper crée un paramètre SQL par id et SQL Server en accepte 2100 au plus
    public const int MaxLiaisons = 1000;

    // Une liaison ne peut relier que des données du même auteur.
    // Message identique pour un id inconnu et un id d'autrui : on ne révèle pas son existence.
    public static async Task ExigerFichesDeAsync(
        this IFicheRepository repository, IReadOnlyCollection<string> ids, string idAuteur,
        CancellationToken cancellationToken)
    {
        if (ids.Count > 0 && await repository.CompterAsync(ids, idAuteur, cancellationToken) != ids.Count)
        {
            throw Erreur("IdsFiches", "Une ou plusieurs fiches n'existent pas.");
        }
    }

    public static async Task ExigerUniversDeAsync(
        this IUniversRepository repository, IReadOnlyCollection<string> ids, string idAuteur,
        CancellationToken cancellationToken)
    {
        if (ids.Count > 0 && await repository.CompterAsync(ids, idAuteur, cancellationToken) != ids.Count)
        {
            throw Erreur("IdsUnivers", "Un ou plusieurs univers n'existent pas.");
        }
    }

    // Refuse un attribut qui n'appartient pas au type de la fiche (ex. Usage sur un LIEU)
    public static void ExigerAttributsDuType(Fiche fiche)
    {
        var erreurs = new List<ValidationFailure>();

        Verifier(nameof(Fiche.Usage), fiche.Usage, TypesFiche.Objet);
        Verifier(nameof(Fiche.MoyenAcces), fiche.MoyenAcces, TypesFiche.Lieu);
        Verifier(nameof(Fiche.Temporalite), fiche.Temporalite, TypesFiche.Evenement);
        Verifier(nameof(Fiche.Cause), fiche.Cause, TypesFiche.Evenement);
        Verifier(nameof(Fiche.Effets), fiche.Effets, TypesFiche.Evenement);

        if (erreurs.Count > 0)
        {
            throw new ValidationException(erreurs);
        }

        void Verifier(string attribut, string? valeur, string type)
        {
            if (!string.IsNullOrEmpty(valeur) && fiche.TypeFiche != type)
            {
                erreurs.Add(new ValidationFailure(attribut, $"Réservé aux fiches de type {type}."));
            }
        }
    }

    private static ValidationException Erreur(string propriete, string message) =>
        new([new ValidationFailure(propriete, message)]);
}
