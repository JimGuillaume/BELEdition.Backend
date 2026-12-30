using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;

namespace Application.Common.Security;

// Droits de l'utilisateur connecté sur une oeuvre, un chapitre ou une scène.
// Lire  : l'auteur, ou OEUVRE_LIRE_TOUTES (+ SCENE_GERER_TOUTES pour les scènes)
// Gérer : l'auteur avec OEUVRE_GERER, ou SCENE_GERER_TOUTES pour les scènes
// Chaque méthode Verifier* lève une AccesRefuseException (403) si le droit manque.
public sealed class ControleAcces(IUtilisateurCourant utilisateur, IChapitreRepository chapitreRepository)
{
    private bool GereSesOeuvres => utilisateur.APermission(Permissions.OeuvreGerer);

    private bool GereToutesLesScenes => utilisateur.APermission(Permissions.SceneGererToutes);

    public bool LitToutesLesOeuvres => utilisateur.APermission(Permissions.OeuvreLireToutes);

    public string IdUtilisateur => utilisateur.Id ?? throw new AccesRefuseException();

    // --- oeuvres et chapitres ---
    public void VerifierLecture(string idAuteur) => Exiger(EstSoi(idAuteur) || LitToutesLesOeuvres);

    public void VerifierGestion(string? idAuteur) => Exiger(EstSoi(idAuteur) && GereSesOeuvres);

    // --- scènes ---
    public async Task VerifierLectureAsync(Scene scene, CancellationToken cancellationToken) =>
        Exiger(LitToutesLesOeuvres || GereToutesLesScenes || await EstAuteurAsync(scene, cancellationToken));

    public async Task VerifierGestionAsync(Scene scene, CancellationToken cancellationToken) =>
        Exiger(GereToutesLesScenes || (GereSesOeuvres && await EstAuteurAsync(scene, cancellationToken)));

    public void VerifierLectureScenes(Chapitre chapitre) =>
        Exiger(LitToutesLesOeuvres || GereToutesLesScenes || EstSoi(chapitre.IdAuteur));

    // Placer une scène dans un chapitre ; null = scène libre
    public async Task VerifierPlacementSceneAsync(string? idChapitre, CancellationToken cancellationToken) =>
        Exiger(GereToutesLesScenes
               || (GereSesOeuvres && (idChapitre is null || await EstAuteurChapitreAsync(idChapitre, cancellationToken))));

    // L'auteur du chapitre a aussi la main sur les scènes qu'un éditeur y a créées,
    // et sur les anciennes scènes sans IdAuteur
    private async Task<bool> EstAuteurAsync(Scene scene, CancellationToken cancellationToken) =>
        EstSoi(scene.IdAuteur)
        || (scene.IdChapitre is not null && await EstAuteurChapitreAsync(scene.IdChapitre, cancellationToken));

    private async Task<bool> EstAuteurChapitreAsync(string idChapitre, CancellationToken cancellationToken)
    {
        var chapitre = await chapitreRepository.GetByIdAsync(idChapitre, cancellationToken);

        return EstSoi(chapitre?.IdAuteur);
    }

    // --- corbeille ---
    // CORBEILLE_RESTAURER : tout ; SCENE_GERER_TOUTES (personnel d'édition) : seulement les scènes
    public bool RestaureTout => utilisateur.APermission(Permissions.CorbeilleRestaurer);

    public void VerifierCorbeille() => Exiger(RestaureTout || GereToutesLesScenes);

    public void VerifierRestauration(string type) =>
        Exiger(RestaureTout || (GereToutesLesScenes && type == TypesCorbeille.Scene));

    private bool EstSoi(string? idAuteur) => idAuteur is not null && idAuteur == utilisateur.Id;

    private static void Exiger(bool autorise)
    {
        if (!autorise) throw new AccesRefuseException();
    }
}
