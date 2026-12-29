using Application.Models;

namespace Application.Common.Interfaces;

public interface IStatistiquesRepository
{
    // Totaux de l'auteur, éléments supprimés exclus
    Task<StatistiquesDto> GetByAuteurIdAsync(string idAuteur, CancellationToken cancellationToken = default);
}
