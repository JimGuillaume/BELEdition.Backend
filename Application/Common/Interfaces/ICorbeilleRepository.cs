using Application.Models;

namespace Application.Common.Interfaces;

public interface ICorbeilleRepository
{
    // Éléments supprimés, le dernier supprimé en premier
    Task<IReadOnlyList<ElementCorbeilleDto>> GetAllAsync(
        bool scenesSeulement, CancellationToken cancellationToken = default);

    // Titre du parent s'il est encore dans la corbeille, sinon null
    Task<string?> GetParentSupprimeAsync(string type, string id, CancellationToken cancellationToken = default);

    // Restaure l'élément et ceux supprimés en même temps que lui ; false s'il n'est pas dans la corbeille
    Task<bool> RestaurerAsync(string type, string id, CancellationToken cancellationToken = default);
}
