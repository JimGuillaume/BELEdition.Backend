using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IUniversRepository
{
    // Retourne null si absent ou supprimé
    Task<Univers?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    // Univers non supprimés de l'auteur, triés par nom
    Task<IReadOnlyList<Univers>> GetByAuteurIdAsync(string idAuteur, CancellationToken cancellationToken = default);

    // Univers non supprimés contenant la fiche, triés par nom
    Task<IReadOnlyList<Univers>> GetByFicheIdAsync(string idFiche, CancellationToken cancellationToken = default);

    // Nombre d'ids correspondant à un univers non supprimé de l'auteur
    Task<int> CompterAsync(
        IReadOnlyCollection<string> ids, string idAuteur, CancellationToken cancellationToken = default);

    Task AddAsync(
        Univers univers, IReadOnlyCollection<string> idsFiches, CancellationToken cancellationToken = default);

    // idsFiches null = liaisons inchangées ; retourne false si absent ou supprimé
    Task<bool> UpdateAsync(
        Univers univers, IReadOnlyCollection<string>? idsFiches, CancellationToken cancellationToken = default);

    // Soft delete ; retourne false si absent ou déjà supprimé
    Task<bool> DeleteAsync(
        string id, DateTime dateSuppression, bool supprimerFiches, CancellationToken cancellationToken = default);
}
