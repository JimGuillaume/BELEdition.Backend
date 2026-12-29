using Application.Models;

namespace Application.Common.Interfaces;

public interface IRechercheRepository
{
    // Éléments non supprimés dont le titre ou la description contient le terme, sans tenir compte
    // de la casse ni des accents ; pour chaque type, titres d'abord et limiteParType résultats au plus.
    // toutesLesOeuvres : oeuvres et chapitres de tous les auteurs ; univers et fiches restent ceux de l'utilisateur
    Task<IReadOnlyList<ResultatRechercheDto>> RechercherAsync(
        string terme,
        string idUtilisateur,
        bool toutesLesOeuvres,
        int limiteParType,
        CancellationToken cancellationToken = default);
}
