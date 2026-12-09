using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IChapitreRepository
{
    // Retourne null si absent ou supprimé
    Task<Chapitre?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    // Chapitres non supprimés de l'oeuvre, triés par Ordre
    Task<IReadOnlyList<Chapitre>> GetByOeuvreIdAsync(string idOeuvre, CancellationToken cancellationToken = default);

    Task AddAsync(Chapitre chapitre, CancellationToken cancellationToken = default);

    // Retourne false si absent ou supprimé
    Task<bool> UpdateAsync(Chapitre chapitre, CancellationToken cancellationToken = default);

    // Soft delete ; retourne false si absent ou déjà supprimé
    Task<bool> DeleteAsync(string id, DateTime dateSuppression, CancellationToken cancellationToken = default);
}
