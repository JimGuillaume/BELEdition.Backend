using Application.Common.Interfaces;
using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Statistiques.Queries.GetStatistiquesGlobales;

public sealed class GetStatistiquesGlobalesQueryHandler(IStatistiquesRepository statistiquesRepository)
    : IRequestHandler<GetStatistiquesGlobalesQuery, StatistiquesGlobalesDto>
{
    private const int JoursActif = 30;
    private const int NbMois = 12;

    public async Task<StatistiquesGlobalesDto> Handle(
        GetStatistiquesGlobalesQuery request, CancellationToken cancellationToken)
    {
        var maintenant = DateTime.UtcNow;
        // Mois en cours + les 11 précédents
        var premierMois = new DateTime(maintenant.Year, maintenant.Month, 1, 0, 0, 0, DateTimeKind.Utc)
            .AddMonths(1 - NbMois);

        var statistiques = await statistiquesRepository.GetGlobalesAsync(
            maintenant.AddDays(-JoursActif), premierMois, cancellationToken);

        // Un mois sans activité est absent du résultat SQL : on le remet à 0
        var parMois = statistiques.Activite.ToDictionary(a => (a.Annee, a.Mois));
        var activite = Enumerable.Range(0, NbMois)
            .Select(i => premierMois.AddMonths(i))
            .Select(m => parMois.GetValueOrDefault((m.Year, m.Month)) ?? new ActiviteMoisDto(m.Year, m.Month, 0, 0))
            .ToList();

        return statistiques with { Activite = activite };
    }
}
