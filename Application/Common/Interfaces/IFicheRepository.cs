using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IFicheRepository
{
    // Retourne null si absente ou supprimée
    Task<Fiche?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    // Fiches non supprimées de l'auteur, triées par nom ; typeFiche null = tous les types
    Task<IReadOnlyList<Fiche>> GetByAuteurIdAsync(
        string idAuteur, string? typeFiche, CancellationToken cancellationToken = default);

    // Fiches non supprimées de l'univers, triées par nom
    Task<IReadOnlyList<Fiche>> GetByUniversIdAsync(string idUnivers, CancellationToken cancellationToken = default);

    // Nombre d'ids correspondant à une fiche non supprimée de l'auteur
    Task<int> CompterAsync(
        IReadOnlyCollection<string> ids, string idAuteur, CancellationToken cancellationToken = default);

    Task AddAsync(Fiche fiche, IReadOnlyCollection<string> idsUnivers, CancellationToken cancellationToken = default);

    // idsUnivers null = liaisons inchangées ; retourne false si absente ou supprimée
    Task<bool> UpdateAsync(
        Fiche fiche, IReadOnlyCollection<string>? idsUnivers, CancellationToken cancellationToken = default);

    // Soft delete ; retourne false si absente ou déjà supprimée
    Task<bool> DeleteAsync(string id, DateTime dateSuppression, CancellationToken cancellationToken = default);
}
