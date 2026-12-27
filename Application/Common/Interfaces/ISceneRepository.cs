using Domain.Entities;

namespace Application.Common.Interfaces;

public interface ISceneRepository
{
    // Retourne null si absente ou supprimée
    Task<Scene?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    // Scènes non supprimées du chapitre, triées par Ordre
    Task<IReadOnlyList<Scene>> GetByChapitreIdAsync(string idChapitre, CancellationToken cancellationToken = default);

    // Scènes non supprimées de l'auteur sans chapitre, la dernière modifiée en premier
    Task<IReadOnlyList<Scene>> GetLibresByAuteurIdAsync(string idAuteur, CancellationToken cancellationToken = default);

    Task AddAsync(Scene scene, CancellationToken cancellationToken = default);

    // Retourne false si absente ou supprimée
    Task<bool> UpdateAsync(Scene scene, CancellationToken cancellationToken = default);

    // Soft delete ; retourne false si absente ou déjà supprimée
    Task<bool> DeleteAsync(string id, DateTime dateSuppression, CancellationToken cancellationToken = default);
}
