using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Security;

public static class Permissions
{
    public const string UtilisateurGerer = "UTILISATEUR_GERER";
    public const string RoleGerer = "ROLE_GERER";
    public const string PaiementConsulter = "PAIEMENT_CONSULTER";
    public const string CorbeilleRestaurer = "CORBEILLE_RESTAURER";
    public const string OeuvreGerer = "OEUVRE_GERER";
    public const string OeuvreLireToutes = "OEUVRE_LIRE_TOUTES";
    public const string RemarqueCreer = "REMARQUE_CREER";
    public const string SceneGererToutes = "SCENE_GERER_TOUTES";
    public const string StatistiquesConsulter = "STATISTIQUES_CONSULTER";

    public static readonly string[] All =
    [
        UtilisateurGerer, RoleGerer, PaiementConsulter, CorbeilleRestaurer,
        OeuvreGerer, OeuvreLireToutes, RemarqueCreer, SceneGererToutes,
        StatistiquesConsulter
    ];
}
