namespace Application.Models;

// Tableau de bord du back-office : toute la plateforme, éléments supprimés exclus (sauf Corbeille)
public sealed record StatistiquesGlobalesDto(
    TotauxDto Totaux,
    CorbeilleDto Corbeille,
    IReadOnlyList<ActiviteMoisDto> Activite);

public sealed record TotauxDto(
    int NbAuteurs,
    int NbAuteursSuspendus,
    int NbAuteursActifs,
    int NbOeuvres,
    int NbMots);

// Éléments supprimés, par type
public sealed record CorbeilleDto(
    int NbOeuvres,
    int NbChapitres,
    int NbScenes,
    int NbUnivers,
    int NbFiches);

public sealed record ActiviteMoisDto(
    int Annee,
    int Mois,
    int NbInscriptions,
    int NbOeuvres);
