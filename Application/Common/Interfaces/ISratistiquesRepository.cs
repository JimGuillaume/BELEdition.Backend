using Application.Models;

namespace Application.Common.Interfaces;

public interface IStatistiquesRepository
{
    // Totaux de l'auteur, éléments supprimés exclus
    Task<StatistiquesDto> GetByAuteurIdAsync(string idAuteur, CancellationToken cancellationToken = default);

    // Totaux de la plateforme. actifsDepuis : un auteur est actif s'il a écrit une scène depuis cette date.
    // Activite ne contient que les mois avec au moins une inscription ou une oeuvre.
    Task<StatistiquesGlobalesDto> GetGlobalesAsync(
        DateTime actifsDepuis, DateTime activiteDepuis, CancellationToken cancellationToken = default);
}
