using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;

namespace Api.Common;

// Identité lue sur la carte. Le numéro national n'est jamais gardé, seulement son hash.
public sealed record InscriptionEid(string EidHash, string Nom, string Prenom);

// Entre la lecture de la carte et l'envoi du formulaire, l'identité reste côté serveur :
// le navigateur ne reçoit qu'un code aléatoire (10 min) et ne peut donc pas la modifier.
public sealed class InscriptionEidStore(IMemoryCache cache)
{
    public string Creer(InscriptionEid identite)
    {
        var code = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        cache.Set(Cle(code), identite, TimeSpan.FromMinutes(10));
        return code;
    }

    // Ne consomme pas le code : l'utilisateur peut corriger son e-mail et renvoyer le formulaire
    public InscriptionEid? Lire(string code) =>
        cache.TryGetValue(Cle(code), out InscriptionEid? identite) ? identite : null;

    public void Supprimer(string code) => cache.Remove(Cle(code));

    private static string Cle(string code) => "inscription-eid:" + code;
}
